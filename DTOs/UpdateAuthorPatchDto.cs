using BookStoreApi.Helpers;

namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) progettato specificamente per le richieste di aggiornamento parziale (HTTP PATCH).
    /// Utilizza il tipo generico custom <see cref="Optional{T}"/> per risolvere il problema dell'ambiguità tra 
    /// un campo omesso nel payload e un campo esplicitamente impostato a null dal client.
    /// </summary>
    public class UpdateAuthorPatchDto
    {
        /// <summary>
        /// Il nome di battesimo dell'autore.
        /// Se il campo è presente nel JSON, il valore verrà aggiornato. Se il campo è del tutto assente, 
        /// il dato originale nel database rimarrà inalterato.
        /// </summary>
        public Optional<string> FirstName { get; set; }

        /// <summary>
        /// Il cognome dell'autore.
        /// </summary>
        public Optional<string> LastName { get; set; }

        /// <summary>
        /// L'anno di nascita dell'autore.
        /// Essendo incapsulato in Optional, possiamo capire se il client ha inviato il valore "0" intenzionalmente 
        /// o se semplicemente non ha inviato il campo BirthYear.
        /// </summary>
        public Optional<int> BirthYear { get; set; }

        /// <summary>
        /// L'anno del decesso dell'autore.
        /// Supporta tre stati: 
        /// 1) Aggiornamento con un nuovo anno.
        /// 2) Impostazione esplicita a 'null' (per indicare che il dato va rimosso dal DB).
        /// 3) Omissione totale del campo (per ignorare l'aggiornamento di questa specifica proprietà).
        /// </summary>
        public Optional<int?> DeathYear { get; set; }
    }
}