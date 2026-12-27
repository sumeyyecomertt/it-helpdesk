# Failed CI pipeline and its fix – IT Help Desk

Jira: [IHD-78](https://salihasumeyyecomert.atlassian.net/browse/IHD-78) · Author: Elif Özkanat · Reviewer: Murad Maharramlı

This document records one failed CI run, its cause, the commit and pull request that fixed it, and the green runs after the fix. Times are Istanbul time (UTC+3).

## Is the failure genuine or controlled?

**Genuine defect, red run produced on purpose (TDD).** The failing test exposed a real bug in code that was already merged into `main`: `Ticket.StartWork` let a `Closed` ticket move back to `In Progress`, which breaks SR-20. A team member found the bug in code review. The red commit was pushed on purpose, before the fix, to show the bug in CI (Red step of Red–Green–Refactor). It was not an accidental pipeline break, and it happened on a feature branch, never on `main`.

The same defect is recorded as **DEF-01** in the [defect log](../defect-log.md).

## The failed run

| | |
| --- | --- |
| Run | [CI #65 – run 48651650136](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48651650136) |
| Result | ❌ Failure – job `build`, step **Test** (exit code 1) |
| Branch | `IHD-29-fix-closed-start-work` (feature branch) |
| Commit | [`d15abd3`](https://github.com/sumeyyecomertt/it-helpdesk/commit/d15abd378fcb926336929007576168fa3adcdb5e) – "IHD-29 fix: red - closed ticket must not move to In Progress via StartWork" |
| Time | 11 Dec 2026, 00:28 |
| Failing test | `TicketStartWorkTests.ClosedTicket_StartWorkByAssignedTechnician_IsRejectedAndStaysClosed` |
| Test result | 1 failed, 16 passed, 17 total |

Test output (the same commit run again locally with `dotnet test`, 27 Dec 2026):

```text
HelpDesk.Tests.Tickets.TicketStartWorkTests.ClosedTicket_StartWorkByAssignedTechnician_IsRejectedAndStaysClosed [FAIL]
  Assert.IsType() Failure: Value is null
  Expected: typeof(System.InvalidOperationException)
  Actual:   null
Failed!  - Failed: 1, Passed: 16, Skipped: 0, Total: 17
```

The test takes a ticket through Assign → StartWork → Resolved → Close and then calls `StartWork` again. It expects an `InvalidOperationException`; no exception was thrown, so the Closed ticket was moved back to In Progress.

## Cause

`Ticket.StartWork` checked only that the caller was the assigned technician (`EnsureAssignedTo`). It did not check the ticket status. The guard `EnsureNotClosed()` existed in `Ticket.ChangeStatus`, but `StartWork` did not call it. A Closed ticket could therefore be reopened to In Progress, against SR-20 ("a Closed ticket shall not be changed") and the IHD-38 rule.

## Fix

| | |
| --- | --- |
| Fixing commit | [`e32536e`](https://github.com/sumeyyecomertt/it-helpdesk/commit/e32536e) – "IHD-29 fix: green – StartWork rejects a Closed ticket" |
| Change | One line in `HelpDesk.Core/Tickets/Ticket.cs`: `EnsureNotClosed();` at the start of `StartWork` |
| Pull request | [#31 – IHD-29 fix closed start work](https://github.com/sumeyyecomertt/it-helpdesk/pull/31), opened by Elif Özkanat, approved by Murad Maharramlı (`sas5188`) on 11 Dec 2026 01:50, merged on 11 Dec 2026 14:13 |
| Refactor | None needed; the fix reuses the existing guard. |

## Green runs after the fix

| Run | Event | Commit | Result |
| --- | --- | --- | --- |
| [CI #68 – run 48652478145](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48652478145) | push to `IHD-29-fix-closed-start-work`, 11 Dec 00:32 | `e32536e` | ✅ Success – 17 passed, 0 failed |
| [CI #69 – run 48653147905](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48653147905) | pull request #31, 11 Dec 00:35 | `e32536e` | ✅ Success |
| [CI #72 – run 48771098273](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48771098273) | push to `main` after the merge, 11 Dec 14:13 | `8cfe7c5` (merge of #31) | ✅ Success |

Timeline: red run 00:28 → fix pushed 00:32 → green run 00:32 → PR green 00:35 → approved 01:50 → merged and `main` green 14:13.

## All failed runs in the Actions history

On 27 Dec 2026 the Actions history had **254 runs: 249 successful and 5 failed**. Every failed run was on a feature branch; **`main` has never had a red run**. None of the five was an accidental break; each failure was intended and is labelled below.

| Run | Branch | Kind | What happened afterwards |
| --- | --- | --- | --- |
| [#4](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48335081211) | `IHD-14-ci-fail-demo` | Controlled CI exercise (IHD-14): a test made to fail on purpose to show that CI turns red | Branch kept as evidence, never merged |
| [#6](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48343266992) | `IHD-21-test-results` | Controlled CI exercise (IHD-21): shows that test results are published on a failed run | Reverted in `13e9ee5`, green run [#7](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48345157799) |
| **[#65](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/48651650136)** | `IHD-29-fix-closed-start-work` | **TDD red for a real defect (DEF-01) – documented above** | Fixed in `e32536e`, PR #31 |
| [#202](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/50198315597) | `IHD-91-92-status-transitions-and-manager-resolve` | TDD red for defect DEF-02 (IHD-91, IHD-92) | Fixed in `ac2c313`, merged in PR [#66](https://github.com/sumeyyecomertt/it-helpdesk/pull/66) |
| [#250](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/52011521685) | `IHD-77-fault-injection-experiment` | Controlled fault injection (IHD-77): reopen limit changed from 2 to 3 to check that the tests catch it | Not merged; used for the IHD-77 fault-injection check |

Run #65 is the example documented in this file because it is the one where CI caught a real bug in merged code, with a clear fix and green runs after it.

## How this was checked

- Run list, jobs and steps: GitHub Actions API for `sumeyyecomertt/it-helpdesk` (27 Dec 2026).
- Failing test and message: commits `d15abd3` (1 failed) and `e32536e` (17 passed) run again locally with `dotnet test`.
- Pull request, approval and merge times: GitHub API for PR #31.
