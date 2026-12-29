# IT Help Desk and Service Request Workflow

Software Engineering semester project (Topic 4).
A small system for a university IT unit to create, classify, assign and track support tickets.

## Client
Simulated client: University IT Unit manager.

## Method
Scrum – three Sprints:
- Sprint 1: 8 – 16 December 2026
- Sprint 2: 17 – 24 December 2026
- Sprint 3: 25 December 2026 – 1 January 2027

## Team
| Name | Role |
| --- | --- |
| Saliha Sümeyye Cömert | Scrum Master, Developer |
| Sema Erol | Product Owner, Developer |
| Naciye Nur Akkuş | Developer |
| Elif Sude Yılmaz | Developer |
| Elif Özkanat | Developer |
| Murad Maharramlı | Developer |

## MVP Scope
1. Ticket creation
2. Ticket classification (category, priority)
3. Ticket assignment to technicians
4. Ticket status workflow
5. Basic service dashboard

Deferred: email integration, automatic machine diagnosis.

## Tools
- Work management: Jira – https://salihasumeyyecomert.atlassian.net
- Version control: GitHub
- CI: GitHub Actions
- Stack: C#

## Working Agreement
- Every change goes through a branch and a pull request with the Jira ID (e.g. `IHD-13-project-skeleton`).
- Every pull request is reviewed by another team member before merging.
- Core business rules are developed with TDD (Red – Green – Refactor).
- The author merges the pull request after approval (and a green CI run), then deletes the branch.

  ## Product Goal

Deliver a web-based IT help desk where employees report IT problems from any device and follow their status, and the IT team takes, tracks and closes every request under clear rules and response times, so that no request is lost and the IT Manager sees the workload at a glance.

## Run locally

