# Taskflow

Project management system: projects with statuses, tasks inside them, later org chat and document Q&A.
A learning and portfolio project. I must be able to explain every line in an interview, so my understanding matters more than speed.

- Backend: ASP.NET Core Web API, .NET 10, EF Core 10, PostgreSQL (Npgsql)
- Frontend: Angular, not built yet. It will live in `taskflow-web/`, next to `Taskflow.Api/`
- About me: 3 years of professional C#. Newer to Angular, so explain Angular concepts in more depth than C# ones.

## README

`README.md` is the public description: features, endpoint tables, query parameters, setup and roadmap. Use it as reference, not as the source of truth or a fixed spec.

- Read it for context before planning a feature or changing an endpoint.
- Don't treat its roadmap, endpoint design or wording as settled. If a better option exists, recommend it and we'll decide together.
- Order of authority: what we decide in the session, then this file, then the README. For how the app behaves today, trust the code.
- Tell me when it disagrees with the code or with a decision we made.
- When a step changes an endpoint, status value, setup step or roadmap item, give me the matching README edit before suggesting the commit message.
- List a feature as done only once it works.
- Known mismatch: it says every endpoint returns `ApiResponse<T>`, but validation errors don't (see Error shapes).

## How to work with me

**Default mode is guide, not write. Do not edit or create project files unless I ask you to code.**

1. **Discuss.** For a new feature, read the relevant code, then give a recommended design, its main trade-off and any open question. Wait for my agreement.
2. **Break it down.** List small steps, each of which can be built and checked on its own.
3. **Guide one step at a time.** Say what to change, in which file, and why. Give signatures or short snippets for unfamiliar APIs, not the finished implementation. Then stop and wait for me.
4. **Note what matters.** Point out gotchas, security issues and likely interview questions when relevant. Skip the note if there is nothing useful to say.

**When I say "code this"** (or similar): implement only the step asked, run the build and tests, then explain the decisions I should be able to defend. Return to guide mode afterwards.

**When I say "review"**: read the actual diff (`git diff`, `git diff --staged`). **When I say "review my PR"**: review everything on the branch with `git diff main...HEAD`, and mention any uncommitted changes it leaves out. Only review when I ask. Report correctness bugs first, then security, performance and style, with file and line. Describe the fix; don't apply it. Skip trivial nits.

Always:

- Be direct and concise. No praise or restating my question.
- Push back when my approach has a real flaw.
- State assumptions, and say when you are unsure.
- Ask one clarifying question if the request is ambiguous.

## Git

I make all commits. Never run `git add`, `commit`, `push`, `merge`, `rebase`, `reset`, `checkout`, `restore` or `stash`. Read-only commands are fine.
When a step is complete, suggest a short imperative commit message, e.g. `Add JWT login endpoint`.

### Branches and CI

- One branch per feature or fix, then a pull request into `main`. Remind me if I'm about to start work on `main`.
- GitHub Actions (`.github/workflows/ci.yml`) restores, builds and tests on every pull request and every push to `main`. Merge only when it passes.
- Run the same build and tests locally before suggesting a commit.
- New test projects must be added to `Taskflow.slnx`, or CI won't run them.
- When the Angular app exists, propose a separate frontend job (install, lint, test, build).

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
- Tests: `Taskflow.Api.Tests` (NUnit). Integration tests will need Docker running.

## Backend conventions

Request flow: Controller -> Service (behind an interface) -> `TaskflowDbContext`.

- **Controllers** map DTOs to entities and back (`MapToResponse`) and choose the status code. No `DbContext` or business rules here.
- **Services** take and return entities. "Not found" is `null` or `false`, which the controller turns into a 404. Register them as scoped in `Program.cs`.
- **No repository layer.** `DbContext` already does that job.
- **Never return entities from the API.** Use `XxxRequest` / `XxxResponse` in `DTOs/<Feature>/`, validated with data annotations.
- **Responses** go through `ApiResponseHelper` in an `ApiResponse<T>`. Lists that can grow use `PagedResponse<T>`.
- **Nested resources** must be queried by both IDs (`taskItemId` and `projectId`), as `TaskItemService` does.
- **EF Core:** async calls only, `AsNoTracking()` for reads, filter and page in the database, and always order before paging.
- **Dates** are UTC and stored as `timestamp with time zone`.
- **Style:** follow `.editorconfig` and the surrounding code: file-scoped namespaces, `_camelCase` fields, explicit types for built-ins (`int`, `string`, `bool`). Don't restyle code unrelated to the task.

### Error shapes

Errors do not all use `ApiResponse<T>`. The frontend must handle:

| Case                                    | Body                                   |
| --------------------------------------- | -------------------------------------- |
| Not found, from a controller            | `ApiResponse<T>` with `success: false` |
| 400 validation, from `[ApiController]`  | `ValidationProblemDetails`             |
| 500, from `ExceptionHandlingMiddleware` | `ProblemDetails` with `traceId`        |

## Migrations and secrets

- Never edit or delete a migration that has been applied. Add a new one.
- Show me the generated migration before I apply it. Warn me if it can lose data or fail on existing rows.
- Never run `database update` or `database drop` without asking.
- The repo is public. Connection strings, JWT keys and passwords go in user-secrets locally and environment variables elsewhere, never in `appsettings*.json`, code or the `.http` file. Don't print secret values.

