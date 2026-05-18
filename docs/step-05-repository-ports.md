# Step 5 — Repository ports (C#)

## What is a repository?

A **repository** hides **how** aggregates are stored (SQL, files, memory). The domain/application code says:

- `GetById` → give me this aggregate
- `Save` → store changes after domain logic

The **interface** (port) lives in the domain. The **implementation** (adapter) comes in Step 7.

```mermaid
flowchart LR
  UC[Use case - Step 6]
  Port[IBookCopyRepository]
  Adapter[In-memory / EF - Step 7]
  DB[(Tables)]
  UC --> Port
  Port -.-> Adapter
  Adapter --> DB
```

## Ports we added

| Interface | Aggregate / entity |
|-----------|-------------------|
| `IMemberRepository` | `Member` |
| `ICatalogBookRepository` | `CatalogBook` |
| `IBookCopyRepository` | `BookCopy` (includes loan state) |

All in `MiniLibrary.Domain.Repositories`.

## Mapping `BookCopy` ↔ tables (recap)

**Load `GetById(copyId)`:**

1. Read `book_copies` row → `CopyId`, `CatalogBookId`
2. Read `loans` where `copy_id = ?` and `returned_on IS NULL` (active), or latest row for restore
3. `BookCopy.Restore(id, catalogBookId, loan)`

**Save `Save(copy)`:**

1. Upsert `book_copies`
2. From `copy.LastLoan` → insert or update `loans` (`returned_on` null or set)

`ActiveLoan` is for **domain use**. `LastLoan` is for **persistence** (active or just returned).

## Test doubles

`MiniLibrary.Infrastructure.InMemory` implements the ports (used in tests; Step 7 may add SQL/EF).

## Not in this step

- No EF Core, no SQL scripts
- No application use cases (Step 6)

## Review checklist (before Step 6)

- [ ] Why are interfaces in **domain**, but SQL in **infrastructure**?
- [ ] What does `Save(copy)` persist for a returned copy?
- [ ] `dotnet test` passes?

When ready: **Step 6 — Application use cases** (`LendCopyHandler`, etc.).
