namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) dedicato alla creazione di una nuova risorsa Libro.
    /// Definisce il contratto di input per l'endpoint HTTP POST, garantendo che il client 
    /// fornisca solo i dati necessari e autorizzati per l'inserimento.
    /// </summary>
    public class CreateBookDto
    {
        /// <summary>
        /// Il titolo del libro.
        /// L'utilizzo del modificatore 'required' rende obbligatoria la presenza di questo campo 
        /// nel payload JSON, prevenendo la creazione di record orfani di titolo.
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Il codice ISBN (International Standard Book Number).
        /// È un tipo nullable (string?) per supportare l'inserimento di opere che ne sono sprovviste 
        /// (ad esempio, manoscritti antichi o pubblicazioni indipendenti non registrate).
        /// </summary>
        public string? Isbn { get; set; }

        /// <summary>
        /// Il prezzo di copertina del libro.
        /// Il tipo 'decimal' assicura la corretta gestione in memoria dei valori valutari, 
        /// evitando i classici problemi di precisione dei tipi a virgola mobile.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// L'identificativo dell'autore a cui associare il libro.
        /// L'applicazione del modificatore 'required' su un tipo di valore (int) impedisce che, 
        /// in caso di omissione del campo nel JSON, il deserializzatore assegni silenziosamente il valore di default (0), 
        /// il quale comprometterebbe l'integrità referenziale sul database.
        /// </summary>
        public required int AuthorId { get; set; }

        /// <summary>
        /// La data ufficiale di pubblicazione dell'opera.
        /// </summary>
        public DateTime PublishedDate { get; set; }
    }
}