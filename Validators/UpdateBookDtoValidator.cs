using FluentValidation;
using BookStoreApi.DTOs;
using System;

namespace BookStoreApi.Validators
{
    /// <summary>
    /// Classe di validazione per il Data Transfer Object <see cref="UpdateBookDto"/>.
    /// Definisce i vincoli di integrità applicati durante la modifica totale di un libro esistente 
    /// (tipicamente associata a un'operazione HTTP PUT), garantendo lo stato valido dei dati prima della persistenza.
    /// </summary>
    public class UpdateBookDtoValidator : AbstractValidator<UpdateBookDto>
    {
        /// <summary>
        /// Inizializza una nuova istanza di <see cref="UpdateBookDtoValidator"/> configurando 
        /// il set di regole per l'aggiornamento del libro.
        /// </summary>
        public UpdateBookDtoValidator()
        {
            // Regole per il Titolo: obbligatorio e con limite dimensionale speculare a quello di creazione.
            RuleFor(book => book.Title)
                .NotEmpty().WithMessage("Il titolo è obbligatorio.")
                .MaximumLength(150).WithMessage("Il titolo non può superare i 150 caratteri.");

            // Regole per l'ISBN: applica l'espressione regolare di controllo formale dello standard ISBN-13
            // esclusivamente se il campo contiene testo, rendendolo di fatto un parametro opzionale in fase di modifica.
            RuleFor(book => book.Isbn)
                .Matches(@"^(978|979)-\d{1,5}-\d{1,7}-\d{1,7}-\d{1}$")
                .WithMessage("L'ISBN non è in un formato valido (es. 978-8845278655).")
                .When(book => !string.IsNullOrWhiteSpace(book.Isbn));

            // Regole per il Prezzo: verifica la presenza del dato e applica i controlli di frontiera (Boundary Checks).
            RuleFor(book => book.Price)
                .NotEmpty().WithMessage("Il prezzo è obbligatorio.")
                .GreaterThan(0).WithMessage("Il prezzo deve essere maggiore di zero.")
                .LessThan(1000).WithMessage("Il prezzo non può superare 999.99.");

            // Regole per la Data di Pubblicazione: obbligatoria e vincolata a non essere nel futuro.
            RuleFor(book => book.PublishedDate)
                .NotEmpty().WithMessage("La data di pubblicazione è obbligatoria.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("La data non può essere nel futuro.");

            // Regole per la Chiave Esterna dell'Autore: garantisce che il vincolo relazionale sia fornito
            // e che punti a un identificativo formalmente valido.
            RuleFor(book => book.AuthorId)
                .NotEmpty().WithMessage("L'autore è obbligatorio.")
                .GreaterThan(0).WithMessage("Seleziona un autore valido.");
        }
    }
}