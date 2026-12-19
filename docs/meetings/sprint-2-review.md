# Sprint 2 Review

| Item | Detail |
| --- | --- |
| Date | 18 December 2026 |
| Place | Campus (in person) |
| Facilitator | Saliha Sümeyye Cömert (Scrum Master) |
| Team | Saliha Sümeyye Cömert, Sema Erol (Product Owner), Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Client | Kemal Aydın, IT Manager |
| Jira task | IHD-67 |

## Sprint Goal

IT staff can take tickets and requesters can confirm or reject a resolution; tickets are stored in a database, an approved requirement change is implemented with regression tests, and the system runs in a test environment through Docker.

**Outcome: met.** Every part of the goal is in `main`, covered by tests that pass in CI:

| Part of the goal | Delivered in | Evidence |
| --- | --- | --- |
| IT staff take a ticket (SR-13); simultaneous takes are handled (SR-14) | IHD-51, IHD-52 | `POST /tickets/{id}/take`; a second take returns 409 |
| Requester confirms or rejects a resolution (SR-23 – SR-26) | IHD-54, IHD-55 | `POST /tickets/{id}/answer` with `Confirm`, `NotSolved`, `NotTestedYet` |
| Tickets are stored in a database | IHD-50 | SQLite through EF Core, integration tests in `HelpDesk.Tests/Persistence` |
| Approved requirement change CR-02 with regression tests | IHD-61 | PRs #57 and #58; change log updated |
| System runs in a test environment through Docker | IHD-59 | `docker compose up`; the CI `deploy-test` job calls `/health` |

## Demonstration

The team showed the increment through Swagger on the Docker test environment:

1. A requester creates a ticket (`POST /tickets`); it starts as New.
2. A technician takes it (`POST /tickets/{id}/take`); it moves to In Progress and gets a holder. A second take is refused.
3. The holder moves it to Resolved (`PATCH /tickets/{id}/status` with the holder and role).
4. The requester answers "Not solved" (`POST /tickets/{id}/answer`); the ticket goes back to In Progress with the same holder.
5. After it is resolved again, the requester confirms; the ticket is Closed.
6. Invalid actions are refused with a clear message, for example closing a New ticket.
7. CR-02 (an Urgent ticket goes to the IT Manager on the 2nd "Not solved") was shown with its tests, because the API has no endpoint for setting the priority yet.

## Completed in Sprint 2

- **Code (TDD):** take a ticket (IHD-51), simultaneous takes (IHD-52), only the holder changes status (IHD-53), confirmation (IHD-54), reopening with a limit (IHD-55), status history (IHD-56), priority and type (IHD-57), requirement change CR-02 (IHD-61).
- **API:** take, answer, my tickets, held tickets and reassign endpoints with API acceptance tests (IHD-58).
- **Infrastructure:** database persistence (IHD-50), Docker test environment and CI deployment (IHD-59), code coverage in CI (IHD-60).
- **Documents:** Week 3 progress report (IHD-48), SRS version 1 (IHD-62), NFR-02 response time check (IHD-63), sequence diagrams and traceability (IHD-64), architecture description (IHD-65), defect log (IHD-66).
- **Process:** In Review column on the board (IHD-49).
- **Defects:** the traceability review (IHD-64) found two defects, logged as Jira bugs IHD-91 and IHD-92 (DEF-02, DEF-03 in the defect log) and fixed with TDD in PR #66.

## Client feedback

- The client watched the demonstration and reported no problems.
- The client asked for no changes to the backlog.

## Decisions and backlog changes

- IHD-91 and IHD-92 are fixed in PR #66; the defect log will be updated from Open to Fixed.
- No backlog changes.

## Unfinished work

None. All other Sprint 2 tasks are Done; IHD-67 is completed with these notes. No task is moved to Sprint 3.
