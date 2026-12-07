namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) impiegato per l'aggiornamento dei dati di un Autore esistente.
    /// Definisce il contratto di input tipicamente utilizzato per le richieste HTTP PUT, 
    /// dove ci si aspetta la sovrascrittura completa dello stato della risorsa.
    /// </summary>
    public class UpdateAuthorDto
    {
        /// <summary>
        /// Il nome di battesimo dell'autore.
        /// Il modificatore 'required' garantisce che il valore venga sempre fornito nel payload,
        /// prevenendo aggiornamenti accidentali che svuoterebbero il campo nel database.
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
        /// L'anno del decesso dell'autore.
        /// Essendo nullable (int?), permette di aggiornare la scheda di un autore 
        /// (ad esempio, inserendo l'anno in un secondo momento) gestendo correttamente l'assenza del dato.
        /// </summary>
        public int? DeathYear { get; set; }
    }
}
