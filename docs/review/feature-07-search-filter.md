# Feature 7 — Search and Filter (Complete)

## What was built

- `GET /api/tickets?search=keyword&status=2` — optional query parameters
- Keyword search matches **title** or **description** (case-insensitive)
- Status filter accepts any `TicketStatus` enum value
- Search + filter can be combined
- Tickets list page updated with search box, status dropdown, Search and Clear buttons

## Query parameters

| Parameter | Type | Description |
|-----------|------|-------------|
| `search` | string (optional) | Keyword in title or description |
| `status` | int (optional) | `1=New`, `2=Open`, `3=InProgress`, `4=Resolved`, `5=Closed` |

## Example

```
GET /api/tickets?search=vpn&status=2
```

Returns open tickets whose title or description contains "vpn".

## All core features complete

The assignment's core feature set is now implemented end-to-end.
