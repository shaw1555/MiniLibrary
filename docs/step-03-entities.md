# Step 3 — Entities (C#)

## Entity vs value object (recap)

| | Value object | Entity |
|---|--------------|--------|
| **Identity** | None — defined by values | Has a stable **id** |
| **Equality** | By value (`Isbn`, `DueDate`) | By id (`MemberId`, `CopyId`) |
| **Change** | Replace with a new instance | Same object, update attributes |
| **Example** | `Isbn`, `MemberName` | `Member`, `CatalogBook` |

> **MemberName** is a value object (the string can change). **Member** is the entity (the person stays the same when the name changes).

## What we added

### New value objects

| Type | Why |
|------|-----|
| `CatalogBookId` | Identity of a catalog entry |
| `MemberName` | Validated display name |

### Entities (`MiniLibrary.Domain.Entities`)

| Entity | Ubiquitous language | Role |
|--------|---------------------|------|
| `Member` | Member | Registered borrower; `Rename` changes name, not id |
| `CatalogBook` | Book (catalog) | ISBN + title in the catalog |
| `BookCopy` | Copy | One physical book; points to `CatalogBookId` |

### Factory methods

| Method | Use |
|--------|-----|
| `Register` / `AddToCatalog` / `AddCopy` | Create **new** things in the domain |
| `Restore` | Rebuild from storage later (repositories) — no new ids |

Lend/return rules were added in **Step 4** on `BookCopy` with child entity `Loan`.

## Example

```csharp
var member = Member.Register(MemberName.Create("Alice"));
member.Rename(MemberName.Create("Alice Smith")); // same member.Id

var book = CatalogBook.AddToCatalog(
    Isbn.Create("9780132350884"),
    BookTitle.Create("Clean Code"));

var copy = BookCopy.AddCopy(book.Id);
```

## Run tests

```bash
dotnet test
```

## Review checklist (before Step 4)

- [ ] Can you point to the **id** on each entity?
- [ ] Why is `MemberName` a value object but `Member` an entity?
- [ ] Why do we need `Restore` as well as `Register`?

When ready: **Step 4 — Aggregates** (`Loan`, lend/return, invariants).
