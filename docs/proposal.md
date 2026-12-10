# Project Proposal – IT Help Desk and Service Request Workflow

Software Engineering semester project, Topic 4.

## 1. Team and Method

| Name | Role |
| --- | --- |
| Saliha Sümeyye Cömert | Scrum Master, Developer |
| Sema Erol | Product Owner, Developer |
| Naciye Nur Akkuş | Developer |
| Elif Sude Yılmaz | Developer |
| Elif Özkanat | Developer |
| Murad Maharramlı | Developer |

**Method: Scrum.** Our team of six fits the 5–7 range for Scrum. Fixed two-week Sprints give regular checkpoints, and each Sprint Review gives the client a working increment to comment on. All members are Developers and contribute requirements, tests, code and reviews.

Planned Sprints:
- Sprint 1: 20 November – 4 December 2026
- Sprint 2: 4 – 18 December 2026
- Sprint 3: 18 December 2026 – 1 January 2027

## 2. Client Profile

Simulated client: **Kemal Aydın, IT Manager** of a fictional logistics company with about 200 employees and a four-person IT team. Employees report IT problems by phone and in person, so requests are lost, employees do not know who is handling their problem, and the IT Manager has no overview of the workload. This is a simulated client; no real organization is represented. Full profile: `docs/client-profile.md`.

## 3. Problem

IT requests are not recorded in one place. Requesters cannot follow the status of their requests, IT staff pick up work without a shared list, and the IT Manager cannot see which tickets are late, reopened repeatedly or waiting for confirmation.

## 4. Expected Value

- Every request is recorded with a unique number, status, priority and the IT staff member handling it.
- Requesters follow their own tickets and confirm whether a problem is solved.
- IT staff see the tickets they hold; the IT Manager can reassign work and see overdue and flagged tickets.
- Status changes follow agreed rules and are recorded in a history.

## 5. System Boundary

**In scope:** a web-based help desk (web API with a browser interface, usable on mobile browsers); three roles (requester, IT staff, IT Manager); ticket creation, classification, taking and reassignment, status workflow with requester confirmation, and a service dashboard; synthetic data.

**Out of scope:** real SMS or email delivery (a simulated SMS service is used), integration with company systems, single sign-on, automatic machine diagnosis.

**Interfaces:** REST API documented with Swagger; browser interface; simulated SMS service.

## 6. Core Capabilities (MVP)

1. Login with roles (requester, IT staff, IT Manager)
2. Ticket creation with validation (what happened, where, priority)
3. Classification and assignment (priority and type set by IT staff, taking a ticket, reassignment by the IT Manager)
4. Status workflow: New, In Progress, On Hold, Resolved, Closed, with requester confirmation
5. Service dashboard (open, overdue and flagged tickets, average resolution time)

## 7. Deferred Features

- Real SMS and email notifications
- File attachments on tickets
- Automatic machine diagnosis

## 8. Stakeholders

| Stakeholder | Goal | Decision authority | Contact |
| --- | --- | --- | --- |
| Kemal Aydın, IT Manager (client) | Overview of workload, fewer lost or late requests | Approves requirements and priorities | Sprint Reviews and weekly feedback |
| Requester (employee) | Report a problem quickly and follow its status | Confirms or rejects a resolution | Represented by the client in reviews |
| IT staff | Clear list of the tickets they hold | Changes status of tickets they hold | Represented by the client in reviews |
| Department managers | Less lost working time caused by IT problems (affected without using the system) | None | Considered in requirements review |

## 9. Initial Risks

Full list: `docs/risk-register.md`.

| Risk | Likelihood | Impact | Mitigation |
| --- | --- | --- | --- |
| Limited time for the planned scope | High | High | Implement core rules first, defer optional features |
| Team unfamiliar with C#, xUnit or CI | Medium | High | Setup guide in README, pairing on first TDD cycles |
| Time-based rules (overdue, automatic closing) are hard to test | Medium | Medium | Single adjustable clock source (SR-32) |
| Client role-player unavailable | Medium | Medium | Agree dates early, record open questions and assumptions |
| Unconfirmed rules (SR-26, SR-29, SR-30) change later | Medium | Medium | Confirm with the client before implementation, record changes in the change log |

## 10. Stack and Toolchain

| Capability | Tool |
| --- | --- |
| Language and framework | C# / .NET, ASP.NET Core Web API |
| Unit tests | xUnit |
| Work management | Jira (Scrum board) |
| Version control and reviews | Git, GitHub (pull requests, protected main branch) |
| Continuous integration | GitHub Actions |
| Packaging and test deployment | Docker (from Sprint 2) |
| API documentation and demo | Swagger |
| Diagrams | draw.io |

## 11. Candidate Requirements

Full list: `docs/requirements/requirements.md`.

- **SR-06:** If "what happened" or "where" is empty, the system shall not create the ticket and shall return an error naming the missing field.
- **SR-14:** If two IT staff members try to take the same ticket at the same time, only the first request shall succeed and the second shall be rejected.
- **SR-21:** Only the IT staff member holding the ticket shall be able to move it to In Progress, On Hold or Resolved.

## 12. Preliminary Scenario – From report to closure

- **Initial state:** A requester and an IT staff member are logged in; no open ticket exists.
- **Normal flow:** The requester reports a broken barcode scanner with "what happened", "where" and priority Normal. The system saves the ticket with status New, a unique number and the creation time. An IT staff member takes the ticket and moves it to In Progress, then to Resolved. The system creates a simulated SMS for the requester. The requester answers "Confirm" and the ticket becomes Closed.
- **Exceptions:** A second IT staff member tries to take the same ticket and is rejected (SR-14). The requester answers "Not solved": the ticket returns to In Progress with the same IT staff member and its reopen count increases (SR-25).
- **Final state:** The ticket is Closed; its history records each status change with old and new status, role and time (SR-31).

## 13. Testable Rule

**SR-26:** A ticket can be reopened at most 2 times. On a third "Not solved" answer, the system rejects the request, keeps the ticket in Resolved and flags it for the IT Manager.

This rule involves a resource limit; SR-21 adds a permission rule and SR-29 a timing rule, which will be tested with the adjustable clock (SR-32). SR-26, SR-29 and SR-30 are awaiting client confirmation.

## 14. Feedback and Independent Review

- Kemal Aydın (client role-player) gives feedback in each Sprint Review and, when available, weekly.
- Requirements are reviewed with the client before implementation; issues and decisions are recorded in `docs/elicitation/requirements-review.md`.
- An independent review of the requirements is done by IT Manager.
- Questions the client cannot answer are recorded as open questions with the assumption used.

## 15. Use of AI Assistance

An AI assistant (Claude) was used to draft the structure and wording of this proposal. The team reviewed and corrected the content.
