# Feature 8 — Persistent Data (Complete)

## What was built

- **SQLite** file database stores users, tickets, and comments
- **EF Core migrations** create and evolve the schema
- **Auto-migrate on startup** — `InitializeDatabaseAsync()` runs `MigrateAsync()` when the API starts
- **Seeded users** — four internal users inserted via migration seed data
- **Stable database path** — relative `Data Source=supporttickets.db` is resolved to an absolute path under the API content root so data persists regardless of the working directory
- **Automated restart test** — `SqlitePersistenceTests` writes to a real SQLite file, disposes the context, reopens it, and verifies tickets, comments, and seeded users still exist

## Database file location

When running the API with `dotnet run` from `src/SupportTicketManagement.Api`:

```
src/SupportTicketManagement.Api/supporttickets.db
```

The file is gitignored (`*.db`). Copy or back it up to move data between machines.

## What persists

| Entity | Persisted fields |
|--------|------------------|
| User | Seeded on first migration |
| Ticket | Title, description, priority, status, assignee, timestamps |
| Comment | Message, author, created time |

All create, update, status change, and comment operations call `SaveChangesAsync`.

## Manual verification

1. Start the API and create a ticket in the UI
2. Stop the API (`Ctrl+C`)
3. Start the API again
4. Open the tickets list — the ticket is still there

## Tests

```powershell
dotnet test --filter SqlitePersistenceTests
```
