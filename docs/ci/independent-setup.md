# Independent setup attempt (IHD-82, NFR-04)

**Tester:** Murad Maharramlı
**Date:** 27 December 2026
**Target:** 15 minutes or less

## Conditions

- Windows laptop, PowerShell. Docker 29.10.2 and Docker Compose v5.8.1.
- Docker Desktop was installed before the timer started.
- The laptop was not a clean machine: it already had Git, the .NET SDK and an earlier copy of the project. The test used a new clone in a separate folder and ran the application only with Docker.
- The tester asked an AI assistant for help during the attempt, so it was not fully unaided.

## Time

**About 20 minutes without the break (tester's estimate). This is over the 15-minute target.**

The timer showed 44 minutes, from just before the clone until the health check after the reset. It kept running during a break. The break was not timed, so the 20 minutes is an estimate and not a measurement.

## Steps and results

| Step | Command or action | Result |
| --- | --- | --- |
| Clone | `git clone` into `ihd82-test` | Succeeded |
| Start | `docker compose up --build -d` | Succeeded; image built and container started |
| Health check | `Invoke-RestMethod http://localhost:8080/health` | `status ok`, `database ok` |
| Log in and use | Swagger: log in as manager, `GET /dashboard` | `200`, sample data shown |
| Reset | `docker compose down -v`, then `docker compose up -d` | Volume removed and created again |
| Health check after reset | Same as above | `status ok`, `database ok` |

## Problems found

1. It was not clear what to do after opening the README.
2. It was not clear which Docker commands to run, or in which order. Help was needed.
3. Start, stop and delete commands were in one block. Copying the whole block would stop the application and delete the data.
4. The demo login email was not found. It was in "Login and roles", with nothing in the Docker section pointing to it.
5. A PowerShell window opened before Docker was installed did not recognise the `docker` command.

## README changes

In "Run with Docker (test environment)":

- Added numbered steps: get the code, start, check, log in (problems 1 and 2).
- Put each action in its own command block (problem 3).
- Added a demo login and a link to the other roles (problem 4).
- Added a note to open a new terminal after installing Docker, and listed Git as a requirement (problem 5).

## Follow-up

The changed README has not been timed. An attempt by someone who has not seen the project would show whether the 15-minute target can be met.
