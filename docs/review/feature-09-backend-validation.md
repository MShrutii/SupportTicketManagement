# Feature 9 — Backend Validation (Complete)

## What was built

- **FluentValidation** on all write endpoints — invalid requests are rejected before reaching the service layer
- **HTTP 400** responses with field-level `errors` dictionary (ASP.NET `ValidationProblemDetails`)
- **Whitespace rejection** — required string fields reject blank/whitespace-only values
- **Enum validation** — invalid priority/status values return 400
- **ID validation** — user IDs must be greater than zero when provided

## Validated endpoints

| Method | Endpoint | Validator |
|--------|----------|-----------|
| `POST` | `/api/tickets` | `CreateTicketRequestValidator` |
| `PUT` | `/api/tickets/{id}` | `UpdateTicketRequestValidator` |
| `PATCH` | `/api/tickets/{id}/status` | `ChangeTicketStatusRequestValidator` |
| `POST` | `/api/tickets/{id}/comments` | `CreateCommentRequestValidator` |

## Validation rules (summary)

### Create / Update ticket
- **Title** — required, max 200 characters
- **Description** — required, max 4000 characters
- **Priority** — must be a defined enum value (`1–4`)
- **AssignedToId** — if provided, must be `> 0`
- **CreatedById** (create only) — must be `> 0`

### Change status
- **Status** — must be a defined enum value (`1–5`)

### Add comment
- **Message** — required, max 2000 characters
- **CreatedById** — must be `> 0`

## Example 400 response

```http
POST /api/tickets
Content-Type: application/json

{ "title": "", "description": "x", "priority": 2, "createdById": 3 }
```

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": ["Title is required."]
  }
}
```

## Business-rule errors (not validation)

These are enforced in the service layer after validation passes:

| Scenario | HTTP status |
|----------|-------------|
| Ticket or user not found | 404 |
| Invalid status transition | 400 (`ProblemDetails`, not field errors) |

## Tests

```powershell
dotnet test --filter "FullyQualifiedName~ValidatorTests"
dotnet test --filter "FullyQualifiedName~TicketsApiValidationTests"
```
