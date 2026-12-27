# NFR-02 – Response Time Measurement

| Item | Detail |
|---|---|
| Jira tasks | IHD-63 – First NFR check: response time (Sprint 2); IHD-80 – NFR check: final response time (Sprint 3) |
| Requirement | NFR-02 ([requirements.md](../requirements/requirements.md#3-non-functional-requirements)) |
| Measured by | Naciye Nur Akkuş |
| Reviewer | Sema Erol |
| Script | [`scripts/nfr/nfr-02-response-time.ps1`](../../scripts/nfr/nfr-02-response-time.ps1) |
| Raw data | Sprint 2: [`nfr-02-raw-results.csv`](nfr-02-raw-results.csv) · Final: [`nfr-02-raw-results-final.csv`](nfr-02-raw-results-final.csv) |

## 1. Requirement

> NFR-02: The system shall answer 95% of 200 ticket creation and status change requests within 500 ms, in the local Docker environment with a database of 5,000 synthetic tickets.

| Measure | Threshold | Conditions |
|---|---|---|
| Share of requests answered within 500 ms | ≥ 95% of 200 requests | Local Docker environment; database with 5,000 synthetic tickets; ticket creation and status change requests |

## 2. Method

The same method was used for both measurements.

1. The API was started with the Docker test environment from IHD-59 on a fresh database:
   ```
   docker compose down -v
   docker compose up --build -d
   ```
   `GET /health` answered `status: ok, database: ok`.
2. The PowerShell script [`nfr-02-response-time.ps1`](../../scripts/nfr/nfr-02-response-time.ps1) was run from the repository root:
   ```
   powershell -ExecutionPolicy Bypass -File scripts/nfr/nfr-02-response-time.ps1
   ```
   For the final measurement the raw data was written to a second file, so the Sprint 2 data is kept:
   ```
   powershell -ExecutionPolicy Bypass -File scripts/nfr/nfr-02-response-time.ps1 -CsvPath docs/nfr/nfr-02-raw-results-final.csv
   ```
3. **Setup (not measured):** the script created 4,790 synthetic tickets through `POST /tickets`. Together with the 5 tickets from the seed data and the warm-up, the database held about 4,800 tickets when the measurement started and 5,000 when it ended.
4. **Warm-up (not measured):** 5 ticket creations and 5 status changes, so that first-call start-up costs (JIT compilation, database connection) do not affect the result.
5. **Measurement:** 100 times, one after another:
   - create a ticket: `POST /tickets` (expected HTTP 201),
   - move that ticket to In Progress: `PATCH /tickets/{id}/status` (expected HTTP 200).

   This gives **200 measured requests** (100 creations, 100 status changes). Each request was timed with a .NET `Stopwatch` in the script, from sending the request until the full response body was received.
6. The script counted the requests answered within 500 ms, compared the share with 95% and wrote every measured request (number, endpoint, ticket ID, HTTP status, time in ms) to the CSV file.

**Change for the final measurement (login, IHD-72):** since IHD-72 every ticket endpoint needs a logged-in user. The script (updated in IHD-72) first logs in, not measured, as the seeded synthetic requester (`requester@logistics.example`, creates the tickets) and IT staff member (`staff1@logistics.example`, moves them to In Progress), with the synthetic demo password from `Seed:DemoPassword`. The requests are the same two endpoints; the requester and the technician now come from the login cookie instead of the request body.

**Tool:** PowerShell script using .NET `HttpClient` and `Stopwatch` (no extra tool to install). The script can be run again with the same commands; its parameters (base URL, number of tickets, number of requests, threshold, CSV path, demo accounts) are listed at the top of the file.

## 3. Conditions (environment)

| Item | Sprint 2 (IHD-63) | Final (IHD-80) |
|---|---|---|
| Date | 16 December 2026 | 27 December 2026 |
| Code | `main` at the time of IHD-63 (before login) | Release candidate: `main` at commit `d3869b3` (after PR #84), before release v1.0.0 |
| Machine | Laptop, 13th Gen Intel® Core™ i7-13700H, 14 GB RAM | Same laptop |
| Operating system | Microsoft Windows 11 Pro | Same |
| Docker | Docker Desktop, engine 29.9.2 | Docker Desktop, engine 29.9.2 |
| Application | `helpdesk-api:local` built with `HelpDesk.Api/Dockerfile` (IHD-59), port 8080 | Same, built from `d3869b3` |
| Database | SQLite in Docker volume `helpdesk-data`, started empty, filled with synthetic tickets | Same |
| Data size | About 4,800 tickets at the start and 5,000 at the end of the measurement | Same |
| Client | PowerShell script on the same machine, `http://localhost:8080`, one client, requests one after another | Same, with login cookies for two synthetic users |

## 4. Raw results

### 4.1 Sprint 2 (IHD-63)

```
NFR-02 result
-------------
Requests measured      : 200 (100 create, 100 status change)
Within 500 ms          : 200 of 200 = %100,0
Required               : %95
Median / p95 / max (ms): 8,0 / 9,1 / 11,1
Create  p95 / max (ms) : 8,8 / 9,9
Status  p95 / max (ms) : 9,3 / 11,1
Threshold met          : YES
Raw results            : docs/nfr/nfr-02-raw-results.csv
```

### 4.2 Final, release candidate (IHD-80)

```
API is healthy at http://localhost:8080
Logged in as the synthetic requester and IT staff member
Creating 4790 synthetic tickets (setup, not measured)...
Warm-up done. Database holds about 4900 tickets during the measurement.

NFR-02 result
-------------
Requests measured      : 200 (100 create, 100 status change)
Within 500 ms          : 200 of 200 = %100,0
Required               : %95
Median / p95 / max (ms): 7,8 / 10,4 / 14,5
Create  p95 / max (ms) : 10,1 / 13,3
Status  p95 / max (ms) : 10,5 / 14,5
Threshold met          : YES
Raw results            : docs/nfr/nfr-02-raw-results-final.csv
```

(The script printed decimal commas because Windows was set to Turkish number format.) All 200 requests in both runs returned the expected HTTP status (201 or 200). Each single request is listed in the CSV files.

## 5. Comparison

| Measure | Sprint 2 | Final | Difference |
|---|---|---|---|
| Requests within 500 ms | 200 of 200 (100%) | 200 of 200 (100%) | none |
| Median, all requests | 8.0 ms | 7.8 ms | −0.2 ms |
| p95, all requests | 9.1 ms | 10.4 ms | +1.3 ms |
| Max, all requests | 11.1 ms | 14.5 ms | +3.4 ms |
| Create: p95 / max | 8.8 / 9.9 ms | 10.1 / 13.3 ms | +1.3 / +3.4 ms |
| Status change: p95 / max | 9.3 / 11.1 ms | 10.5 / 14.5 ms | +1.2 / +3.4 ms |

### Why the numbers differ

- **The typical request is as fast as before.** The median is almost the same (8.0 → 7.8 ms).
- **The slowest requests take about 1–3 ms longer.** This fits the work that was added to both requests between Sprint 2 and the release candidate:
  - **Login (IHD-72):** every request now carries a login cookie, which the API reads and checks before the endpoint runs.
  - **Status change (IHD-51, IHD-56):** moving a New ticket to In Progress now takes the ticket for the logged-in IT staff member and stores an entry in the status history (SR-31) before saving.
  - **More rules on the ticket (IHD-57, IHD-69, IHD-70):** priority, type, overdue and automatic closing fields are part of each saved ticket.
- **Normal variation between runs.** Each measurement is one run on a laptop with other programs running. Differences of 1–3 ms in the slowest few requests are within what one would expect between two runs, so they are not taken as a trend.
- **Relation to the threshold.** The slowest final request (14.5 ms) is below 3% of the 500 ms threshold. The added work has no effect on meeting NFR-02.

## 6. Final conclusion

**NFR-02 is met by the release candidate.** In the final measurement, 200 of 200 requests (100%) were answered within 500 ms; the requirement asks for 95%. The result is the same as in Sprint 2. The median stayed at about 8 ms, and the slowest request rose from 11.1 ms to 14.5 ms because of the login check and the extra work in a status change.

### Limits of this measurement

- **One client, no parallel load.** The requests were sent one after another. NFR-02 does not ask for parallel users, but several IT staff working at the same time could give longer times; this is not measured.
- **Same machine.** Client and API ran on the same laptop, so network delay is almost zero. In a real deployment the network adds time.
- **Data size grows during the run.** The database had about 4,800 tickets at the start and 5,000 at the end of the measurement, not 5,000 for every request. With times around 10 ms against a 500 ms threshold, this does not change the conclusion.
- **Warm-up and login excluded.** The first 10 requests and the two logins were not counted, so start-up costs after a restart are not included.
- **One run each.** Each measurement is a single run; small differences between them are not statistically tested.

### Next steps

- Run the script again before any later release that changes ticket creation or status changes.
- If parallel users become a requirement, add a parallel run (for example with k6) as a separate NFR check.
