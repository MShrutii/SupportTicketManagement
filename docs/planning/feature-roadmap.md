# Planning — Support Ticket Management

## Goal

Build a small internal support ticket application with incremental feature delivery for an assignment. The app must run on any machine with minimal setup.

## Approach

1. **Incremental features** — One feature at a time, starting with Create Ticket.
2. **Portable persistence** — SQLite file database; no external DB server required.
3. **Clean architecture** — Core (domain), Infrastructure (data), Api (HTTP), Web (UI).
4. **Validation at API** — FluentValidation rejects invalid input before persistence.
5. **Meaningful errors in UI** — API returns structured errors; Blazor displays them.

## Entities

| Entity | Purpose |
|--------|---------|
| User | Seeded internal users (no user-management UI) |
| Ticket | Support request with lifecycle status |
| Comment | Thread on a ticket (schema ready; UI in later feature) |

## Ticket Status State Machine (for later features)

```
New → Open, Closed
Open → InProgress, Resolved, Closed
InProgress → Resolved, Open, Closed
Resolved → Closed, Open
Closed → Open
```

New tickets always start in **New** status.

## Feature 1 Scope — Create Ticket

- POST `/api/tickets` with validation
- GET `/api/users` for form dropdowns
- Blazor create form with success and error states
- EF Core migration + seed data
- Unit/integration tests

## Out of Scope (Feature 1)

- Authentication / authorization
- List, detail, update, comments, search
- User management UI

## Feature 2 Scope — List Tickets (Complete)

- GET `/api/tickets` returns ticket summaries
- Sorted by `UpdatedAt` descending
- Blazor list page with loading, error, and empty states
- Integration test for list ordering

## Feature 3 Scope — View Ticket Detail (Complete)

- GET `/api/tickets/{id}` with 404 handling
- Detail page with description, metadata, and comments list
- Links from ticket list to detail

## Feature 4 Scope — Update Ticket Fields (Complete)

- PUT `/api/tickets/{id}` for title, description, priority, assignee
- Edit page with validation and error handling
- Does not change status

## Feature 5 Scope — Change Ticket Status (Complete)

- PATCH `/api/tickets/{id}/status` with state machine validation
- Allowed transitions returned on ticket detail
- Status change UI on detail page

## Feature 6 Scope — Add Comments (Complete)

- POST `/api/tickets/{id}/comments`
- Comment form on ticket detail page
- Updates ticket `UpdatedAt` on new comment

## Feature 7 Scope — Search and Filter (Complete)

- GET `/api/tickets?search=&status=` query parameters
- List page search box and status filter
- Combined keyword + status filtering

## Core features — complete

## Feature 8 Scope — Persistent Data (Complete)

- SQLite file database with EF Core migrations
- All tickets, comments, and seeded users survive API restarts
- Database path resolved under API content root for portability
- `SqlitePersistenceTests` verifies data survives context restart

## Feature 9 Scope — Backend Validation (Complete)

- FluentValidation on all write endpoints
- Reject invalid input with HTTP 400 and field-level errors
- API integration tests verify 400 responses end-to-end

## Feature 10 Scope — UI Error States (Complete)

- Shared error and loading components across all pages
- Client-side and server-side validation messages shown clearly
- API connection, not-found, empty, and success states

## All assignment features — complete
