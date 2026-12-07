using BookStoreApi.Data;
using BookStoreApi.DTOs;
using BookStoreApi.Models;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.Controllers
{

    /// <summary>
    /// Controller dedicato alla gestione del ciclo di vita (operazioni CRUD) della risorsa Libro.
    /// Implementa criteri di autorizzazione differenziati per utenti non autenticati, clienti e amministratori.
    /// </summary>
    [Authorize] // Applica il vincolo di autenticazione a livello di controller, esigendo un token JWT valido per l'accesso.
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BookStoreContext _context;

        /// <summary>
        /// Inizializza una nuova istanza di <see cref="BooksController"/>.
        /// </summary>
        /// <param name="context">Il contesto del database fornito tramite iniezione delle dipendenze (Dependency Injection).</param>
        public BooksController(BookStoreContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Recupera l'elenco paginato dei libri presenti a catalogo.
        /// Questo endpoint è pubblico e permette la consultazione del catalogo senza necessità di autenticazione.
        /// </summary>
        /// <param name="pageNumber">L'indice della pagina da recuperare (il valore predefinito è 1).</param>
        /// <param name="pageSize">La quantità di elementi da includere nella pagina (il valore predefinito è 10).</param>
        /// <returns>Una risposta HTTP 200 OK contenente un oggetto <see cref="PagedResult{BookDto}"/> con i dati e i metadati della paginazione.</returns>
        [AllowAnonymous] // Sovrascrive l'eventuale attributo [Authorize] impostato a livello di controller per consentire l'accesso pubblico in sola lettura.
        [HttpGet]
        public async Task<ActionResult<PagedResult<BookDto>>> GetBooks([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            // 1. Sanificazione e validazione dell'input
            // Previene eccezioni causate da indici negativi e mitiga il rischio di attacchi DoS (Denial of Service) 
            // imponendo un limite massimo di record estraibili in una singola richiesta HTTP.
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 50) pageSize = 50; // Hard-cap di sicurezza per limitare il carico sul database.

            // 2. Calcolo dei metadati globali
            // Esegue una query COUNT(*) asincrona sul database per determinare il numero totale di entità.
            var totalCount = await _context.Books.CountAsync();

            // 3. Esecuzione della query paginata con proiezione DTO
            var items = await _context.Books
                // L'ordinamento esplicito è obbligatorio nei database relazionali per garantire 
                // risultati deterministici quando si utilizzano le clausole di paginazione.
                .OrderBy(b => b.Id)
                // Proiezione (Select): mappa le entità di dominio nei DTO direttamente lato database,
                // prevenendo l'over-fetching (non vengono estratte colonne inutili dal DB).
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Isbn = b.Isbn,
                    Price = b.Price,
                    PublishedDate = b.PublishedDate,
                    AuthorId = b.AuthorId,
                    // Flattening dei dati: risolve la relazione con l'entità Author senza richiedere .Include() espliciti
                    AuthorFullName = b.Author.FirstName + " " + b.Author.LastName
                })
                // Paginazione lato server: tradotti da Entity Framework in clausole SQL OFFSET e FETCH NEXT
                .Skip((pageNumber - 1) * pageSize) // Ignora i record delle pagine precedenti
                .Take(pageSize)                    // Estrae esclusivamente il subset per la pagina corrente
                .ToListAsync();

            // 4. Costruzione del payload di risposta
            // Incapsula i risultati e i metadati nella classe wrapper standardizzata per il client.
            var result = new PagedResult<BookDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return Ok(result);
        }

        /// <summary>
        /// Recupera i dettagli di un singolo libro tramite il suo identificativo univoco.
        /// </summary>
        /// <param name="id">L'identificativo del libro da interrogare.</param>
        /// <returns>Il DTO della risorsa richiesta, oppure lo stato 404 Not Found se inesistente.</returns>
        // GET: api/books/5
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBook(int id)
        {
            // Analogamente all'endpoint GetBooks, la proiezione dei dati viene demandata al motore SQL.
            var book = await _context.Books
                .Where(b => b.Id == id)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Isbn = b.Isbn,
                    Price = b.Price,
                    PublishedDate = b.PublishedDate,
                    AuthorId = b.AuthorId,
                    AuthorFullName = b.Author.FirstName + " " + b.Author.LastName
                })
                .FirstOrDefaultAsync();

            if (book == null)
            {
                return NotFound();
            }

            return book;
        }

        /// <summary>
        /// Sostituisce integralmente i dati di un libro esistente.
        /// Accesso riservato agli utenti con ruolo di Amministratore.
        /// </summary>
        /// <param name="id">L'identificativo del libro da modificare.</param>
        /// <param name="bookDto">Il payload contenente i nuovi dati completi della risorsa.</param>
        /// <param name="validator">Servizio di validazione iniettato nel contesto del metodo.</param>
        /// <returns>Stato 204 No Content in caso di esito positivo.</returns>
        // PUT: api/books/5
        [Authorize(Roles = "Admin")] // Controllo degli accessi basato sui ruoli (Role-Based Access Control).
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, [FromBody] UpdateBookDto bookDto, [FromServices] IValidator<UpdateBookDto> validator)
        {
            // Esecuzione della validazione strutturale dell'input mediante FluentValidation,
            // disaccoppiando le regole di integrità dalla logica di orchestrazione del controller.
            var validationResult = await validator.ValidateAsync(bookDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            // Estrazione dell'entità dal database per l'inclusione nel contesto di tracciamento (Change Tracker).
            var bookFromDb = await _context.Books.FindAsync(id);

            if (bookFromDb == null)
            {
                return NotFound();
            }

            // L'operazione PUT implica la sovrascrittura totale dello stato dell'entità.
            bookFromDb.Title = bookDto.Title;
            bookFromDb.Isbn = bookDto.Isbn;
            bookFromDb.Price = bookDto.Price;
            bookFromDb.PublishedDate = bookDto.PublishedDate;
            bookFromDb.AuthorId = bookDto.AuthorId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Genera e memorizza un nuovo libro a catalogo.
        /// Accesso riservato agli utenti con ruolo di Amministratore.
        /// </summary>
        /// <param name="bookDto">Il payload con le specifiche della nuova risorsa.</param>
        /// <param name="validator">Servizio per la validazione formale del payload in ingresso.</param>
        /// <returns>La risorsa generata corredata dall'URI per la relativa consultazione.</returns>
        // POST: api/books
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<BookDto>> PostBook(
        [FromBody] CreateBookDto bookDto,
        [FromServices] IValidator<CreateBookDto> validator)
        {
            var validationResult = await validator.ValidateAsync(bookDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            // Trasformazione (Mapping) dal DTO di trasferimento all'entità del modello di dominio.
            var book = new Book
            {
                Title = bookDto.Title,
                AuthorId = bookDto.AuthorId,
                Isbn = bookDto.Isbn,
                Price = bookDto.Price,
                PublishedDate = bookDto.PublishedDate
            };

            _context.Books.Add(book);
            // Il processo di persistenza genera e valorizza automaticamente la chiave primaria (Identity) sul database.
            await _context.SaveChangesAsync();

            // Estrazione delle informazioni dell'autore per la corretta idratazione del DTO di risposta.
            var autore = await _context.Authors.FindAsync(book.AuthorId);

            var responseDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Isbn = book.Isbn,
                Price = book.Price,
                PublishedDate = book.PublishedDate,
                AuthorId = book.AuthorId,
                // Composizione sicura del nominativo per mitigare eventuali anomalie di integrità referenziale (edge-case).
                AuthorFullName = autore != null ? $"{autore.FirstName} {autore.LastName}" : "Autore Sconosciuto"
            };

            // Restituisce il codice di stato HTTP 201 Created nel rispetto dei vincoli REST, 
            // includendo l'intestazione Location con l'URI della risorsa generata.
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, responseDto);
        }

        /// <summary>
        /// Applica un aggiornamento parziale ai dati di un libro esistente.
        /// Accesso riservato agli utenti con ruolo di Amministratore.
        /// </summary>
        /// <param name="id">L'identificativo del libro da aggiornare.</param>
        /// <param name="bookDto">Oggetto di trasferimento contenente esclusivamente i parametri da mutare.</param>
        /// <param name="validator">Servizio di validazione strutturale per la richiesta PATCH.</param>
        /// <returns>Stato 204 No Content in caso di elaborazione completata con successo.</returns>
        // PATCH: api/books/id
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchBook(int id, [FromBody] UpdateBookPatchDto bookDto, [FromServices] IValidator<UpdateBookPatchDto> validator)
        {
            var validationResult = await validator.ValidateAsync(bookDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            var bookFromDb = await _context.Books.FindAsync(id);

            if (bookFromDb == null)
            {
                return NotFound();
            }

            // Implementazione dell'aggiornamento selettivo. 
            // Lo stato dell'entità viene mutato esclusivamente per le proprietà il cui corrispondente campo nullable nel payload risulta valorizzato.
            if (bookDto.Title.HasValue)
                bookFromDb.Title = bookDto.Title.Value;

            if (bookDto.Isbn.HasValue)
                bookFromDb.Isbn = bookDto.Isbn.Value;

            if (bookDto.Price.HasValue)
                bookFromDb.Price = bookDto.Price.Value;

            if (bookDto.PublishedDate.HasValue)
                bookFromDb.PublishedDate = bookDto.PublishedDate.Value;

            if (bookDto.AuthorId.HasValue)
                bookFromDb.AuthorId = bookDto.AuthorId.Value;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Rimuove definitivamente un libro dal sistema.
        /// Accesso riservato agli utenti con ruolo di Amministratore.
        /// </summary>
        /// <param name="id">L'identificativo del libro da eliminare.</param>
        /// <returns>Stato 204 No Content in caso di successo, o 404 Not Found se la risorsa è inesistente.</returns>
        // DELETE: api/books/id
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            // Esegue la cancellazione diretta (bulk delete) a livello di database,
            // evitando il caricamento preventivo dell'entità in memoria.
            var rowsAffected = await _context.Books
                .Where(b => b.Id == id)
                .ExecuteDeleteAsync();

            if (rowsAffected == 0)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}