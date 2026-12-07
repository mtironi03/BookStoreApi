namespace BookStoreApi.Dtos
{
    /// <summary>
    /// Data Transfer Object (DTO) utilizzato per richiedere un nuovo invio del codice di verifica (es. OTP o link di attivazione).
    /// Definisce il contratto di input essenziale per innescare nuovamente il flusso di verifica dell'identità.
    /// </summary>
    public class ResendCodeDto
    {
        /// <summary>
        /// L'indirizzo di posta elettronica associato all'account dell'utente.
        /// Il modificatore 'required' assicura che il client fornisca obbligatoriamente questo dato nel payload JSON, 
        /// bloccando a monte richieste malformate prima che raggiungano la logica di business.
        /// </summary>
        public required string Email { get; set; }
    }
}


