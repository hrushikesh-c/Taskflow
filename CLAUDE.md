# Taskflow

Project management system: projects with statuses, tasks inside them, later document upload and document Q&A.

- Backend: ASP.NET Core Web API, .NET 10, EF Core 10, PostgreSQL (Npgsql)
- Frontend: Angular, not built yet. It will live in `taskflow-web/`, next to `Taskflow.Api/`

## README

`README.md` is the public description. For how the app behaves today, trust the code, then this file, then the README.

- Update it in the same PR when an endpoint, status value, setup step or roadmap item changes.
- List a feature as done only once it works.

## Workflow

1. Agree the design and its main trade-off before building a feature.
2. Split the work into small steps that can be built and tested on their own.
3. Reproduce a bug with a failing test before fixing it.
4. In reviews, report correctness first, then security, performance and style.

## Git

Commits are made by the maintainer. AI assistants must not run `git add`, `commit`, `push`, `merge`, `rebase`, `reset`, `checkout`, `restore` or `stash`. Read-only commands are fine.
Commit messages are short and imperative, e.g. `Add JWT login endpoint`.

### Branches and CI

- One branch per feature or fix, then a pull request into `main`. Never work directly on `main`.
- GitHub Actions (`.github/workflows/ci.yml`) restores, builds and tests on every pull request and every push to `main`. Merge only when it passes.
- Run the same build, tests and format check locally before committing.
- New test projects must be added to `Taskflow.slnx`, or CI won't run them.

## Commands

Run from the repo root:

```bash
dotnet build Taskflow.slnx
dotnet test Taskflow.slnx
dotnet format Taskflow.slnx   # CI fails if the code isn't formatted
dotnet run --project Taskflow.Api --launch-profile https   # https://localhost:7190, http://localhost:5130
dotnet ef migrations add <Name> --project Taskflow.Api
dotnet ef database update --project Taskflow.Api
```

- OpenAPI document (Development only): `/openapi/v1.json`
- Manual requests: `Taskflow.Api/Taskflow.Api.http`
- Tests: `Taskflow.Api.Tests` (NUnit). Integration tests need Docker running.

## Backend conventions

Request flow: Controller -> Service (behind an interface) -> `TaskflowDbContext`.

- **Controllers** map DTOs to entities and back (`MapToResponse`) and choose the status code. No `DbContext` or business rules here.
- **Services** take and return entities. "Not found" is `null` or `false`, which the controller turns into a 404. Register them as scoped in `Program.cs`.
- **No repository layer.** `DbContext` already does that job.
- **Never return entities from the API.** Use `XxxRequest` / `XxxResponse` in `DTOs/<Feature>/`, validated with data annotations.
- **Responses** are the DTO itself, with no wrapper. Lists that can grow use `PagedResponse<T>`: take a `PaginationParameters` and end the ordered query with `ToPagedResponseAsync`. Deletes return 204. For a 404, return `Problem(detail: ..., statusCode: ...)`, not `NotFound()`.
- **Nested resources** must be queried by both IDs (`taskItemId` and `projectId`), as `TaskItemService` does.
- **EF Core:** async calls only, `AsNoTracking()` for reads, filter and page in the database, and always order before paging.
- **Dates** are UTC and stored as `timestamp with time zone`.
- **Style:** follow `.editorconfig` and the surrounding code: file-scoped namespaces, `_camelCase` fields, explicit types for built-ins (`int`, `string`, `bool`). Don't restyle code unrelated to the task.

### Error shapes

Every error is `ProblemDetails` (`application/problem+json`) with the correlation ID as `traceId`. The frontend must handle:

| Case                                   | Body                                     |
| -------------------------------------- | ---------------------------------------- |
| 404, from a controller                 | `ProblemDetails` with `detail`           |
| 404 or 405, no matching endpoint       | `ProblemDetails` without `detail`        |
| 400 validation, from `[ApiController]` | `ValidationProblemDetails` with `errors` |
| 500, from `GlobalExceptionHandler`     | `ProblemDetails` with a generic `detail` |

## Migrations and secrets

- Never edit or delete a migration that has been applied. Add a new one.
- Review the generated migration before applying it. Check whether it can lose data or fail on existing rows.
- Never run `database update` or `database drop` without approval.
- The repo is public. Connection strings, JWT keys and passwords go in user-secrets locally and environment variables elsewhere, never in `appsettings*.json`, code or the `.http` file. Never print secret values.

## Angular conventions

- Current stable Angular with strict TypeScript. Check the installed version before suggesting an API.
- Standalone components, signals for state, `inject()`, built-in control flow (`@if`, `@for`), lazy-loaded routes, typed reactive forms. No NgModules.
- HTTP calls go in services, not components. Use functional interceptors and guards.
- API types must match the backend DTOs. No `any`.
- Angular Material and its CDK for UI, `angular-eslint` for linting, Vitest for unit tests, and Playwright for a few full journeys once the pages work.
- No state library, Tailwind or server-side rendering. Ask before adding any other library.

## Roadmap

Each item is one small PR with tests, or a few if it grows. Work in this order. Mark an item done in the PR that finishes it.

**Phase 1: backend**

1. UUIDv7 IDs, keeping existing rows
2. Due dates: fix the 500
3. Database limits: column lengths and valid statuses
4. Search and filters: search projects by name or description and tasks by title, filter tasks by status. Also fixes numeric enum values and cancellation (see Known issues)
5. Change a task's status without resending the whole task
6. Swagger UI on the built-in OpenAPI document, Development only, with the real response codes