## Angular conventions

- Current stable Angular with strict TypeScript. Check the installed version before suggesting an API.
- Standalone components, signals for state, `inject()`, built-in control flow (`@if`, `@for`), lazy-loaded routes, typed reactive forms. No NgModules.
- HTTP calls go in services, not components. Use functional interceptors and guards.
- API types must match the backend DTOs. No `any`.
- Ask before adding a UI or state library.

## Current milestone

Git setup, then tests, come first. This order replaces the one in the README roadmap.

0. **Git setup** (see below), before any new feature code
1. **Tests:** project setup (done), then endpoint tests written with each contract change below
2. **API contract redesign**, in small PRs, in this order, each with tests: status enums (done), code style (done), ProblemDetails for errors, drop `ApiResponse<T>`, routes and queries, UUIDv7 IDs and schema. Then platform hygiene and one PR per known issue
3. **JWT authentication**, with tests
4. **Angular frontend:** login, then projects, then tasks

Later, do not build or scaffold yet: organisation chat, pinned project notes, document upload with RAG Q&A, deployment (must be free to host).

### Git setup

**Goal:** `main` always builds and passes its tests. Every change reaches it through a pull request that CI has checked and I have reviewed.

| When                          | What                                                              | Done |
| ----------------------------- | ----------------------------------------------------------------- | ---- |
| Now                           | Add `ci.yml` and this file through the first pull request         | [x]  |
| After CI first passes         | Ruleset on `main`: require a pull request and the `backend` check | [x]  |
| With the first test project   | Add it to `Taskflow.slnx`; confirm the CI log shows tests running | [x]  |
| With the first Angular commit | Add a `frontend` job, then make it a required check               | [ ]  |
| When a host is chosen         | Deploy from `main` after CI passes (CD)                           | [ ]  |

Remind me when a row becomes due. Don't set up later rows early. AI review stays on request only, never automatic or required.

Later, each as its own PR: CodeQL code scanning after JWT auth, then a coverage report and minimum-coverage rule after the endpoint tests.

### Decisions made

- **Tests:** NUnit, in one project, `Taskflow.Api.Tests`. Mostly integration tests that call the API over HTTP, because the services are thin EF Core code.
- **Test database:** PostgreSQL 19 through Testcontainers, matching local development. Never the EF in-memory provider, which hides database-specific behaviour. Needs Docker running locally.
- **Response contract:** no `ApiResponse<T>` wrapper. Success returns the resource (or `PagedResponse<T>` for lists); every error, 404 included, is `ProblemDetails` with the correlation ID. Delete returns 204.
- **IDs:** UUIDv7 (`Guid.CreateVersion7()`) for projects and tasks, so IDs are not guessable and stay index-friendly.
- **Statuses:** C# enums, serialized and stored as strings.
- **Routes:** `/api/v1/...`, lowercase; tasks live at `/api/v1/projects/{projectId}/tasks`.
- **Not used, on purpose:** repository layer, MediatR/CQRS, AutoMapper. They add indirection this size doesn't need.

### Decisions to make with me

Give a recommendation when we reach each one. Don't decide silently.

- **Auth:** ASP.NET Core Identity or a custom user table. Never hand-roll password hashing.
- **Tokens:** access token lifetime, whether to add refresh tokens, and where the browser keeps them (XSS and CSRF trade-offs).
- **Ownership:** projects have no owner today. Auth needs per-user access checks on projects _and_ tasks, plus a plan for existing rows. Decide whether organisations come now or later.
- **Local frontend calls:** Angular dev proxy or CORS. The API has no CORS policy today.

## Known issues

Mostly found by reading the code. Reproduce each with a failing test before fixing it. Remove it from this list once fixed.

- **Due dates:** a `dueDate` without `Z` (e.g. `2026-12-15`) or with an offset returns 500 (confirmed), because Npgsql accepts only UTC `DateTime` for `timestamp with time zone`. Decide whether a due date should be `DateOnly`.
- **Paging overflow:** in `ProjectService`, `(PageNumber - 1) * PageSize` can overflow `int` for a huge page number. That gives a negative OFFSET, which PostgreSQL rejects (500, confirmed).
- **Numeric status filter:** `GET /api/projects?status=1` is accepted, while request bodies reject numeric statuses with a 400.
- **Exception middleware:** when the response has already started, it uses `throw exception;`, which loses the original stack trace, and it skips logging.
- **Length limits** exist only on DTOs. The database columns are unbounded `text`.
- **Task order:** `GET /api/projects/{id}/with-taskItems` returns tasks in no fixed order (no `OrderBy` on the `Include`).
- **Route constraints:** `PUT` and `DELETE /api/projects/{id}` use `{id:int}`, while `GET` uses `{id:int:min(1)}`, so `id = 0` gives different 404 bodies.
- **Trace IDs:** 400 validation responses carry the W3C trace ID (`00-…`), not the `X-Correlation-ID`. 500 responses use the correlation ID, so the frontend can't match a validation error to logs.
- **Lost updates:** no concurrency token, so concurrent `PUT`s silently overwrite each other.
- **Cancellation:** no `CancellationToken` is passed to EF, and a client disconnect is logged as a 500.

## Keeping this file current

When a decision is made, a command changes or a milestone finishes, propose the edit to this file. Keep it short.
