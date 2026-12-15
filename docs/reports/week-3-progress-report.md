# Week 3 Integrated Progress Report

| Item | Detail |
| --- | --- |
| Project | IT Help Desk and Service Request Workflow (Topic 4) |
| Method | Scrum, three two-week Sprints |
| Report written | 10 December 2026 |
| Author | Saliha Sümeyye Cömert (Scrum Master), reviewed by the team |
| Jira task | [IHD-48](https://salihasumeyyecomert.atlassian.net/browse/IHD-48) |
| Evidence index | [evidence-index.md](../evidence-index.md) |

## 1. Feasibility and scope

Sprint 1 met its Sprint Goal ([Sprint 1 Review](../meetings/sprint-1-review.md)). In Sprint 2, the core rule and persistence work is done; the integration, deployment and documentation tasks are still open.

| Sprint 2 task | Status |
| --- | --- |
| IHD-47 Backlog and Sprint 2 scope | Done |
| IHD-50 Database persistence (SQLite, EF Core) | Done |
| IHD-51 IT staff takes a New ticket | Done |
| IHD-52 Simultaneous take requests | Done |
| IHD-53 Only the ticket holder changes status | Done |
| IHD-54 Requester confirms a resolved ticket | Done |
| IHD-55 "Not solved" reopens a ticket | Done |
| IHD-49 Process improvement 1 | In review |
| IHD-56 – IHD-67 (status history, priority and type, API endpoints, Docker, coverage, requirement change, SRS, NFR check in Docker, diagrams, architecture, defect log, Sprint 2 Review) | Not started |

**Feasibility:** the requirements table holds 47 system requirements, more than the six-week window allows. The MVP stays at the five core capabilities in the [proposal](../proposal.md). Login with passwords (SR-01 – SR-03) and the simulated SMS (SR-22) are candidates for deferral; the Product Owner decides in Sprint 3 Planning (IHD-68).

## 2. Requirements and design

- Requirements table, baseline v1: 8 user requirements, 47 system requirements, 7 non-functional requirements ([requirements.md](../requirements/requirements.md)).
- Elicitation: client interview with Kemal Aydın, IT Manager ([interview notes](../elicitation/interview-notes.md)) and document analysis of university IT help desk pages ([document analysis](../elicitation/document-analysis.md)).
- Client requirements review: 24 issues with decisions ([requirements review](../../requirements_review_with_the_client.md)).
- Status rules, decision table and scenarios: [ticket-status-rules.md](../rules/ticket-status-rules.md), [decision table](../requirements/decision-table-status-change.md), [scenarios.md](../requirements/scenarios.md).
- Models: [use case](../diagrams/use-case.png), [class](../diagrams/class.png), [ticket state](../diagrams/ticket-state.png). Sequence diagrams (IHD-64) and the architecture description (IHD-65) follow in Sprint 2.
- Traceability: [traceability.md](../requirements/traceability.md).

## 3. Working increment

The API runs locally and stores tickets in a SQLite database (Entity Framework Core). Available through Swagger:

- `GET /health`, `POST /tickets` (rejects a missing "what happened" or "where"), `PATCH /tickets/{id}/status` (rejects invalid transitions, e.g. closing a New ticket returns 400 with "Only a Resolved ticket can be closed").

Implemented and tested in the core domain: taking a ticket, holder-only status changes, requester confirmation, "Not solved" with escalation to the IT Manager on the third answer, and protection against two simultaneous take requests. The API endpoints for these rules follow in IHD-58.

## 4. TDD and CI history

- Sprint 1: six Red–Green–Refactor cycles, one per team member (IHD-22, IHD-23, IHD-26, IHD-29, IHD-30, IHD-38).
- Sprint 2: IHD-51, IHD-52, IHD-53, IHD-54, IHD-55.
- Every change goes through a pull request with review; `main` is protected. [All pull requests](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr)
- GitHub Actions builds and runs all tests on every push and pull request and publishes readable test results. [CI run history](https://github.com/sumeyyecomertt/it-helpdesk/actions)

## 5. Initial measurable NFR check – NFR-02 (response time)

| Item | Detail |
| --- | --- |
| Date | 10 December 2026 |
| Environment | Laptop, Intel Core i5-10200H 2.40 GHz, 16 GB RAM, Windows, .NET 8, API run with `dotnet run`, SQLite database with seed data |
| Workload | 200 sequential `POST /tickets` requests from the same machine (PowerShell script) |
| Threshold | Answered within 500 ms |
| Result | **200 of 200 within 500 ms (100%)**; average 3.6 ms, 95th percentile 3.6 ms, maximum 112.6 ms (likely the first, warm-up request) |
| Conclusion | Threshold met under these conditions |

**Limitations:** only ticket creation was measured; requests were sequential and local. The full check in the Docker test environment, including status changes and a larger data set, follows in IHD-63.

## 6. Remaining scope forecast

- **Sprint 2 (until 18 December):** status history, priority and type, API endpoints, Docker and test deployment, coverage report, implementation of CR-02, SRS v1, NFR-02 in Docker, sequence diagrams, architecture, defect log, Sprint 2 Review and Retrospective.
- **Sprint 3 (18 December – 1 January):** overdue tickets and automatic closing, dashboard, simple web pages, acceptance tests, coverage and fault injection, recovery and rollback, independent setup, client acceptance, release v1.0.0, final report.
- **Main risk:** 12 Sprint 2 tasks are still open. If they slip, optional requirements (login, SMS) will be deferred instead of cutting the testing or CI work.

## 7. Approved requirement change – CR-02

| Item | Detail |
| --- | --- |
| Requested by | Kemal Aydın, IT Manager (client) |
| Date received | [4 December 2026] |
| Change | Urgent tickets escalate to the IT Manager on the second "Not solved" answer instead of the third. Normal tickets keep the existing rule. |
| Affected requirement | SR-26 (already implemented in IHD-55) |
| Decision | Approved; recorded in the [change log](../requirements/change-log.md) |
| Implementation | IHD-61: replace the affected IHD-55 test, add tests for Urgent and Normal tickets, run all tests as regression |

## 8. Process improvement

From the Sprint 1 Retrospective: an **In Review** column was added to the Jira board so tasks reach Done only after their pull request is merged ([process-improvements.md](../process-improvements.md)). The after-state is measured at the Sprint 2 Retrospective.

## Use of AI assistance

An AI assistant (Claude) was used to structure this report and to prepare the NFR measurement script. The measurement was run by the author; the figures are the actual output.
