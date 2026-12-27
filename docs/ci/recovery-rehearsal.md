# Deployment recovery and rollback rehearsal – IT Help Desk

Jira: [IHD-81](https://salihasumeyyecomert.atlassian.net/browse/IHD-81) · Author: Elif Özkanat · Reviewer: Murad Maharramlı

This document shows a recovery from a failed deployment in the Docker test environment (`docker-compose.yml`, IHD-59): a broken version was deployed, `/health` detected the failure, and the environment was rolled back to the previous image tag until `/health` was OK again. All commands and outputs below are copied from the run log; nothing was edited except shortening long build output.

**When and where:** 27 Dec 2026, 14:22–14:24 (Istanbul time), Elif Özkanat's computer, Docker 29.9.1 (client and server), Windows PowerShell. The commands were run in one PowerShell script so that every command and its output was written to the log with a timestamp.

## Versions

| | Image tag | Source | CI |
| --- | --- | --- | --- |
| **Good** (previous version) | `helpdesk-api:46147b6` | `main` at [`46147b6`](https://github.com/sumeyyecomertt/it-helpdesk/commit/46147b651da990daca2cfba047cba91c5ad32688) (merge of PR #78) | [CI #248](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/51808941791) ✅ |
| **Bad** (failed deployment) | `helpdesk-api:efc2e5d` | branch [`IHD-81-broken-deploy`](https://github.com/sumeyyecomertt/it-helpdesk/tree/IHD-81-broken-deploy) at [`efc2e5d`](https://github.com/sumeyyecomertt/it-helpdesk/commit/efc2e5d) | [CI #257](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/52101050194) ❌ |

The bad version is a **controlled failure**: on a separate branch, never merged into `main`, the Dockerfile start command was deliberately changed to a wrong file name (`HelpDesk.API.dll` instead of `HelpDesk.Api.dll`). File names are case-sensitive in the Linux container, so the API cannot start. This is a realistic release mistake (a typo in the deployment configuration) that the unit tests cannot see.

```diff
-ENTRYPOINT ["dotnet", "HelpDesk.Api.dll"]
+ENTRYPOINT ["dotnet", "HelpDesk.API.dll"]
```

Commit message: `IHD-81: deliberately broken deployment for the recovery rehearsal (do not merge)`.

## 1. Deploy the good version

```text
[14:22:09] PS> docker build -q -f HelpDesk.Api/Dockerfile -t helpdesk-api:46147b6 .
    sha256:3ba8be5bb8655bf0de90e8f09d502b2cfd6283c880fd9aa048c9fc707a050a46
[14:22:28] PS> docker compose down -v
     Volume it-helpdesk_helpdesk-data Removed
[14:22:29] PS> $env:HELPDESK_TAG = '46147b6'
[14:22:29] PS> docker compose up -d --no-build
     Volume it-helpdesk_helpdesk-data Created
     Container it-helpdesk-api-1 Started
[14:22:31] PS> Invoke-WebRequest http://localhost:8080/health
[14:22:35]     /health -> HTTP 200 {"status":"ok","database":"ok"}
[14:22:35] PS> docker compose ps
    NAME                IMAGE                  SERVICE   STATUS         PORTS
    it-helpdesk-api-1   helpdesk-api:46147b6   api       Up 5 seconds   0.0.0.0:8080->8080/tcp
```

`docker compose down -v` was run once at the start so the rehearsal begins with an empty test database (the seed adds the synthetic users and tickets).

To check later that data survives the rollback, one synthetic ticket was created as the seeded demo requester (`requester@logistics.example`):

```text
[14:22:37]     POST /tickets -> id 6, status New, whatHappened 'IHD-81 rehearsal ticket'
```

## 2. Deploy the bad version – the failure is detected by `/health`

```text
[14:22:43] PS> docker build -q -f HelpDesk.Api/Dockerfile -t helpdesk-api:efc2e5d .
    sha256:817d20849b6a3ea973cffdd8f7b7f7774c53c275e3e3fdf00489a8f713f8f97c
[14:22:57] PS> $env:HELPDESK_TAG = 'efc2e5d'
[14:22:57] PS> docker compose up -d --no-build
     Container it-helpdesk-api-1 Recreated
     Container it-helpdesk-api-1 Started
[14:23:01] PS> Invoke-WebRequest http://localhost:8080/health   (polling)
[14:24:33]     /health -> NO RESPONSE: Uzak sunucuya bağlanılamıyor   (unable to connect to the remote server)
```

`docker compose` reported the container as "Started", but `/health` never answered. The health check is what shows that the deployment failed. The cause is visible in the container status and log:

```text
[14:24:33] PS> docker compose ps -a
    NAME                IMAGE                  SERVICE   STATUS
    it-helpdesk-api-1   helpdesk-api:efc2e5d   api       Exited (145) About a minute ago
[14:24:33] PS> docker compose logs api --tail 15
    api-1  | The command could not be loaded, possibly because:
    api-1  |   * You intended to execute a .NET application:
    api-1  |       The application 'HelpDesk.API.dll' does not exist.
```

The CI pipeline caught the same failure when the branch was pushed: in [CI #257](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/52101050194) the `build` job (build and all tests) passed, and the `docker-deploy-test` job failed at its **Health check** step. So this broken version would also have been stopped before release.

## 3. Roll back to the previous image tag

The rollback only changes which image tag Docker Compose runs; no rebuild is needed because the good image is still on the machine.

```text
[14:24:35] PS> $env:HELPDESK_TAG = '46147b6'
[14:24:35] PS> docker compose up -d --no-build
     Container it-helpdesk-api-1 Recreated
     Container it-helpdesk-api-1 Started
[14:24:36] PS> Invoke-WebRequest http://localhost:8080/health
[14:24:39]     /health -> HTTP 200 {"status":"ok","database":"ok"}
[14:24:39] PS> docker compose ps
    NAME                IMAGE                  SERVICE   STATUS         PORTS
    it-helpdesk-api-1   helpdesk-api:46147b6   api       Up 3 seconds   0.0.0.0:8080->8080/tcp
```

The data from before the failed deployment is still there:

```text
[14:24:40]     GET /tickets/6 after rollback -> status New, whatHappened 'IHD-81 rehearsal ticket'
[14:24:40] PS> docker images helpdesk-api
    IMAGE                  ID
    helpdesk-api:46147b6   3ba8be5bb865   (in use)
    helpdesk-api:efc2e5d   817d20849b6a
[14:24:40] PS> docker volume ls --filter name=helpdesk
    DRIVER    VOLUME NAME
    local     it-helpdesk_helpdesk-data
```

**Result:** failed deployment detected at 14:24:33; rollback started at 14:24:35 and `/health` was OK again at 14:24:39, **about 4 seconds later**. The rehearsal ticket was kept.

| Step | Image | `/health` |
| --- | --- | --- |
| Good version deployed | `helpdesk-api:46147b6` | ✅ `HTTP 200 {"status":"ok","database":"ok"}` |
| Bad version deployed | `helpdesk-api:efc2e5d` | ❌ no response (container exited, code 145) |
| Rolled back | `helpdesk-api:46147b6` | ✅ `HTTP 200 {"status":"ok","database":"ok"}` |

## Rollback procedure

1. Check the deployment: `Invoke-RestMethod http://localhost:8080/health` (or `curl http://localhost:8080/health`). Anything other than `{"status":"ok","database":"ok"}` means the deployment failed.
2. Find the cause: `docker compose ps -a` and `docker compose logs api --tail 50`.
3. Set the last good image tag (the commit of the last green `main` run): `$env:HELPDESK_TAG = '<good tag>'` (Linux/macOS: `export HELPDESK_TAG=<good tag>`).
4. Start it without rebuilding: `docker compose up -d --no-build`.
5. Check `/health` again until it returns OK.
6. Do **not** run `docker compose down -v` during a rollback: `-v` deletes the database volume.
7. Fix the broken version on its branch; it reaches `main` only through a reviewed PR with green CI.

## Data compatibility

Replacing the image does **not** change or undo the database. The SQLite database is in the Docker volume `it-helpdesk_helpdesk-data`, which stays when the container or image is replaced. That is why the rehearsal ticket survived the rollback.

This worked here because both versions use the **same database schema**: the bad version changed only the start command. A rollback across a **schema change** needs care:

- The project creates the database with EF Core `EnsureCreated`, not with migrations (see README, "Database"). There is no automatic "down" step: going back to an older image never removes tables or columns that a newer version added.
- `EnsureCreated` also does not add new tables to an existing database. Example from this project: the `Users` table came with IHD-72 (login). An image from before IHD-72 does not know that table, so rolling back to it is expected to start, but with the old requests and no login (not tried in this rehearsal). Rolling forward from a database created before IHD-72 needs a database reset, as the README says.
- So, before a release that changes the schema: back up the volume first, and keep the previous image tag. If a rollback is needed after the schema changed, restore the backup that matches the old version instead of only switching the image (planned procedure; these backup commands were not part of this rehearsal):

```powershell
# backup before deploying a schema change
docker run --rm -v it-helpdesk_helpdesk-data:/data -v ${PWD}:/backup alpine tar czf /backup/helpdesk-data-backup.tgz -C /data .
# restore it together with the old image
docker compose down
docker run --rm -v it-helpdesk_helpdesk-data:/data -v ${PWD}:/backup alpine sh -c "rm -rf /data/* && tar xzf /backup/helpdesk-data-backup.tgz -C /data"
$env:HELPDESK_TAG = '<old tag>'; docker compose up -d --no-build
```

  Restoring a backup loses tickets created after it was taken; this is acceptable for the test environment. If data must be kept across schema changes in production, the team should move from `EnsureCreated` to EF Core migrations with a written down-migration for each change.

## Clean-up

- The branch `IHD-81-broken-deploy` is kept on GitHub as evidence and must **not** be merged.
- After the rehearsal the test environment was left running on the good image (`helpdesk-api:46147b6`). It can be stopped with `docker compose down` (without `-v`, so the data stays).
