# Sprint 3 Planning

| Item | Detail |
| --- | --- |
| Date | 18 December 2026, after the Sprint 2 Retrospective |
| Place | Campus (in person) |
| Facilitator | Saliha Sümeyye Cömert (Scrum Master) |
| Product Owner | Sema Erol |
| Team | Saliha Sümeyye Cömert, Sema Erol, Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Client | Kemal Aydın, IT Manager |
| Sprint | IHD Sprint 3: 18 December 2026 – 1 January 2027 (last Sprint) |
| Jira task | IHD-68 |

## Sprint Goal

Requesters, IT staff and the IT Manager log in with their own role and use simple web pages to create, take, resolve and answer tickets; overdue tickets and automatic closing follow business hours, requesters get a simulated SMS when a ticket is resolved, the IT Manager sees the service dashboard, and release v1.0.0 is accepted by the client, backed by automated acceptance tests, 80% core coverage and the NFR checks.

## Unfinished Sprint 2 work

None. All 22 Sprint 2 tasks are Done, including the two defects found in the traceability review (IHD-91, IHD-92, fixed in PR #66). No task is moved into Sprint 3 (see [sprint-2-review.md](sprint-2-review.md)).

## Scope decisions

Sprint 2 Planning fixed the MVP (CR-01): every Must requirement plus SR-47. This planning checked again the two items that were left open there.

| Item | Decision | Reason |
| --- | --- | --- |
| Login and roles (SR-01 – SR-03, NFR-03), IHD-72 | **Stays in scope** | All three are Must. Every permission rule (SR-21, SR-26) still depends on a temporary user header, and SR-03 roles, NFR-03 and the requester's name and phone (Q3) cannot be shown without login. NFR-01 also needs a requester who is logged in on a phone. |
| Simulated SMS (SR-22), IHD-71 | **Stays in scope** | Must, and small: an interface in Core and a fake service that stores messages; no real SMS is sent. It answers the client's main complaint that requesters are not told when the work is done (Q1). |

Fallback: if IHD-72 is not merged by 26 December, login is limited to the three roles with seeded synthetic users, and registration with the domain rule (SR-02) is proposed to the client for deferral as a change request.

No other requirement is added or deferred. The deferred list from CR-01 is unchanged.

## Rules confirmed with the client

Risk R5 says the rules SR-26, SR-29 and SR-30 must be confirmed before they are implemented. They were checked with the client:

| Requirement | Rule | Result |
| --- | --- | --- |
| SR-26 | A Normal ticket goes to the IT Manager on the 3rd "Not solved", an Urgent ticket on the 2nd (CR-02). | Confirmed as implemented in IHD-55 and IHD-61 (requirements version 1.3). No change. |
| SR-29 | A New ticket is overdue if it is not In Progress within 30 working minutes (Urgent) or 4 working hours (Normal); time starts at the next working day for tickets created outside working hours. | Confirmed as written. Implemented in IHD-69. |
| SR-30 | Business days Monday – Friday, working hours 08:30 – 17:30 without a lunch break deduction, public holidays not counted. | Confirmed as written. The 2026–2027 public holidays stay pre-loaded; the holiday editing screen stays deferred (CR-01). Half-day holiday eves (open question O2, "nice to have" for the client) are not handled in this version. |

SR-29 and SR-30 change from Proposed to Approved in `docs/requirements/requirements.md` as part of IHD-85 (final update of SRS, UML and traceability).

## Open points

The check of the MVP against the Sprint 3 tasks found four Must requirements that are not yet implemented and have no Sprint 3 task:

| Requirement | Proposal | Owner |
| --- | --- | --- |
| SR-46 (On Hold time not counted) | Add to IHD-69, because it changes the same working-time calculation. | Naciye Nur Akkuş |
| SR-42 (notify on overdue, on-screen until the channel is decided) | Add to IHD-73 as an on-screen list for the IT Manager. | Murad Maharramlı |
| SR-36 (reason required for On Hold) | New small TDD task. | Product Owner to assign |
| SR-47 (management numbers for a chosen period) | Add to IHD-73 if time allows; otherwise ask the client to defer it with a change request. | Sema Erol |

The Product Owner confirms these with the team by 22 December and updates the Jira tasks.

## Sprint 3 backlog (in order)

Every task has acceptance criteria in Jira.

| Order | Jira | Task | Requirements | Owner | Due |
| --- | --- | --- | --- | --- | --- |
| 1 | IHD-68 | Agree Sprint 3 scope and release plan | – | Sema Erol | 19 Dec |
| 2 | IHD-69 | TDD: overdue tickets with business hours | SR-29, SR-30 | Naciye Nur Akkuş | 22 Dec |
| 3 | IHD-70 | TDD: automatic closing after 2 business days | SR-27 | Elif Sude Yılmaz | 22 Dec |
| 4 | IHD-71 | Simulated SMS when a ticket is resolved | SR-22 | Sema Erol | 22 Dec |
| 5 | IHD-72 | Login and roles with hashed passwords | SR-01 – SR-03, NFR-03 | Elif Özkanat | 24 Dec |
| 6 | IHD-73 | Service dashboard | SR-33 – SR-35 | Murad Maharramlı | 24 Dec |
| 7 | IHD-74 | Simple web pages for requesters and IT staff | SR-04 | Saliha Sümeyye Cömert | 26 Dec |
| 8 | IHD-75 | Automated acceptance tests for three scenarios | S1 – S3 | Elif Sude Yılmaz | 26 Dec |
| 9 | IHD-76 | Reach and report 80% core coverage | – | Naciye Nur Akkuş | 27 Dec |
| 10 | IHD-77 | Controlled fault-injection check | – | Murad Maharramlı | 27 Dec |
| 11 | IHD-78 | Document a failed pipeline and its fix | – | Elif Özkanat | 27 Dec |
| 12 | IHD-79 | NFR check: usability | NFR-01 | Sema Erol | 28 Dec |
| 13 | IHD-80 | NFR check: final response time | NFR-02 | Naciye Nur Akkuş | 28 Dec |
| 14 | IHD-81 | Deployment recovery and rollback rehearsal | – | Elif Özkanat | 29 Dec |
| 15 | IHD-82 | Independent setup attempt | NFR-04 | Murad Maharramlı | 29 Dec |
| 16 | IHD-83 | Analyse three significant defects | – | Murad Maharramlı | 29 Dec |
| 17 | IHD-84 | Apply second process improvement (A2) | – | Saliha Sümeyye Cömert | 29 Dec |
| 18 | IHD-85 | Final update of SRS, UML and traceability | – | Elif Sude Yılmaz | 30 Dec |
| 19 | IHD-86 | Client acceptance session | – | Sema Erol | 30 Dec |
| 20 | IHD-87 | Publish release v1.0.0 | – | Elif Özkanat | 31 Dec |
| 21 | IHD-88 | Final evidence index and final report | – | Saliha Sümeyye Cömert | 31 Dec |
| 22 | IHD-89 | Demo rehearsal and individual defense preparation | – | Saliha Sümeyye Cömert | 1 Jan |
| 23 | IHD-90 | Facilitate Sprint 3 Review and Retrospective | – | Saliha Sümeyye Cömert | 1 Jan |

The order follows the dependencies: the business-time rules (IHD-69, IHD-70) come first because the dashboard (IHD-73) uses them; login (IHD-72) comes before the web pages (IHD-74), and both come before the acceptance tests (IHD-75) and the usability check (IHD-79). Every pull request follows the merge order rule A2 from the Sprint 2 Retrospective.

## Release plan

| Date | Milestone | Jira |
| --- | --- | --- |
| 22 December | Business-time rules and simulated SMS merged | IHD-69, IHD-70, IHD-71 |
| 24 December | Login and dashboard merged; feature freeze for new rules | IHD-72, IHD-73 |
| 26 December | Web pages and acceptance tests merged; **code complete** | IHD-74, IHD-75 |
| 27 – 29 December | Quality checks: coverage, fault injection, NFR-01, NFR-02, NFR-04, recovery and rollback; only defect fixes are merged | IHD-76 – IHD-83 |
| 30 December | Documents final; client acceptance session on the Docker test environment | IHD-85, IHD-86 |
| 31 December | **Release v1.0.0**: Git tag and GitHub release from `main` with release notes | IHD-87 |
| 1 January | Demo rehearsal, Sprint 3 Review and Retrospective | IHD-89, IHD-90 |

Release v1.0.0 is published only if the client accepts it in IHD-86, CI is green on `main`, and the Definition of Done is met for every merged task.

## Product backlog

After Sprint 3: the user stories (IHD-41 – IHD-46) and the deferred requirements from CR-01, which stay below the Sprint 3 line and are not planned. IHD-1 – IHD-5 are early placeholder items from before the requirements table; the Product Owner checks whether the Sprint 1 – 3 tasks cover them and closes them if so.
