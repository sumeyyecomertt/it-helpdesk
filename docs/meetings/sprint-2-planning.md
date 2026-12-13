# Sprint 2 Planning

| Item | Detail |
| --- | --- |
| Date | 4 December 2026, after the Sprint 1 Retrospective |
| Place | Campus (in person) |
| Facilitator | Saliha Sümeyye Cömert (Scrum Master) |
| Product Owner | Sema Erol |
| Team | Saliha Sümeyye Cömert, Sema Erol, Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Client | Kemal Aydın, IT Manager |
| Sprint | Sprint 2: 4 – 18 December 2026 (Sprint 3: 18 December 2026 – 1 January 2027) |
| Jira task | IHD-47 |

## Sprint Goal

An IT staff member can take a ticket, classify it and move it through the whole status workflow, and the requester can confirm it or report it as not solved. Tickets that nobody takes are escalated to the IT Manager by priority, every change is recorded in the ticket history, and the API runs in Docker.

## Scope decision (MVP)

The requirements table had 47 system requirements; with two Sprints left, not all of them fit (risk R1). Rule agreed with the client: **the MVP contains every Must requirement, plus SR-47 (made Must by the client in the requirements review, R18). Should and Could requirements are deferred.**

| Decision | Requirements |
| --- | --- |
| In the MVP | SR-01 – SR-36, SR-42, SR-46, SR-47, SR-48 (new, CR-02); NFR-01 – NFR-04 |
| Deferred (after Sprint 3) | SR-37 (automatic return from "waiting for user"), SR-38 (requester cancels), SR-39 (release to the pool), SR-40 (direct closing by the manager), SR-41 (deputy), SR-43 (On Hold > 5 days alert), SR-44 (reminder before automatic closing), SR-45 (linked tickets); NFR-05, NFR-06, NFR-07 |
| Partly deferred | SR-05: photo upload (file attachments were already out of scope in the proposal). SR-30: holiday editing screen; the 2026–2027 public holidays are pre-loaded (R9). |

Effects on MVP requirements: SR-17 keeps the Cancelled status, but nothing moves a ticket to it yet; SR-18 has no direct closing by the IT Manager; SR-42 notifies only the IT Manager; the flagged section of the dashboard shows only tickets flagged by SR-26 and escalated by SR-48. The deferred rows are marked in `docs/requirements/requirements.md` (version 1.2) and in `docs/requirements/change-log.md` (CR-01).

## Requirement change request (CR-02)

The client asked for a **priority-based escalation policy**: an overdue warning alone can be missed, so a ticket that nobody takes must reach the IT Manager. Agreed rule (new SR-48): if a ticket is still New after 60 working minutes (Urgent) or 8 working hours (Normal), it is flagged for the IT Manager, the IT Manager gets a simulated SMS for Urgent tickets, and the escalation is recorded in the history. The priority does not change (client, Q14). **Decision: Approved.** Recorded as CR-02 in the change log; implementation in IHD-61.

Also confirmed by the Product Owner for this Sprint: taking a ticket moves it to In Progress (R6) and the ticket number is a short sequential number (R3).

## Sprint plan

| Sprint | Focus | Requirements |
| --- | --- | --- |
| Sprint 2 | Ticket workflow end to end in the API; escalation | SR-05 – SR-08, SR-11 – SR-26, SR-28 – SR-31, SR-36, SR-48; Docker image |
| Sprint 3 | Login, deadlines, dashboard, reports, release | SR-01 – SR-04, SR-09, SR-10, SR-27, SR-33 – SR-35, SR-42, SR-46, SR-47; NFR-01 – NFR-04 |

## Sprint 2 backlog (in order)

Every item has acceptance criteria in Jira.

| # | Item | Requirements | Owner |
| --- | --- | --- | --- |
| 1 | Complete status model and transition rules | SR-17 – SR-20 | Murad Maharramlı |
| 2 | Take a ticket: one holder, moves to In Progress, second take rejected | SR-13, SR-14 | Elif Sude Yılmaz |
| 3 | Holder moves a ticket to On Hold (with reason), back to In Progress and to Resolved | SR-21, SR-36 | Elif Özkanat |
| 4 | Requester answers a Resolved ticket (Confirm, Not solved, Not tested yet; third "Not solved" goes to the IT Manager) | SR-23 – SR-26, SR-28 | Saliha Sümeyye Cömert |
| 5 | Ticket history of status, priority, type and holder changes | SR-31 | Murad Maharramlı |
| 6 | Create ticket with all fields, short sequential number and priority rules | SR-05 – SR-08 | Naciye Nur Akkuş |
| 7 | Priority and type set by IT staff (reason when Urgent is lowered) | SR-11, SR-12 | Naciye Nur Akkuş |
| 8 | IT Manager assigns and reassigns; IT staff list their tickets | SR-15, SR-16 | Sema Erol |
| 9 | Simulated SMS when a ticket is Resolved | SR-22 | Elif Sude Yılmaz |
| 10 | Docker image with health check (Definition of Done, from Sprint 2) | NFR-04 | Elif Özkanat |
| 11 | In Review column on the Jira board (Retrospective action A1) | – | Saliha Sümeyye Cömert |
| 12 | Working-time calculation and overdue tickets | SR-29, SR-30, SR-32 | Sema Erol |
| 13 | Priority-based escalation (IHD-61) | SR-48 | Owner in IHD-61 |

Items 1–4 are the minimum for the Sprint Goal. Item 13 needs item 12. Items 9–11 are the first to move to Sprint 3 if time runs out. To avoid the merge conflicts seen in Sprint 1, items 1–5 are merged into `main` in this order and each pull request is kept small.

## Product backlog

The Jira backlog is ordered as: Sprint 2 items above, then the Sprint 3 items in the table above, then the deferred requirements. The deferred requirements carry the label `deferred` in Jira.
