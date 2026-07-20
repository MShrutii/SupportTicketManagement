# Feature 5 — Change Ticket Status (Complete)

## What was built

- `PATCH /api/tickets/{id}/status` with body `{ "status": 2 }`
- Enforced transitions via `TicketStatusStateMachine`
- **400** when transition is invalid; **404** when ticket not found
- Ticket detail includes `allowedStatusTransitions` for the UI dropdown
- Status change panel on ticket detail page

## State machine

| From | Allowed transitions |
|------|---------------------|
| New | Open, Closed |
| Open | In Progress, Resolved, Closed |
| In Progress | Resolved, Open, Closed |
| Resolved | Closed, Open |
| Closed | Open |

## Next feature

Add comments to a ticket.
