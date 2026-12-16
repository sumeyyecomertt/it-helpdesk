# Architecture Description – IT Help Desk

| Item | Detail |
| --- | --- |
| Project | IT Help Desk and Service Request Workflow (Aydın Lojistik A.Ş.) |
| Jira task | [IHD-65](https://salihasumeyyecomert.atlassian.net/browse/IHD-65) |
| Depends on | [IHD-50](https://salihasumeyyecomert.atlassian.net/browse/IHD-50) (SQLite database), [IHD-59](https://salihasumeyyecomert.atlassian.net/browse/IHD-59) (Docker) |
| Author | Murad Maharramlı |
| Reviewer | Saliha Sümeyye Cömert |
| Baseline | Sprint 2 (`main`, .NET 8 SDK `8.0.428`) |

---

## 1. Component Diagram

![System Component Architecture](diagrams/architecture.png)

*Solid boxes represent implemented Sprint 2 components on `main`. The dashed box marks the simulated SMS service planned for Sprint 3 ([IHD-71](https://salihasumeyyecomert.atlassian.net/browse/IHD-71)). Editable source: [architecture.drawio](diagrams/architecture.drawio).*

---

## 2. Components, Responsibilities and Interfaces

### 2.1 `HelpDesk.Core` (Domain Library)
- **Location:** `HelpDesk.Core/` (`net8.0`, zero external NuGet dependencies).
- **Responsibility:** Owns all business entities and domain rules:
  - `Ticket` validation (`SR-06`), default and allowed priorities (`TicketPriority`, `SR-07`, `SR-11`), allowed ticket types (`TicketType`, `SR-12`), taking untaken tickets (`SR-13`), holder status permissions (`SR-21`), requester answers (`RequesterAnswer`, `SR-23`, `SR-24`, `SR-28`), reopen counting and priority-based escalation to the IT Manager (`SR-25`, `SR-26`, `CR-02`), IT Manager assignment/reassignment (`SR-16`), and closed-ticket protection (`SR-20`).
  - In-memory status change history (`StatusChange`, `SR-31`).
  - Role definitions (`UserRole`: `Requester`, `Technician`, `ITManager`, `SR-03`).
- **Interfaces:**
  - **Called by `HelpDesk.Api`** through a direct .NET project reference (`HelpDesk.Api.csproj` → `HelpDesk.Core.csproj`). Every rule violation throws `ArgumentException`, `ArgumentOutOfRangeException`, or `InvalidOperationException`, which the API maps to HTTP `400 Bad Request`.
  - **Tested directly by `HelpDesk.Tests`** via in-memory unit tests using injectable `System.TimeProvider` doubles (`FixedClock`, `ManualClock`, `SR-32`).
  - Has **no** dependency on ASP.NET Core, Entity Framework Core, SQLite, or HTTP types.

### 2.2 `HelpDesk.Api` (HTTP Web API & Application Host)
- **Location:** `HelpDesk.Api/` (`net8.0` ASP.NET Core Minimal API; uses `Microsoft.AspNetCore.OpenApi 8.0.34`, `Microsoft.EntityFrameworkCore.Sqlite 8.0.11`, and `Swashbuckle.AspNetCore 7.3.2`).
- **Responsibility:**
  - Exposes JSON HTTP endpoints and Swagger/OpenAPI documentation (`/swagger`):
    - `GET /health` — verifies API and database reachability (`200 OK` or `503 Service Unavailable`, `NFR-04`).
    - `POST /tickets`, `GET /tickets/{id}`, `PATCH /tickets/{id}/status`.
    - `POST /tickets/{id}/take`, `POST /tickets/{id}/answer`, `POST /tickets/{id}/reassign`.
    - `GET /tickets/mine`, `GET /tickets/held`.
  - Translates JSON DTOs (`TicketContracts.cs`) to `HelpDesk.Core` calls, persists only successful state changes through `TicketStore`, maps domain exceptions to `400 Bad Request` and `DbUpdateConcurrencyException` to `409 Conflict` (`SR-14`), and registers `TimeProvider.System`.
  - Logs rejected changes via `RejectedChangeLog` without personal data (records only action, ticket ID, and current status).
  - Seeds synthetic demo tickets on startup when `Database:Seed` is `true` and the database is empty (`SeedData.cs`).
- **Interfaces:**
  - **Inbound:** HTTP/JSON on port `8080` (used by Swagger UI, automated tests via `WebApplicationFactory<Program>`, the `NFR-02` response-time script, and the planned Sprint 3 web UI `IHD-74`). Until login is implemented in Sprint 3 (`IHD-72`), caller identity and `UserRole` are supplied in the request payload or query parameters.
  - **Outbound:** Direct method calls to `HelpDesk.Core`; persistence calls to `TicketStore` / `HelpDeskDbContext` (EF Core → SQLite).

### 2.3 Database (SQLite via Entity Framework Core)
- **Location:** Configured in `HelpDesk.Api/Data/HelpDeskDbContext.cs` and `HelpDesk.Api/Data/TicketStore.cs`; file stored at `/data/helpdesk.db` inside Docker (or `<ContentRoot>/helpdesk.db` locally).
- **Responsibility:**
  - Stores `Ticket` entities in the `Tickets` table with `Status` stored as a string.
  - Generates the sequential numeric ticket ID (`SR-08`) as a database-only shadow key (`Id`), keeping persistence keys out of `HelpDesk.Core`.
  - Enforces optimistic concurrency (`SR-14`) through a database-only shadow `Version` column configured as an EF Core concurrency token (`IsConcurrencyToken()`), incremented in `HelpDeskDbContext.SaveChanges` on every modified ticket so a concurrent second `take` fails with `DbUpdateConcurrencyException`.
  - *Current Sprint 2 scope note:* `Ticket.History` is explicitly ignored in `HelpDeskDbContext` (`ticket.Ignore(t => t.History)`) and remains in-memory until history persistence is added.
- **Interfaces:**
  - Accessed exclusively by `HelpDesk.Api` through `TicketStore` and `HelpDeskDbContext` using the `ConnectionStrings:HelpDesk` SQLite connection string.
  - No other component connects directly to the `.db` file (tests inspect it through the same EF Core context).

### 2.4 Simulated SMS Service *(Planned — Sprint 3, `IHD-71`)*
- **Status:** Specified in `docs/srs.md` (`SR-22`, `SR-42`, `R7`, `AC-05`); implementation is scheduled in Sprint 3 ([IHD-71](https://salihasumeyyecomert.atlassian.net/browse/IHD-71)).
- **Responsibility:**
  - Records and displays simulated SMS notifications instead of sending messages through an external telecom gateway (`R7`).
  - Triggered when a ticket moves to `Resolved` (notifies the requester, `SR-22`) and when an `Urgent` ticket becomes overdue (notifies IT Manager, deputy, and IT staff, `SR-42`).
- **Planned Interface:**
  - Defined behind an abstraction injected into `HelpDesk.Api` (and/or application handlers), with a concrete in-process/database-backed simulated store in `HelpDesk.Api` and a test double in `HelpDesk.Tests`. This preserves `HelpDesk.Core`'s zero-I/O boundary while allowing API endpoints and tests to inspect created notifications.

### 2.5 Docker Packaging and Test Deployment
- **Location:** `HelpDesk.Api/Dockerfile`, `docker-compose.yml`, `.dockerignore`.
- **Responsibility:**
  - Multi-stage build: compiles and publishes `HelpDesk.Api` with `mcr.microsoft.com/dotnet/sdk:8.0`, then copies only the published output into the smaller `mcr.microsoft.com/dotnet/aspnet:8.0` runtime image.
  - Runs the container as the non-root `$APP_UID` user, exposes port `8080`, and sets `ConnectionStrings__HelpDesk="Data Source=/data/helpdesk.db"`.
  - `docker-compose.yml` builds/runs the `api` service (`helpdesk-api:${HELPDESK_TAG:-local}`), maps host port `8080` to container port `8080`, sets `Database__Seed="true"`, and mounts the named Docker volume `helpdesk-data` at `/data` so tickets survive container restarts (`docker compose down` keeps data; `docker compose down -v` resets it).
- **Interfaces:**
  - Exposes `http://localhost:8080` to host clients and CI health probes; writes SQLite files to the `helpdesk-data` volume; configured via environment variables (`HELPDESK_TAG`, `ConnectionStrings__HelpDesk`, `Database__Seed`).

### 2.6 Continuous Integration Pipeline (GitHub Actions)
- **Location:** `.github/workflows/ci.yml`, `.github/scripts/trx_summary.py`, `.github/scripts/coverage_summary.py`, `coverlet.runsettings`.
- **Responsibility:** Automatically builds, tests, measures coverage, and verifies container deployment on every `push` and `pull_request` on `ubuntu-latest`:
  1. **`build` job:** Installs the .NET SDK pinned in `global.json` (`8.0.428`), runs `dotnet restore`, `dotnet build --no-restore -c Release`, and `dotnet test --no-build -c Release` with TRX output and XPlat Code Coverage (`coverlet.runsettings`). Even on failure, publishes a readable test summary (`trx_summary.py`), a `HelpDesk.Core` line-coverage summary (`coverage_summary.py`), and an HTML coverage report (`reportgenerator 5.3.11`), uploading `test-results` and `coverage-report` artifacts.
  2. **`deploy-test` job (`needs: build`):** Runs only when `build` succeeds. Builds a commit-tagged image (`helpdesk-api:<github.sha>`), deploys it with `docker compose up -d --no-build`, polls `GET http://localhost:8080/health` for up to 60 seconds, writes the result to `$GITHUB_STEP_SUMMARY`, captures container logs, and tears down the environment with `docker compose down -v`.
- **Interfaces:** Triggered by GitHub push/PR events; executes `HelpDesk.Tests` (unit + `WebApplicationFactory` SQLite integration tests) and communicates with the deployed container over `http://localhost:8080/health`.

---

## 3. Architecture Decisions and Trade-Offs

### Decision 1: Keep all business rules in `HelpDesk.Core`, not in `HelpDesk.Api`
- **Decision:** Domain validation, ticket lifecycle transitions, holder/role checks, priority/type rules, and reopen escalation (`SR-06`–`SR-31`) live exclusively inside `HelpDesk.Core`, which has zero framework or database dependencies. `HelpDesk.Api` only translates HTTP requests, delegates to `Ticket`, and saves via `TicketStore` when no exception is thrown.
- **Alternatives considered:**
  - Putting business rules directly inside Minimal API route handlers or EF Core service classes.
- **Trade-offs:**
  - *Benefits:* Domain unit tests run in milliseconds without starting HTTP servers or SQLite; TDD Red–Green–Refactor cycles stay fast and isolated; `SeedData` and future Sprint 3 background jobs (`IHD-69`, `IHD-70`) can reuse the exact same domain rules; `HelpDesk.Core` line coverage (`IHD-60`) measures rule coverage cleanly.
  - *Costs:* Requires explicit mapping between HTTP DTOs (`TicketContracts.cs`) and Core methods, and creates a risk if an API endpoint calls a permissive or outdated overload instead of the guarded Core method (as seen in defect [IHD-91](https://salihasumeyyecomert.atlassian.net/browse/IHD-91)).

### Decision 2: Use SQLite with Entity Framework Core instead of a separate database server
- **Decision:** Store tickets in a single-file SQLite database (`/data/helpdesk.db`) accessed through `Microsoft.EntityFrameworkCore.Sqlite` and persisted in a Docker volume.
- **Alternatives considered:**
  - Running a dedicated database server container such as PostgreSQL or SQL Server in `docker-compose.yml`.
  - Keeping the Sprint 1 in-memory store (`InMemoryTicketStore`).
- **Trade-offs:**
  - *Benefits:* Zero database server setup, credentials, or container-startup ordering issues; satisfies `NFR-04` (independent setup in ≤ 15 minutes with `docker compose up --build`) and `NFR-02` (200/200 requests well under 500 ms with ~4,800 tickets in `docs/nfr/nfr-02-response-time.md`); fits Aydın Lojistik's modest scale (~200 employees, 4 IT staff). Because access goes through EF Core, switching to PostgreSQL later requires minimal code change.
  - *Costs:* SQLite serializes writes at the file level and does not support multi-instance horizontal scaling or concurrent write throughput comparable to a client–server RDBMS.

### Decision 3: Enforce concurrent-take protection (`SR-14`) with an EF Core shadow concurrency token (`Version`)
- **Decision:** Add a database-only shadow column `Version` in `HelpDeskDbContext` marked `IsConcurrencyToken()` and incremented in `SaveChanges`, mapping `DbUpdateConcurrencyException` to HTTP `409 Conflict` in `POST /tickets/{id}/take`.
- **Alternatives considered:**
  - Adding a `Version` property directly to `HelpDesk.Core.Tickets.Ticket`.
  - Using process-wide in-memory locks (`lock` / `SemaphoreSlim`) in `HelpDesk.Api`.
- **Trade-offs:**
  - *Benefits:* Keeps persistence metadata out of `HelpDesk.Core`; prevents double-takes reliably at the database level without holding long-lived locks across requests; verified deterministically in `ConcurrentTakeTests` using `SaveGate`.
  - *Costs:* Concurrency detection only runs when changes go through `HelpDeskDbContext.SaveChanges`, and callers must handle `409 Conflict` retries or refreshes when two users modify the same ticket simultaneously.