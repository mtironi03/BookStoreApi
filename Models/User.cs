namespace BookStoreApi.Models
{
    /// <summary>
    /// Entità di dominio che rappresenta un Utente registrato nel sistema.
    /// Gestisce i dati anagrafici essenziali, le credenziali di accesso (in forma sicura) 
    /// e lo stato del processo di verifica dell'identità.
    /// </summary>
    public class User
    {
        /// <summary>
        /// L'identificativo univoco (Primary Key) dell'utente nel database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Il nome utente scelto per l'accesso al sistema.
        /// L'inizializzazione a string.Empty previene valori nulli di default, 
        /// allineandosi alle direttive sui tipi di riferimento non nullable.
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// L'indirizzo di posta elettronica dell'utente, utilizzato come canale di contatto 
        /// e potenziale identificativo alternativo per il login.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// L'impronta crittografica (Hash) della password dell'utente.
        /// Per motivi di sicurezza, la password in chiaro non viene MAI persistita sul database.
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Il ruolo assegnato all'utente per la gestione dei permessi (Role-Based Access Control - RBAC).
        /// Di default, ogni nuovo account viene creato con i privilegi base di "Customer" (Cliente).
        /// </summary>
        public string Role { get; set; } = "Customer";

        /// <summary>
        /// La data e l'ora (in formato UTC) in cui l'account è stato generato.
        /// L'utilizzo di DateTime.UtcNow è una best practice assoluta per garantire 
        /// coerenza temporale indipendentemente dal fuso orario del server.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Nuove proprietà per la verifica dell'email

        /// <summary>
        /// Flag booleano che indica se l'indirizzo email dell'utente è stato confermato con successo.
        /// Viene inizializzato a 'false' per garantire che i nuovi account debbano obbligatoriamente 
        /// completare il flusso di verifica.
        /// </summary>
        public bool IsEmailVerified { get; set; } = false;

        /// <summary>
        /// Il token o codice OTP temporaneo generato dal sistema e inviato all'utente via email.
        /// È nullable (string?) poiché, una volta completata la verifica o in assenza di richieste pendenti, 
        /// questo campo viene tipicamente svuotato (impostato a null).
        /// </summary>
        public string? VerificationCode { get; set; }

        /// <summary>
        /// La marca temporale (Timestamp) che definisce la scadenza esatta del codice di verifica.
        /// Essendo nullable (DateTime?), assume un valore solo quando un codice è attivamente in circolazione, 
        /// permettendo al backend di invalidare tempestivamente i tentativi di verifica ritardati o fraudolenti.
        /// </summary>
        public DateTime? VerificationCodeExpiryTime { get; set; }
    }
}