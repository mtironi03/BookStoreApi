using FluentValidation;
using BookStoreApi.DTOs;
using System;

namespace BookStoreApi.Validators
{
    /// <summary>
    /// Classe di validazione per il Data Transfer Object <see cref="UpdateBookPatchDto"/>.
    /// Gestisce l'aggiornamento parziale (PATCH) per l'entità Libro, validando esclusivamente 
    /// i campi che il client ha esplicitamente deciso di includere nel payload della richiesta.
    /// </summary>
    public class UpdateBookPatchDtoValidator : AbstractValidator<UpdateBookPatchDto>
    {
        /// <summary>
        /// Inizializza una nuova istanza di <see cref="UpdateBookPatchDtoValidator"/>,
        /// configurando il set di regole condizionali per l'aggiornamento parziale del libro.
        /// </summary>
        public UpdateBookPatchDtoValidator()
        {
            // Regole per il Titolo: applicate solo se il campo è presente nella richiesta (HasValue).
            // Verifica che non sia vuoto e che rispetti il limite massimo di caratteri definito a schema.
            RuleFor(book => book.Title)
                .ChildRules(title =>
                {
                    title.RuleFor(t => t.Value)
                         .NotEmpty().WithMessage("Se inserito, il titolo non può essere vuoto.")
                         .MaximumLength(150).WithMessage("Il titolo non può superare i 150 caratteri.");
                })
                // Maschera la struttura interna del wrapper restituendo la chiave pulita "Title" 
                // nel dizionario degli errori (ModelState) inviato al client.
                .OverridePropertyName("Title")
                .When(book => book.Title.HasValue);


            // Regole per l'ISBN: applica la validazione formale tramite espressione regolare (Regex) 
            // esclusivamente se il campo è stato inviato nel payload e il suo valore non è esplicitamente nullo.
            RuleFor(book => book.Isbn)
                .ChildRules(isbn =>
                {
                    isbn.RuleFor(i => i.Value)
                        .Matches(@"^(978|979)-\d{1,5}-\d{1,7}-\d{1,7}-\d{1}$")
                        .WithMessage("L'ISBN non è in un formato valido.")
                        .When(i => i.Value != null); // Permette l'azzeramento (null) del campo ISBN
                })
                .OverridePropertyName("Isbn")
                .When(book => book.Isbn.HasValue);


            // Regole per il Prezzo: controlla i limiti di frontiera (Boundary Checks) 
            // solo se il client ha esplicitamente richiesto la modifica di questo parametro.
            RuleFor(book => book.Price)
                .ChildRules(price =>
                {
                    price.RuleFor(p => p.Value)
                         .GreaterThan(0).WithMessage("Il prezzo deve essere maggiore di zero.")
                         .LessThan(1000).WithMessage("Il prezzo non può superare 999.99.");
                })
                .OverridePropertyName("Price")
                .When(book => book.Price.HasValue);


            // Regole per la Data di Pubblicazione: garantisce la coerenza temporale
            // bloccando l'inserimento di date future, se la proprietà è inclusa nell'aggiornamento.
            RuleFor(book => book.PublishedDate)
                .ChildRules(date =>
                {
                    date.RuleFor(d => d.Value)
                        .LessThanOrEqualTo(DateTime.Now).WithMessage("La data di pubblicazione non può essere nel futuro.");
                })
                .OverridePropertyName("PublishedDate")
                .When(book => book.PublishedDate.HasValue);


            // Regole per la Chiave Esterna (AuthorId): verifica che l'identificativo fornito
            // sia formalmente valido (maggiore di zero) nel caso in cui si voglia riassegnare l'opera a un altro autore.
            RuleFor(book => book.AuthorId)
                .ChildRules(author =>
                {
                    author.RuleFor(a => a.Value)
                          .GreaterThan(0).WithMessage("L'ID dell'autore deve essere maggiore di zero.");
                })
                .OverridePropertyName("AuthorId")
                .When(book => book.AuthorId.HasValue);
        }
    }
}