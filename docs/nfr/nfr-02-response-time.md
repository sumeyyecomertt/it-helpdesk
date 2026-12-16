# NFR-02 – Response Time Measurement

| Item | Detail |
|---|---|
| Jira task | IHD-63 – First NFR check: response time |
| Requirement | NFR-02 ([requirements.md](../requirements/requirements.md#3-non-functional-requirements)) |
| Measured by | Naciye Nur Akkuş |
| Measurement date | 16 December 2026 |
| Reviewer | Sema Erol |
| Script | [`scripts/nfr/nfr-02-response-time.ps1`](../../scripts/nfr/nfr-02-response-time.ps1) |
| Raw data | [`nfr-02-raw-results.csv`](nfr-02-raw-results.csv) |

## 1. Requirement

> NFR-02: The system shall answer 95% of 200 ticket creation and status change requests within 500 ms, in the local Docker environment with a database of 5,000 synthetic tickets.

| Measure | Threshold | Conditions |
|---|---|---|
| Share of requests answered within 500 ms | ≥ 95% of 200 requests | Local Docker environment; database with 5,000 synthetic tickets; ticket creation and status change requests |

## 2. Method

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
3. **Setup (not measured):** the script created 4,790 synthetic tickets through `POST /tickets`. Together with the 5 tickets from the seed data and the warm-up, the database held about 4,800 tickets when the measurement started and 5,000 when it ended.
4. **Warm-up (not measured):** 5 ticket creations and 5 status changes, so that first-call start-up costs (JIT compilation, database connection) do not affect the result.
5. **Measurement:** 100 times, one after another:
   - create a ticket: `POST /tickets` (expected HTTP 201),
   - move that ticket to In Progress: `PATCH /tickets/{id}/status` with technician "Selin" (expected HTTP 200).

   This gives **200 measured requests** (100 creations, 100 status changes). Each request was timed with a .NET `Stopwatch` in the script, from sending the request until the full response body was received.
6. The script counted the requests answered within 500 ms, compared the share with 95% and wrote every measured request (number, endpoint, ticket ID, HTTP status, time in ms) to the CSV file.

**Tool:** PowerShell script using .NET `HttpClient` and `Stopwatch` (no extra tool to install). The script can be run again with the same commands; its parameters (base URL, number of tickets, number of requests, threshold) are listed at the top of the file.

## 3. Conditions (environment)

| Item | Value |
|---|---|
| Machine | Laptop, 13th Gen Intel® Core™ i7-13700H, 14 GB RAM |
| Operating system | Microsoft Windows 11 Pro |
| Docker | Docker Desktop, engine version 29.9.2 |
| Application | `helpdesk-api:local` built from `main` with `HelpDesk.Api/Dockerfile` (IHD-59), port 8080 |
| Database | SQLite in the Docker volume `helpdesk-data`, started empty (`docker compose down -v`), filled with synthetic tickets |
| Data size | About 4,800 tickets at the start and 5,000 at the end of the measurement |
| Client | PowerShell script on the same machine, calling `http://localhost:8080` |
| Load | One client, requests sent one after another (no parallel users) |

## 4. Raw result

Output of the script:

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

(The script printed decimal commas because Windows was set to Turkish number format.)

| Request type | Count | Within 500 ms | p95 | Max |
|---|---|---|---|---|
| Create ticket (`POST /tickets`) | 100 | 100 | 8.8 ms | 9.9 ms |
| Change status (`PATCH /tickets/{id}/status`) | 100 | 100 | 9.3 ms | 11.1 ms |
| **All requests** | **200** | **200 (100%)** | **9.1 ms** | **11.1 ms** |

Median of all requests: 8.0 ms. All 200 requests returned the expected HTTP status (201 or 200). Each single request is listed in [`nfr-02-raw-results.csv`](nfr-02-raw-results.csv).

## 5. Conclusion

**NFR-02 is met.** 200 of 200 requests (100%) were answered within 500 ms; the requirement asks for 95%. The slowest request took 11.1 ms, far below the threshold.

### Limits of this measurement

- **One client, no parallel load.** The requests were sent one after another. NFR-02 does not ask for parallel users, but several IT staff working at the same time could give longer times; this is not measured here.
- **Same machine.** Client and API ran on the same laptop, so network delay is almost zero. In a real deployment the network adds time.
- **Data size grows during the run.** The database had about 4,800 tickets at the start and 5,000 at the end of the measurement, not 5,000 for every request. With times around 10 ms against a 500 ms threshold, this does not change the conclusion.
- **Warm-up excluded.** The first 10 requests were not counted, so start-up costs after a restart are not included.

### Next steps

- Run the script again after larger changes to ticket creation or status changes, and before the final release (Sprint 3).
- If parallel users become a requirement, add a parallel run (for example with k6) as a separate NFR check.
