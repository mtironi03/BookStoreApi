using BookStoreApi.DTOs;
using FluentValidation;

namespace BookStoreApi.Validators
{
    /// <summary>
    /// Classe di validazione per il Data Transfer Object <see cref="RegisterUserDto"/>.
    /// Intercetta le richieste di registrazione per garantire che le credenziali e i dati di contatto 
    /// forniti dal client rispettino i vincoli minimi di sicurezza e formato prima dell'elaborazione.
    /// </summary>
    public class RegisterUserDtoValidator : AbstractValidator<RegisterUserDto>
    {
        /// <summary>
        /// Inizializza una nuova istanza di <see cref="RegisterUserDtoValidator"/>, 
        /// costruendo la pipeline delle regole di validazione per i campi di iscrizione.
        /// </summary>
        public RegisterUserDtoValidator()
        {
            // Regole per lo Username: assicura che il campo sia popolato e applica vincoli dimensionali 
            // per evitare identificativi troppo brevi o anomalie di formattazione nel database.
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Lo username è obbligatorio.")
                .Length(3, 20).WithMessage("Lo username deve essere compreso tra 3 e 20 caratteri.");

            // Regole per l'Email: garantisce la presenza del dato e delega al validatore integrato 
            // la verifica formale della stringa secondo gli standard RFC per gli indirizzi di posta elettronica.
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("L'indirizzo email è obbligatorio.")
                .EmailAddress().WithMessage("L'indirizzo email non è in un formato valido.");

            // Regole per la Password: forza l'inserimento della credenziale e stabilisce 
            // una policy di sicurezza di base richiedendo una lunghezza minima.
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La password è obbligatoria.")
                .MinimumLength(6).WithMessage("La password deve essere di almeno 6 caratteri.");
        }
    }
}