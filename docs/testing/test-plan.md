# Testing Notes

## Test Tiers

| Tier | Location | Coverage |
|------|----------|----------|
| Unit | `TicketStatusStateMachineTests` | Status transition rules |
| Unit | `CreateTicketRequestValidatorTests` | Input validation rules |
| Integration | `TicketServiceTests` | Ticket operations (InMemory EF) |
| Integration | `SqlitePersistenceTests` | SQLite file persistence across restart |
| Unit | `*ValidatorTests` | FluentValidation rules for all write DTOs |
| Integration | `TicketsApiValidationTests` | HTTP 400 responses for invalid API input |

## Running Tests

```powershell
dotnet test
```

## Manual Test Checklist — UI Error States (Feature 10)

1. Stop the API and open Create Ticket — see API unreachable error with instructions
2. Start API, submit empty Create Ticket form — client validation messages appear
3. Open `/tickets/99999` — not-found warning with link to list
4. Search for nonsense keyword — empty state with clear filters action

## Manual Test Checklist — Backend Validation (Feature 9)

1. Start API and Web apps
2. Submit Create Ticket with empty title — API returns 400; UI shows validation error
3. Submit Create Ticket with invalid priority (e.g. via API client) — 400 with field errors
4. Submit comment with empty message — 400

## Manual Test Checklist — Persistent Data (Feature 8)

1. Start API and Web apps
2. Create a ticket and add a comment
3. Stop the API (`Ctrl+C`)
4. Start the API again
5. Open the tickets list — ticket and comment are still present
6. Confirm `supporttickets.db` exists under `src/SupportTicketManagement.Api/`

## Manual Test Checklist — Create Ticket

1. Start API and Web apps
2. Open Create Ticket page — users load in dropdown
3. Submit empty form — validation errors shown
4. Submit valid ticket — success message with ticket ID

## Future Test Ideas

- API integration tests with WebApplicationFactory
- Blazor UI tests for error states (Feature 10)
