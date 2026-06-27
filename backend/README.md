# Imagine-stories — Backend

.NET 10 Web API för plattformen Imagine-stories.

## Arkitektur

```
src/
├── Api/              Minimal API, endpoints, kontrakt (DTOs)
├── Application/      Use cases, gränssnitt, validering
├── Domain/           Entiteter, enums, statusmaskiner
├── Infrastructure/   EF Core, externa tjänster, persistence
└── Jobs/             Hangfire-bakgrundsjobb (steg 4)
```

## Förutsättningar

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Snabbstart (utveckling)

```bash
cd backend
dotnet restore
dotnet build
dotnet run --project src/Api
```

**Med hot reload** (rekommenderat under utveckling):

```bash
cd backend
dotnet watch --project src/Api run
```

> `backend/`-mappen innehåller bara solution-filen — API-projektet ligger i `src/Api/`.
> Du måste alltid ange `--project src/Api` om du kör från `backend/`.

API:t startar på `http://localhost:5080` (eller den port som visas i konsolen).

### Felsökning: "file is locked by ImagineStories.Api"

En tidigare API-instans kör fortfarande och låser DLL-filer. Stoppa den först:

```powershell
# Windows — döda alla API-processer
Get-Process ImagineStories.Api -ErrorAction SilentlyContinue | Stop-Process -Force

# Alternativt: Ctrl+C i terminalen där API:t körs
dotnet build
```

- **Health:** `GET /health` (ingen auth)
- **OpenAPI:** `GET /openapi/v1.json` (endast Development)
- Övriga endpoints kräver JWT (implementeras i steg 6)

Migrationer körs automatiskt vid start i Development.

## Databas

| Miljö | Provider | Connection string |
|-------|----------|-------------------|
| Utveckling | SQLite | `Data Source=imagine-stories.dev.db` |
| Produktion | PostgreSQL | Se `appsettings.Production.json` / miljövariabler |

Växla provider via `Database:Provider` (`Sqlite` eller `PostgreSQL`).

### Manuella migrationer

```bash
cd backend
dotnet ef migrations add <Namn> \
  --project src/Infrastructure/ImagineStories.Infrastructure.csproj \
  --startup-project src/Api/ImagineStories.Api.csproj \
  --output-dir Persistence/Migrations

dotnet ef database update \
  --project src/Infrastructure/ImagineStories.Infrastructure.csproj \
  --startup-project src/Api/ImagineStories.Api.csproj
```

## Miljövariabler

| Variabel | Beskrivning |
|----------|-------------|
| `ConnectionStrings__DefaultConnection` | Databasanslutning |
| `Database__Provider` | `Sqlite` eller `PostgreSQL` |
| `Jwt__SigningKey` | JWT-signeringsnyckel (minst 32 tecken i produktion) |
| `Jwt__Issuer` | JWT issuer |
| `Jwt__Audience` | JWT audience |

Externa API-nycklar (steg 4+):

| Variabel | Beskrivning |
|----------|-------------|
| `Llm__ApiKey` | LLM API-nyckel |
| `ElevenLabs__ApiKey` | ElevenLabs TTS |
| `Storage__R2__*` / `Storage__Azure__*` | Blob-lagring |

## Datamodell

| Entitet | Beskrivning |
|---------|-------------|
| `User` | Användare med krediter och prenumerationsnivå |
| `Story` | Berättelse med statusmaskin (Draft → … → Completed) |
| `Chapter` | Kapitel med redigerbar text |
| `AudioAsset` | Ljudfil per kapitel (R2/Azure + CDN-URL) |
| `GenerationJob` | Idempotent bakgrundsjobb (Text/Audio) |
| `VoiceProfile` | Tillgängliga TTS-röster |

### Story-statusflöde

```
Draft → TextGenerating → TextReady → TextEditing → VoiceSelection → AudioGenerating → Completed
                              ↓ (kan hoppa över redigering)
                         VoiceSelection
```

### GenerationJob-idempotens

Unikt index på `(StoryId, JobType)` — samma jobb uppdateras vid retry istället för att dupliceras.

## API-endpoints (struktur)

| Grupp | Prefix | Status |
|-------|--------|--------|
| Health | `/health` | ✅ Implementerad |
| Auth | `/api/auth` | 🔜 Steg 6 |
| Genres | `/api/genres` | ✅ Lista genrer |
| Stories | `/api/stories` | 🔜 Steg 2–4 |
| Library | `/api/library` | 🔜 Steg 3 |
| Voices | `/api/voices` | 🔜 Steg 4 |

## Hangfire (steg 4)

- Dashboard (dev): `http://127.0.0.1:5080/hangfire`
- Jobb körs automatiskt efter `POST /api/stories` (text) och `POST /api/stories/{id}/generate-audio` (ljud)
- **Utan API-nycklar** används dev-fallback (platshållartext + tyst MP3)
- Sätt `Llm:ApiKey` och `ElevenLabs:ApiKey` i `appsettings.Development.json` för produktionlik generering

| Miljövariabel | Beskrivning |
|---------------|-------------|
| `Llm__ApiKey` | OpenAI-kompatibel LLM |
| `Llm__BaseUrl` | API-bas-URL |
| `Llm__Model` | Modellnamn |
| `ElevenLabs__ApiKey` | ElevenLabs TTS |
| `Storage__PublicBaseUrl` | CDN/bas-URL för ljudfiler |
| `Hangfire__ConnectionString` | Hangfire SQLite (dev) |

**Krediter:** Ljudgenerering kostar `TargetLengthMinutes × AudioGenerationCostPerMinute` (default 2/min). En 15-min story kräver 30 krediter.

## Testa API:t (PowerShell)

```powershell
# 1. Registrera
$reg = Invoke-RestMethod -Uri "http://127.0.0.1:5080/api/auth/register" `
  -Method POST -ContentType "application/json" `
  -Body '{"email":"du@example.com","password":"password123"}'

# 2. Använd token
$headers = @{ Authorization = "Bearer $($reg.accessToken)" }

# 3. Skapa berättelse (genre: Fantasy, SciFi, Mystery, Romance, Horror)
Invoke-RestMethod -Uri "http://127.0.0.1:5080/api/stories" `
  -Method POST -Headers $headers -ContentType "application/json" `
  -Body '{"title":"Min saga","genre":"Fantasy","prompt":"En hjälte hittar en magisk bok","targetLengthMinutes":15}'

# 4. Kolla status
Invoke-RestMethod -Uri "http://127.0.0.1:5080/api/stories/<storyId>/status" -Headers $headers
```

## Implementationsstatus

- [x] **Steg 1:** Domain, EF Core, migrationer, API-struktur
- [x] **Steg 2:** GenerationJob-tjänst med statushantering och idempotens
- [x] **Steg 3:** API-endpoints (auth, stories, library, voices, status)
- [x] **Steg 4:** Hangfire-jobb (LLM + ElevenLabs)
- [ ] **Steg 5:** React-frontend
- [x] **Steg 6 (delvis):** JWT-auth, krediter och validering