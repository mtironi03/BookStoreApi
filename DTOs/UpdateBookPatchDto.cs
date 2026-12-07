using BookStoreApi.Helpers;

namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) dedicato alle richieste di aggiornamento parziale (HTTP PATCH) per la risorsa Libro.
    /// Sfrutta il wrapper <see cref="Optional{T}"/> per differenziare in modo inequivocabile i campi 
    /// esplicitamente modificati dal client da quelli semplicemente omessi nel payload della richiesta.
    /// </summary>
    public class UpdateBookPatchDto
    {
        /// <summary>
        /// Il titolo del libro.
        /// Se il campo è presente nel JSON, verrà applicato il nuovo valore. Se omesso, il titolo originale rimarrà invariato.
        /// </summary>
        public Optional<string> Title { get; set; }

        /// <summary>
        /// Il codice ISBN (International Standard Book Number).
        /// L'utilizzo di un tipo nullable all'interno del wrapper (Optional di string?) gestisce la logica a tre stati:
        /// 1) Aggiornamento con un nuovo codice ISBN.
        /// 2) Rimozione dell'ISBN (impostando il campo esplicitamente a null nel JSON).
        /// 3) Nessuna operazione (omettendo totalmente la proprietà dal JSON).
        /// </summary>
        public Optional<string?> Isbn { get; set; }

        /// <summary>
        /// Il prezzo aggiornato del libro.
        /// Grazie a Optional, l'assenza di questo campo nel payload impedisce al deserializzatore 
        /// di azzerare accidentalmente il prezzo dell'opera impostandolo al valore di default (0).
        /// </summary>
        public Optional<decimal> Price { get; set; }

        /// <summary>
        /// La data di pubblicazione dell'opera.
        /// </summary>
        public Optional<DateTime> PublishedDate { get; set; }

        /// <summary>
        /// L'identificativo dell'autore a cui il libro è associato.
        /// Permette di riassegnare il libro a un autore differente, preservando il vincolo relazionale 
        /// solo se il client decide esplicitamente di trasmettere questo dato nella richiesta PATCH.
        /// </summary>
        public Optional<int> AuthorId { get; set; }
    }
}