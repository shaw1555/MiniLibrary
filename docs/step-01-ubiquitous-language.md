# Step 1 — Problem & Ubiquitous Language

## The problem (in plain language)

The library needs to:

1. Register members.
2. Add books to the catalog (title, ISBN — several physical **copies** can share one catalog entry).
3. **Lend** one available copy to a member with a due date.
4. **Return** a copy so it can be lent again.
5. Reject invalid actions (e.g. lend a copy that is already out).

We are not building search, fines, reservations, or a public website yet — only the core lending rules.

## Ubiquitous language

Everyone on the team (and in code) uses the **same words** for the same concepts.

| Term | Meaning |
|------|---------|
| **Member** | A person registered with the library. Identified by a stable id. |
| **Book (catalog)** | A title in the catalog (e.g. ISBN + title). Not a physical object. |
| **Copy** | One physical book on the shelf. Belongs to exactly one catalog book. |
| **Loan** | The fact that a specific copy is with a specific member until return or due date. |
| **Lend** | Start a loan: assign an available copy to a member. |
| **Return** | End a loan: copy becomes available again. |
| **Available** | A copy that is not currently on loan. |
| **Due date** | Calendar day by which the member should return the copy. |

### Verbs we will model as operations later

- `registerMember`
- `addBookToCatalog` / `addCopy`
- `lendCopy(memberId, copyId, dueDate)`
- `returnCopy(copyId)`

## Bounded context (first cut)

**One context for now:** *Library Lending*.

Everything above lives inside this boundary. Other contexts (payments, notifications) would be separate later and talk via integration, not shared database tables.

## How this maps to DDD layers (preview)

| Layer | Responsibility in our project |
|-------|-------------------------------|
| **Domain** | Rules: “cannot lend unavailable copy”, Loan lifecycle |
| **Application** | “Lend this copy to this member” — loads data, calls domain, saves |
| **Infrastructure** | In-memory or file DB, CLI/API (much later) |

**Important:** Domain must not depend on application or infrastructure. Dependencies point inward.

## What we deliberately skip in Step 1

- No C# code yet (added from Step 2 onward).
- No database, no REST API.

## Review checklist (before Step 2)

- [ ] Do the terms (Member, Copy, Loan, …) match how you think about a library?
- [ ] Is the scope small enough?
- [ ] Any term you would rename? (We should rename in docs and code together.)

When you are ready, ask to continue with **Step 2: Value objects** (e.g. `ISBN`, `DueDate`, `MemberId`).
