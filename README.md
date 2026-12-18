# Snooker Tournament API

Individuell examination i **Testdriven utveckling (TDD)** – Systemutvecklare .NET, Systementor AB.

Projektet är ett **ASP.NET Core Web API** för att hantera spelare, snookerturneringar och tävlingsanmälningar. Det bygger på Robert Johanssons startprojekt (`upstream`). Affärsreglerna i KRAV-01–07 är nu implementerade och testade med enhetstester och integrationstester, och dokumentationen finns i mappen `docs/`.

## Tekniker

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core med SQL Server
- Code First och migrations
- Dependency Injection (DI)
- Controllers, services och repositories
- Swagger för manuell API-testning
- xUnit, Moq och `WebApplicationFactory` för tester

## Förutsättningar

- .NET 8 SDK och exempelvis Visual Studio
- En lokalt installerad och startad **SQL Server** som kan nås via `localhost`
- Behörighet att skapa databaser med Windows-autentisering

## Kom igång

1. Klona repositoryt:

   ```bash
   git clone https://github.com/Linaslala/SnookerTournamentAPI.git
   ```

2. Öppna `SnookerTournamentAPI.slnx` i Visual Studio.
3. Kontrollera anslutningssträngen i `SnookerTournamentAPI/appsettings.json`:

   ```text
   Server=localhost;Database=SnookerMatchDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True
   ```

4. Starta **SnookerTournamentAPI** med utvecklingsprofilen `http` eller `https`.
5. Öppna Swagger. Med `http`-profilen är adressen normalt:

   **http://localhost:5233/swagger**

   Med `https`-profilen är adressen `https://localhost:7146/swagger`.

Vid uppstart använder `DataInitializer` Entity Framework Cores `MigrateAsync()` för att applicera befintliga migrations och skapa databasen om den saknas. Därefter läggs grunddata in om respektive tabell är tom. Det behövs därför inget manuellt `Update-Database`.

**Obs:** SQL Server måste vara installerad, igång och tillgänglig. Om din instans inte heter `localhost` behöver anslutningssträngen anpassas.

## Grunddata

Vid första uppstart skapas turneringen **Karlstad Snooker Open** och nio spelare, bland andra Ronnie O'Sullivan, Judd Trump och Mark Selby. Spelarna är inte automatiskt anmälda till turneringen.

Grunddata är till för manuell kontroll i Swagger. De automatiska testerna skapar och isolerar sin egen testdata och är inte beroende av grunddatan.

## API-endpoints

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/players` | Hämta alla spelare |
| GET | `/api/players/{id}` | Hämta spelare med ID |
| POST | `/api/players` | Registrera spelare |
| GET | `/api/tournaments` | Hämta turneringar |
| GET | `/api/tournaments/{id}` | Hämta turnering med ID |
| POST | `/api/tournaments/{id}/registrations` | Anmäl en spelare till turneringen |
| GET | `/api/tournaments/{id}/players` | Hämta turneringens deltagare |
| POST | `/api/tournaments/{id}/draw` | Lotta deltagare till matcher |

Vid anmälan tar `POST /api/tournaments/{id}/registrations` emot ett **heltal** (`playerId`) som JSON i request body, till exempel `1` – inte ett objekt som `{ "playerId": 1 }`.

Filen `SnookerTournamentAPI/SnookerTournamentAPI.http` innehåller ett anrop per endpoint, samt anrop som återskapar kända fel, för manuell testning.

## Krav

| Krav | Regel | Svar vid nekande |
|---|---|---|
| KRAV-01 | En e-postadress får bara användas av en spelare (stora och små bokstäver räknas som samma) | `409 Conflict` |
| KRAV-02 | Alla spelare, och en spelare med ID, kan hämtas | `404 Not Found` för okänt ID |
| KRAV-03 | Bara en registrerad spelare kan anmälas till en turnering som finns | `404 Not Found` |
| KRAV-04 | En spelare kan bara anmälas en gång till samma turnering | `409 Conflict` |
| KRAV-05 | En turnering får ha högst 16 deltagare | `409 Conflict` |
| KRAV-06 | Turneringens deltagare kan hämtas | – |
| KRAV-07 | Lottning tillåts vid minst 8 och ett jämnt antal deltagare. Spelarna slumpas och paras två och två, och varje spelare förekommer en gång | `409 Conflict` (färre än 8 eller ojämnt antal), `404 Not Found` (turneringen finns inte) |

## Testning

Testerna ligger i projektet `SnookerTournamentAPI.Tests`:

- `Unit/` – enhetstester av services. Repositories mockas med **Moq**, och ingen databas används.
- `Integration/` – integrationstester som anropar API:t via HTTP med `WebApplicationFactory`.

### Köra alla tester

Stoppa API:t om det körs (det låser filerna vid bygget). Kör sedan från repots rotmapp:

```bash
dotnet test SnookerTournamentAPI.Tests/SnookerTournamentAPI.Tests.csproj
```

Eller i Visual Studio: **Test > Run All Tests** (Test Explorer).

### Testdatabasen

Integrationstesterna använder en separat databas, **`SnookerMatchDb_Test`**, på samma SQL Server. De rör aldrig `SnookerMatchDb`.

- Databasen skapas av testerna vid start (samma migrations som i appen) och tas bort när testkörningen är klar.
- Innan databasen tas bort kontrollerar koden att den heter exakt `SnookerMatchDb_Test`, så att den riktiga databasen inte kan raderas av misstag.
- Varje test skapar sin egen testdata. Testerna delar en testsamling (`IntegrationTestCollection`) så att de inte körs samtidigt mot samma databas.
- Om en testkörning avbryts mitt i kan `SnookerMatchDb_Test` ligga kvar. Ta i så fall bort den manuellt (till exempel i SQL Server Management Studio) innan nästa körning.

## Dokumentation

| Fil | Innehåll |
|---|---|
| [`docs/test-plan.md`](docs/test-plan.md) | Testplan (på engelska) |
| [`docs/acceptance-assessment.md`](docs/acceptance-assessment.md) | Acceptansbedömning av KRAV-01–07, med testfall och bevis (på engelska) |
| [`docs/bug-report.md`](docs/bug-report.md) | Felrapport (på engelska) |

## Kända begränsningar

Dessa är dokumenterade och ingår inte i kraven:

- En turnering som inte finns svarar `200 OK` med en tom lista på `GET /api/tournaments/{id}/players` (felrapporterat, se `docs/bug-report.md`).
- Kravspecifikationen anger inte om en turnering får lottas mer än en gång, och det finns ingen kontroll för det.
- Kravspecifikationen anger inte att förnamn, efternamn och e-post måste vara ifyllda, och systemet kräver det inte.
- Databasen har inga unika index för e-post eller för (turnering, spelare). Skyddet ligger i servicen, och två samtidiga anmälningar vid 15 deltagare kan i teorin ge 17.
