# Feature 4 — Update Ticket Fields (Complete)

## What was built

- `PUT /api/tickets/{id}` updates title, description, priority, and assignee
- FluentValidation on `UpdateTicketRequest`
- `UpdatedAt` refreshed on each save
- Status is **not** changed here (reserved for state machine feature)
- Edit page at `/tickets/{id}/edit` with pre-filled form
- **Edit** button on ticket detail page

## Files touched

- `src/SupportTicketManagement.Core/DTOs/UpdateTicketRequest.cs`
- `src/SupportTicketManagement.Api/Validators/UpdateTicketRequestValidator.cs`
- `src/SupportTicketManagement.Infrastructure/` — repository and service
- `src/SupportTicketManagement.Api/Controllers/TicketsController.cs`
- `src/SupportTicketManagement.Web/Pages/EditTicket.razor`
- `src/SupportTicketManagement.Web/Pages/TicketDetail.razor`
- `tests/SupportTicketManagement.Tests/`

## Next feature

Change ticket status through the enforced state machine.
