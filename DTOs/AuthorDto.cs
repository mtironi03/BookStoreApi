namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) principale utilizzato per restituire i dettagli di un Autore.
    /// Isola il contratto API dal modello di dominio (Entity) del database.
    /// </summary>
    public class AuthorDto
    {
        /// <summary>
        /// L'identificativo univoco dell'autore (Chiave Primaria).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Il nome di battesimo dell'autore.
        /// Il modificatore 'required' garantisce che la proprietà venga valorizzata in fase di inizializzazione.
        /// </summary>
        public required string FirstName { get; set; }

        /// <summary>
        /// Il cognome dell'autore.
        /// </summary>
        public required string LastName { get; set; }

        /// <summary>
        /// L'anno di nascita dell'autore.
        /// </summary>
        public int BirthYear { get; set; }

        /// <summary>
        /// L'anno di morte dell'autore. 
        /// È un tipo nullable (int?) poiché l'autore potrebbe essere ancora in vita.
        /// </summary>
        public int? DeathYear { get; set; }

        /// <summary>
        /// Collezione dei libri scritti dall'autore.
        /// Utilizza un DTO specifico e alleggerito (AuthorBookDto) per prevenire riferimenti circolari 
        /// in fase di serializzazione JSON e per ottimizzare la dimensione del payload della risposta.
        /// Inizializzata di default a una lista vuota per evitare eccezioni di tipo NullReference.
        /// </summary>
        public List<AuthorBookDto> Books { get; set; } = new();
    }

    /// <summary>
    /// Data Transfer Object (DTO) nidificato, progettato specificamente per rappresentare 
    /// la sintesi di un libro all'interno del dettaglio di un autore (<see cref="AuthorDto"/>).
    /// </summary>
    public class AuthorBookDto
    {
        /// <summary>
        /// L'identificativo univoco del libro.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Il titolo dell'opera. 
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Il codice ISBN (International Standard Book Number) del libro, se disponibile.
        /// </summary>
        public string? Isbn { get; set; }
    }
}