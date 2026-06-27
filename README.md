# Imagine-stories

En nischad plattform där inloggade användare skapar korta ljudböcker (10–40 min) via prompts, redigerar genererad text, väljer röst och får professionellt upplästa historier sparade i ett personligt bibliotek.

## Teknisk stack

| Lager | Teknik |
|-------|--------|
| Backend | .NET 10 Web API (Minimal API) |
| Frontend | React 18 + TypeScript + Vite *(steg 5)* |
| Databas | PostgreSQL (prod) / SQLite (dev) + EF Core |
| Bakgrundsjobb | Hangfire *(steg 4)* |
| LLM | Structured JSON output *(steg 4)* |
| TTS | ElevenLabs *(steg 4)* |
| Lagring | Cloudflare R2 / Azure Blob + CDN *(steg 4)* |
| Auth | JWT + refresh tokens *(steg 6)* |

## Projektstruktur

```
Imagine-stories/
├── backend/          .NET 10 API — se backend/README.md
├── frontend/         React-app *(kommer i steg 5)*
├── docker-compose.yml *(kommer)*
└── README.md
```

## Kom igång

### Backend (steg 1 — klar)

```bash
cd backend
dotnet restore
dotnet build
dotnet run --project src/Api

# Med hot reload:
dotnet watch --project src/Api run
```

Verifiera: `GET http://localhost:<port>/health`

Detaljerad setup, miljövariabler och API-dokumentation finns i [backend/README.md](backend/README.md).

### Frontend (steg 5 — klar)

```bash
cd frontend
npm install
npm run dev
```

Öppna `http://localhost:5173` — se till att backend körs parallellt på port 5080.

Miljövariabel: `VITE_API_BASE_URL` (default `http://127.0.0.1:5080` i `.env.development`)

## MVP-flöde

```
Prompt → Generera text → Granska/redigera → Välj röst → Generera ljud → Bibliotek → Uppspelning
```

## Implementationsplan

| Steg | Innehåll | Status |
|------|----------|--------|
| 1 | Domain, EF Core, migrationer, API-struktur | ✅ Klar |
| 2 | GenerationJob-tjänst | ✅ Klar |
| 3 | API-endpoints | ✅ Klar |
| 4 | Bakgrundsjobb (LLM + TTS) | ✅ Klar |
| 5 | React-frontend | ✅ Klar |
| 6 | Credits och validering | 🔶 Delvis (refresh tokens återstår) |

## Licens

Privat projekt.