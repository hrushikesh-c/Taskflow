# Taskflow

A project management REST API built with **ASP.NET Core (.NET 10)**, **Entity Framework Core** and **PostgreSQL**.
Users can create projects, break them into tasks, and track the status of each.

> **Status:** Backend in active development. Angular frontend and further features are planned (see [Roadmap](#roadmap)).

## Features

- **Projects:** create, read, update and delete projects, each with its own status (`Planning`, `Active`, `Completed`, `OnHold`, `Archived`).
- **Tasks:** each project has its own tasks with independent statuses (`Pending`, `InProgress`, `Completed`, `Cancelled`) and optional due dates.
- **Filtering, sorting and pagination:** filter projects by status, sort by name, status or creation date, and page through results.
- **Request validation:** DTO-level validation with clear error messages.
- **Consistent API responses:** successful requests return the resource itself, and project lists include page metadata. Deletes return `204 No Content`.
- **Standard errors:** every error returns RFC 9457 `ProblemDetails` with a trace ID. Exception details are shown only in Development.
- **Correlation IDs:** each request carries an `X-Correlation-ID` header, either from the caller or generated, which is used in logs and returned in the response.

## Tech stack

| Layer     | Technology                                        |
| --------- | ------------------------------------------------- |
| Framework | ASP.NET Core Web API (.NET 10)                    |
| ORM       | Entity Framework Core 10 (code-first migrations)  |
| Database  | PostgreSQL (Npgsql provider)                      |
| API docs  | OpenAPI (built-in `Microsoft.AspNetCore.OpenApi`) |

## Architecture

```
Taskflow.Api/
├── Controllers/   # HTTP endpoints (Projects, TaskItems)
├── Services/      # Business logic behind interfaces (IProjectService, ITaskItemService)
├── Data/          # TaskflowDbContext and relationship configuration
├── Models/        # EF Core entities (Project, TaskItem)
├── DTOs/          # Request/response contracts, kept separate from entities
├── Middleware/    # Exception handler and correlation ID middleware
└── Migrations/    # EF Core migrations
```

- **Controllers stay thin.** They validate input and delegate to services, which are registered with dependency injection (scoped lifetime).
- **DTOs separate the API contract from the database model**, so entities can change without breaking clients.
- **Read queries use `AsNoTracking()`** to avoid change-tracking overhead.
- **Project → Task is a one-to-many relationship with cascade delete.** Deleting a project removes its tasks.

## API endpoints

### Projects

| Method | Endpoint                            | Description                        |
| ------ | ----------------------------------- | ---------------------------------- |
| GET    | `/api/projects`                     | List projects (filter, sort, page) |
| GET    | `/api/projects/{id}`                | Get a project                      |
| GET    | `/api/projects/{id}/with-taskItems` | Get a project with its tasks       |
| POST   | `/api/projects`                     | Create a project                   |
| PUT    | `/api/projects/{id}`                | Update a project                   |
| DELETE | `/api/projects/{id}`                | Delete a project and its tasks     |

**Query parameters for `GET /api/projects`:**

| Parameter    | Example                          | Notes                   |
| ------------ | -------------------------------- | ----------------------- |
| `status`     | `Active`                         | Case-insensitive filter |
| `sortBy`     | `name`, `status`, `createdAtUtc` | Defaults to ID order    |
| `sortOrder`  | `asc` / `desc`                   | Default `asc`           |
| `pageNumber` | `1`                              | Minimum 1               |
| `pageSize`   | `10`                             | 1–100, default 10       |

### Tasks

| Method | Endpoint                                           | Description            |
| ------ | -------------------------------------------------- | ---------------------- |
| GET    | `/api/projects/{projectId}/taskitems`              | List a project's tasks |
| GET    | `/api/projects/{projectId}/taskitems/{taskItemId}` | Get a task             |
| POST   | `/api/projects/{projectId}/taskitems`              | Create a task          |
| PUT    | `/api/projects/{projectId}/taskitems/{taskItemId}` | Update a task          |
| DELETE | `/api/projects/{projectId}/taskitems/{taskItemId}` | Delete a task          |

### Example responses

`GET /api/projects` returns `200 OK`:

```json
{
    "items": [
        {
            "id": 1,
            "name": "Website redesign",
            "description": "Q1 refresh",
            "status": "Active",
            "createdAtUtc": "2026-11-10T10:28:29Z"
        }
    ],
    "pageNumber": 1,
    "pageSize": 10,
    "totalRecords": 1,
    "totalPages": 1,
    "hasPreviousPage": false,
    "hasNextPage": false
}
```

`GET /api/projects/999` returns `404 Not Found`:

```json
{
    "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
    "title": "Not Found",
    "status": 404,
    "detail": "Project not found.",
    "traceId": "913c096cb7914d37b7917e431b2e4d4f"
}
```

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL
- EF Core CLI: `dotnet tool install --global dotnet-ef`
- [Docker Desktop](https://www.docker.com/products/docker-desktop/), to run the tests

### Setup

```bash
git clone https://github.com/hrushikesh-c/taskflow-project-management.git
cd taskflow-project-management/Taskflow.Api

# Store the connection string outside source control
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=taskflow;Username=postgres;Password=<your-password>"

# Create the database schema
dotnet ef database update

# Run the API
dotnet run --launch-profile https
```

The API runs at `https://localhost:7190`. In Development, the OpenAPI document is at `/openapi/v1.json`.

You can try the endpoints with `Taskflow.Api.http` in VS Code (REST Client extension). Run the setup requests at the top first.

### Running tests

Integration tests start a PostgreSQL 19 container with Testcontainers, so Docker must be running.

```bash
dotnet test Taskflow.slnx
```

## Roadmap

- [ ] Unit and integration tests
- [ ] Authentication and authorization (JWT)
- [ ] Angular frontend (standalone components, signals)
- [ ] Organisation-scoped project chat
- [ ] Pinned project notes
- [ ] Document upload with RAG-based Q&A over project documents
