# Learning DDD — Step by Step

We build a **small library lending system** in small steps. Each step adds one idea; review before moving on.

## Stack

| Layer | Technology |
|-------|------------|
| Domain | C# .NET 8 |
| Application | Use case handlers |
| Infrastructure | In-memory **or** EF Core + SQLite |
| API | ASP.NET Core Web API |
| UI | React + TypeScript (Vite) |
| CLI | Optional console app |

## Quick start (full stack)

**Terminal 1 — API:**

```bash
dotnet run --project src/MiniLibrary.Api
```

**Terminal 2 — React:**

```bash
cd client
npm install
npm run dev
```

Open http://localhost:5173 (UI). API + Swagger: http://localhost:5203

## Architecture diagrams

**[docs/diagrams.md](docs/diagrams.md)** — Mermaid + [PNG](docs/diagrams/png/)

## Learning path

| Step | Topic | Status |
|------|--------|--------|
| 1 | Ubiquitous language | Done |
| 2 | Value objects | Done |
| 3 | Entities | Done |
| 4 | Aggregates & invariants | Done |
| 5 | Repository ports | Done |
| 6 | Application use cases | Done |
| 7 | CLI + in-memory infrastructure | Done |
| 8 | EF Core, Web API, React UI | Done |

## Project layout

```
src/
  MiniLibrary.Domain/
  MiniLibrary.Application/
  MiniLibrary.Infrastructure.InMemory/
  MiniLibrary.Infrastructure.Sql/
  MiniLibrary.Api/
  MiniLibrary.Cli/
client/                 # React app
tests/
docs/
```

## Run tests

```bash
dotnet test
```

## Docs

- **[Diagrams](docs/diagrams.md)**
- [Step 8 — Full stack (API + React + SQL)](docs/step-08-full-stack.md)
- [Steps 1–7](docs/step-01-ubiquitous-language.md) … [step-07](docs/step-07-infrastructure.md)
