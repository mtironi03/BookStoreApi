using Microsoft.EntityFrameworkCore;
using BookStoreApi.Models;

namespace BookStoreApi.Data
{
    /// <summary>
    /// Rappresenta la sessione principale con il database dell'applicazione.
    /// Estende <see cref="DbContext"/> fungendo da Unit of Work, gestendo il tracciamento delle modifiche (Change Tracking)
    /// e traducendo in modo trasparente le espressioni LINQ in istruzioni SQL native.
    /// </summary>
    public class BookStoreContext : DbContext
    {
        /// <summary>
        /// Inizializza una nuova istanza di <see cref="BookStoreContext"/>.
        /// </summary>
        /// <param name="options">Le opzioni di configurazione (es. Connection String e Provider DB) iniettate tramite Dependency Injection.</param>
        public BookStoreContext(DbContextOptions<BookStoreContext> options) : base(options)
        {
        }

        /// <summary>
        /// Rappresenta il set di entità mappato sulla tabella dei Libri.
        /// </summary>
        public DbSet<Book> Books { get; set; }

        /// <summary>
        /// Rappresenta il set di entità mappato sulla tabella degli Autori.
        /// </summary>
        public DbSet<Author> Authors { get; set; }

        /// <summary>
        /// Rappresenta il set di entità per la gestione degli Utenti (Core per i flussi di Autenticazione e Autorizzazione).
        /// </summary>
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// Intercetta la fase di inizializzazione del modello per applicare configurazioni strutturali avanzate, 
        /// vincoli relazionali e popolamento dei dati di base avvalendosi delle Fluent API.
        /// </summary>
        /// <param name="modelBuilder">L'API builder fornita da EF Core per eseguire il mapping object-relational (ORM).</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Richiama l'implementazione base per garantire l'applicazione delle convenzioni strutturali predefinite del framework.
            base.OnModelCreating(modelBuilder);

            // --- Configurazione del Modello Relazionale (Fluent API) ---

            // Configurazione esplicita della relazione Uno-a-Molti tra Autore e Libro.
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)           // Definisce la proprietà di navigazione verso l'entità principale (Lato "Uno")
                .WithMany(a => a.Books)          // Definisce la collezione di navigazione dipendente (Lato "Molti")
                .HasForeignKey(b => b.AuthorId); // Mappa esplicitamente la Chiave Esterna (Foreign Key) per garantire l'integrità referenziale

            // --- Data Seeding (Popolamento iniziale del database) ---

            modelBuilder.Entity<Author>().HasData(
                new Author
                {
                    Id = 1,
                    FirstName = "Umberto",
                    LastName = "Eco",
                    BirthYear = 1932,
                    DeathYear = 2016
                }
            );
        }
    }
}