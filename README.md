# Job Tracker API

**Live demo:** <https://job-tracker-api-1l44.onrender.com>

- Health check: <https://job-tracker-api-1l44.onrender.com/api/health>
- Swagger UI: <https://job-tracker-api-1l44.onrender.com/swagger/index.html>

The demo runs on a free Render instance, so it sleeps after 15 minutes without traffic and takes about a minute to wake up. Its SQLite file lives on the container's temporary disk, so any accounts and applications you create there disappear when the service restarts.

A REST API for tracking job applications: which company I applied to, for which position, the current status, and short notes. Every user has an account and sees only their own applications.

Built with ASP.NET Core 9, EF Core (SQLite) and JWT authentication.

## Screenshots

Swagger UI, with every endpoint listed:

![Swagger UI](docs/screenshots/swagger.png)

The health check response from the live deployment:

![Health check response](docs/screenshots/health.png)

## Endpoints

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| GET | `/api/health` | no | Service status |
| POST | `/api/auth/register` | no | Creates an account and returns a JWT |
| POST | `/api/auth/login` | no | Returns a JWT |
| GET | `/api/jobs` | yes | My applications, optional `?status=` and `?search=` |
| GET | `/api/jobs/{id}` | yes | One application, 404 if it is not mine |
| POST | `/api/jobs` | yes | Adds an application |
| PUT | `/api/jobs/{id}` | yes | Replaces an application |
| DELETE | `/api/jobs/{id}` | yes | Deletes an application |

Statuses: `Applied`, `Interview`, `Offer`, `Rejected`.

## How it fits together

```
HTTP request
  -> Controller        Controllers/AuthController.cs, Controllers/JobsController.cs
  -> EF Core           Data/AppDbContext.cs  (tables: Users, JobApplications)
  -> SQLite file       jobtracker.db
```

- **Authentication.** `POST /api/auth/register` and `/api/auth/login` return a JWT signed with a key from `appsettings.json`. Every `/api/jobs` request must send it as `Authorization: Bearer <token>`. `[Authorize]` on the controller rejects requests without a valid token with 401.
- **One user sees only their own data.** The token carries the user id. Each query filters on that id, so another user's rows behave as if they do not exist (404, not 403).
- **Passwords** are never stored as text. `Security/PasswordHasher.cs` hashes them with PBKDF2-SHA256 and a random salt, and checks them in constant time.
- **The database** is created and updated by EF Core migrations in `Migrations/`. The app applies them at start-up, so the first run creates `jobtracker.db`.
- **DTOs** (`Dtos/`) are the shapes the API accepts and returns. The database models (`Models/`) are never sent directly.

## Run it

Requirements: the .NET 9 SDK.

```bash
git clone https://github.com/MahmoudAshraf011/job-tracker-api.git
cd job-tracker-api
dotnet run --urls http://localhost:5080
```

Then open `http://localhost:5080/swagger`. The app starts on `http://localhost:5080`, and the Swagger page lists every endpoint and lets you call it from the browser (Authorize takes the token from register or login). The OpenAPI document is at `http://localhost:5080/openapi/v1.json`, and `JobTracker.Api.http` has ready-made requests for Visual Studio or the VS Code REST Client.

Typical first call:

```bash
curl -X POST http://localhost:5080/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"me@example.com","password":"Passw0rd!"}'
```

## Tests

```bash
dotnet test
```

Six integration tests start the real API in memory against a throwaway SQLite database: health, 401 without a token, the full register/create/read/update/delete flow, one user not seeing another's applications, a duplicate email, and a wrong password.

## Project structure

```
Program.cs                  start-up: services, JWT, database, middleware, routes
Controllers/                API endpoints
Models/                     database entities (User, JobApplication, JobStatuses)
Dtos/                       request and response shapes
Data/AppDbContext.cs        EF Core context and table rules
Security/                   password hashing and JWT creation
Migrations/                 EF Core migrations (the database schema history)
Tests/                      xUnit integration tests
```

## Notes

- `Jwt:Key` in `appsettings.json` is a development key. In a real deployment it belongs in user-secrets or an environment variable, never in the repository.
- The SQLite file `jobtracker.db` is created on first run and is git-ignored.
- Adding a migration after changing a model: `dotnet ef migrations add <Name>`.
