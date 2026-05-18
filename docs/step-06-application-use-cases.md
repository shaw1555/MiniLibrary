# Step 6 — Application use cases (C#)

## What is the application layer?

It **orchestrates** work: load data → call **domain** → save.  
It does **not** contain business rules like “copy must be available” (those stay in `BookCopy.Lend`).

```mermaid
sequenceDiagram
  participant H as LendCopyHandler
  participant R as IBookCopyRepository
  participant C as BookCopy
  H->>R: GetByIdAsync
  R-->>H: copy
  H->>C: Lend(...)
  H->>R: SaveAsync(copy)
```

## Projects added

| Project | Role |
|---------|------|
| `MiniLibrary.Application` | Commands + handlers (use cases) |
| `MiniLibrary.Infrastructure.InMemory` | In-memory repository adapters (preview of Step 7) |

## Handlers

| Command | Handler | Returns |
|---------|---------|---------|
| `RegisterMemberCommand` | `RegisterMemberHandler` | `MemberId` |
| `AddCatalogBookCommand` | `AddCatalogBookHandler` | `CatalogBookId` |
| `AddBookCopyCommand` | `AddBookCopyHandler` | `CopyId` |
| `LendCopyCommand` | `LendCopyHandler` | — |
| `ReturnCopyCommand` | `ReturnCopyHandler` | — |

## Thin handler example

`LendCopyHandler` only:

1. Parses strings → value objects  
2. Loads member + copy (or `NotFoundException`)  
3. Calls `copy.Lend(...)`  
4. Saves copy  

Domain exceptions (`DomainException`) still come from the aggregate for rule violations.

## Errors

| Exception | Layer | When |
|-----------|--------|------|
| `DomainException` | Domain | Copy not available, bad due date, etc. |
| `NotFoundException` | Application | Unknown member or copy id |

## Run tests

```bash
dotnet test
```

See `tests/MiniLibrary.Application.Tests/LendingUseCaseTests.cs` for a full flow.

## Review checklist (before Step 7)

- [ ] Can you trace `LendCopyCommand` from handler to `BookCopy.Lend`?
- [ ] Why does the handler not check `IsAvailable` itself?
- [ ] What would Step 7 add on top of this?

When ready: **Step 7 — Infrastructure** (wire handlers to CLI or keep in-memory + optional SQL notes).

See also: [Architecture diagrams](diagrams.md).
