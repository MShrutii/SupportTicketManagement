# Feature 1 — Create Ticket (Complete)

## What was built

- API endpoint to create tickets with server-side validation
- Seeded users endpoint for form dropdowns
- Blazor UI form with meaningful error and success feedback
- SQLite persistence via EF Core migrations
- Tests for validator, state machine, and create service

## Files touched

- `src/SupportTicketManagement.Core/**` — Domain model
- `src/SupportTicketManagement.Infrastructure/**` — Data access, TicketService
- `src/SupportTicketManagement.Api/**` — Controllers, validators, Program.cs
- `src/SupportTicketManagement.Web/Pages/CreateTicket.razor` — UI
- `tests/SupportTicketManagement.Tests/**` — Unit/integration tests

## Review notes

- Tickets default to `New` status per lifecycle design
- Assignee is optional; only Agents/Admins shown in assignee dropdown
- CORS configured for local Blazor dev ports
