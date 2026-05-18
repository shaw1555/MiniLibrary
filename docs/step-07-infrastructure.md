# Step 7 — Infrastructure & CLI (C#)

## What we added

| Piece | Project | Role |
|-------|---------|------|
| In-memory repositories | `MiniLibrary.Infrastructure.InMemory` | Implements repository **ports** |
| `AddMiniLibraryInMemory()` | same | Wires adapters into DI |
| CLI | `MiniLibrary.Cli` | **Composition root** — starts app, parses commands |

The CLI is **presentation + composition**: it does not contain business rules.

```mermaid
flowchart LR
  CLI[MiniLibrary.Cli]
  App[Application handlers]
  Infra[InMemory repositories]
  Dom[Domain]

  CLI --> App
  CLI --> Infra
  App --> Dom
  Infra --> Dom
```

## Run the CLI

From the solution folder:

```bash
dotnet run --project src/MiniLibrary.Cli -- help
```

### Example session

```bash
# 1. Register a member
dotnet run --project src/MiniLibrary.Cli -- register-member Alice

# 2. Add a catalog book (copy the CatalogBook Id from output)
dotnet run --project src/MiniLibrary.Cli -- add-book 9780132350884 "Clean Code"

# 3. Add a physical copy (use catalog id from step 2)
dotnet run --project src/MiniLibrary.Cli -- add-copy <catalogBookId>

# 4. Lend (use copy id + member id from earlier outputs)
dotnet run --project src/MiniLibrary.Cli -- lend <copyId> <memberId> 2026-06-01

# 5. Check status
dotnet run --project src/MiniLibrary.Cli -- status <copyId>

# 6. Return
dotnet run --project src/MiniLibrary.Cli -- return <copyId>
```

Data lives **in memory** for this process only — restarting the CLI clears it.

## Commands

| Command | Handler |
|---------|---------|
| `register-member` | `RegisterMemberHandler` |
| `add-book` | `AddCatalogBookHandler` |
| `add-copy` | `AddBookCopyHandler` |
| `lend` | `LendCopyHandler` |
| `return` | `ReturnCopyHandler` |
| `status` | reads via `IBookCopyRepository` |

## Swapping infrastructure later

To use SQL Server / PostgreSQL / EF Core:

1. New project `MiniLibrary.Infrastructure.Sql` (or similar).
2. Implement `IMemberRepository`, `ICatalogBookRepository`, `IBookCopyRepository`.
3. In `Program.cs`, replace `AddMiniLibraryInMemory()` with `AddMiniLibrarySql(connectionString)`.
4. **Do not change** domain or application handlers.

See [diagrams — persistence](diagrams.md#6-persistence) for table layout.

## Learning path complete

You now have a full vertical slice:

1. Ubiquitous language  
2. Value objects  
3. Entities  
4. Aggregates  
5. Repository ports  
6. Application use cases  
7. Infrastructure + CLI  

## Review checklist

- [ ] Can you trace a CLI command to a handler to domain to repository?
- [ ] Why is `Program.cs` the composition root?
- [ ] What would you change to add a real database?
