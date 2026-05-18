# Step 8 — EF Core, Web API & React UI

Extends the DDD tutorial with a full vertical slice.

## New projects

| Project | Role |
|---------|------|
| `MiniLibrary.Infrastructure.Sql` | EF Core + SQLite, repository implementations, read queries |
| `MiniLibrary.Api` | REST API, composition root, migrations |
| `client/` | React + Vite responsive UI |

## Architecture

```text
React (client)  →  HTTP  →  MiniLibrary.Api  →  Application handlers
                              ↓
                    Infrastructure.Sql (EF Core)
                              ↓
                         minilibrary.db
```

Domain and Application projects are **unchanged** in spirit — only new adapters and presentation.

## Database

- **SQLite** file: `minilibrary.db` (created in API working directory on first run)
- Connection string: `appsettings.json` → `ConnectionStrings:MiniLibrary`
- Migrations: `src/MiniLibrary.Infrastructure.Sql/Migrations/`

To use **SQL Server** later, change `AddMiniLibrarySql` to `UseSqlServer(connectionString)` and update the connection string.

## Run the API

```bash
cd d:\Workspace\S2026\DDD
dotnet run --project src/MiniLibrary.Api
```

- API: http://localhost:5203  
- Swagger: http://localhost:5203/swagger  

## Run the React app

```bash
cd client
npm install
npm run dev
```

- UI: http://localhost:5173  
- Vite proxies `/api` → `http://localhost:5203`

## API endpoints

| Method | Path | Action |
|--------|------|--------|
| GET | `/api/members` | List members |
| POST | `/api/members` | Register member |
| GET | `/api/books` | List catalog |
| POST | `/api/books` | Add book |
| GET | `/api/copies` | List copies (with loan status) |
| POST | `/api/copies` | Add copy |
| POST | `/api/copies/{id}/lend` | Lend |
| POST | `/api/copies/{id}/return` | Return |

## Persistence mapping

| Domain | Table |
|--------|-------|
| `Member` | `members` |
| `CatalogBook` | `catalog_books` |
| `BookCopy` | `book_copies` |
| `Loan` | `loans` |

Repositories map rows ↔ `Restore()` / `Save()` on aggregates (see Step 5–7 docs).

## CLI still works

In-memory CLI is unchanged:

```bash
dotnet run --project src/MiniLibrary.Cli -- help
```

Swap `AddMiniLibraryInMemory()` for `AddMiniLibrarySql(...)` in CLI `Program.cs` if you want the CLI to use the database too.
