namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) impiegato per il processo di verifica dell'indirizzo email.
    /// Definisce il contratto di input per l'endpoint di conferma, accoppiando l'identità dell'utente 
    /// (Email) alla prova di possesso (Code).
    /// </summary>
    public class VerifyEmailDto
    {
        /// <summary>
        /// L'indirizzo di posta elettronica associato all'account da verificare.
        /// L'utilizzo del modificatore 'required' assicura che l'identificativo sia sempre presente nel payload, 
        /// permettendo al backend di recuperare il record corretto dal database.
        /// </summary>
        public required string Email { get; set; }

        /// <summary>
        /// Il codice di verifica (ad esempio un OTP numerico a 6 cifre o un token alfanumerico) inviato all'utente.
        /// Essendo 'required', il deserializzatore bloccherà automaticamente qualsiasi richiesta 
        /// priva del fattore di validazione.
        /// </summary>
        public required string Code { get; set; }
    }
}