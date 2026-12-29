# Defect Log – IT Help Desk

| Item | Detail |
| --- | --- |
| Project | IT Help Desk and Service Request Workflow (Aydın Lojistik A.Ş.) |
| Jira task | [IHD-66](https://salihasumeyyecomert.atlassian.net/browse/IHD-66) |
| Owner | Murad Maharramlı (maintained with the whole team) |
| Reviewer | Saliha Sümeyye Cömert |
| Last updated | 29 December 2026 (Sprint 3, IHD-93, IHD-94) |

---

## 1. Defect Tracking Process

1. **Log in Jira first:** Whenever a real defect is found (a failed CI run caused by a real bug, a wrong test, a broken rule, or an integration mismatch), create a Jira **Bug** issue in project `IHD` with steps to reproduce and the affected requirement (`SR-xx` / `NFR-xx`).
2. **Record in this file:** Add a row to the table below using one primary defect class: `requirement ambiguity`, `logic`, `boundary`, `integration`, `configuration`, or `concurrency`.
3. **Fix with TDD:** Reproduce the defect with a failing regression test (**Red**), fix the root cause (**Green**), refactor if needed, and update the row with the fix PR, CI run, and regression test name.

---

## 2. Defect Log

| ID | Status | Symptom | Discovery method | Affected behaviour | Root cause | Severity | Class | Corrective action | Regression test | Links (Jira bug, PR, CI run) |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **DEF-01** | Fixed | Calling `Ticket.StartWork(assignedTechnician)` on a `Closed` ticket moved its status back to `InProgress`. | Code review after Sprint 1 `IHD-29` (`PR #26`) and `IHD-38` (`PR #18`), then reproduced with a failing TDD test in CI. | Terminal `Closed` tickets could be reopened to `InProgress` through `StartWork`, violating `SR-20`. | `Ticket.StartWork` checked `EnsureAssignedTo(technician)` but omitted `EnsureNotClosed()`, which existed only in `Ticket.ChangeStatus`. | High | `logic` | Added `EnsureNotClosed()` at the start of `Ticket.StartWork` (`e32536e`, merged 11 Dec 2026). | `TicketStartWorkTests.ClosedTicket_StartWorkByAssignedTechnician_IsRejectedAndStaysClosed` | Jira: *(predates Bug process; related to [IHD-29](https://salihasumeyyecomert.atlassian.net/browse/IHD-29) / [IHD-38](https://salihasumeyyecomert.atlassian.net/browse/IHD-38))* · PR: [#31](https://github.com/sumeyyecomertt/it-helpdesk/pull/31) · Red CI: [#48651650136](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48651650136) · Green CI: [#48653147905](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48653147905) |
| **DEF-02** | Fixed | `PATCH /tickets/{id}/status` allows moving a `New` or `OnHold` ticket straight to `Resolved` (or `New` to `OnHold`), does not enforce caller role/holder permissions for `OnHold`/`Resolved`, does not state allowed next statuses in errors, and does not append to `Ticket.History`. | Sprint 2 traceability audit (`IHD-64`, `PR #63`) and code inspection of `Program.cs`, `TicketContracts.cs`, and `Ticket.cs`. | Status transition validation (`SR-18`, `SR-19`), holder/role checks (`SR-21`), and status history recording (`SR-31`) are bypassed via `PATCH /tickets/{id}/status` and `Ticket.ChangeStatus`. | `ChangeTicketStatusRequest` has no `Role` field and `Program.cs` routes `OnHold`/`Resolved` to the 1-argument `Ticket.ChangeStatus(status)` overload, skipping holder checks and `MoveTo` history logging; additionally, neither `ChangeStatus` overload validates allowed transitions (`SR-18`) or formats `SR-19` allowed-next-status errors. | High | `integration` | `Ticket` now allows only the listed transitions and names the allowed next statuses in the error; the API passes the logged-in user and role, so holder checks and history apply (`ac2c313`, merged 18 Dec 2026). | `TicketStatusTransitionTests`; `TicketEndpointsTests.PatchStatus_NewToResolved_IsRejectedWithAllowedNextStatusesAndStaysNew` | Jira bug: [IHD-91](https://salihasumeyyecomert.atlassian.net/browse/IHD-91) · Found in: [PR #63](https://github.com/sumeyyecomertt/it-helpdesk/pull/63) (`IHD-64`) · Fix PR: [#66](https://github.com/sumeyyecomertt/it-helpdesk/pull/66) · Red: [`9ccebc1`](https://github.com/sumeyyecomertt/it-helpdesk/commit/9ccebc1) · Green: [`ac2c313`](https://github.com/sumeyyecomertt/it-helpdesk/commit/ac2c313) |
| **DEF-03** | Fixed | Calling `Ticket.ChangeStatus(TicketStatus.Resolved, user, UserRole.ITManager)` on an `InProgress` ticket (held by a technician or escalated to the IT Manager under `SR-26`) throws `InvalidOperationException` and leaves status unchanged. | Sprint 2 traceability audit (`IHD-64`, `PR #63`) comparing `Ticket.cs` against `requirements.md` (`SR-21` v1.1) and `decision-table-status-change.md` (`R13`). | IT Manager cannot move an `InProgress` ticket to `Resolved`, violating `SR-21` and decision table rule `R13`. | `Ticket.EnsureHeldByItStaff` required `UserRole.Technician` and a matching `AssignedTechnician` for all three statuses (`InProgress`, `OnHold`, `Resolved`), following the narrower `IHD-53` Jira summary instead of `SR-21` v1.1. | Medium | `requirement ambiguity` | The IT Manager may move an `InProgress` ticket to `Resolved`; `InProgress` and `OnHold` remain limited to the holding technician (`ac2c313`, merged 18 Dec 2026). | `TicketHolderPermissionTests.HeldTicket_ItManagerMovesToResolved_ChangesStatusToResolvedAndRecordsHistory`; `TicketEndpointsTests.PatchStatus_InProgressToResolvedByItManager_MovesTicketToResolved` | Jira bug: [IHD-92](https://salihasumeyyecomert.atlassian.net/browse/IHD-92) · Found in: [PR #63](https://github.com/sumeyyecomertt/it-helpdesk/pull/63) (`IHD-64`) · Fix PR: [#66](https://github.com/sumeyyecomertt/it-helpdesk/pull/66) · Red: [`9ccebc1`](https://github.com/sumeyyecomertt/it-helpdesk/commit/9ccebc1) · Green: [`ac2c313`](https://github.com/sumeyyecomertt/it-helpdesk/commit/ac2c313) |
| **DEF-04** | Fixed | `POST /tickets/{id}/take` moves a `Closed` ticket without a holder back to `InProgress`. | Final document check against the code (`IHD-85`), then reproduced through the API. | `Closed` is not final for escalated tickets, violating `SR-20`; tickets that are not `New` can be taken (`SR-13`, `SR-18`). | `Ticket.Take` checked the role and the holder but not the status; escalation (`SR-26`) removes the holder, so the holder check passed. | High | `logic` | `Ticket.Take` now accepts only a `New` ticket (`b492c99`). | `TicketTakeTests.TicketWithoutHolder_NotNew_TakenByItStaff_IsRejectedAndUnchanged`; `TicketEndpointsTests.Take_ClosedTicketWithoutHolder_IsRejectedAndStaysClosed` | Jira bug: [IHD-93](https://salihasumeyyecomert.atlassian.net/browse/IHD-93) · Fix PR: [#90](https://github.com/sumeyyecomertt/it-helpdesk/pull/90) · Fix commit: [`b492c99`](https://github.com/sumeyyecomertt/it-helpdesk/commit/b492c99) |
| **DEF-05** | Fixed | `PATCH /tickets/{id}/status` with `Closed` closes a `Resolved` ticket for any logged-in user. | Final document check against the code (`IHD-85`), then reproduced through the API. | A user who does not own the ticket can close it, violating `SR-24` and decision table rule `R33`. | The endpoint called `Ticket.Close()` without the logged-in user and role, and the method checked only the status. The `Closed` path was added in `IHD-33` before login existed and was not updated in `IHD-72`. | High | `integration` | New `Ticket.Close(user, role)` accepts only the ticket's requester, and the endpoint now calls it (`b492c99`). | `TicketEndpointsTests.PatchStatus_ResolvedToClosedByAnotherUser_IsRejectedAndStaysResolved`; `TicketEndpointsTests.PatchStatus_ResolvedToClosedByItsRequester_IsClosed` | Jira bug: [IHD-94](https://salihasumeyyecomert.atlassian.net/browse/IHD-94) · Fix PR: [#90](https://github.com/sumeyyecomertt/it-helpdesk/pull/90) · Fix commit: [`b492c99`](https://github.com/sumeyyecomertt/it-helpdesk/commit/b492c99) |

---

## 3. Analysis of Three Significant Defects (IHD-83)

All three are real defects from the table above, not controlled exercises.

### DEF-01: a Closed ticket could be moved back to In Progress

- **Symptom:** `StartWork` by the assigned technician changed a `Closed` ticket to `InProgress`.
- **How it was found:** code review after `IHD-29` and `IHD-38`, then reproduced with a failing test.
- **Root cause:** the Closed check was in `ChangeStatus` but missing from `StartWork`, a second way to change the status.
- **Class and severity:** logic, High. `Closed` must be final (`SR-20`).
- **Fix:** `StartWork` now calls `EnsureNotClosed()` (PR #31).
- **Regression test:** `TicketStartWorkTests.ClosedTicket_StartWorkByAssignedTechnician_IsRejectedAndStaysClosed`.

### DEF-02: the status endpoint skipped the status rules

- **Symptom:** `PATCH /tickets/{id}/status` could move a `New` or `OnHold` ticket straight to `Resolved`, without holder checks or a history entry.
- **How it was found:** the Sprint 2 traceability audit (`IHD-64`) and code inspection.
- **Root cause:** the API called the short `ChangeStatus(status)` method, which did not check the holder or write history, and neither `ChangeStatus` method checked the allowed transitions.
- **Class and severity:** integration, High. The rules could be bypassed through the public API.
- **Fix:** allowed transitions are checked in `Ticket`, and the API passes the user and role (PR #66).
- **Regression tests:** `TicketStatusTransitionTests` and the `PatchStatus_*` tests in `TicketEndpointsTests`.

### DEF-03: the IT Manager could not resolve a ticket

- **Symptom:** moving an `InProgress` ticket to `Resolved` as IT Manager was rejected.
- **How it was found:** the same audit, by comparing `Ticket.cs` with `SR-21` v1.1 and decision table rule `R13`.
- **Root cause:** the code followed the shorter Jira summary of `IHD-53`, not the current requirement.
- **Class and severity:** requirement ambiguity, Medium. The ticket holder could still resolve it.
- **Fix:** the IT Manager may now resolve an `InProgress` ticket (PR #66).
- **Regression tests:** the IT Manager cases in `TicketHolderPermissionTests` and `TicketEndpointsTests`.

## 4. Lesson and Resulting Change

**Lesson:** tests for allowed actions are not enough. A rule about status is only protected when the forbidden moves are tested too, including through the API. DEF-01 and DEF-02 were both ways around a rule that the tests did not try.

**Resulting change in the tests (PR #66):** `TicketStatusTransitionTests` was added. It tries forbidden transitions from every status that can still change and checks that the ticket is not changed. `PatchStatus_*` tests check rejected moves through the API.

---

## 5. Excluded Non-Defect CI Failures (Verified)

The GitHub Actions history contains two other failed runs that were **intentional controlled exercises** to verify the CI pipeline rather than real defects:
- Run [#48335081211](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48335081211) (`IHD-14-ci-fail-demo`): controlled CI failure exercise (`IHD-14`).
- Run [#48343266992](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48343266992) (`IHD-21-test-results`): controlled failure to verify TRX test results publish on failed runs (`IHD-21`).