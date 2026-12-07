using FluentValidation;
using BookStoreApi.DTOs;
using System;

namespace BookStoreApi.Validators
{
    /// <summary>
    /// Classe di validazione per il Data Transfer Object <see cref="UpdateAuthorPatchDto"/>.
    /// È progettata specificamente per gestire la complessità degli aggiornamenti parziali (PATCH),
    /// intervenendo solo sui campi esplicitamente inviati dal client grazie all'uso di un tipo wrapper custom.
    /// </summary>
    public class UpdateAuthorPatchDtoValidator : AbstractValidator<UpdateAuthorPatchDto>
    {
        /// <summary>
        /// Inizializza una nuova istanza di <see cref="UpdateAuthorPatchDtoValidator"/>,
        /// configurando le regole condizionali per l'aggiornamento parziale.
        /// </summary>
        public UpdateAuthorPatchDtoValidator()
        {
            // Regole per il Nome: validate esclusivamente se il campo è presente nel payload HTTP (HasValue).
            RuleFor(a => a.FirstName)
                .ChildRules(firstName =>
                {
                    firstName.RuleFor(fn => fn.Value)
                        .NotEmpty().WithMessage("Se inserito, il nome non può essere vuoto.")
                        .MaximumLength(100).WithMessage("Il nome non può superare i 100 caratteri.");
                })
                // Sovrascrive il nome della proprietà nel dizionario degli errori (ModelState),
                // mascherando la struttura interna (FirstName.Value) e restituendo semplicemente "FirstName" al client.
                .OverridePropertyName("FirstName")
                .When(a => a.FirstName.HasValue);

            // Regole per il Cognome: applicate solo se il client ha richiesto la modifica di questo campo.
            RuleFor(a => a.LastName)
                .ChildRules(lastName =>
                {
                    lastName.RuleFor(ln => ln.Value)
                        .NotEmpty().WithMessage("Se inserito, il cognome non può essere vuoto.")
                        .MaximumLength(100).WithMessage("Il cognome non può superare i 100 caratteri.");
                })
                .OverridePropertyName("LastName")
                .When(a => a.LastName.HasValue);

            // Regole per l'Anno di Nascita: garantisce il rispetto dei vincoli temporali
            // solo se la proprietà è stata inclusa nella richiesta PATCH.
            RuleFor(a => a.BirthYear)
                .ChildRules(birthYear =>
                {
                    birthYear.RuleFor(by => by.Value)
                        .InclusiveBetween(1000, DateTime.Now.Year).WithMessage($"Se inserito, l'anno di nascita deve essere compreso tra 1000 e {DateTime.Now.Year}.");
                })
                .OverridePropertyName("BirthYear")
                .When(a => a.BirthYear.HasValue);

            // Regole per l'Anno di Morte: gestisce l'aggiornamento condizionale, supportando anche
            // l'eventualità in cui il valore inviato sia intenzionalmente nullo (es. autore erroneamente segnato come deceduto).
            RuleFor(a => a.DeathYear)
                .ChildRules(deathYear =>
                {
                    deathYear.RuleFor(dy => dy.Value)
                        .InclusiveBetween(1000, DateTime.Now.Year)
                        .WithMessage($"L'anno di morte deve essere compreso tra 1000 e {DateTime.Now.Year}.")
                        .When(dy => dy.Value != null); // Valida il range solo se il nuovo valore non è null
                })
                .OverridePropertyName("DeathYear")
                .When(a => a.DeathYear.HasValue);

            // Regola Cross-Property per la coerenza temporale:
            // Confronta i due anni solo se ENTRAMBI sono stati inviati nella stessa richiesta PATCH
            // e se l'anno di morte non è stato esplicitamente annullato.
            RuleFor(a => a)
                .Must(a => a.DeathYear.Value >= a.BirthYear.Value)
                .WithMessage("L'anno di morte non può essere precedente all'anno di nascita.")
                .OverridePropertyName("DeathYear")
                .When(a => a.BirthYear.HasValue &&
                           a.DeathYear.HasValue &&
                           a.DeathYear.Value != null);
        }
    }
}