Requirements: .NET 8 SDK.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project HelpDesk.Api
```

Swagger opens at `/swagger`. The health check is `GET /health`.

## Database

Tickets are stored in a SQLite database with Entity Framework Core (IHD-50).
The business rules stay in `HelpDesk.Core`; only storage lives in `HelpDesk.Api/Data`.

**How the database is created**

- The connection string is `ConnectionStrings:HelpDesk` in `HelpDesk.Api/appsettings.json` (default `Data Source=helpdesk.db`).
- A relative file name is placed in the API project folder, normally `HelpDesk.Api/helpdesk.db`. The full path is written to the console when the API starts (`Ticket database: ...`).
- When the API starts, it creates the database file and the `Tickets` table if they do not exist (`EnsureCreated`).
- If the database is empty, it adds five synthetic tickets (`HelpDesk.Api/Data/SeedData.cs`), one in each of the statuses New, New with a technician, In Progress, Resolved and Closed. No real personal data is used.
- To start without seed data, set `Database:Seed` to `false`.

**How to reset the database**

1. Stop the API.
2. Delete the database file shown in the `Ticket database: ...` log line, normally `HelpDesk.Api/helpdesk.db` (and `helpdesk.db-shm` / `helpdesk.db-wal` if present):
   ```bash
   rm HelpDesk.Api/helpdesk.db*                          # macOS / Linux / Git Bash
   Remove-Item HelpDesk.Api\helpdesk.db*                 # PowerShell
   ```
3. Start the API again. A new database with the seed tickets is created.

Database files are ignored by Git (`.gitignore`), so local data is never committed.

**Schema changes:** `EnsureCreated` does not update an existing database. After a change to the stored ticket fields (for example a new column), reset the database as above. We will switch to EF Core migrations if existing data must be kept across releases.

**Tests:** the integration tests in `HelpDesk.Tests/Persistence` start the API with a new, empty SQLite file in the temp folder for each test class and delete it afterwards, so they never touch `helpdesk.db`.

## Login and roles

Users log in with their company email address and password (SR-01, IHD-72). The login is kept in an HTTP-only cookie (`helpdesk.auth`); every ticket endpoint needs a logged-in user, and the requester, the IT staff member and the role are taken from the login, never from the request.

| Endpoint | What it does |
| --- | --- |
| `POST /auth/register` | `{ "email", "password", "displayName" }`. Creates a **Requester**. Only emails of the company domain (`Auth:CompanyDomain` in `appsettings.json`, default `logistics.example`) are accepted (SR-02); the password needs at least 8 characters. |
| `POST /auth/login` | `{ "email", "password" }`. Sets the login cookie and returns the user and role. A wrong email or password returns `401`. |
| `POST /auth/logout` | Ends the login. |
| `GET /auth/me` | The logged-in user: email, name and role. |

- **Roles (SR-03):** `Requester`, `Technician` (IT staff) and `ITManager`. Registration always creates a Requester; IT staff and IT Manager accounts are created by the seed data.
- **Passwords (NFR-03):** only a salted hash made by the ASP.NET Core password hasher (`PasswordHasher`) is stored in the `Users` table; the plain password is never stored or logged. `PasswordStorageTests` checks every stored user record.
- **Identity on tickets:** the user's email is stored as the ticket's requester and holder, because it is unique.
- **Without login** the ticket endpoints return `401`; a user without the right role gets `403` or `400` with the rule message.

**Synthetic demo users** (added by the seed when the database is empty; not real people):

| Email | Role |
| --- | --- |
| `requester@logistics.example` | Requester |
| `staff1@logistics.example`, `staff2@logistics.example` | IT staff |
| `manager@logistics.example` | IT Manager |

All four use the synthetic demo password from `Seed:DemoPassword` in `appsettings.json` (`Demo-Pass-2026`). It is only for local runs and demos; no real password is in the repository.

**Existing databases:** the `Users` table is new. `EnsureCreated` does not add it to an old database, so reset the database once: delete `HelpDesk.Api/helpdesk.db`, or run `docker compose down -v` for Docker (see "Database").

In Swagger, call `POST /auth/login` first; the browser keeps the cookie for the following requests.

## Run with Docker (test environment)

The test environment is the Docker Compose setup in `docker-compose.yml` (IHD-59). It starts the API with its SQLite database, which is kept in the Docker volume `helpdesk-data`.

Requirements: Git and Docker Desktop (or Docker Engine with Compose). After installing Docker, open a new terminal and make sure Docker Desktop is running.

Run the steps in order. Each command block does one thing.

**1. Get the code.** No configuration is needed for a local test run.

```bash
git clone https://github.com/sumeyyecomertt/it-helpdesk.git
cd it-helpdesk
```

**2. Build and start the API.** The first build downloads the .NET images and takes longer.

```bash
docker compose up --build -d
```

**3. Check that it works.** Wait a few seconds, then open `http://localhost:8080/health` in a browser. It shows `{"status":"ok","database":"ok"}`.

**4. Log in.** Open Swagger at `http://localhost:8080/swagger`, call `POST /auth/login`, then try `GET /dashboard`. These are the synthetic demo login values:

```json
{ "email": "manager@logistics.example", "password": "Demo-Pass-2026" }
```

