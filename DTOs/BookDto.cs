namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) principale per la risorsa Libro.
    /// Definisce il contratto di output per gli endpoint di lettura, esponendo i dati 
    /// essenziali del libro e aggregando informazioni relazionali per facilitarne il consumo lato client.
    /// </summary>
    public class BookDto
    {
        /// <summary>
        /// L'identificativo univoco del libro (Chiave Primaria).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Il titolo dell'opera. 
        /// Il modificatore 'required' assicura che il campo non sia mai nullo al momento dell'inizializzazione.
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Il codice univoco internazionale del libro (International Standard Book Number).
        /// È nullable (string?) poiché potrebbe non essere disponibile per tutte le edizioni.
        /// </summary>
        public string? Isbn { get; set; }

        /// <summary>
        /// Il prezzo di vendita del libro.
        /// L'utilizzo del tipo 'decimal' è la best practice in C# per gestire valori monetari 
        /// garantendo un'elevata precisione senza errori di arrotondamento (floating-point).
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// La data di pubblicazione dell'opera.
        /// </summary>
        public DateTime PublishedDate { get; set; }

        /// <summary>
        /// L'identificativo dell'autore che ha scritto il libro (Chiave Esterna).
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Il nome e cognome dell'autore concatenati in un'unica stringa.
        /// Esempio pratico di "Data Flattening" (appiattimento dei dati).
        /// </summary>
        public required string AuthorFullName { get; set; }
    }
}