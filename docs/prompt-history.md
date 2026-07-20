# Prompt History

## Session 1 — Project Bootstrap & Feature 1: Create Ticket

**User request:** Build a Support Ticket Management application from scratch in `D:\Projects` using .NET Core fullstack. Add features incrementally, starting with Create Ticket.

**Requirements captured:**
- Entities: User (seeded), Ticket, Comment
- Core features: create, list, view, update, status machine, comments, search/filter
- Technical: API, frontend, SQLite persistence, migrations, seed data, validation, error handling, tests, README, docs artifacts

**Implementation (Feature 1):**
1. Scaffolded solution with Api, Core, Infrastructure, Web (Blazor WASM), Tests
2. Defined entities, enums, DTOs, status state machine
3. EF Core + SQLite with InitialCreate migration and seeded users
4. `POST /api/tickets` and `GET /api/users` endpoints
5. FluentValidation for create ticket request
6. Blazor Create Ticket page with error/success states
7. xUnit tests (10 passing)
8. README and docs folder structure

**Next planned feature:** List tickets
