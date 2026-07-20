# Feature 6 — Add Comments (Complete)

## What was built

- `POST /api/tickets/{id}/comments` with message and author validation
- Comments persisted and shown on ticket detail page
- Ticket `UpdatedAt` refreshed when a comment is added
- Add-comment form on detail page with user dropdown

## API request body

```json
{
  "message": "Customer confirmed the issue is resolved.",
  "createdById": 2
}
```

## Next feature

Keyword search and filter by status.
