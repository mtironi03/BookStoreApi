using FluentValidation;
using BookStoreApi.DTOs;


namespace BookStoreApi.Validators
{
    /// <summary>
    /// Classe di validazione per il Data Transfer Object <see cref="CreateAuthorDto"/>.
    /// Utilizza la libreria FluentValidation per disaccoppiare e centralizzare le regole 
    /// di integrità dei dati in ingresso, mantenendo puliti i controller e le entità di dominio.
    /// </summary>
    public class CreateAuthorDtoValidator : AbstractValidator<CreateAuthorDto>
    {
        /// <summary>
        /// Inizializza una nuova istanza di <see cref="CreateAuthorDtoValidator"/> configurando 
        /// la pipeline delle regole (ruleset) per ciascuna proprietà esposta dal DTO.
        /// </summary>
        public CreateAuthorDtoValidator()
        {
            // Regole di validazione per il nome di battesimo
            RuleFor(a => a.FirstName)
                .NotEmpty().WithMessage("Il nome dell'autore è obbligatorio.")
                .MaximumLength(50).WithMessage("Il nome dell'autore non può superare i 50 caratteri");

            // Regole di validazione per il cognome
            RuleFor(a => a.LastName)
                .NotEmpty().WithMessage("Il cognome dell'autore è obbligatorio.")
                .MaximumLength(50).WithMessage("Il cognome dell'autore non può superare i 50 caratteri");

            // Regole di validazione per l'anno di nascita: garantisce che il dato sia fornito 
            // e che rientri in un intervallo storico e logico valido (dal Medioevo all'anno in corso).
            RuleFor(a => a.BirthYear)
                .NotEmpty().WithMessage("L'anno di nascita è obbligatorio.")
                .InclusiveBetween(1000, DateTime.Now.Year).WithMessage($"L'anno di nascita deve essere compreso tra 1000 e {DateTime.Now.Year}");

            // Regole di validazione condizionale per l'anno del decesso.
            // Vengono applicate esclusivamente se il campo contiene un valore (HasValue).
            RuleFor(a => a.DeathYear)
               .LessThanOrEqualTo(DateTime.Now.Year).WithMessage($"L'anno di morte non può essere maggiore dell'anno corrente ({DateTime.Now.Year})")
               // Regola cross-property: garantisce la coerenza temporale verificando che 
               // l'anno del decesso non sia antecedente all'anno di nascita.
               .Must((author, deathYear) => deathYear >= author.BirthYear).WithMessage("L'anno di morte deve essere maggiore o uguale all'anno di nascita.")
               .When(a => a.DeathYear.HasValue);
        }
    }
}