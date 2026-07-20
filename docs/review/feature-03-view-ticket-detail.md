# Feature 3 — View Ticket Detail (Complete)

## What was built

- `GET /api/tickets/{id}` returns full ticket detail including comments
- Returns **404** when ticket does not exist
- Blazor detail page at `/tickets/{id}` with description, metadata, and comments section
- Ticket list rows link to detail page (click row or title)

## API response shape

`TicketDetailResponse` includes all ticket fields plus a `comments` array (`id`, `message`, `createdByName`, `createdAt`).

## Files touched

- `src/SupportTicketManagement.Core/DTOs/TicketDetailResponse.cs`
- `src/SupportTicketManagement.Core/DTOs/CommentResponse.cs`
- `src/SupportTicketManagement.Infrastructure/` — repository and service
- `src/SupportTicketManagement.Api/Controllers/TicketsController.cs`
- `src/SupportTicketManagement.Web/Pages/TicketDetail.razor`
- `src/SupportTicketManagement.Web/Pages/TicketList.razor`
- `tests/SupportTicketManagement.Tests/TicketServiceTests.cs`

## Next feature

Update ticket fields (title, description, priority, assignee).
