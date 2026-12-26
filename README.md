# MoviesAPI

A REST API for movies, TV shows, people and reviews, built with **ASP.NET Core 8**, **Clean Architecture** and **CQRS**.

**Live demo:** https://moviesapi-7856.onrender.com — Swagger UI at [`/swagger`](https://moviesapi-7856.onrender.com/swagger).
It runs on a free instance, so the first request after an idle period can take up to a minute. The demo database is
SQLite and is reseeded on restart; the project itself targets SQL Server.

I built it to practise the parts of a real backend that tutorials tend to skip: keeping layer boundaries honest, one handler per use case, validation and caching as pipeline behaviors instead of copy-paste, a `Result<T>` for expected failures instead of exceptions everywhere, and tests around the parts that actually break.

## Features

- **Catalog** — movies and TV shows with filtering and pagination, plus trending, top-rated, upcoming and "airing today" lists, similar titles, seasons and episodes.
- **People** — cast and crew with their filmography across both movies and TV shows.
- **Reviews** — create, edit, delete and like. Only the review's author, an admin or a moderator can edit or delete a review.
- **Per-user data** — watchlists, favorites and watch history, always scoped to the authenticated user.
- **Search** — one endpoint across movies, TV shows and people, plus per-entity search.
- **Auth** — JWT access tokens with rotating refresh tokens and role-based policies (`User`, `Admin`).

## Architecture

Four projects, dependencies pointing inward:

```
MoviesAPI.sln
├── src/
│   ├── MoviesAPI.Domain           entities, enums, base types — no dependencies
│   ├── MoviesAPI.Application      CQRS handlers, DTOs, validators, pipeline behaviors, interfaces
│   ├── MoviesAPI.Infrastructure   EF Core + SQL Server, repositories, unit of work, JWT and cache services
│   └── MoviesAPI.API              controllers, middleware, DI wiring, Swagger
└── tests/
    ├── MoviesAPI.UnitTests
    └── MoviesAPI.IntegrationTests
```

`API` depends on `Application` and `Infrastructure`; `Infrastructure` depends on `Application`; `Application` depends on `Domain`; `Domain` depends on nothing.

A request moves like this:

```
Controller → MediatR → ValidationBehavior → LoggingBehavior → CachingBehavior → Handler
           → Repository / UnitOfWork → EF Core → SQL Server
```

- **Validation** — FluentValidation runs inside `ValidationBehavior`, so no controller validates by hand.
- **Caching** — `CachingBehavior` serves read queries from `IMemoryCache`. Trending lists are cached for 15 minutes, top-rated for 30, the genre list for 12 hours.
- **Errors** — handlers return `Result<T>`; `ExceptionMiddleware` turns anything unexpected into a consistent `ApiError` response.
- **Entities** — `BaseEntity`, `AuditableEntity` (created/updated timestamps) and `SoftDeletableEntity` (deletes are soft, and the DbContext filters them out).
- **Logging** — Serilog to console and to daily rolling files.

## Endpoints

| Group | Routes |
| --- | --- |
| Auth | `POST /api/auth/register`, `/login`, `/refresh`, `/logout` |
| Movies | `GET /api/movies`, `/{id}`, `/{id}/cast`, `/{id}/crew`, `/{id}/reviews`, `/{id}/similar`, `/trending`, `/top-rated`, `/upcoming` · admin: `POST`, `PUT /{id}`, `DELETE /{id}` |
| TV shows | `GET /api/tvshows`, `/{id}`, `/{id}/seasons`, `/{id}/seasons/{seasonNumber}`, `.../episodes/{episodeNumber}`, `/{id}/cast`, `/{id}/reviews`, `/trending`, `/top-rated`, `/airing-today` · admin: `POST`, `PUT /{id}`, `DELETE /{id}` |
| Genres | `GET /api/genres`, `/{id}/movies`, `/{id}/tvshows` |
| People | `GET /api/people/{id}`, `/{id}/movies`, `/{id}/tvshows` |
| Reviews | `POST /api/reviews`, `PUT /{id}`, `DELETE /{id}`, `POST /{id}/like` |
| Users | `GET/PUT /api/users/me`, `/me/watchlists` (+ items), `/me/favorites`, `/me/history`, `/me/reviews` |
| Search | `GET /api/search`, `/movies`, `/tvshows`, `/people` |

