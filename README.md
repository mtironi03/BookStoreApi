# BookStore API

Un'API RESTful robusta e scalabile sviluppata in **ASP.NET Core**, progettata per la gestione del catalogo di una libreria (Libri e Autori). Il progetto si distingue per un'architettura pulita, un'enfasi rigorosa sulla validazione dei dati e un sistema di autenticazione sicuro.

## Funzionalità Principali

- **Gestione Catalogo (CRUD):** Creazione, lettura, aggiornamento e cancellazione di Libri e Autori.
- **Aggiornamenti Parziali (PATCH) Avanzati:** Implementazione di un wrapper `Optional<T>` personalizzato per distinguere tra campi omessi e valori intenzionalmente nulli durante le richieste HTTP PATCH.
- **Autenticazione & Sicurezza:** Generazione e validazione di JSON Web Tokens (JWT) per la protezione degli endpoint.
- **Verifica Account via Email:** Sistema integrato per l'invio e la validazione di codici OTP (One-Time Password) tramite protocollo SMTP.
- **Validazione Dati Robusta:** Integrazione estensiva di **FluentValidation** per garantire l'integrità del dominio (es. controlli incrociati sulle date di nascita/morte, validazione Regex per codici ISBN).
- **Gestione Globale degli Errori:** Middleware personalizzato (`GlobalExceptionHandler`) per restituire risposte standardizzate in formato RFC 7807 (ProblemDetails), nascondendo stack trace sensibili in produzione.
- **Documentazione Interattiva:** Configurazione automatica di Swagger UI tramite NSwag, completa di supporto per l'iniezione del token Bearer.

## Stack Tecnologico

- **Linguaggio:** C# (.NET)
- **Framework Web:** ASP.NET Core
- **ORM & Database:** Entity Framework Core, SQLite
- **Librerie Principali:** FluentValidation, Microsoft.AspNetCore.Authentication.JwtBearer, NSwag

## Struttura del Progetto

L'architettura segue il principio della Separation of Concerns (SoC):

```text
├── Controllers/       # Gestione delle richieste HTTP e routing
├── Data/              # Contesto Entity Framework e persistenza (BookStoreContext)
├── DTOs/              # Data Transfer Objects per disaccoppiare dominio e API
├── Helpers/           # Classi di utilità (es. wrapper Optional.cs per le PATCH)
├── Middlewares/       # Intercettori della pipeline HTTP (GlobalExceptionHandler)
├── Services/          # Logica di business infrastrutturale (es. EmailService)
└── Validators/        # Regole di validazione FluentValidation isolate per ogni DTO
```

## Come iniziare (Getting Started)

### Prerequisiti
- [.NET SDK](https://dotnet.microsoft.com/download) (versione 6.0 o superiore)
- Un editor come Visual Studio 2022 o VS Code

### Configurazione
1. Clona il repository:
   ```bash
   git clone https://github.com/mtironi03/BookStoreApi.git
   ```
2. Configura i segreti locali (User Secrets) per non esporre dati sensibili:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "JwtSettings:Key" "LA_TUA_CHIAVE_SEGRETA_LUNGA_ALMENO_32_CARATTERI"
   dotnet user-secrets set "SmtpSettings:Password" "LA_TUA_PASSWORD_SMTP"
   dotnet user-secrets set "SmtpSettings:Username" "IL_TUO_USERNAME_SMTP"
   ```
3. Applica le migrazioni del database:
   ```bash
   dotnet ef database update
   ```
4. Avvia l'applicazione:
   ```bash
   dotnet run
   ```

### Esplora l'API
Una volta avviata l'applicazione, naviga su `https://localhost:<porta>/swagger` per accedere all'interfaccia interattiva e testare tutti gli endpoint disponibili.

