# Defect Log – IT Help Desk

| Item | Detail |
| --- | --- |
| Project | IT Help Desk and Service Request Workflow (Aydın Lojistik A.Ş.) |
| Jira task | [IHD-66](https://salihasumeyyecomert.atlassian.net/browse/IHD-66) |
| Owner | Murad Maharramlı (maintained with the whole team) |
| Reviewer | Saliha Sümeyye Cömert |
| Last updated | 17 December 2026 (Sprint 2) |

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
| **DEF-02** | Open | `PATCH /tickets/{id}/status` allows moving a `New` or `OnHold` ticket straight to `Resolved` (or `New` to `OnHold`), does not enforce caller role/holder permissions for `OnHold`/`Resolved`, does not state allowed next statuses in errors, and does not append to `Ticket.History`. | Sprint 2 traceability audit (`IHD-64`, `PR #63`) and code inspection of `Program.cs`, `TicketContracts.cs`, and `Ticket.cs`. | Status transition validation (`SR-18`, `SR-19`), holder/role checks (`SR-21`), and status history recording (`SR-31`) are bypassed via `PATCH /tickets/{id}/status` and `Ticket.ChangeStatus`. | `ChangeTicketStatusRequest` has no `Role` field and `Program.cs` routes `OnHold`/`Resolved` to the 1-argument `Ticket.ChangeStatus(status)` overload, skipping holder checks and `MoveTo` history logging; additionally, neither `ChangeStatus` overload validates allowed transitions (`SR-18`) or formats `SR-19` allowed-next-status errors. | High | `integration` | **Planned (TDD fix PR):** Enforce allowed transitions and `SR-19` error messages in both `Ticket.ChangeStatus` overloads and `StartWork`; add optional `Role` to `ChangeTicketStatusRequest` and require `Role` on `OnHold`/`Resolved` via the 3-argument `ChangeStatus`; update `TicketEndpointsTests.CreateResolvedTicket` to pass holder + role; document temporary role-less `New -> InProgress` fallback until login (`IHD-72`). | *Pending fix PR* (planned: `TicketStatusTransitionTests.*` + API tests in `TicketEndpointsTests`) | Jira bug: [IHD-91](https://salihasumeyyecomert.atlassian.net/browse/IHD-91) · Found in: [PR #63](https://github.com/sumeyyecomertt/it-helpdesk/pull/63) (`IHD-64`) · Fix PR / CI run: *Pending* |
| **DEF-03** | Open | Calling `Ticket.ChangeStatus(TicketStatus.Resolved, user, UserRole.ITManager)` on an `InProgress` ticket (held by a technician or escalated to the IT Manager under `SR-26`) throws `InvalidOperationException` and leaves status unchanged. | Sprint 2 traceability audit (`IHD-64`, `PR #63`) comparing `Ticket.cs` against `requirements.md` (`SR-21` v1.1) and `decision-table-status-change.md` (`R13`). | IT Manager cannot move an `InProgress` ticket to `Resolved`, violating `SR-21` and decision table rule `R13`. | `Ticket.EnsureHeldByItStaff` required `UserRole.Technician` and a matching `AssignedTechnician` for all three statuses (`InProgress`, `OnHold`, `Resolved`), following the narrower `IHD-53` Jira summary instead of `SR-21` v1.1. | Medium | `requirement ambiguity` | **Planned (TDD fix PR):** Permit `UserRole.ITManager` to move an `InProgress` ticket to `Resolved` while keeping `InProgress` and `OnHold` restricted to the holding `Technician` (`R12`, `R22`). | *Pending fix PR* (planned: `TicketHolderPermissionTests` IT Manager resolve cases + `TicketEndpointsTests.PatchStatus_ResolvedByItManager_MovesTicketToResolved`) | Jira bug: [IHD-92](https://salihasumeyyecomert.atlassian.net/browse/IHD-92) · Found in: [PR #63](https://github.com/sumeyyecomertt/it-helpdesk/pull/63) (`IHD-64`) · Fix PR / CI run: *Pending* |

---

## 3. Excluded Non-Defect CI Failures (Verified)

The GitHub Actions history contains two other failed runs that were **intentional controlled exercises** to verify the CI pipeline rather than real defects:
- Run [#48335081211](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48335081211) (`IHD-14-ci-fail-demo`): controlled CI failure exercise (`IHD-14`).
- Run [#48343266992](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48343266992) (`IHD-21-test-results`): controlled failure to verify TRX test results publish on failed runs (`IHD-21`).