**Phase 2: users and security**

7. Register and log in with JWT, with a limit on attempts
8. Ownership: users see and search only their own projects and tasks, with a cap on projects per user and tasks per project
9. Rate limiting for the whole API
10. CI checks: CodeQL code scanning, then a coverage report and minimum-coverage rule

**Phase 3: Angular app**

11. Setup and login, with a `frontend` CI job (install, lint, test, build) that becomes a required check
12. First deployment to a free host, from `main` after CI passes, with a `/health` endpoint
13. Project screens
14. Task screens, a demo account with sample data that resets every night, and README screenshots
15. Task board with drag and drop, and Playwright tests

**Phase 4: documents.** Do not build or scaffold these early.

16. Document upload: upload, list, download and delete files in a project, with size and storage limits
17. Document Q&A (RAG) over the uploaded documents, with sources in the answers and daily limits

**Maybe later:** teams (after fixing lost updates, see Known issues), pinned project notes, team chat.

Finished: CI, test project, status enums, code style, `ProblemDetails` errors, unwrapped responses, versioned routes, list queries.

### Decisions made

- **Tests:** NUnit, in one project, `Taskflow.Api.Tests`. Mostly integration tests that call the API over HTTP, because the services are thin EF Core code.
- **Test database:** PostgreSQL 19 through Testcontainers, matching local development. Never the EF in-memory provider, which hides database-specific behaviour. Needs Docker running locally.
- **Response contract:** no `ApiResponse<T>` wrapper. Success returns the resource (or `PagedResponse<T>` for lists); every error, 404 included, is `ProblemDetails` with the correlation ID. Delete returns 204.
- **IDs:** UUIDv7 for projects and tasks, generated by the EF Core PostgreSQL provider, so IDs are hard to guess and stay index-friendly. They do not replace access checks.
- **Statuses:** C# enums, serialized and stored as strings.
- **Routes:** `/api/v1/...`, lowercase; tasks live at `/api/v1/projects/{projectId}/tasks`.
- **Search:** PostgreSQL `ILIKE` with `%` and `_` escaped. No ranking or special index until it is needed.
- **Swagger:** only `Swashbuckle.AspNetCore.SwaggerUI`, not the full Swashbuckle package, which would add a second document generator.
- **Not used, on purpose:** repository layer, MediatR/CQRS, AutoMapper. They add indirection this size doesn't need.

### Usage limits

Starting values, kept in configuration. The demo account gets stricter ones.

| Limit              | Value                                                              | Item |
| ------------------ | ------------------------------------------------------------------ | ---- |
| Login and register | 5 attempts per minute per IP address                               | 7    |
| Projects and tasks | 50 projects per user, 500 tasks per project                        | 8    |
| API requests       | 100 per minute per user                                            | 9    |
| Documents          | 10 MB per file, 20 per project, 50 MB per user                     | 16   |
| Document questions | 10 per user and 400 in total per day                               | 17   |
| AI tokens          | Daily limit per user and a maximum answer length, values to be set | 17   |

- Rate limiting uses the middleware built into ASP.NET Core and returns 429. Going over a quota returns 409. Both are `ProblemDetails`.
- Behind a host's proxy, configure forwarded headers, or every user appears to share one IP address.

### Open decisions

Settle each one before building on it.

- **Auth:** ASP.NET Core Identity or a custom user table. Never hand-roll password hashing.
- **Tokens:** access token lifetime, whether to add refresh tokens, and where the browser keeps them (XSS and CSRF trade-offs).
- **Ownership:** projects have no owner today. Auth needs per-user access checks on projects _and_ tasks, plus a plan for existing rows. Teams may come later.
- **Local frontend calls:** Angular dev proxy or CORS. The API has no CORS policy today.
- **Hosting:** Render and Neon are the candidates. Check that the database host offers PostgreSQL 18 or newer, which the UUIDv7 migration needs.
- **File storage:** where uploaded documents live. Many free hosts wipe their disk on restart. Cloudflare R2 is the candidate.
- **AI provider:** Gemini's free tier is the candidate, behind an interface so it can be swapped. Google may use free-tier content to improve its products, so warn users not to upload private files. Its terms require the paid tier for users in the EEA, UK or Switzerland.

## Known issues

Mostly found by reading the code. Reproduce each with a failing test before fixing it. Remove it from this list once fixed.

- **Due dates:** a `dueDate` without `Z` (e.g. `2026-12-15`) or with an offset returns 500 (confirmed), because Npgsql accepts only UTC `DateTime` for `timestamp with time zone`. Decide whether a due date should be `DateOnly`.
- **Numeric enum values in query strings:** `GET /api/v1/projects` accepts numbers for `status`, `sortBy` and `sortOrder` (e.g. `status=1`), while request bodies reject numeric statuses with a 400.
- **Length limits** exist only on DTOs. The database columns are unbounded `text`.
- **Route constraints:** `PUT` and `DELETE /api/v1/projects/{id}` use `{id:int}`, while `GET` uses `{id:int:min(1)}`, so for `id = 0` only `PUT` and `DELETE` return a `detail`.
- **Lost updates:** no concurrency token, so concurrent `PUT`s silently overwrite each other.
- **Cancellation:** no `CancellationToken` is passed to EF, and a client disconnect is logged as a 500.

## Keeping this file current

Update this file when a decision is made, a command changes or a roadmap item finishes. Keep it short.
