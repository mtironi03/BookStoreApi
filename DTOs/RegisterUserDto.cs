namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) preposto alla registrazione di un nuovo utente nel sistema.
    /// Definisce il contratto di input (payload) per l'endpoint di iscrizione, incapsulando 
    /// esclusivamente i dati strettamente necessari per il provisioning dell'account.
    /// </summary>
    public class RegisterUserDto
    {
        /// <summary>
        /// L'identificativo univoco scelto dall'utente per l'accesso al sistema.
        /// L'inizializzazione a string.Empty previene problemi di referenze nulle durante il binding del modello.
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// L'indirizzo di posta elettronica dell'utente.
        /// Rappresenta il canale di comunicazione primario, fondamentale per il recupero delle credenziali 
        /// e per i processi di verifica dell'identità.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// La chiave di accesso scelta dall'utente in fase di registrazione.
        /// Trasmessa in chiaro all'interno del payload protetto da TLS (HTTPS), destinata a essere 
        /// sottoposta a hashing crittografico dal backend prima della persistenza su database.
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}