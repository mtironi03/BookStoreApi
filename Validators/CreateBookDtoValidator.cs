using FluentValidation;
using BookStoreApi.DTOs;
using System;

namespace BookStoreApi.Validators
{
    /// <summary>
    /// Classe di validazione per il Data Transfer Object <see cref="CreateBookDto"/>.
    /// Definisce le regole di integrità e i vincoli di formato per i dati in ingresso 
    /// relativi alla creazione di una nuova risorsa Libro.
    /// </summary>
    public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
    {
        /// <summary>
        /// Inizializza una nuova istanza di <see cref="CreateBookDtoValidator"/> configurando 
        /// la pipeline delle regole di validazione per le singole proprietà.
        /// </summary>
        public CreateBookDtoValidator()
        {
            // Regole per il Titolo: garantisce la presenza del dato e ne limita la dimensione 
            // per allinearsi presumibilmente alla capienza della colonna sul database (es. VARCHAR(150)).
            RuleFor(book => book.Title)
                .NotEmpty().WithMessage("Il titolo è obbligatorio.")
                .MaximumLength(150).WithMessage("Il titolo non può superare i 150 caratteri.");

            // Regole per l'ISBN: verifica la presenza e applica una validazione formale 
            // tramite Espressione Regolare (Regex) per garantire lo standard ISBN-13.
            RuleFor(book => book.Isbn)
                .Matches(@"^(978|979)-\d{1,5}-\d{1,7}-\d{1,7}-\d{1}$")
                .WithMessage("L'ISBN non è in un formato valido (es. 978-8845278655).")
                .When(book => !string.IsNullOrWhiteSpace(book.Isbn));

            // Regole per il Prezzo: applica controlli di frontiera (Boundary Checks) 
            // per evitare valori negativi o fuori scala per la logica di business.
            RuleFor(book => book.Price)
                .GreaterThan(0).WithMessage("Il prezzo deve essere maggiore di zero.")
                .LessThan(1000).WithMessage("Il prezzo non può superare 999.99.");

            // Regole per la Data di Pubblicazione: previene l'inserimento di date future, 
            // mantenendo la coerenza temporale del catalogo.
            RuleFor(book => book.PublishedDate)
                .NotEmpty().WithMessage("La data di pubblicazione è obbligatoria.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("La data non può essere nel futuro.");

            // Regole per la Chiave Esterna (AuthorId): impedisce l'invio del valore di default (0) 
            // dei tipi intero, garantendo che venga fornito un identificativo valido per il vincolo relazionale.
            RuleFor(book => book.AuthorId)
                .GreaterThan(0).WithMessage("Seleziona un autore valido.");
        }
    }
}