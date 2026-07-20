# Feature 10 — UI Error States (Complete)

## What was built

- **Shared `ApiErrorAlert` component** — consistent danger/warning/success alerts with optional title, message, validation list, and API connection hint
- **Shared `LoadingAlert` component** — consistent loading indicator
- **`ApiErrorHelper`** — maps `HttpRequestException`, `ApiException`, and other errors into a `UiErrorState` for display
- **Client-side validation** — `DataAnnotationsValidator`, `ValidationSummary`, and field-level `ValidationMessage` on create, edit, and comment forms
- **Improved API client** — `GetUsersAsync` and `GetTicketsAsync` parse error responses like other endpoints

## Error states by page

| Page | Loading | API unreachable | Not found | Validation errors | Empty state | Success |
|------|---------|---------------|-----------|-------------------|-------------|---------|
| Create Ticket | Yes | Yes | — | Client + server | — | Ticket created |
| Ticket List | Yes | Yes | — | — | No results / no tickets | — |
| Ticket Detail | Yes | Yes | Yes | Comment form | No comments | Status updated |
| Edit Ticket | Yes | Yes | Yes | Client + server | — | Redirect on save |

## Validation error display

Server validation errors from the API (HTTP 400) are shown as a bulleted list with field names:

```
Title: Title is required.
Description: Description is required.
```

Client-side validation runs first via data annotations before the form is submitted.

## Components

| File | Purpose |
|------|---------|
| `Components/ApiErrorAlert.razor` | Reusable error/warning alert |
| `Components/LoadingAlert.razor` | Reusable loading message |
| `Services/ApiErrorHelper.cs` | Exception → `UiErrorState` mapping |

## Manual verification

1. Stop the API and open any page — see a clear "Cannot reach the API" message with run instructions
2. Submit Create Ticket with empty title — client validation blocks submit
3. Submit with whitespace-only description via API bypass — server returns field errors shown in UI
4. Open ticket `/tickets/99999` — "Ticket not found" warning with link back to list
5. Ticket list with no matches — "No tickets match your filters" with clear action
