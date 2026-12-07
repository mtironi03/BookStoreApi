
namespace BookStoreApi.DTOs
{
    /// <summary>
    /// Classe generica (wrapper) utilizzata per standardizzare le risposte dell'API 
    /// quando si restituiscono collezioni di dati parziali.
    /// Incapsula il payload effettivo (gli elementi) assieme ai metadati fondamentali per 
    /// gestire la navigazione e la paginazione lato client (Frontend o Mobile).
    /// </summary>
    /// <typeparam name="T">Il tipo di entità o DTO contenuto nella pagina (es. BookDto, AuthorDto).</typeparam>
    public class PagedResult<T>
    {
        /// <summary>
        /// Ottiene o imposta la collezione dei dati effettivi recuperati per la pagina corrente.
        /// Viene inizializzata a una lista vuota per prevenire fastidiose NullReferenceException 
        /// nel caso in cui non ci siano risultati.
        /// </summary>
        public List<T> Items { get; set; } = new List<T>();

        /// <summary>
        /// Ottiene o imposta il numero totale assoluto di record presenti nel database 
        /// che soddisfano eventuali criteri di ricerca, indipendentemente dalla pagina corrente.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Ottiene o imposta l'indice della pagina attualmente restituita 
        /// (convenzionalmente si utilizza una numerazione a base 1).
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Ottiene o imposta la dimensione della pagina, ovvero il limite massimo 
        /// di elementi che possono essere contenuti nella proprietà <see cref="Items"/>.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Ottiene il numero complessivo di pagine disponibili.
        /// È una proprietà di sola lettura (computed property) calcolata a runtime 
        /// dividendo il totale dei record per la capienza di ogni pagina.
        /// L'utilizzo di Math.Ceiling assicura che eventuali resti generino un'ulteriore pagina.
        /// </summary>
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}