# Design — Architecture Overview

## Layered Architecture

```mermaid
flowchart TB
    subgraph Web["Blazor WebAssembly"]
        UI[Create Ticket Page]
        Client[TicketApiClient]
    end

    subgraph Api["ASP.NET Core API"]
        TC[TicketsController]
        UC[UsersController]
        VAL[FluentValidation]
    end

    subgraph Infra["Infrastructure"]
        SVC[TicketService]
        REPO[Repositories]
        DB[(SQLite)]
    end

    subgraph Core["Core"]
        ENT[Entities / DTOs]
        SM[Status State Machine]
    end

    UI --> Client
    Client -->|HTTP| TC
    Client -->|HTTP| UC
    TC --> VAL
    TC --> SVC
    UC --> REPO
    SVC --> REPO
    REPO --> DB
    SVC --> ENT
    SM --> ENT
```

## Key Decisions

| Decision | Rationale |
|----------|-----------|
| SQLite | Zero-config; portable across machines |
| Blazor WASM | Full .NET frontend; clear API separation |
| FluentValidation | Declarative rules; consistent 400 responses |
| Record DTOs | Immutable request/response contracts |
| Auto-migrate on startup | Simpler first-run experience for reviewers |

## Error Handling

- **400** — Validation failures (FluentValidation auto-validation)
- **404** — Referenced user not found when creating ticket
- **UI** — Parses API error body and shows field-level messages
