# Final Report – IT Help Desk and Service Request Workflow

| Item | Detail |
| --- | --- |
| Course project | Software Engineering semester project, Topic 4 |
| Team | Saliha Sümeyye Cömert (Scrum Master), Sema Erol (Product Owner), Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Client | Kemal Aydın, IT Manager |
| Method | Scrum, three Sprints of two weeks (Jira project IHD) |
| Release assessed | [v1.0.0](https://github.com/sumeyyecomertt/it-helpdesk/releases/tag/v1.0.0), commit `13cdbd9` |
| Jira task | [IHD-88](https://salihasumeyyecomert.atlassian.net/browse/IHD-88) |

All evidence is listed in the [evidence index](../evidence-index.md). This report summarises it and links to it.

## 1. Product scope

The system replaces the client's e-mail and phone requests with a ticket workflow:

- **Requesters** log in with their company e-mail, report a problem ("what happened" and "where"), follow their tickets and confirm a solution or answer "Not solved".
- **IT staff** take New tickets, move them through In Progress, On Hold (with a reason) and Resolved; the requester gets a simulated SMS when a ticket is resolved.
- **The IT Manager** reassigns tickets, can resolve an In Progress ticket, gets escalated tickets after repeated "Not solved" answers (CR-02), and sees the dashboard, overdue notifications and a management report.
- **Time rules** use business hours (Monday – Friday, 08:30 – 17:30, public holidays excluded): overdue tickets (SR-29, SR-30) and automatic closing after 2 business days (SR-27).

Technology: C# / .NET 8, ASP.NET Core Web API with simple web pages, EF Core with SQLite, xUnit, GitHub Actions, Docker. The structure and its trade-offs are in [architecture.md](../architecture.md).

**MVP rule (CR-01):** every Must requirement plus SR-47 is in scope; Should and Could requirements are deferred ([change-log.md](../requirements/change-log.md)). The state of each requirement in v1.0.0 is in [srs.md, section 6.1](../srs.md#61-state-in-release-v100) and [traceability.md](../requirements/traceability.md).

## 2. Important decisions

| Decision | Reason | Where |
| --- | --- | --- |
| Business rules only in `HelpDesk.Core`, the API only calls them | Rules can be tested fast with TDD and reused by the API, the seed data and background jobs | [architecture.md](../architecture.md) |
| SQLite through EF Core instead of a database server | Easy local setup and Docker volume; enough for the expected load (NFR-02 met) | [architecture.md](../architecture.md) |
| One adjustable clock (SR-32) for all time rules | Overdue and automatic-closing rules can be tested at exact boundaries | [risk-register.md](../risk-register.md), R6 |
| Cookie login; the user and role always come from the login, never from the request | Permission rules (SR-21, SR-24, SR-26) cannot be bypassed by sending another name | [traceability.md](../requirements/traceability.md) |
| Simulated SMS service instead of a real provider | No cost and no real phone numbers; the interface allows a real service later | [README](../../README.md) |
| Login and SMS kept in Sprint 3 | Both are Must and other rules depend on login | [sprint-3-planning.md](../meetings/sprint-3-planning.md) |

## 3. Deviations from the plan

- **Scope reduced (CR-01).** 47 system requirements did not fit; the Should and Could requirements were deferred with the client in Sprint 2 Planning.
- **Requirements added late.** Sprint 3 Planning found four Must requirements without a task (SR-36, SR-42, SR-46, SR-47). SR-46 was added to IHD-69; SR-36, SR-42 and SR-47 were implemented on 29 December 2026 in [PR #90](https://github.com/sumeyyecomertt/it-helpdesk/pull/90), together with the fixes for DEF-04 and DEF-05, and accepted by the client the same day. This work had no separate Jira task and was not split into Red, Green and Refactor commits.
- **Partly implemented requirements.** Priority and type (SR-05, SR-07, SR-11, SR-12) have rules and tests in Core but no API or page; the status history (SR-31) is kept in memory only (see section 6).
- **Process slips.** Some tasks were moved to Done before the merge, and others skipped the In Review column (see section 7). The IHD-84 file was first uploaded to the repository root and moved to `docs/` in [PR #91](https://github.com/sumeyyecomertt/it-helpdesk/pull/91).

## 4. Requirement changes

| Change | Requested by | Effect | Status |
| --- | --- | --- | --- |
| CR-01 – MVP scope | Product Owner, with the client | Should and Could requirements deferred | Approved, applied in requirements version 1.2 |
| CR-02 – priority-based escalation | Client | An Urgent ticket goes to the IT Manager on the 2nd "Not solved", a Normal ticket on the 3rd (SR-26) | Approved, implemented in IHD-61 with regression tests |

Details: [change-log.md](../requirements/change-log.md). The rules SR-26, SR-29 and SR-30 were confirmed again with the client in Sprint 3 Planning.

## 5. Testing outcomes

| Check | Result | Evidence |
| --- | --- | --- |
| Automated tests | 258 tests: 258 passed, 0 failed, 0 skipped (CI run #297 on tag `v1.0.0`, commit `13cdbd9`) | [GitHub Actions](https://github.com/sumeyyecomertt/it-helpdesk/actions) |
| TDD | Red, Green and Refactor commits for the rule tasks; saved outputs for IHD-23, IHD-56, IHD-57 | [evidence index](../evidence-index.md) |
| Acceptance tests | Scenarios S1 – S3 automated against the real API and a test database | [ScenarioAcceptanceTests.cs](../../HelpDesk.Tests/Acceptance/ScenarioAcceptanceTests.cs) |
| Core line coverage | 99.2% of `HelpDesk.Core` (396 of 399 lines; target 80%); `Ticket.cs` 98.9%, every other file 100% | Coverage summary and `coverage-report` artifact of CI run #297 |
| Fault injection | Changing the SR-26 limit from 2 to 3 was detected by 3 failing tests | [fault-injection.md](../testing/fault-injection.md) |
| Failed pipeline | A real defect (DEF-01) caused a red run; fixed and green again | [failed-pipeline.md](../ci/failed-pipeline.md) |
| Test deployment | CI run #297 deployed the release image with Docker Compose; `/health` returned `{"status":"ok","database":"ok"}` | CI run #297, "docker-deploy-test" summary |
| Recovery | A failing deployment was detected by `/health` and rolled back to the previous image | [recovery-rehearsal.md](../ci/recovery-rehearsal.md) |
| Defects | 5 defects logged (DEF-01 – DEF-05), all fixed with regression tests; 3 analysed in detail | [defect-log.md](../defect-log.md) |
| NFR-01 usability | **Not met:** all 5 participants within 60 s, but only 1 of 5 without help | [nfr-01-usability.md](../nfr/nfr-01-usability.md) |
| NFR-02 response time | **Met:** 200 of 200 requests within 500 ms (p95 10.4 ms on the release candidate) | [nfr-02-response-time.md](../nfr/nfr-02-response-time.md) |
| NFR-03 passwords | **Met:** salted hashes, checked by an automated test | [traceability.md](../requirements/traceability.md) |
| NFR-04 setup | **Not met:** about 20 minutes (estimate) against 15 | [independent-setup.md](../ci/independent-setup.md) |
| Client acceptance | All six user stories accepted on 29 December 2026; NFR-01 and NFR-04 accepted as limitations | [client-acceptance.md](../meetings/client-acceptance.md) |

## 6. Unresolved limitations

From the client acceptance session and [srs.md, section 6.1](../srs.md#61-state-in-release-v100):

- Priority and type have no API or page, so every ticket is Normal and has no type in the running system.
- The status history is in memory only, has no screen and does not record priority, type or holder changes.
- The requester view shows no IT notes and no time of the last update.
- Overdue notifications are on screen only; there is no deputy for the IT Manager.
- The automatic-closing period (2 business days) can only be changed in the code.
- The dashboard has an API (`GET /dashboard`) but no web page.
- NFR-01 and NFR-04 are not met; the usability test and the setup timing should be repeated after the improvements.
- `PATCH /tickets/{id}/status` returns 500 instead of 409 when two status changes happen at the same time (found on 28 December 2026, low severity).
- Deferred with the client (CR-01): SR-37 – SR-41, SR-43 – SR-45 and the holiday editing screen.

## 7. Process learning

- **In Review column (improvement 1).** After Sprint 1, tasks reached Done before their pull request was merged. The new column helped, but 2 of 7 checked Sprint 2 tasks were still moved early. Result: partly effective ([process-improvements.md](../process-improvements.md)).
- **Fixed merge order (improvement 2).** In Sprint 2, approvals were dismissed after branch updates and pull requests waited for each other. With "update → green CI → approve → merge right away → Done", Sprint 3 had 0 of 15 tasks moved to Done before the merge and no branch updates after a pull request was opened. Result: effective. Remaining issue: 9 of the 15 tasks skipped In Review.
- **Defects found by checking documents against code.** The traceability review (IHD-64) and the final document check (IHD-85) found four of the five defects. Lesson ([defect-log.md](../defect-log.md)): tests for allowed actions are not enough; forbidden moves need their own tests.
- **Small, ordered changes to `Ticket.cs`.** Merge conflicts in Sprint 1 led to merging the tasks that change this class in an agreed order.
- **AI assistance.** An AI assistant (Claude) helped with planning, task descriptions, document drafts and code suggestions. Team members reviewed and ran everything, and AI use is noted in pull requests.

## 8. Contribution of each member

Based on the Jira assignees and the merged pull requests. Every member also reviewed other members' pull requests.

| Member | Role | Main contributions |
| --- | --- | --- |
| Saliha Sümeyye Cömert | Scrum Master, developer | Project setup in Jira and GitHub, proposal (IHD-6), risk register (IHD-7), Definition of Done (IHD-17), evidence index (IHD-35, IHD-88), Sprint Reviews and Retrospectives (IHD-36, IHD-67, IHD-90), progress report (IHD-48), process improvements (IHD-49, IHD-84), TDD for SR-06 (IHD-22) and status history (IHD-56), web pages (IHD-74), final report (IHD-88) |
| Sema Erol | Product Owner, developer | Client contact and interview (IHD-8, IHD-18), user stories and backlog (IHD-9, IHD-20), client requirements review (IHD-32), Sprint 2 and 3 scope (IHD-47, IHD-68), TDD for SR-08 (IHD-23) and confirmation (IHD-54), API endpoints (IHD-58), requirement change CR-02 (IHD-61), simulated SMS (IHD-71), NFR-01 test (IHD-79), client acceptance (IHD-86), SR-36/SR-42/SR-47 and the DEF-04/DEF-05 fixes (PR #90) |
| Naciye Nur Akkuş | Developer | Interview questions and notes (IHD-10, IHD-19), document analysis (IHD-11), requirements table and change log (IHD-24, IHD-25), scenarios (IHD-37), TDD for assignment (IHD-26) and reopening (IHD-55), SRS version 1 (IHD-62), NFR-02 checks (IHD-63, IHD-80), overdue rules (IHD-69), coverage (IHD-76) |
| Elif Sude Yılmaz | Developer | Use case, class and state diagrams (IHD-12, IHD-27, IHD-28), traceability (IHD-34, IHD-64), sequence diagrams (IHD-64), TDD for closed tickets (IHD-38), taking tickets and simultaneous takes (IHD-51, IHD-52), automatic closing (IHD-70), acceptance tests (IHD-75), final SRS, UML and traceability (IHD-85) |
| Elif Özkanat | Developer | Project skeleton and CI (IHD-13, IHD-14, IHD-21), TDD for In Progress (IHD-29), database persistence (IHD-50), Docker and CI deployment (IHD-59), coverage in CI (IHD-60), login and roles (IHD-72), failed pipeline (IHD-78), recovery rehearsal (IHD-81), release v1.0.0 (IHD-87) |
| Murad Maharramlı | Developer | Status rules and decision table (IHD-15, IHD-31), review of skeleton and CI (IHD-16), TDD for closing (IHD-30), first API (IHD-33), holder permission (IHD-53), priority and type (IHD-57), architecture (IHD-65), defect log and analysis (IHD-66, IHD-83), fixes for DEF-02/DEF-03 (IHD-91, IHD-92), dashboard (IHD-73), fault injection (IHD-77), independent setup (IHD-82) |

## 9. Quick-start guide

Requirements: Git and Docker Desktop. Full guide: [README](../../README.md).

```bash
git clone https://github.com/sumeyyecomertt/it-helpdesk.git
cd it-helpdesk
git checkout v1.0.0
docker compose up --build -d
```

1. Open `http://localhost:8080/health`; it shows `{"status":"ok","database":"ok"}`.
2. Open `http://localhost:8080` and log in with a synthetic demo user (password `Demo-Pass-2026`):
   - `requester@logistics.example` – create and follow tickets
   - `staff1@logistics.example` – take and resolve tickets
   - `manager@logistics.example` – IT Manager
3. The API is documented at `http://localhost:8080/swagger`.
4. Stop with `docker compose down`; reset the data with `docker compose down -v`.

To run the tests: install the .NET 8 SDK and run `dotnet test` in the repository folder.

A downloadable archive of the release: [it-helpdesk-1.0.0.zip](https://github.com/sumeyyecomertt/it-helpdesk/archive/refs/tags/v1.0.0.zip).
