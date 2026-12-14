# Sprint 2 Planning

| Item | Detail |
| --- | --- |
| Date | 4 December 2026, after the Sprint 1 Retrospective |
| Place | Campus (in person) |
| Facilitator | Saliha Sümeyye Cömert (Scrum Master) |
| Product Owner | Sema Erol |
| Team | Saliha Sümeyye Cömert, Sema Erol, Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Client | Kemal Aydın, IT Manager |
| Sprint | IHD Sprint 2: 4 – 18 December 2026 (IHD Sprint 3: 18 December 2026 – 1 January 2027) |
| Jira task | IHD-47 |

## Sprint Goal

IT staff can take tickets and requesters can confirm or reject a resolution; tickets are stored in a database, an approved requirement change is implemented with regression tests, and the system runs in a test environment through Docker.

## Scope decision (MVP)

The requirements table has 47 system requirements; with two Sprints left, not all of them fit (risk R1). Rule agreed with the client: **the MVP contains every Must requirement, plus SR-47 (made Must by the client in the requirements review, R18). Should and Could requirements are deferred.**

| Decision | Requirements |
| --- | --- |
| In the MVP | SR-01 – SR-36, SR-42, SR-46, SR-47; NFR-01 – NFR-04 |
| Deferred (after Sprint 3) | SR-37 (automatic return from "waiting for user"), SR-38 (requester cancels), SR-39 (release to the pool), SR-40 (direct closing by the manager), SR-41 (deputy), SR-43 (On Hold > 5 days alert), SR-44 (reminder before automatic closing), SR-45 (linked tickets); NFR-05, NFR-06, NFR-07 |
| Partly deferred | SR-05: photo upload (file attachments were already out of scope in the proposal). SR-30: holiday editing screen; the 2026–2027 public holidays are pre-loaded (R9). |

Effects on MVP requirements: SR-17 keeps the Cancelled status, but nothing moves a ticket to it yet; SR-18 has no direct closing by the IT Manager; SR-42 notifies only the IT Manager; the flagged section of the dashboard shows only tickets flagged by SR-26. The deferred rows are marked in `docs/requirements/requirements.md` (version 1.2) and in `docs/requirements/change-log.md` (CR-01). Sprint 3 Planning (IHD-68) checks again whether login (SR-01 – SR-03) and the simulated SMS (SR-22) stay in scope.

## Requirement change request (CR-02)

The client asked for a **priority-based escalation policy** for reopened tickets: an Urgent ticket that comes back "Not solved" twice goes to the IT Manager on the 2nd answer; a Normal ticket keeps the current rule (3rd answer). This changes SR-26, which is implemented in Sprint 2 (IHD-55). **Decision: Approved.** Recorded as CR-02 in the change log; the requirement, its acceptance criteria and the tests are changed in IHD-61.

## Sprint 2 backlog (in order)

Every task has acceptance criteria in Jira.

| Order | Jira | Task | Requirements | Owner |
| --- | --- | --- | --- | --- |
| 1 | IHD-47 | Refine backlog and agree Sprint 2 scope | – | Sema Erol |
| 2 | IHD-49 | Apply Sprint 1 retrospective improvement | – | Saliha Sümeyye Cömert |
| 3 | IHD-51 | TDD: IT staff takes a New ticket | SR-13 | Elif Sude Yılmaz |
| 4 | IHD-50 | Add database persistence with integration tests | – | Elif Özkanat |
| 5 | IHD-53 | TDD: only the ticket holder changes status | SR-21 | Murad Maharramlı |
| 6 | IHD-52 | Handle simultaneous take requests | SR-14 | Elif Sude Yılmaz |
| 7 | IHD-54 | TDD: requester confirms a resolved ticket | SR-23, SR-24, SR-28 | Sema Erol |
| 8 | IHD-48 | Write Week 3 integrated progress report | – | Saliha Sümeyye Cömert |
| 9 | IHD-55 | TDD: "Not solved" reopens a ticket with a limit | SR-25, SR-26 | Naciye Nur Akkuş |
| 10 | IHD-56 | TDD: record status history | SR-31 | Saliha Sümeyye Cömert |
| 11 | IHD-57 | TDD: priority and type set by IT staff | SR-07, SR-11, SR-12 | Murad Maharramlı |
| 12 | IHD-60 | Add code coverage report to CI | – | Elif Özkanat |
| 13 | IHD-58 | API endpoints for take, answer, list and reassign | SR-09, SR-10, SR-15, SR-16 | Sema Erol |
| 14 | IHD-59 | Package with Docker and deploy to a test environment | NFR-04 | Elif Özkanat |
| 15 | IHD-61 | Process the approved requirement change | SR-26 (CR-02) | Sema Erol |
| 16 | IHD-62 | Write SRS version 1 | – | Naciye Nur Akkuş |
| 17 | IHD-63 | First NFR check: response time | NFR-02 | Naciye Nur Akkuş |
| 18 | IHD-64 | Draw two sequence diagrams and update traceability | – | Elif Sude Yılmaz |
| 19 | IHD-65 | Write architecture description | – | Murad Maharramlı |
| 20 | IHD-66 | Start defect log | – | Murad Maharramlı |
| 21 | IHD-67 | Facilitate Sprint 2 Review and Retrospective | – | Saliha Sümeyye Cömert |

The order follows the dependencies in Jira: IHD-51 and IHD-50 come first because most other tasks build on them. To avoid the merge conflicts seen in Sprint 1, changes to `Ticket.cs` are kept small and merged in this order.

## Product backlog

After Sprint 2: the Sprint 3 tasks (IHD-68 – IHD-90), then the user stories (IHD-41 – IHD-46). The deferred requirements are not planned in any Sprint; they are listed above and marked in the requirements file.
