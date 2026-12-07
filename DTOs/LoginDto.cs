namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) utilizzato per il processo di autenticazione.
    /// Definisce il contratto di input (payload) richiesto dall'endpoint di login 
    /// per verificare le credenziali e, tipicamente, rilasciare un token di accesso (es. JWT).
    /// </summary>
    public class LoginDto
    {
        /// <summary>
        /// L'identificativo univoco dell'utente (username o indirizzo email) richiesto per l'accesso.
        /// L'inizializzazione a string.Empty previene eccezioni di tipo NullReference e 
        /// soddisfa i controlli del compilatore sui tipi di riferimento non nullable (Nullable Reference Types).
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// La chiave di accesso (password) fornita dal client.
        /// Viene trasmessa in chiaro nel payload della richiesta e utilizzata dal backend 
        /// esclusivamente per la comparazione crittografica con l'hash salvato a database.
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}