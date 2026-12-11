# Sprint 1 Review

| Item | Detail |
| --- | --- |
| Date | 4 December 2026, about 13:00–13:45 |
| Place | Campus (in person) |
| Facilitator | Saliha Sümeyye Cömert (Scrum Master) |
| Team | Saliha Sümeyye Cömert, Sema Erol (Product Owner), Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Client | Kemal Aydın, IT Manager |
| Jira task | IHD-36 |

## Sprint Goal

A requester can create a ticket and its status can be changed according to the defined rules. The repository, board and CI pipeline are working, and the first TDD cycles are recorded.

**Outcome: met.**

## Demonstration

Murad Maharramlı ran the API locally and showed it through Swagger:

1. `GET /health` returned `{"status": "ok"}`.
2. `POST /tickets` created a ticket with "what happened" and "where"; the ticket started with status New.
3. `PATCH /tickets/{id}/status` changed the ticket's status according to the rules.

## Completed in Sprint 1

- Project setup: Jira board, protected `main` branch, .NET solution, CI pipeline with readable test results.
- Planning: proposal, risk register, Definition of Done, product backlog with user stories.
- Requirements: client interview, document analysis, requirements table, scenarios, status rules, decision table, client requirements review, change log, traceability table.
- Models: use case, class and ticket state diagrams.
- Code: six TDD cycles (IHD-22, IHD-23, IHD-26, IHD-29, IHD-30, IHD-38), one by each team member, and the create ticket / change status API (IHD-33).

## Client feedback

- Overall, the client liked the increment.
- The client asked to see the system refuse an invalid action: closing a newly created ticket directly. The team tried it during the meeting: `PATCH /tickets/{id}/status` with `Closed` on a New ticket returned **400 Bad Request** with the message "Current status: New. Only a Resolved ticket can be closed." The ticket stayed New.


## Decisions and backlog changes

- No backlog changes.

## Unfinished work

None. All Sprint 1 tasks are Done.
