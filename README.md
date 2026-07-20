# Support Ticket Management

A .NET full-stack application for managing internal support tickets. **Features 1–10** are complete.

## Tech Stack

| Layer | Technology |
|-------|------------|
| Backend API | ASP.NET Core 10 Web API |
| Frontend | Blazor WebAssembly |
| Database | SQLite + Entity Framework Core |
| Validation | FluentValidation |
| Tests | xUnit |

## Solution Structure

```
SupportTicketManagement/
├── src/
│   ├── SupportTicketManagement.Api/          # REST API
│   ├── SupportTicketManagement.Core/         # Entities, DTOs, interfaces
│   ├── SupportTicketManagement.Infrastructure/ # EF Core, repositories, services
│   └── SupportTicketManagement.Web/            # Blazor WASM frontend
├── tests/
│   └── SupportTicketManagement.Tests/
└── docs/                                     # Planning, design, prompt history
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or .NET 9+ with compatible EF packages)
- Any modern browser

## Quick Start

### 1. Clone and restore

```powershell
cd D:\Projects\SupportTicketManagement
dotnet restore
```

### 2. Apply database migrations

Migrations run automatically on API startup. To apply manually:

```powershell
dotnet ef database update --project src/SupportTicketManagement.Infrastructure --startup-project src/SupportTicketManagement.Api
```

The SQLite database file `supporttickets.db` is created in the API project directory (`src/SupportTicketManagement.Api/`). The path is resolved relative to the API content root, so the same file is used even if you start the API from another folder.

### 3. Run the API (Terminal 1)

```powershell
cd src/SupportTicketManagement.Api
dotnet run
```

API runs at:
- HTTP: `http://localhost:5158`
- HTTPS: `https://localhost:7141`

### 4. Run the Web app (Terminal 2)

```powershell
cd src/SupportTicketManagement.Web
dotnet run
```

Web app runs at:
- HTTP: `http://localhost:5212`
- HTTPS: `https://localhost:7258`

Open the web URL in your browser and click **Create Ticket**.

### 5. Run tests

```powershell
dotnet test
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/tickets` | List tickets (`?search=&statuses=&priorities=&assignedToIds=&createdByIds=`) |
| `GET` | `/api/tickets/{id}` | Get ticket detail with comments |
| `PUT` | `/api/tickets/{id}` | Update ticket fields (title, description, priority, assignee) |
| `PATCH` | `/api/tickets/{id}/status` | Change ticket status (enforced state machine) |
| `POST` | `/api/tickets/{id}/comments` | Add a comment to a ticket |
| `GET` | `/api/users` | List seeded users (for create form dropdowns) |
| `POST` | `/api/tickets` | Create a new ticket |

### Create ticket example

```http
POST http://localhost:5158/api/tickets
Content-Type: application/json

{
  "title": "VPN not connecting",
  "description": "Cannot connect from home office.",
  "priority": 3,
  "createdById": 3,
  "assignedToId": 2
}
```

Priority values: `1=Low`, `2=Medium`, `3=High`, `4=Critical`

## Seeded Users

| Id | Name | Email | Role |
|----|------|-------|------|
| 1 | Alice Admin | alice@support.local | Admin |
| 2 | Bob Agent | bob@support.local | Agent |
| 3 | Carol User | carol@support.local | User |
| 4 | Dave Agent | dave@support.local | Agent |

## Feature Roadmap

- [x] **Feature 1:** Create a ticket
- [x] **Feature 2:** List tickets
- [x] **Feature 3:** View ticket detail
- [x] **Feature 4:** Update ticket fields
- [x] **Feature 5:** Change ticket status (state machine)
- [x] **Feature 6:** Add comments
- [x] **Feature 7:** Search and filter by status
- [x] **Feature 8:** Persist all data (SQLite survives restart)
- [x] **Feature 9:** Validate required fields (FluentValidation, HTTP 400)
- [x] **Feature 10:** Meaningful error states in the UI

## Configuration

**API** (`src/SupportTicketManagement.Api/appsettings.json`):

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=supporttickets.db"
}
```

**Web** (`src/SupportTicketManagement.Web/wwwroot/appsettings.Development.json`):

```json
{
  "ApiBaseUrl": "https://localhost:7141"
}
```

Update `ApiBaseUrl` if your API runs on a different port.

## Troubleshooting

### `Failed to fetch` / Unable to load users

The Blazor app calls the API at `http://localhost:5158`. This error usually means:

1. **API is not running** — start it first in a separate terminal:
   ```powershell
   cd src/SupportTicketManagement.Api
   dotnet run
   ```
2. **Wrong API URL** — both `wwwroot/appsettings.json` and `appsettings.Development.json` should use `"ApiBaseUrl": "http://localhost:5158"`.
3. **Hard-refresh the browser** (Ctrl+Shift+R) after changing appsettings so the WASM app reloads config.

### `ETag header not found` when opening the Web app

This happens when the Web project targets **.NET 10** but uses **Blazor 9.x** NuGet packages, or when running a **Release** build with an older SDK/runtime combo.

**Fix:**
1. Ensure ASP.NET package versions are current for your installed .NET 10 SDK (e.g. **10.0.9** for `Microsoft.AspNetCore.Components.WebAssembly` and `Microsoft.AspNetCore.OpenApi`). If you use SDK **10.0.202** with older **10.0.6** Blazor packages, the dev server can throw this error and WASM files may return 404.
2. Clean and rebuild:
   ```powershell
   dotnet clean
   dotnet restore
   dotnet build
   ```
3. Run the Web app in **Debug** configuration (default for `dotnet run`).
4. Hard-refresh the browser (Ctrl+Shift+R) or clear site cache.

### Build fails — file locked by `SupportTicketManagement.Api`

Stop the running API process first (**Ctrl+C** in its terminal), then rebuild.

## Documentation

See the `docs/` folder for planning, design decisions, testing notes, and prompt history.
