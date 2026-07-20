# Feature 2 — List Tickets (Complete)

## What was built

- `GET /api/tickets` returns all tickets as summary rows
- Tickets ordered by `UpdatedAt` descending (most recently updated first)
- Blazor **Tickets** page at `/tickets` with table, badges, loading/error/empty states
- Navigation link added to sidebar and home page

## API response shape

Each list item includes: `id`, `title`, `priority`, `status`, `assignedToName`, `createdByName`, `createdAt`, `updatedAt`.

## Files touched

- `src/SupportTicketManagement.Core/DTOs/TicketListItemResponse.cs`
- `src/SupportTicketManagement.Core/Interfaces/IRepositories.cs`
- `src/SupportTicketManagement.Infrastructure/Repositories/Repositories.cs`
- `src/SupportTicketManagement.Infrastructure/Services/TicketService.cs`
- `src/SupportTicketManagement.Api/Controllers/TicketsController.cs`
- `src/SupportTicketManagement.Web/Pages/TicketList.razor`
- `tests/SupportTicketManagement.Tests/TicketServiceTests.cs`

## Next feature

View ticket detail (single ticket with full description and comments placeholder).