For the other roles, see [Login and roles](#login-and-roles).

**Reset the data** (deletes all test tickets and users, then starts again):

```bash
docker compose down -v
docker compose up -d
```

**Stop** (keeps the tickets):

```bash
docker compose down
```

**Show the API log:**

```bash
docker compose logs api
```

**Health check:** `GET /health` returns `200 {"status":"ok","database":"ok"}` when the API and the database are reachable, and `503 {"status":"unhealthy","database":"unreachable"}` when the database is not.

**CI deployment:** after the `build` job (build and all tests) passes, the `deploy-test` job builds the image tagged with the commit (`helpdesk-api:<commit SHA>`), starts it with `docker compose up` on the runner, calls `/health` and writes the result to the run summary. If the tests fail, no image is built.

**Logs:** rejected changes (status change, take, answer, reassign) are logged as warnings with the action, the ticket number and the current status only. Failed health checks and database start-up errors are logged as errors. Names, ticket text and passwords are not written to the log.

## Simulated SMS

When a ticket moves to Resolved, the requester gets an SMS notification (SR-22, IHD-71). **No real SMS is sent**: the project uses a simulated SMS service.

- **Interface:** `ISmsService` in `HelpDesk.Core/Notifications`. `Ticket.ChangeStatus` calls it only after a successful move to Resolved, so a rejected change sends nothing. A ticket without a requester sends nothing.
- **Fake service:** `SimulatedSmsService` stores each message (recipient and text) in memory. The API registers it as a singleton, so the messages are kept until the API stops and are lost on restart.
- **See the messages:** `GET /notifications/sms` (login needed). A requester sees only their own messages; IT staff and the IT Manager see all messages or filter with `?recipient=<email>`. Use Swagger at `/swagger` during the demo.
- **Tests:** `HelpDesk.Tests/Tickets/TicketResolvedSmsTests.cs` (unit tests with a new `SimulatedSmsService`) and two API tests in `TicketEndpointsTests`.
- **Real SMS later:** a real provider would be a new class that implements `ISmsService`, registered in `Program.cs` instead of `SimulatedSmsService`. The ticket rules do not change.

## On Hold reason, overdue notifications and management report

Added before the client acceptance (decisions with the client on 29 December 2026). All need a login.

- **On Hold reason (SR-36):** `PATCH /tickets/{id}/status` with `{ "status": "OnHold", "reason": "WaitingForPart" }`. The reason is required: `WaitingForPart`, `WaitingForUser` or `WaitingForExternalCompany`; without it the change is rejected (400). The reason is returned as `onHoldReason` and shown to the requester until the ticket leaves On Hold.
- **Overdue notifications (SR-42):** `GET /notifications/overdue` lists the overdue tickets of the logged-in user, shown on the web page. An Urgent overdue ticket is shown to the IT Manager and all IT staff, a Normal one only to the IT Manager; requesters get none (403) and the priority is not changed. The notification channel is not decided yet, so notifications are on screen only. There is no deputy for the IT Manager yet: every IT Manager account sees the Normal ones.
- **Management report (SR-47):** `GET /reports/management?from=2026-12-21&to=2026-12-27` (IT Manager only; both days included, Türkiye time). It returns tickets opened and closed in the period, closed tickets split into confirmed by requester and closed automatically, the share taken within the SR-29 target (30 working minutes for Urgent, 4 working hours for Normal) and tickets opened per type. Tickets still New and not yet overdue are left out of the share, because their result is not known yet.

**Existing databases:** these changes add the columns `OnHoldReason`, `TakenAt` and `ClosedAutomatically`. `EnsureCreated` does not add them to an old database, so reset the database once (`docker compose down -v`, see "Database").

## Code coverage

CI measures **line coverage of `HelpDesk.Core`** on every run (IHD-60).

- **Scope:** only `HelpDesk.Core`, where the business rules live. `HelpDesk.Api` (endpoints, database setup) and `HelpDesk.Tests` are not measured; the API is checked by the integration tests instead.
- **Exclusions:** code marked as generated by the compiler (`GeneratedCode`, `CompilerGenerated`) or with `[ExcludeFromCodeCoverage]`. No other files are excluded.
- **Settings:** `coverlet.runsettings` (used by the CI test step).
- **Where to see it:** the **Code coverage (HelpDesk.Core)** section in the summary of each CI run shows the percentage and one row per file; the **coverage-report** artifact contains the full HTML report.
- **Target:** at least 80% line coverage of `HelpDesk.Core` by the end of the project. The build does not fail below the target yet.

Run it locally:

```bash
dotnet test --collect:"XPlat Code Coverage" --settings coverlet.runsettings --results-directory ./TestResults
```

The coverage file is written to `TestResults/<id>/coverage.cobertura.xml`.
