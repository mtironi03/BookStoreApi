using BookStoreApi.DTOs;
using FluentValidation;

namespace BookStoreApi.Validators
{
    /// <summary>
    /// Classe di validazione per il Data Transfer Object <see cref="VerifyEmailDto"/>.
    /// Intercetta le richieste di verifica dell'account per garantire che l'indirizzo email 
    /// e il token OTP (One-Time Password) forniti dal client rispettino i formati attesi 
    /// prima di interrogare il database.
    /// </summary>
    public class VerifyEmailDtoValidator : AbstractValidator<VerifyEmailDto>
    {
        /// <summary>
        /// Inizializza una nuova istanza di <see cref="VerifyEmailDtoValidator"/>, 
        /// costruendo la pipeline delle regole di validazione per il processo di conferma email.
        /// </summary>
        public VerifyEmailDtoValidator()
        {
            // Regole per l'Email: garantisce la presenza del dato e delega al validatore integrato 
            // la verifica formale della stringa secondo gli standard RFC per gli indirizzi di posta elettronica.
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress().WithMessage("L'indirizzo email non è valido.");

            // Regole per il Codice di Verifica: assicura che il campo sia popolato e che 
            // corrisponda all'esatta lunghezza (6 caratteri) del token OTP generato dal sistema.
            RuleFor(x => x.Code)
                .NotEmpty()
                .Length(6).WithMessage("Il codice di verifica deve essere lungo 6 caratteri.");
        }
    }
}