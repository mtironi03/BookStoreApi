namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) impiegato per la creazione di un nuovo Autore.
    /// Definisce il contratto di input per l'endpoint HTTP POST, isolando i dati 
    /// forniti dal client dal modello di dominio (Entity) sottostante.
    /// </summary>
    public class CreateAuthorDto
    {
        /// <summary>
        /// Il nome di battesimo dell'autore.
        /// L'utilizzo del modificatore 'required' impone che il payload della richiesta 
        /// contenga obbligatoriamente questo campo, prevenendo stati inconsistenti.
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
        /// Essendo di tipo nullable (int?), consente la registrazione di autori viventi 
        /// omettendo semplicemente il dato nel payload JSON.
        /// </summary>
        public int? DeathYear { get; set; }
    }
}
