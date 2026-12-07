namespace BookStoreApi.Models
{
    /// <summary>
    /// Entità di dominio che rappresenta un Libro all'interno del sistema.
    /// Mappa la tabella dei libri nel database relazionale e definisce il lato "Molti" (N) 
    /// della relazione con l'entità <see cref="Models.Author"/>.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// L'identificativo univoco (Primary Key) del libro nel database.
        /// Configurato di default da Entity Framework Core come colonna Identity (auto-incrementante).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Il titolo dell'opera.
        /// Il modificatore 'required' impone il vincolo 'NOT NULL' a livello di schema del database.
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Il codice ISBN (International Standard Book Number).
        /// Il tipo nullable (string?) riflette un vincolo opzionale nel database, permettendo 
        /// l'inserimento di opere sprovviste di registrazione ISBN.
        /// </summary>
        public string? Isbn { get; set; }

        /// <summary>
        /// Il prezzo di copertina del libro.
        /// Il tipo 'decimal' è la scelta architetturale corretta per mappare valori valutari, 
        /// in quanto evita le approssimazioni intrinseche dei tipi a virgola mobile (come float o double).
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// La data di pubblicazione dell'opera.
        /// </summary>
        public DateTime PublishedDate { get; set; }

        /// <summary>
        /// Chiave Esterna (Foreign Key) che collega il libro al suo autore.
        /// Essendo un tipo di valore non nullable (int e non int?), Entity Framework Core deduce 
        /// automaticamente che la relazione con l'Autore è obbligatoria (Required Relationship).
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Proprietà di navigazione verso l'entità Autore.
        /// Permette di attraversare la relazione e accedere ai dati dell'autore tramite Object-Relational Mapping 
        /// (es. utilizzando il metodo .Include() di EF Core).
        /// L'assegnazione dell'operatore null-forgiving (null!) sopprime gli avvisi del compilatore sui 
        /// tipi di riferimento non nullable, indicando che sarà l'ORM a farsi carico dell'inizializzazione a runtime.
        /// </summary>
        public Author Author { get; set; } = null!;
    }
}