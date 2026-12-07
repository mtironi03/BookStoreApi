using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace BookStoreApi.Middlewares
{
    /// <summary>
    /// Gestore globale delle eccezioni (Global Exception Handler) integrato nella pipeline HTTP.
    /// Intercetta le eccezioni non gestite lanciate dall'applicazione e le converte in risposte 
    /// HTTP standardizzate, prevenendo l'esposizione di dati sensibili (stack trace) al client.
    /// </summary>
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        /// <summary>
        /// Inizializza una nuova istanza di <see cref="GlobalExceptionHandler"/> con il servizio di logging iniettato.
        /// </summary>
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Tenta di gestire l'eccezione in modo asincrono, mappando l'errore a una risposta RESTful strutturata.
        /// </summary>
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // Registra l'eccezione nei log di sistema per il monitoraggio e il debugging interno
            _logger.LogError(exception, "Si è verificato un errore: {Message}", exception.Message);

            // Mapping dell'eccezione al codice di stato HTTP e ai messaggi descrittivi 
            // sfruttando le espressioni switch (Pattern Matching)
            var (statusCode, title, detail) = exception switch
            {
                JsonException => (StatusCodes.Status400BadRequest, "Errore di validazione JSON", exception.Message),
                DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Conflitto di concorrenza", exception.Message),
                DbUpdateException => (StatusCodes.Status400BadRequest, "Errore aggiornamento database", exception.Message),
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Risorsa non trovata", exception.Message),
                _ => (StatusCodes.Status500InternalServerError, "Errore interno del server", "Si è verificato un errore imprevisto. Riprova più tardi.")
            };

            // Imposta lo Status Code calcolato sulla risposta in uscita
            httpContext.Response.StatusCode = statusCode;

            // Incapsula i dettagli dell'errore nello standard REST (RFC 7807 Problem Details)
            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            };

            // Serializza l'oggetto ProblemDetails e lo scrive nel corpo della risposta HTTP
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true; // Segnala alla pipeline di ASP.NET Core che l'eccezione è stata gestita con successo
        }
    }
}