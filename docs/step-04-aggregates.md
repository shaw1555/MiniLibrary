# Step 4 — Aggregates & invariants (C#)

## What is an aggregate?

An **aggregate** is a cluster of objects we treat as **one unit** for changes. It has:

- **Aggregate root** — the only object outsiders should call directly (`BookCopy`)
- **Child entities** — owned inside the boundary (`Loan`)
- **Invariants** — rules that must always be true within the boundary

```
BookCopy (aggregate root)
  └── Loan (child entity, when on loan)
```

Outside code must **not** create a `Loan` on its own and attach it somewhere. They call:

- `copy.Lend(...)`
- `copy.Return(...)`

## Invariants we enforce

| Rule | How |
|------|-----|
| Cannot lend an unavailable copy | `Lend` checks `IsAvailable` |
| Due date not before lend day | Compare `DueDate` to `lendDate` |
| Cannot return when not on loan | `Return` checks active loan |
| Return not before lend day | `Loan.CompleteReturn` |
| After return, copy can be lent again | New `Loan` on next `Lend` |

## Why `BookCopy` is the root (not `Loan`)

`Loan` describes lending, but the rule **“this physical copy cannot be out twice”** belongs to the **copy**. One entry point (`BookCopy`) keeps all copy-related rules in one place.

`Member` and `CatalogBook` stay **separate** aggregates for now — we only reference `MemberId`, not the whole `Member` object.

## `lendDate` parameter

`Lend(..., DateOnly lendDate)` is the calendar day of lending (for tests we pass a fixed date). In a real app, the application layer would pass `DateOnly.FromDateTime(DateTime.UtcNow)` or a clock abstraction.

## Types added

| Type | Role |
|------|------|
| `LoanId` | Identity of one lend cycle |
| `Loan` | Child entity (member, due date, lent/returned dates) |
| `BookCopy` | Aggregate root — `Lend`, `Return`, `IsAvailable` |

## Run tests

```bash
dotnet test
```

## Review checklist (before Step 5)

- [ ] What is the aggregate root for lending?
- [ ] Why should UI/API call `copy.Lend` instead of `new Loan(...)`?
- [ ] Name two invariants enforced in this step.

When ready: **Step 5 — Repository ports** (interfaces to load/save aggregates).
