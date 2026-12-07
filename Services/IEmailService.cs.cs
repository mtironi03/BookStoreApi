namespace BookStoreApi.Services
{
    /// <summary>
    /// Definisce il contratto astratto per il servizio di gestione e invio della posta elettronica.
    /// L'esposizione di questa interfaccia garantisce il disaccoppiamento tra la logica di business 
    /// (che richiede l'invio di email) e l'effettiva implementazione infrastrutturale.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Invia un messaggio di posta elettronica in modo asincrono.
        /// </summary>
        /// <param name="toEmail">L'indirizzo di posta elettronica del destinatario.</param>
        /// <param name="subject">L'oggetto del messaggio.</param>
        /// <param name="body">Il corpo del messaggio, tipicamente formattato in HTML.</param>
        /// <returns>Un Task che rappresenta il completamento dell'operazione asincrona di invio sulla rete.</returns>
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}