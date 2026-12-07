using BookStoreApi.Data;
using BookStoreApi.Dtos;
using BookStoreApi.DTOs;
using BookStoreApi.Middlewares;
using BookStoreApi.Models;
using BookStoreApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BookStoreApi.Controllers
{
    /// <summary>
    /// Controller per la gestione dell'autenticazione: registrazione utente, 
    /// verifica dell'identità tramite OTP via email e rilascio token JWT per l'accesso.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly BookStoreContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public AuthController(BookStoreContext context, IConfiguration configuration, IEmailService emailService, ILogger<GlobalExceptionHandler> logger)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
            _logger = logger;
        }

        /// <summary>
        /// Registra un nuovo account. Salva l'utente a database e avvia il processo di verifica inviando un OTP.
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            // Controlla l'assenza di duplicati per username ed email
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            {
                return BadRequest("Questo username è già in uso.");
            }

            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower()))
            {
                return BadRequest("Questo indirizzo email è già registrato.");
            }

            // Genera l'hash della password tramite BCrypt per l'archiviazione sicura
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            // Genera un codice OTP crittograficamente sicuro a 6 cifre valido per 15 minuti
            string otpCode = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
            DateTime expiryTime = DateTime.UtcNow.AddMinutes(15);

            // Istanzia il nuovo utente. Assegna dinamicamente il ruolo Admin in base al dominio dell'email.
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = dto.Email.EndsWith("admin@miosito.com", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Customer",
                IsEmailVerified = false,
                VerificationCode = otpCode,
                VerificationCodeExpiryTime = expiryTime
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            try
            {
                // Prepara e invia il payload dell'email di verifica
                string emailSubject = "Conferma il tuo account - BookStore API";
                string emailBody = $@"
                <h2>Benvenuto su BookStore API, {user.Username}!</h2>
                <p>Grazie per esserti registrato. Usa il seguente codice OTP per verificare la tua email:</p>
                <h1 style='color: #0275d8; letter-spacing: 5px;'>{otpCode}</h1>
                <p>Il codice scadrà tra 15 minuti.</p>";

                await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
            }
            catch (Exception ex)
            {
                // Gestione del fallimento dell'invio email: l'utente viene salvato, ma si notifica l'errore
                _logger.LogError(ex, "Errore durante l'invio dell'email di verifica OTP per l'utente {UserId}", user.Id);

                return Ok(new
                {
                    Success = true,
                    Message = "Registrazione completata, ma si è verificato un errore nell'invio dell'email di verifica. Potrai richiederne una nuova in seguito."
                });
            }

            return Ok(new
            {
                Success = true,
                Message = "Registrazione completata con successo! Controlla la tua casella di posta per il codice di verifica."
            });
        }

        /// <summary>
        /// Confronta l'OTP fornito con quello a database per attivare l'account dell'utente.
        /// </summary>
        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            if (user == null)
            {
                return NotFound("Utente non trovato.");
            }

            // Verifica che l'account non sia già stato attivato
            if (user.IsEmailVerified)
            {
                return BadRequest("L'email è già stata verificata. Puoi effettuare il login.");
            }

            // Valida la corrispondenza dell'OTP
            if (user.VerificationCode != dto.Code)
            {
                return BadRequest("Il codice di verifica non è corretto.");
            }

            // Controlla che la finestra temporale di validità dell'OTP non sia scaduta
            if (user.VerificationCodeExpiryTime < DateTime.UtcNow)
            {
                return BadRequest("Il codice di verifica è scaduto. Richiedine uno nuovo.");
            }

            // Attiva l'utente ed elimina i dati temporanei del codice OTP
            user.IsEmailVerified = true;
            user.VerificationCode = null;
            user.VerificationCodeExpiryTime = null;

            await _context.SaveChangesAsync();

            return Ok("Email verificata con successo! Ora puoi effettuare il login.");
        }

        /// <summary>
        /// Esegue l'autenticazione tramite credenziali e rilascia un token JWT se l'email è verificata.
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user == null)
            {
                return Unauthorized("Credenziali non valide (Username errato).");
            }

            // Confronta la password fornita in chiaro con l'hash a database
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                return Unauthorized("Credenziali non valide (Password errata).");
            }

            // Blocca l'accesso se l'account non ha completato l'iter di attivazione
            if (!user.IsEmailVerified)
            {
                return Unauthorized("Account non attivo. Controlla la tua casella di posta per verificare l'indirizzo email.");
            }

            // Genera il token autorizzativo
            string token = GenerateJwtToken(user);

            return Ok(new { Token = token });
        }

        /// <summary>
        /// Genera e invia un nuovo codice OTP per gli account non ancora attivati.
        /// </summary>
        [HttpPost("resend-code")]
        public async Task<IActionResult> ResendCode([FromBody] ResendCodeDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            if (user == null)
            {
                return NotFound("Utente non trovato.");
            }

            if (user.IsEmailVerified)
            {
                return BadRequest("Questo account è già stato verificato.");
            }

            // Genera un nuovo OTP aggiornando la scadenza a 15 minuti da ora
            string newOtpCode = Random.Shared.Next(100000, 999999).ToString();
            user.VerificationCode = newOtpCode;
            user.VerificationCodeExpiryTime = DateTime.UtcNow.AddMinutes(15);

            await _context.SaveChangesAsync();

            try
            {
                string emailSubject = "Nuovo codice di verifica - BookStore API";
                string emailBody = $@"
            <h2>Ciao {user.Username},</h2>
            <p>Hai richiesto un nuovo codice di verifica. Usa il seguente codice OTP per attivare il tuo account:</p>
            <h1 style='color: #d9534f; letter-spacing: 5px;'>{newOtpCode}</h1>
            <p>Questo codice scadrà tra 15 minuti.</p>";

                await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
            }
            catch (Exception ex)
            {
                return Ok("Nuovo codice generato nel sistema, ma si è verificato un errore nell'invio dell'email.");
            }

            return Ok("Un nuovo codice di verifica è stato inviato alla tua casella di posta.");
        }

        /// <summary>
        /// Costruisce e firma il token JWT con i claim dell'utente.
        /// </summary>
        private string GenerateJwtToken(User user)
        {
            // Definisce i claim (payload) da includere nel token
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            // Estrae la chiave segreta dalla configurazione per la firma simmetrica
            var keyBytes = Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]!);
            var symmetricKey = new SymmetricSecurityKey(keyBytes);
            var credentials = new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256);

            // Configura il token impostando scadenza, emittente, audience e credenziali di firma
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JwtSettings:ExpirationInMinutes"]!)),
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                SigningCredentials = credentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenObject = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(tokenObject);
        }
    }
}