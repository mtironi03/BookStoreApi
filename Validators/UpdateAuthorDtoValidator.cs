using FluentValidation;
using BookStoreApi.DTOs;
using System;

namespace BookStoreApi.Validators
{
    /// <summary>
    /// Classe di validazione per il Data Transfer Object <see cref="UpdateAuthorDto"/>.
    /// Definisce il set di regole (ruleset) applicato durante le operazioni di aggiornamento 
    /// integrale (tipicamente richieste HTTP PUT), assicurando che i nuovi dati sovrascritti 
    /// mantengano l'integrità del dominio.
    /// </summary>
    public class UpdateAuthorDtoValidator : AbstractValidator<UpdateAuthorDto>
    {
        /// <summary>
        /// Inizializza una nuova istanza di <see cref="UpdateAuthorDtoValidator"/> configurando 
        /// le regole di validazione per ciascuna proprietà del DTO in ingresso.
        /// </summary>
        public UpdateAuthorDtoValidator()
        {
            // Regole di validazione per il nome di battesimo in fase di aggiornamento
            RuleFor(a => a.FirstName)
                .NotEmpty().WithMessage("Il nome dell'autore è obbligatorio.")
                .MaximumLength(50).WithMessage("Il nome dell'autore non può superare i 50 caratteri");

            // Regole di validazione per il cognome
            RuleFor(a => a.LastName)
                .NotEmpty().WithMessage("Il cognome dell'autore è obbligatorio.")
                .MaximumLength(50).WithMessage("Il cognome dell'autore non può superare i 50 caratteri");

            // Regole di validazione per l'anno di nascita: assicura che il dato non venga 
            // accidentalmente svuotato o impostato su un valore fuori dal range storico consentito.
            RuleFor(a => a.BirthYear)
                .NotEmpty().WithMessage("L'anno di nascita è obbligatorio.")
                .InclusiveBetween(1000, DateTime.Now.Year).WithMessage($"L'anno di nascita deve essere compreso tra 1000 e {DateTime.Now.Year}");

            // Regole di validazione condizionale per l'anno del decesso.
            // Permette di gestire sia l'inserimento postumo della data, sia l'aggiornamento di una data preesistente,
            // garantendo sempre la coerenza cronologica rispetto alla nascita.
            RuleFor(a => a.DeathYear)
                .LessThanOrEqualTo(DateTime.Now.Year).WithMessage($"L'anno di morte non può essere maggiore dell'anno corrente ({DateTime.Now.Year})")
                .Must((author, deathYear) => deathYear >= author.BirthYear).WithMessage("L'anno di morte deve essere maggiore o uguale all'anno di nascita.")
                .When(a => a.DeathYear.HasValue);
        }
    }
}