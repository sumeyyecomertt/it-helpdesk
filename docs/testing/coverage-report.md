# Code Coverage Report – HelpDesk.Core

| Item | Detail |
|---|---|
| Jira task | IHD-76 – Check coverage and add tests for untested rules |
| Owner | Naciye Nur Akkuş |
| Reviewer | Sema Erol |
| Measured by | CI (`.github/workflows/ci.yml`, step "Test" with `--collect:"XPlat Code Coverage"`), set up in IHD-60 |
| Project target | At least 80% line coverage of `HelpDesk.Core` ([README – Code coverage](../../README.md#code-coverage)) |

## 1. Scope

- **Measured:** the `HelpDesk.Core` assembly only: tickets and status rules, business calendar, dashboard numbers, simulated SMS and company email check. This is where the business rules are.
- **Not measured:** `HelpDesk.Api` (endpoints, database, web pages) and `HelpDesk.Tests`. The API is checked by the integration and acceptance tests (IHD-50, IHD-75), but it is not part of the coverage number.
- **Kind of coverage:** line coverage is the project measure. Branch coverage is reported as extra information.
- **Tool:** coverlet (`coverlet.collector` 6.0.0) writes Cobertura files; `.github/scripts/coverage_summary.py` writes the summary on the run page; ReportGenerator 5.3.11 builds the HTML report (artifact **coverage-report**).

## 2. Exclusions

Defined in [`coverlet.runsettings`](../../coverlet.runsettings):

| Exclusion | Why |
|---|---|
| Assemblies other than `HelpDesk.Core` (`<Include>[HelpDesk.Core]*</Include>`) | Scope above |
| Code marked `GeneratedCodeAttribute` or `CompilerGeneratedAttribute` | Code written by the compiler, not by the team |
| Code marked `[ExcludeFromCodeCoverage]` | No code in `HelpDesk.Core` uses this attribute |

**No exclusion was added in this task.** The number was not raised by leaving code out.

## 3. Result before this task (main)

CI run on `main` after PR #77, 25 December 2026, 14:56 UTC: commit [`db91ddb`](https://github.com/sumeyyecomertt/it-helpdesk/commit/db91ddb) (its CI run and coverage summary open from the green check on the commit page).

| | Covered | Total | Coverage |
|---|---|---|---|
| **Lines** | 320 | 326 | **98.2%** |
| Branches | 145 | 152 | 95.3% |

| File | Line coverage | Covered / lines |
|---|---|---|
| `Calendar/BusinessCalendar.cs` | 100.0% | 49 / 49 |
| `Dashboard/DashboardSummary.cs` | 100.0% | 32 / 32 |
| `Notifications/SimulatedSmsService.cs` | 100.0% | 9 / 9 |
| `Notifications/SmsMessage.cs` | 100.0% | 1 / 1 |
| `Tickets/StatusChange.cs` | 100.0% | 5 / 5 |
| `Tickets/Ticket.cs` | 97.3% | 215 / 221 |
| `Users/CompanyEmail.cs` | 100.0% | 9 / 9 |

The run summary shows 98.2% and the HTML report shows 98.1% for the same 320 of 326 lines (98.16%): the summary rounds, ReportGenerator cuts the decimal.

**No file was below 80%,** so no test was needed to reach the target. The uncovered lines were still checked one by one.

## 4. Uncovered lines and what was done

All 6 uncovered lines were in `Tickets/Ticket.cs`:

| Lines | Code | Rule? | Action |
|---|---|---|---|
| 486–487 | `EnsureResolvedBeforeAnswer`: throws "Only a Resolved ticket can be answered." | **Yes** – SR-23: the requester may answer only a Resolved ticket. No test answered a ticket that was New, In Progress or On Hold. | **Tested.** `TicketNotResolved_AnsweredByItsRequester_IsRejectedAndUnchanged` (3 cases): the answer is rejected, the exact message states the current status, status and reopen count do not change. |
| 397 | `FormatStatus`: `TicketStatus.Closed => "Closed"` | **Yes** – SR-19: the status names in messages. `FormatStatus` is public; the name "Closed" was never checked. | **Tested.** `FormatStatus_ReturnsTheNameShownToUsers` (5 cases, one per status). |
| 398 | `FormatStatus`: `_ => status.ToString()` | No – fallback for a value that is not a defined `TicketStatus`. | **Not tested.** It can only be reached by casting an undefined number to the enum; a test would check the language, not a rule. |
| 407 | `AllowedNextStatuses`: `TicketStatus.Closed => "none"` | No – unreachable today: every method that builds this message calls `EnsureNotClosed()` first, which rejects a Closed ticket with its own message. | **Not tested.** Kept as a safe default; see note below. |
| 408 | `AllowedNextStatuses`: `_ => "none"` | No – fallback for an undefined enum value. | **Not tested.** Same reason as line 398. |

New tests: [`HelpDesk.Tests/Tickets/TicketCoverageGapTests.cs`](../../HelpDesk.Tests/Tickets/TicketCoverageGapTests.cs), 8 test cases, each with assertions on the outcome.

## 5. Result after this task

CI run of the IHD-76 pull request: **[actions/runs/51805598979](https://github.com/sumeyyecomertt/it-helpdesk/actions/runs/51805598979)**

| | Covered | Total | Coverage |
|---|---|---|---|
| **Lines** | 323 | 326 | **99.1%** (was 98.2%) |

| File | Line coverage | Covered / lines |
|---|---|---|
| `Calendar/BusinessCalendar.cs` | 100.0% | 49 / 49 |
| `Dashboard/DashboardSummary.cs` | 100.0% | 32 / 32 |
| `Notifications/SimulatedSmsService.cs` | 100.0% | 9 / 9 |
| `Notifications/SmsMessage.cs` | 100.0% | 1 / 1 |
| `Tickets/StatusChange.cs` | 100.0% | 5 / 5 |
| `Tickets/Ticket.cs` | 98.6% | 218 / 221 (was 215 / 221) |
| `Users/CompanyEmail.cs` | 100.0% | 9 / 9 |

As expected, the 3 lines with a rule (397, 486, 487) are now covered. Branch coverage for this run is in the **coverage-report** artifact of the run.

## 6. Lower-covered parts and why

- **`Tickets/Ticket.cs`** is the only file below 100%. The 3 lines still uncovered are `switch` fallbacks (lines 398, 408) and one branch that the current rules make unreachable (line 407). None of them is a business rule, so no test was forced.
- **Note for the team:** line 407 could be removed, but changing production code only to raise the number is not part of this task. It is left as a safe default.
- **Branch coverage** is lower than line coverage because some lines hold several conditions; for example `RequiresHolderPermission` (line 361) and `FormatStatus` have branches for each status. The partly covered branches are the same fallbacks as above.
- **Outside the scope:** `HelpDesk.Api` has no coverage number. Its behaviour is checked by the endpoint and acceptance tests, not by this report.
