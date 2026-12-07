using BookStoreApi.Data;
using BookStoreApi.Middlewares;
using BookStoreApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// Inizializza il builder dell'applicazione Web. Questo oggetto funge da 
// contenitore di Dependency Injection (DI) e gestore della configurazione.
var builder = WebApplication.CreateBuilder(args);

// ==============================================================================
// 1. REGISTRAZIONE DEI SERVIZI (DEPENDENCY INJECTION CONTAINER)
// ==============================================================================

// Registra i controller dell'API, abilitando il routing basato sugli attributi.
builder.Services.AddControllers();

// Registra il gestore globale delle eccezioni (Global Exception Handler) personalizzato.
// Intercetterà tutte le eccezioni non gestite per restituire risposte standardizzate.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Abilita la formattazione degli errori secondo lo standard RFC 7807 (Problem Details).
builder.Services.AddProblemDetails();

// --- INIZIO CONFIGURAZIONE NSWAG (OPENAPI/SWAGGER) ---
// Esplora gli endpoint per generare la documentazione.
builder.Services.AddEndpointsApiExplorer();

// Configura il documento OpenAPI (Swagger) tramite NSwag.
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "BookStore API";
    config.Version = "v1";

    // Configurazione dello schema di sicurezza JWT (il "lucchetto" nell'interfaccia UI).
    // Istruisce Swagger ad accettare e inviare il token Bearer nell'header HTTP.
    config.AddSecurity("Bearer", Enumerable.Empty<string>(), new NSwag.OpenApiSecurityScheme
    {
        Type = NSwag.OpenApiSecuritySchemeType.ApiKey,
        Name = "Authorization",
        In = NSwag.OpenApiSecurityApiKeyLocation.Header,
        Description = "Inserisci il token in questo formato: Bearer {il_tuo_token}"
    });

    // Applica globalmente lo schema di sicurezza appena definito a tutte le operazioni (endpoint),
    // permettendo di testare le chiamate autenticate direttamente dalla UI.
    config.OperationProcessors.Add(new NSwag.Generation.Processors.Security.AspNetCoreOperationSecurityScopeProcessor("Bearer"));
});
// --- FINE CONFIGURAZIONE NSWAG ---

// Registra il Contesto del Database (Entity Framework Core) nel contenitore DI.
// Configura l'uso del provider SQLite, leggendo la stringa di connessione dal file appsettings.json.
builder.Services.AddDbContext<BookStoreContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Esegue la scansione dell'assembly corrente (Program) e registra automaticamente 
// tutte le classi che ereditano da AbstractValidator di FluentValidation.
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// ==============================================================================
// 2. CONFIGURAZIONE AUTENTICAZIONE E AUTORIZZAZIONE (JWT)
// ==============================================================================

// Estrae la sezione delle impostazioni JWT dal file di configurazione (appsettings.json).
var jwtSettings = builder.Configuration.GetSection("JwtSettings");

// Codifica la chiave segreta in un array di byte utilizzando UTF-8.
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

// Aggiunge i servizi di autenticazione, impostando lo schema predefinito su JWT Bearer.
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
// Configura il gestore del token JWT.
.AddJwtBearer(options =>
{
    // Definisce i parametri rigorosi per la validazione crittografica del token in ingresso.
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,                // Verifica chi ha emesso il token
        ValidateAudience = true,              // Verifica i destinatari del token
        ValidateLifetime = true,              // Verifica che il token non sia scaduto
        ValidateIssuerSigningKey = true,      // Verifica la firma crittografica
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(secretKey) // Fornisce la chiave simmetrica per decodificare
    };
});

// Registra l'infrastruttura per l'invio delle email.
// Utilizza un ciclo di vita Transient: una nuova istanza di EmailService 
// verrà creata ogni volta che IEmailService viene richiesto.
builder.Services.AddTransient<IEmailService, EmailService>();

// Registra i servizi di autorizzazione (necessari per valutare i ruoli e le policy).
builder.Services.AddAuthorization();

// Termina la fase di configurazione e costruisce l'applicazione.
var app = builder.Build();

// ==============================================================================
// 3. CONFIGURAZIONE DELLA PIPELINE DELLE RICHIESTE HTTP (MIDDLEWARE)
// ==============================================================================

// Inserisce il middleware per la gestione globale delle eccezioni registrato in precedenza.
app.UseExceptionHandler();

// --- INIZIO MIDDLEWARE NSWAG ---
// Espone gli endpoint Swagger solo se l'applicazione è in esecuzione in ambiente di Sviluppo.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();    // Genera e serve il documento JSON OpenAPI dietro le quinte
    app.UseSwaggerUi();  // Monta l'interfaccia grafica web interattiva all'indirizzo /swagger
}
// --- FINE MIDDLEWARE NSWAG ---

// Reindirizza automaticamente le richieste HTTP verso il protocollo sicuro HTTPS.
app.UseHttpsRedirection();

// Middleware di Autenticazione: legge il token dalla richiesta e identifica l'utente.
app.UseAuthentication();

// Middleware di Autorizzazione: valuta se l'utente identificato ha i permessi per accedere alla risorsa.
// NOTA ARCHITETTURALE: L'ordine è critico. UseAuthentication DEVE precedere UseAuthorization.
app.UseAuthorization();

// Mappa le rotte verso i relativi Controller.
app.MapControllers();

// Mette in ascolto l'applicazione e avvia l'elaborazione delle richieste HTTP.
app.Run();