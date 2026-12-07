namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) utilizzato per l'aggiornamento integrale di una risorsa Libro esistente.
    /// Definisce il contratto di input per l'endpoint HTTP PUT, assicurando che tutti i dati necessari 
    /// per la sovrascrittura dell'entità siano validati e forniti dal client.
    /// </summary>
    public class UpdateBookDto
    {
        /// <summary>
        /// Il titolo del libro.
        /// L'utilizzo del modificatore 'required' impedisce che un aggiornamento accidentale o malformato 
        /// possa svuotare il campo titolo nel database.
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Il codice ISBN (International Standard Book Number).
        /// Essendo nullable (string?), consente al client di rimuovere un ISBN precedentemente salvato 
        /// inviando esplicitamente il valore null nel payload JSON.
        /// </summary>
        public string? Isbn { get; set; }

        /// <summary>
        /// Il prezzo aggiornato del libro.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// L'identificativo dell'autore associato al libro.
        /// L'obbligatorietà ('required') di questo campo garantisce che, anche durante un aggiornamento, 
        /// non si perda mai il vincolo di integrità referenziale (Foreign Key) con la tabella degli Autori.
        /// </summary>
        public required int AuthorId { get; set; }

        /// <summary>
        /// La data di pubblicazione dell'opera.
        /// </summary>
        public DateTime PublishedDate { get; set; }
    }
}