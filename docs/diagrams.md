# Mini Library — Architecture diagrams

- **PNG images:** [diagrams/png/](diagrams/png/) (for slides, docs, offline viewing)
- **Mermaid source:** [diagrams/mermaid/](diagrams/mermaid/) (edit and re-render)
- **Live preview:** paste `.mmd` files into [mermaid.live](https://mermaid.live)

To regenerate PNGs (requires Node.js):

```bash
cd docs/diagrams/mermaid
npx @mermaid-js/mermaid-cli -i 01-layer-architecture.mmd -o ../png/01-layer-architecture.png
# … or run all via PowerShell loop in diagrams/README.md
```

## Which diagram when?

| You want to explain… | Section |
|----------------------|---------|
| Project structure and dependencies | [Layer architecture](#1-layer-architecture) |
| Entities, value objects, aggregates | [Domain model](#2-domain-model) |
| Scope and future split | [Bounded context](#3-bounded-context) |
| One feature end-to-end | [LendCopy sequence](#4-lendcopy-sequence) |
| Copy availability rules | [Copy lifecycle](#5-copy-lifecycle) |
| Tables vs aggregates | [Persistence](#6-persistence) |
| How you run the app (Step 7+) | [Deployment](#7-deployment) |

---

## 1. Layer architecture

Dependencies point **inward**. Domain has no references to Application or Infrastructure.

![Layer architecture](diagrams/png/01-layer-architecture.png)

<details>
<summary>Mermaid source</summary>

```mermaid
flowchart TB
  subgraph presentation [Presentation - Step 7+]
    CLI[CLI / API / UI]
  end

  subgraph application [Application]
    H1[RegisterMemberHandler]
    H2[AddCatalogBookHandler]
    H3[AddBookCopyHandler]
    H4[LendCopyHandler]
    H5[ReturnCopyHandler]
  end

  subgraph domain [Domain]
    E[Entities and aggregates]
    VO[Value objects]
    P[Repository interfaces]
  end

  subgraph infrastructure [Infrastructure]
    IM[InMemoryRepositories]
    DB[(SQL or EF - later)]
  end

  CLI --> H1 & H2 & H3 & H4 & H5
  H1 & H2 & H3 & H4 & H5 --> E & VO
  H1 & H2 & H3 & H4 & H5 --> P
  IM -.implements.-> P
  DB -.implements.-> P
  IM --> E
```

</details>

---

## 2. Domain model

`BookCopy` is the **aggregate root** for lending. `Loan` is a child entity inside that boundary.

![Domain model](diagrams/png/02-domain-model.png)

<details>
<summary>Mermaid source</summary>

```mermaid
classDiagram
  class Member {
    +MemberId Id
    +MemberName Name
    +Register()
    +Rename()
  }

  class CatalogBook {
    +CatalogBookId Id
    +Isbn Isbn
    +BookTitle Title
  }

  class BookCopy {
    <<aggregate root>>
    +CopyId Id
    +CatalogBookId CatalogBookId
    +IsAvailable
    +Lend()
    +Return()
  }

  class Loan {
    <<entity in aggregate>>
    +LoanId Id
    +MemberId MemberId
    +DueDate DueDate
  }

  class MemberId
  class CopyId
  class CatalogBookId
  class Isbn
  class DueDate

  BookCopy "1" *-- "0..1" Loan : contains
  BookCopy --> CatalogBookId : references
  BookCopy ..> MemberId : on Lend
  Member --> MemberId
  Member --> MemberName
  CatalogBook --> Isbn
  CatalogBook --> BookTitle
  Loan --> DueDate
```

</details>

---

## 3. Bounded context

Today everything lives in one context. Other contexts would integrate later, not share one database model.

![Bounded context](diagrams/png/03-bounded-context.png)

<details>
<summary>Mermaid source</summary>

```mermaid
flowchart LR
  subgraph library [Library Lending - this project]
    M[Members]
    C[Catalog]
    L[Lending]
  end

  Future[Fines / Notifications - future] -.->|integrate later| library
```

</details>

---

## 4. LendCopy sequence

Application layer: **load → domain → save**. Business rules run inside `BookCopy.Lend`.

![LendCopy sequence](diagrams/png/04-lendcopy-sequence.png)

<details>
<summary>Mermaid source</summary>

```mermaid
sequenceDiagram
  actor User
  participant Handler as LendCopyHandler
  participant MemberRepo as IMemberRepository
  participant CopyRepo as IBookCopyRepository
  participant Copy as BookCopy

  User->>Handler: LendCopyCommand
  Handler->>MemberRepo: GetByIdAsync(memberId)
  MemberRepo-->>Handler: Member
  Handler->>CopyRepo: GetByIdAsync(copyId)
  CopyRepo-->>Handler: BookCopy
  Handler->>Copy: Lend(memberId, dueDate, lendDate)
  Note over Copy: Domain rules<br/>available? due date?
  Handler->>CopyRepo: SaveAsync(copy)
  Handler-->>User: success
```

</details>

---

## 5. Copy lifecycle

![Copy lifecycle](diagrams/png/05-copy-lifecycle.png)

<details>
<summary>Mermaid source</summary>

```mermaid
stateDiagram-v2
  [*] --> Available : AddCopy
  Available --> OnLoan : Lend
  OnLoan --> Available : Return
  OnLoan --> OnLoan : Lend rejected
  Available --> Available : Return rejected
```

</details>

---

## 6. Persistence

**Source of truth for lending:** `loans` rows. Active loan = `returned_on IS NULL`.

Optional fast read: `book_copies.available` (maintained with each lend/return, not a second truth).

![Persistence ER diagram](diagrams/png/06-persistence.png)

<details>
<summary>Mermaid source</summary>

```mermaid
erDiagram
  MEMBERS ||--o{ LOANS : borrows
  BOOK_COPIES ||--o{ LOANS : has
  CATALOG_BOOKS ||--o{ BOOK_COPIES : has

  MEMBERS {
    string id PK
    string name
  }
  CATALOG_BOOKS {
    string id PK
    string isbn
    string title
  }
  BOOK_COPIES {
    string id PK
    string catalog_book_id FK
  }
  LOANS {
    string id PK
    string copy_id FK
    string member_id FK
    date due_date
    date lent_on
    date returned_on
  }
```

</details>

**Load aggregate:** read `book_copies` + active `loans` row → `BookCopy.Restore(...)`.  
**Save aggregate:** upsert copy + insert/update loan from `copy.LastLoan`.

---

## 7. Deployment

Current: in-memory repositories. Step 7 can add a CLI; later swap storage for a database.

![Deployment](diagrams/png/07-deployment.png)

<details>
<summary>Mermaid source</summary>

```mermaid
flowchart LR
  User[User / Developer]
  CLI[MiniLibrary.Cli - Step 7]
  App[Application handlers]
  Store[(In-memory or database)]

  User --> CLI --> App --> Store
```

</details>

---

## Related docs

- [Step 1 — Ubiquitous language](step-01-ubiquitous-language.md)
- [Step 4 — Aggregates](step-04-aggregates.md)
- [Step 5 — Repository ports](step-05-repository-ports.md)
- [Step 6 — Application use cases](step-06-application-use-cases.md)
