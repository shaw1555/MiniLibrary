# Step 2 — Value objects (C#)

## What is a value object?

A **value object** is defined by its **attributes**, not by a long-lived identity.

- Two `MemberId` instances with the same string **are equal** (`==` / `Equals`).
- You do not mutate them; you create new instances when something changes.

**Entities** (Step 3) keep the same id while other data changes — e.g. a `Member` keeps `MemberId` even if their display name changes.

## Why use them?

| Benefit | Example |
|--------|---------|
| Validation in one place | Invalid ISBN only rejected in `Isbn.Create` |
| Ubiquitous language | `DueDate`, not `string` everywhere |
| Type safety | Compiler distinguishes `MemberId` from `CopyId` |

## C# patterns we use

1. **`sealed record`** — value-based equality by default.
2. **Private constructor** — only `Create` / `Generate` can build instances.
3. **`DomainException`** — invariant violations in the domain layer.
4. **No dependencies** on ASP.NET, EF Core, or UI packages in this project.

## Types in `MiniLibrary.Domain`

| Type | Role |
|------|------|
| `MemberId` | Registered borrower identity |
| `CopyId` | One physical copy on the shelf |
| `Isbn` | Catalog identifier (ISBN-13 + check digit) |
| `BookTitle` | Non-empty title |
| `DueDate` | Calendar day `YYYY-MM-DD` |
| `DomainException` | Thrown when rules fail |

Namespace: `MiniLibrary.Domain.ValueObjects`

## Try it

```bash
dotnet test
```

Example (e.g. in a test or small console later):

```csharp
var isbn = Isbn.Create("978-0-13-235088-4");
Console.WriteLine(isbn.Formatted()); // 978-0-13-235088-4

var due = DueDate.FromIsoDate("2026-06-15");
```

## Not in this step

- No entities (`Member`, `Loan`, …)
- No “due date must be future” on lend (aggregate / use case later)
- No database or API

## Review checklist (before Step 3)

- [ ] Value object vs entity — can you explain both?
- [ ] Why `Isbn.Create` instead of raw `string`?
- [ ] `dotnet test` passes?

When ready: **Step 3 — Entities**.
