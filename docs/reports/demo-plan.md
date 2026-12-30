# Demo Plan and Individual Defense Preparation

| Item | Detail |
| --- | --- |
| Jira task | [IHD-89](https://salihasumeyyecomert.atlassian.net/browse/IHD-89) |
| Owner | Saliha Sümeyye Cömert (Scrum Master) |
| Release shown | [v1.0.0](https://github.com/sumeyyecomertt/it-helpdesk/releases/tag/v1.0.0), commit `13cdbd9` |
| Length | 15 minutes |

## 1. Before the demo

- [ ] Start the release on a fresh database: `git checkout v1.0.0`, `docker compose down -v`, `docker compose up --build -d`.
- [ ] Check `http://localhost:8080/health` → `{"status":"ok","database":"ok"}`.
- [ ] Open the browser tabs in this order: web page (`http://localhost:8080`), Swagger (`/swagger`), GitHub (CI run #297, release v1.0.0, PR #54), Jira board, `docs/requirements/traceability.md`, `docs/process-improvements.md`.
- [ ] Demo users (password `Demo-Pass-2026`): `requester@logistics.example`, `staff1@logistics.example`, `staff2@logistics.example`, `manager@logistics.example`. Use a private window for the second user, so both logins stay open.
- [ ] Backup: if Docker fails, show the green `docker-deploy-test` summary of CI run #297 and run the API with `dotnet run --project HelpDesk.Api`.

## 2. Demo order (15 minutes)

| # | Time | Part | Presenter | What is shown | Evidence |
| --- | --- | --- | --- | --- | --- |
| 1 | 0:00 – 1:30 | Client problem and scope | Sema Erol | Requests came by e-mail and phone, requesters were not told when work was done. MVP rule CR-01: every Must requirement plus SR-47. | [proposal.md](../proposal.md) · [interview-notes.md](../elicitation/interview-notes.md) · [change-log.md](../requirements/change-log.md) |
| 2 | 1:30 – 4:30 | Normal workflow (live) | Saliha Sümeyye Cömert | Requester creates "Barcode scanner does not turn on" → `staff1` takes it → Resolved → simulated SMS (`GET /notifications/sms` in Swagger) → requester presses **Yes, solved** → Closed. | Web page (IHD-74, [#74](https://github.com/sumeyyecomertt/it-helpdesk/pull/74)) · [scenarios.md, S1](../requirements/scenarios.md) |
| 3 | 4:30 – 6:00 | Invalid and boundary cases (live) | Murad Maharramlı | `staff2` takes the same ticket → 409. `PATCH` a New ticket to Closed → 400 with the allowed next statuses. Another user closes a Resolved ticket → rejected (DEF-05). | [defect-log.md](../defect-log.md) · [decision-table-status-change.md](../requirements/decision-table-status-change.md) |
| 4 | 6:00 – 7:45 | A TDD cycle | Naciye Nur Akkuş | IHD-69 overdue rule: the Red commit with boundary tests (exactly at the limit, one minute after, Friday 16:00 → Monday), then Green, then Refactor. | Red [`24bdcc3`](https://github.com/sumeyyecomertt/it-helpdesk/commit/24bdcc3) · Green [`fc16268`](https://github.com/sumeyyecomertt/it-helpdesk/commit/fc16268) · Refactor [`dea0247`](https://github.com/sumeyyecomertt/it-helpdesk/commit/dea0247) · [#69](https://github.com/sumeyyecomertt/it-helpdesk/pull/69) |
| 5 | 7:45 – 9:15 | Requirement-to-test trace | Elif Sude Yılmaz | SR-14 (two IT staff take the same ticket at the same time): requirement row → sequence diagram → `ConcurrentTakeTests` → PR #50 → release. | [traceability.md](../requirements/traceability.md) · [sequence-concurrent-take.png](../diagrams/sequence-concurrent-take.png) · [ConcurrentTakeTests.cs](../../HelpDesk.Tests/Persistence/ConcurrentTakeTests.cs) · [#50](https://github.com/sumeyyecomertt/it-helpdesk/pull/50) |
| 6 | 9:15 – 11:15 | CI run and deployed package | Elif Özkanat | CI run #297 on `v1.0.0`: build, 258 tests passed, 99.2% Core coverage, `docker-deploy-test` with `/health` ok. Then the release page and `docker compose` as the deployed package; one line on the rollback rehearsal. | [GitHub Actions](https://github.com/sumeyyecomertt/it-helpdesk/actions) · [v1.0.0](https://github.com/sumeyyecomertt/it-helpdesk/releases/tag/v1.0.0) · [recovery-rehearsal.md](../ci/recovery-rehearsal.md) |
| 7 | 11:15 – 13:15 | Requirement change CR-02 | Sema Erol | The client asked that Urgent tickets go to the IT Manager on the 2nd "Not solved" (Normal on the 3rd). Change log entry, SR-26 update, Red–Green–Refactor in IHD-61, all tests run as regression. | [change-log.md](../requirements/change-log.md) · [#57](https://github.com/sumeyyecomertt/it-helpdesk/pull/57) · [#58](https://github.com/sumeyyecomertt/it-helpdesk/pull/58) |
| 8 | 13:15 – 15:00 | Process improvements | Saliha Sümeyye Cömert | Improvement 1 (In Review column): partly effective, 2 of 7 tasks still moved to Done early. Improvement 2 (fixed merge order): 0 of 15 tasks moved early in Sprint 3. Close with the limitations accepted by the client. | [process-improvements.md](../process-improvements.md) · [client-acceptance.md](../meetings/client-acceptance.md) |

If time is short, part 6 drops the rollback sentence and part 8 shows only the two "Measures" tables.

## 3. Each member's contributions and requirement trace

Every member explains their own work and traces **one requirement** from its source to the code, the tests and the release. All contributions are listed in [final-report.md, section 8](final-report.md#8-contribution-of-each-member).

| Member | Work to show | Requirement trace: source → requirement → test → code → PR → release |
| --- | --- | --- |
| Saliha Sümeyye Cömert | [IHD-22](https://salihasumeyyecomert.atlassian.net/browse/IHD-22), [IHD-56](https://salihasumeyyecomert.atlassian.net/browse/IHD-56) ([#54](https://github.com/sumeyyecomertt/it-helpdesk/pull/54), [Red](../evidence/IHD-56-red.txt), [Green](../evidence/IHD-56-green.txt)), [IHD-74](https://salihasumeyyecomert.atlassian.net/browse/IHD-74) ([#74](https://github.com/sumeyyecomertt/it-helpdesk/pull/74)), [process-improvements.md](../process-improvements.md), [evidence-index.md](../evidence-index.md), this plan | **SR-31** status history: [requirements.md](../requirements/requirements.md) → `TicketStatusHistoryTests` → `Ticket.MoveTo` in `HelpDesk.Core/Tickets/Ticket.cs` → [#54](https://github.com/sumeyyecomertt/it-helpdesk/pull/54) → v0.2.0. Limitation: in memory only, no screen. |
| Sema Erol | [IHD-18](https://salihasumeyyecomert.atlassian.net/browse/IHD-18), [IHD-32](https://salihasumeyyecomert.atlassian.net/browse/IHD-32), [IHD-54](https://salihasumeyyecomert.atlassian.net/browse/IHD-54), [IHD-58](https://salihasumeyyecomert.atlassian.net/browse/IHD-58), [IHD-61](https://salihasumeyyecomert.atlassian.net/browse/IHD-61), [IHD-71](https://salihasumeyyecomert.atlassian.net/browse/IHD-71), [IHD-86](https://salihasumeyyecomert.atlassian.net/browse/IHD-86), [#90](https://github.com/sumeyyecomertt/it-helpdesk/pull/90) | **SR-24** requester confirms: [requirements.md](../requirements/requirements.md) → `TicketAnswerTests`, `TicketEndpointsTests.RequesterConfirmsResolvedTicket_TicketIsClosed` → `Ticket.Answer` → [#51](https://github.com/sumeyyecomertt/it-helpdesk/pull/51) → v0.2.0 |
| Naciye Nur Akkuş | [IHD-10](https://salihasumeyyecomert.atlassian.net/browse/IHD-10), [IHD-24](https://salihasumeyyecomert.atlassian.net/browse/IHD-24), [IHD-55](https://salihasumeyyecomert.atlassian.net/browse/IHD-55), [IHD-62](https://salihasumeyyecomert.atlassian.net/browse/IHD-62), [IHD-69](https://salihasumeyyecomert.atlassian.net/browse/IHD-69), [IHD-80](https://salihasumeyyecomert.atlassian.net/browse/IHD-80) | **SR-29** overdue tickets: confirmed with the client in [Sprint 3 Planning](../meetings/sprint-3-planning.md) → [requirements.md](../requirements/requirements.md) → `TicketOverdueTests` → `Ticket.IsOverdue`, `BusinessCalendar` → [#69](https://github.com/sumeyyecomertt/it-helpdesk/pull/69) → v1.0.0 |
| Elif Sude Yılmaz | [IHD-12](https://salihasumeyyecomert.atlassian.net/browse/IHD-12), [IHD-34](https://salihasumeyyecomert.atlassian.net/browse/IHD-34), [IHD-51](https://salihasumeyyecomert.atlassian.net/browse/IHD-51), [IHD-52](https://salihasumeyyecomert.atlassian.net/browse/IHD-52), [IHD-70](https://salihasumeyyecomert.atlassian.net/browse/IHD-70), [IHD-75](https://salihasumeyyecomert.atlassian.net/browse/IHD-75), [IHD-85](https://salihasumeyyecomert.atlassian.net/browse/IHD-85) | **SR-14** simultaneous take: [requirements.md](../requirements/requirements.md) → [sequence diagram](../diagrams/sequence-concurrent-take.png) → `ConcurrentTakeTests` → concurrency token in `HelpDeskDbContext`, 409 in `POST /tickets/{id}/take` → [#50](https://github.com/sumeyyecomertt/it-helpdesk/pull/50) → v0.2.0 |
| Elif Özkanat | [IHD-13](https://salihasumeyyecomert.atlassian.net/browse/IHD-13), [IHD-14](https://salihasumeyyecomert.atlassian.net/browse/IHD-14), [IHD-50](https://salihasumeyyecomert.atlassian.net/browse/IHD-50), [IHD-59](https://salihasumeyyecomert.atlassian.net/browse/IHD-59) ([#59](https://github.com/sumeyyecomertt/it-helpdesk/pull/59)), [IHD-72](https://salihasumeyyecomert.atlassian.net/browse/IHD-72) ([#72](https://github.com/sumeyyecomertt/it-helpdesk/pull/72)), [failed-pipeline.md](../ci/failed-pipeline.md), [recovery-rehearsal.md](../ci/recovery-rehearsal.md) | **NFR-03** passwords as salted hashes: [requirements.md](../requirements/requirements.md) → `PasswordStorageTests` → `AccountService` with the ASP.NET Core password hasher → [#72](https://github.com/sumeyyecomertt/it-helpdesk/pull/72) → v1.0.0 |
| Murad Maharramlı | [IHD-15](https://salihasumeyyecomert.atlassian.net/browse/IHD-15), [IHD-33](https://salihasumeyyecomert.atlassian.net/browse/IHD-33), [IHD-53](https://salihasumeyyecomert.atlassian.net/browse/IHD-53), [IHD-65](https://salihasumeyyecomert.atlassian.net/browse/IHD-65), [IHD-73](https://salihasumeyyecomert.atlassian.net/browse/IHD-73), [IHD-77](https://salihasumeyyecomert.atlassian.net/browse/IHD-77), [IHD-83](https://salihasumeyyecomert.atlassian.net/browse/IHD-83), [#66](https://github.com/sumeyyecomertt/it-helpdesk/pull/66) | **SR-21** only the holder changes status: [ticket-status-rules.md](../rules/ticket-status-rules.md) → [requirements.md](../requirements/requirements.md) → `TicketHolderPermissionTests` → `Ticket.ChangeStatus` (`EnsureHeldByItStaff`) → [#49](https://github.com/sumeyyecomertt/it-helpdesk/pull/49), fixed in [#66](https://github.com/sumeyyecomertt/it-helpdesk/pull/66) → v0.2.0 |

Each member checks their own row and adds anything missing before the rehearsal.

## 4. Questions to prepare for

- Why are the business rules in `HelpDesk.Core` and not in the API? ([architecture.md](../architecture.md))
- Why are NFR-01 and NFR-04 not met, and what would you change? ([nfr-01-usability.md](../nfr/nfr-01-usability.md), [independent-setup.md](../ci/independent-setup.md))
- Why can priority and type not be set in the running system? (srs.md, section 6.1)
- How did you find the defects, and what did you learn? ([defect-log.md](../defect-log.md))
- How was AI assistance used, and how did you check its output?

## 5. Rehearsal record


| Item | Detail |
| --- | --- |
| Date and time | 30 December 2026, 21:00 |
| Place | Online, Microsoft Teams |
| Participants | Saliha Sümeyye Cömert, Sema Erol, Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Total time | 15 minutes (within the limit; total only, the parts were not timed one by one) |

**Result:** the full demo was rehearsed once with every member presenting their part. No part failed: the live workflow, the invalid cases and the CI and release pages worked as planned.

**Changes for the real demo:** none needed. As a precaution, one member keeps time and gives a signal at 13:00, so part 8 starts on time; if a part runs long, use the shortened version from section 2.
