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
    /// Controller per la gestione delle risorse autore.
    /// Espone gli endpoint CRUD e gestisce la relazione uno-a-molti tra autori e libri.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly BookStoreContext _context;

        public AuthorsController(BookStoreContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Recupera l'elenco completo degli autori memorizzati, 
        /// includendo per ciascuno una sintesi dei libri associati.
        /// </summary>
        // GET: api/authors
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAuthors()
        {
            // Ottimizza l'estrazione eseguendo un'unica query sul database.
        
            return await _context.Authors
                .Select(a => new AuthorDto
                {
                    Id = a.Id,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    BirthYear = a.BirthYear,
                    DeathYear = a.DeathYear,
                    Books = a.Books.Select(b => new AuthorBookDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Isbn = b.Isbn
                    }).ToList()
                })
                .ToListAsync();
        }

        /// <summary>
        /// Recupera i dettagli di un singolo autore tramite il suo identificativo univoco.
        /// </summary>
        // GET: api/authors/5
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDto>> GetAuthor(int id)
        {
            var author = await _context.Authors
                .Where(a => a.Id == id)
                .Select(a => new AuthorDto
                {
                    Id = a.Id,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    BirthYear = a.BirthYear,
                    DeathYear = a.DeathYear,
                    Books = a.Books.Select(b => new AuthorBookDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Isbn = b.Isbn
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (author == null)
            {
                return NotFound();
            }

            return author;
        }

        /// <summary>
        /// Crea un nuovo autore previa validazione formale dei dati in ingresso.
        /// </summary>
        // POST: api/authors
        [HttpPost]
        public async Task<ActionResult<AuthorDto>> PostAuthor([FromBody] CreateAuthorDto authorDto, [FromServices] IValidator<CreateAuthorDto> validator)
        {
            // Esegue la validazione strutturale del payload tramite FluentValidation
            var validationResult = await validator.ValidateAsync(authorDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            // Trasferisce i dati dal DTO all'entità di dominio
            var author = new Author
            {
                FirstName = authorDto.FirstName,
                LastName = authorDto.LastName,
                BirthYear = authorDto.BirthYear,
                DeathYear = authorDto.DeathYear
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            // Costruisce il DTO di risposta inizializzando una lista vuota per la relazione dei libri
            var responseDto = new AuthorDto
            {
                Id = author.Id,
                FirstName = author.FirstName,
                LastName = author.LastName,
                BirthYear = author.BirthYear,
                DeathYear = author.DeathYear,
                Books = new List<AuthorBookDto>()
            };

            return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, responseDto);
        }

        /// <summary>
        /// Sostituisce integralmente i dati anagrafici di un autore esistente.
        /// </summary>
        // PUT: api/authors/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAuthor(int id, [FromBody] UpdateAuthorDto authorDto, [FromServices] IValidator<UpdateAuthorDto> validator)
        {
            var validationResult = await validator.ValidateAsync(authorDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            var authorFromDb = await _context.Authors.FindAsync(id);

            if (authorFromDb == null)
            {
                return NotFound();
            }

            // Aggiornamento totale dello stato dell'entità
            authorFromDb.FirstName = authorDto.FirstName;
            authorFromDb.LastName = authorDto.LastName;
            authorFromDb.BirthYear = authorDto.BirthYear;
            authorFromDb.DeathYear = authorDto.DeathYear;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Aggiorna in modo parziale i dati di un autore, applicando le regole di business del dominio.
        /// </summary>
        // PATCH: api/authors/5
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchAuthor(int id, [FromBody] UpdateAuthorPatchDto authorDto, [FromServices] IValidator<UpdateAuthorPatchDto> validator)
        {
            var validationResult = await validator.ValidateAsync(authorDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            var authorFromDb = await _context.Authors.FindAsync(id);
            if (authorFromDb == null)
            {
                return NotFound();
            }

            // Unisce le modifiche parziali in ingresso con i dati correnti per calcolare lo stato finale
            int finalBirthYear = authorDto.BirthYear.HasValue ? authorDto.BirthYear.Value : authorFromDb.BirthYear;
            int? finalDeathYear = authorDto.DeathYear.HasValue ? authorDto.DeathYear.Value : authorFromDb.DeathYear;

            // L'anno di morte non può antecedere l'anno di nascita
            if (finalDeathYear.HasValue && finalDeathYear.Value < finalBirthYear)
            {
                return BadRequest(new Dictionary<string, string[]>
                {
                    { "DeathYear", new[] { "L'anno di morte non può essere precedente all'anno di nascita registrato nel sistema." } }
                });
            }

            // Esegue l'aggiornamento selettivo dei soli campi valorizzati nella richiesta
            if (authorDto.FirstName.HasValue)
                authorFromDb.FirstName = authorDto.FirstName.Value;

            if (authorDto.LastName.HasValue)
                authorFromDb.LastName = authorDto.LastName.Value;

            if (authorDto.BirthYear.HasValue)
                authorFromDb.BirthYear = authorDto.BirthYear.Value;

            if (authorDto.DeathYear.HasValue)
                authorFromDb.DeathYear = authorDto.DeathYear.Value;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Elimina in modo definitivo un autore dal sistema.
        /// </summary>
        // DELETE: api/authors/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            // Esegue la cancellazione diretta (bulk delete) a livello di database,
            // evitando il caricamento preventivo dell'entità in memoria.
            var rowsAffected = await _context.Authors
                .Where(a => a.Id == id)
                .ExecuteDeleteAsync();

            if (rowsAffected == 0)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}