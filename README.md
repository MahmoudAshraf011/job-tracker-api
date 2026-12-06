# Job Tracker API

A small REST API for tracking job applications: which company I applied to, for which position, the current status, and short notes.

This is a learning and portfolio project. I am building it in small steps, and every step is a version that actually runs. The README is updated as the project grows.

## Status: step 1 of 5

| Step | What it adds | State |
| --- | --- | --- |
| 1 | Project skeleton, health endpoint, read endpoints for job applications (data in memory) | Done |
| 2 | EF Core with SQLite: real persistence | Next |
| 3 | Create, update and delete endpoints | Planned |
| 4 | JWT authentication, so every user sees only their own applications | Planned |
| 5 | Automated tests and a small front end | Planned |

## Tech stack

- ASP.NET Core 9 Web API, controller based
- C# and .NET 9
- Built-in OpenAPI document generation
- EF Core with SQLite (from step 2)

## Endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/health` | Service status |
| GET | `/api/jobs` | All job applications |
| GET | `/api/jobs/{id}` | One job application, or 404 when the id does not exist |

## Run it

Requirements: the .NET 9 SDK.

```bash
git clone https://github.com/MahmoudAshraf011/job-tracker-api.git
cd job-tracker-api
dotnet run --urls http://localhost:5080
```

The OpenAPI document is then at `http://localhost:5080/openapi/v1.json`. The requests in `JobTracker.Api.http` can be sent from Visual Studio or from VS Code with the REST Client extension.

## Project structure

```
Program.cs          start-up: services, middleware, route mapping
Controllers/        API endpoints
Models/             data classes
appsettings.json    configuration
```

## Notes

- The data is kept in memory for now, so it resets every time the API restarts. Step 2 replaces it with a SQLite database.
- No external packages beyond the OpenAPI generator.
