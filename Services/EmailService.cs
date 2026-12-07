using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace BookStoreApi.Services
{
    /// <summary>
    /// Servizio concreto per la gestione e l'invio della posta elettronica.
    /// Implementa il contratto <see cref="IEmailService"/> e utilizza la libreria MailKit 
    /// per la comunicazione sicura tramite protocollo SMTP.
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        /// <summary>
        /// Inizializza una nuova istanza di <see cref="EmailService"/>.
        /// </summary>
        /// <param name="config">L'interfaccia di configurazione iniettata tramite Dependency Injection per accedere ad appsettings.json.</param>
        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        /// <summary>
        /// Compone e trasmette un messaggio di posta elettronica in modo asincrono.
        /// </summary>
        /// <param name="toEmail">L'indirizzo di posta elettronica del destinatario.</param>
        /// <param name="subject">L'oggetto dell'email.</param>
        /// <param name="body">Il corpo del messaggio formattato in HTML.</param>
        /// <returns>Un Task che rappresenta l'operazione asincrona di invio.</returns>
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            // Istanziazione del contenitore del messaggio secondo lo standard MIME
            var email = new MimeMessage();

            // Configurazione del mittente (recuperato dai segreti o dalle impostazioni di configurazione)
            email.From.Add(new MailboxAddress(
                _config["SmtpSettings:SenderName"],
                _config["SmtpSettings:SenderEmail"]
            ));

            // Aggiunta del destinatario (con parsing automatico dell'indirizzo)
            email.To.Add(MailboxAddress.Parse(toEmail));

            // Impostazione dell'oggetto
            email.Subject = subject;

            // Costruzione del corpo dell'email delegando il rendering HTML a BodyBuilder
            var builder = new BodyBuilder { HtmlBody = body };
            email.Body = builder.ToMessageBody();

            // Inizializzazione del client SMTP di MailKit.
            // L'istruzione 'using var' garantisce il corretto smaltimento (Dispose) 
            // delle risorse di rete non gestite al termine dell'ambito di esecuzione.
            using var smtp = new SmtpClient();

            // Connessione al server SMTP applicando il protocollo di sicurezza StartTLS
            await smtp.ConnectAsync(
                _config["SmtpSettings:Host"],
                int.Parse(_config["SmtpSettings:Port"]!),
                SecureSocketOptions.StartTls);

            // Autenticazione con le credenziali del servizio di posta
            await smtp.AuthenticateAsync(
                _config["SmtpSettings:Username"],
                _config["SmtpSettings:Password"]);

            // Trasmissione del payload
            await smtp.SendAsync(email);

            // Chiusura pulita della sessione SMTP
            await smtp.DisconnectAsync(true);
        }
    }
}