List endpoints take pagination and filter parameters and return a `PagedResult<T>`.

## Authentication

- `POST /api/auth/register` creates an account; `POST /api/auth/login` returns a short-lived **access token (15 minutes)** and a **refresh token (7 days)**.
- `POST /api/auth/refresh` exchanges a valid refresh token for a new pair; the old refresh token is revoked, so a stolen token has one use.
- `POST /api/auth/logout` revokes the caller's refresh token.
- Refresh tokens are stored per user with their own expiry, a revoked flag, timestamps and a pointer to the token that replaced them, so token theft shows up in the data.
- Write access to the catalog is gated by the `AdminOnly` policy; review edits and deletes check the review's owner or an admin/moderator role.

## Tests

```bash
dotnet test tests/MoviesAPI.UnitTests
```

The unit tests cover the handlers and validators. `tests/MoviesAPI.IntegrationTests` boots the API through
`WebApplicationFactory` against the EF in-memory provider; it needs a local `testhost.deps.json` next to the test
assembly, which current test SDKs no longer copy, so run it from an IDE or fix the test host copy step first.

## Deployment

The repo ships a `Dockerfile` (multi-stage, .NET 8) and a `render.yaml` blueprint, so the same image runs anywhere
that takes a container.

- **Image**: `dotnet publish` into `mcr.microsoft.com/dotnet/aspnet:8.0`, listening on port `10000`
  (`ASPNETCORE_HTTP_PORTS`).
- **Database**: set `Database:Provider` to `Sqlite` for the demo deployment, or leave it out to use SQL Server with
  `ConnectionStrings:DefaultConnection`. On SQLite the schema is created from the model and a small sample catalog is
  seeded; on SQL Server the EF migrations run instead.
- **JWT**: set `Jwt__SecretKey` as an environment variable. It must be at least 64 characters (HS512).
- **Health check**: `GET /health` returns `{"status":"ok","database":"connected"}`.

```bash
docker build -t moviesapi .
docker run -p 10000:10000 -e Jwt__SecretKey="<64+ char secret>" moviesapi
```

## Running it locally


Requirements: .NET 8 SDK and SQL Server (LocalDB is fine on Windows).

```bash
git clone https://github.com/ahmedaly14/MoviesAPI.git
cd MoviesAPI
dotnet restore
dotnet run --project src/MoviesAPI.API
```

Before the first run, set your own connection string and JWT secret rather than editing `appsettings.json`:

```bash
cd src/MoviesAPI.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>"
dotnet user-secrets set "Jwt:SecretKey" "<a random secret of at least 64 characters>"
```

`appsettings.json` ships with a placeholder secret and a LocalDB connection string, so nothing sensitive is committed.

In Development and Staging the app applies EF Core migrations on startup, so the database is created for you. In Development, Swagger is at `/swagger` and has a JWT authorize button.

## Tests

```bash
dotnet test
```

- **Unit tests** cover the auth and movie handlers.
- **Integration tests** start the API with a `CustomWebApplicationFactory` and assert real HTTP responses: list and detail endpoints return 200, a missing movie returns 404, creating a movie without a token returns 401, and the genres endpoint returns 200.

## What I would add next

- Redis behind `ICacheService` for a cache shared across instances (it is `IMemoryCache` today, so it is per-process).
- Rate limiting on the auth endpoints.
- Docker Compose for the API plus SQL Server, and a CI workflow running `dotnet test` on every push.
