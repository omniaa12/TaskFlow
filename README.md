# TaskFlow

Early-stage task management REST API built with **ASP.NET Core (.NET 9)**.

## Current state

- `TodoItem` domain model (title, description, completion, priority, created date)
- In-memory data store (persistence is the next step)
- Task endpoints with basic validation and proper HTTP status codes
- OpenAPI enabled in Development

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/tasks` | List all tasks |
| GET | `/api/tasks/{id}` | Get one task |
| POST | `/api/tasks` | Create a task |
| DELETE | `/api/tasks/{id}` | Delete a task |

## Run locally

```bash
dotnet run
```

Then call e.g. `GET https://localhost:<port>/api/tasks` (see `TaskFlow.http`).

## Roadmap

- [ ] EF Core + SQL Server persistence
- [ ] DTOs and request validation
- [ ] Update endpoint (PUT/PATCH)
- [ ] Authentication (JWT)
- [ ] Unit tests and CI

## Tech stack

C# · ASP.NET Core Web API · .NET 9 · OpenAPI
