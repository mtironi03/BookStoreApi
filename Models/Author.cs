namespace BookStoreApi.Models
{
    /// <summary>
    /// Entità di dominio che rappresenta un Autore all'interno del sistema.
    /// Questa classe viene mappata direttamente su una tabella del database tramite l'ORM (es. Entity Framework Core).
    /// </summary>
    public class Author
    {
        /// <summary>
        /// L'identificativo univoco (Primary Key) dell'autore nel database.
        /// Entity Framework Core riconosce automaticamente la proprietà denominata "Id" come chiave primaria.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Il nome di battesimo dell'autore.
        /// Il modificatore 'required' informa l'ORM che questo campo è obbligatorio, 
        /// generando una colonna 'NOT NULL' nel database.
        /// </summary>
        public required string FirstName { get; set; }

        /// <summary>
        /// Il cognome dell'autore.
        /// Al pari del nome, è un campo obbligatorio ('NOT NULL') per l'integrità dei dati.
        /// </summary>
        public required string LastName { get; set; }

        /// <summary>
        /// L'anno di nascita dell'autore.
        /// </summary>
        public int BirthYear { get; set; }

        /// <summary>
        /// L'anno del decesso dell'autore.
        /// Il tipo nullable (int?) permette di mappare correttamente il valore NULL nel database 
        /// per gli autori che sono ancora in vita.
        /// </summary>
        public int? DeathYear { get; set; }

        /// <summary>
        /// Proprietà di navigazione (Navigation Property) che definisce una relazione "Uno a Molti" (1:N).
        /// Rappresenta l'insieme dei libri scritti da questo autore.
        /// Viene inizializzata con una nuova lista vuota per prevenire eccezioni di tipo NullReference 
        /// durante l'aggiunta di nuovi elementi prima del salvataggio.
        /// </summary>
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}