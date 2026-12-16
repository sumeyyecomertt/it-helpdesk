# Software Requirements Specification (SRS) – IT Help Desk

| Item | Detail |
|---|---|
| Version | 1.0 |
| Jira task | IHD-62 – Write SRS version 1 |
| Due | 15 December 2026 |
| Owner | Naciye Nur Akkuş |
| Works with | Sema Erol (Product Owner), Elif Sude Yılmaz |
| Reviewer | Sema Erol |
| Depends on | IHD-47 Sprint 2 scope ([sprint-2-planning.md](meetings/sprint-2-planning.md)); Product Owner decisions on the requirements review R1–R24 ([requirements_review_with_the_client.md](../requirements_review_with_the_client.md)) |

This document follows the Chapter 4 structure. It does not copy the requirements table, the diagrams or the rules: it links to the files that hold them, so there is one source for each item.

## Contents

1. [Introduction](#1-introduction)
2. [Scope](#2-scope)
3. [Stakeholders](#3-stakeholders)
4. [Glossary](#4-glossary)
5. [User requirements](#5-user-requirements)
6. [System requirements](#6-system-requirements)
7. [Interfaces](#7-interfaces)
8. [System models](#8-system-models)
9. [Non-functional requirements](#9-non-functional-requirements)
10. [Organisational development requirements](#10-organisational-development-requirements)
11. [Form-based specifications](#11-form-based-specifications)
12. [Resolving ambiguous and conflicting client expectations](#12-resolving-ambiguous-and-conflicting-client-expectations)
13. [Assumptions and constraints](#13-assumptions-and-constraints)
14. [Change history](#14-change-history)

---

## 1. Introduction

### 1.1 Purpose

This SRS describes what the IT Help Desk system must do and how well it must do it. It is written for the client (Kemal Aydın, IT Manager), the Product Owner, the development team and the reviewers of the semester project.

### 1.2 Product overview

Aydın Lojistik A.Ş. (simulated client) has about 200 employees and a four-person IT team. Today IT problems are reported by phone, email, WhatsApp and in person; requests get lost or are handled twice, requesters cannot see progress, and the IT Manager has no overview of the workload ([proposal.md](proposal.md), [interview-notes.md](elicitation/interview-notes.md) F1–F2).

The system is a web-based help desk. Employees report IT problems and follow their tickets, IT staff take and resolve tickets under agreed status rules, and the IT Manager reassigns work and sees overdue and escalated tickets.

### 1.3 Sources

| Source | File |
|---|---|
| Project proposal | [proposal.md](proposal.md) |
| Client interview and notes | [interview/questions.md](elicitation/interview/questions.md), [interview-notes.md](elicitation/interview-notes.md) |
| Document analysis | [document-analysis.md](elicitation/document-analysis.md) |
| Requirements table | [requirements/requirements.md](requirements/requirements.md) |
| Requirements review with the client | [requirements_review_with_the_client.md](../requirements_review_with_the_client.md) |
| Change log | [requirements/change-log.md](requirements/change-log.md) |
| Status rules (IHD-15) | [rules/ticket-status-rules.md](rules/ticket-status-rules.md) |

---

## 2. Scope

### 2.1 In scope (first version, MVP)

The MVP was decided in Sprint 2 Planning ([sprint-2-planning.md](meetings/sprint-2-planning.md), change request CR-01): **every Must requirement plus SR-47**.

| Area | Requirements |
|---|---|
| Login, roles and access | SR-01 – SR-04 (login is checked again in Sprint 3 Planning, IHD-68) |
| Ticket creation and requester view | SR-05 – SR-10 (SR-05 without photo upload) |
| Classification and assignment | SR-11 – SR-16 |
| Status workflow | SR-17 – SR-32, SR-36 (SR-30 with pre-loaded 2026–2027 holidays, no editing screen) |
| Deadlines and notifications | SR-42, SR-46 |
| Dashboard and reports | SR-33 – SR-35, SR-47 |
| Non-functional | NFR-01 – NFR-04 |

### 2.2 Deferred (after Sprint 3)

SR-37 – SR-41, SR-43 – SR-45, NFR-05 – NFR-07, the photo upload of SR-05 and the holiday editing screen of SR-30. They stay in [requirements.md](requirements/requirements.md) with status **Deferred** or **Partly deferred**.

### 2.3 Out of scope

Real SMS delivery (SMS is simulated, R7), weekly and monthly management reports beyond SR-47, single sign-on, a native mobile app, external email integration, automatic machine diagnosis, an on-call process for nights, and warehouse-wide ticket views for shift supervisors (R4, backlog candidate).

---

## 3. Stakeholders

| Stakeholder | Role in the system | Interest | Source |
|---|---|---|---|
| Kemal Aydın, IT Manager (client) | IT Manager user; decides requirements with the Product Owner | Overview of the workload, control over hard and late tickets, numbers for management | Interview, review |
| Employees (requesters) | Requester | Report a problem quickly, see who is handling it and when it is solved | Q3, Q4 |
| Warehouse staff and shift supervisors | Requester (mostly on phones and shared PCs) | Short form, works on a phone | Q1, Q4, NFR-01 |
| Field sales staff (10–15) | Requester outside the company network | Access from outside the network | Q4, UR-01 |
| IT staff (Selin, Okan, Murat) | IT staff | Take tickets themselves, see their own tickets, clear rules | Q5, Q7 |
| Murat (fixed deputy) | IT staff with the IT Manager's rights | Act for the IT Manager (deferred, SR-41) | R13 |
| Senior management | Not a user | Three numbers about IT work (SR-47) | Q15, R18 |
| Development team | Builds and tests the system | Clear, testable requirements | [README.md](../README.md) |

---

## 4. Glossary

| Term | Meaning |
|---|---|
| Ticket | One reported IT problem or request, with a number, status, priority, type, requester and holder. |
| Requester | The employee who created the ticket. For "New employee / request" tickets, the person who asked for the work. |
| IT staff (technician) | A member of the IT team who takes and works on tickets. |
| IT Manager | The head of the IT team; assigns and reassigns tickets and receives escalated tickets. |
| Holder | The IT staff member currently responsible for a ticket (`AssignedTechnician` in the code). |
| Take | An IT staff member becomes the holder of an untaken "New" ticket; the ticket moves to In Progress (SR-13, R6). |
| Status | New, In Progress, On Hold, Resolved, Closed or Cancelled (SR-17). |
| Requester answer | Confirm, Not solved or Not tested yet, given to a Resolved ticket (SR-23). |
| Reopen count | How many times the requester answered "Not solved" (SR-25). |
| Escalation / flag | Removing the holder, assigning the ticket to the IT Manager and marking it on the dashboard (SR-26). |
| Priority | Urgent or Normal (SR-07). |
| Business day / working hours | Monday–Friday, 08:30–17:30, without public holidays (SR-30). |
| Overdue | A New ticket not taken within 30 working minutes (Urgent) or 4 working hours (Normal) (SR-29). |
| Simulated SMS | A notification that the system stores and shows but does not send to a phone (SR-22, R7). |
| MVP | The first version: every Must requirement plus SR-47 (CR-01). |
| CR | Change request recorded in [change-log.md](requirements/change-log.md). |

---

## 5. User requirements

The full rows, with statement, rationale and dependencies, are in [requirements.md § 1](requirements/requirements.md#1-user-requirements). The table below gives the fields this SRS must show for each requirement.

| ID | Requirement (short) | Classification | Source | Priority | Status | Verification method |
|---|---|---|---|---|---|---|
| UR-01 | Report an IT problem from a PC, shared PC or phone, also from outside the network | User, functional | Q1, Q3, Q4; F1, F4 | Must | Proposed | Demo |
| UR-02 | Requesters follow their own tickets (status, handler, IT notes) | User, functional | Q2, Q4; F2 | Must | Proposed | Demo |
| UR-03 | Requesters confirm a fix or report that it is not solved | User, functional | Q10 – Q12 | Must | Proposed | Demo |
| UR-04 | IT staff take, classify and work on tickets without the manager distributing them | User, functional | Q5, Q7; F5 | Must | Proposed | Demo |
| UR-05 | The IT Manager assigns, reassigns and, in exceptional cases, closes tickets | User, functional | Q7, Q8, Q10; F7 | Must | Proposed | Demo |
| UR-06 | The IT Manager sees overdue, untaken and escalated tickets and the workload on one screen | User, functional | Q15; F12 | Must | Proposed | Demo |
| UR-07 | The IT team is warned when a ticket is not taken in time | User, functional | Q13, Q14; F10, F11; R2 | Must | Proposed | Demo |
| UR-08 | The IT Manager gets three numbers for senior management | User, functional | Q2, Q15; F12; R18 | Must (R18) | Proposed | Demo |

UR-08 is Must because the Product Owner decided R18 in the requirements review; the row in `requirements.md` still shows Should and is updated through the change log.

---

## 6. System requirements

All 47 system requirements are kept in one place: **[requirements.md § 2](requirements/requirements.md#2-system-requirements)**. Every row there has ID, statement, level and type (classification), source, rationale, priority, dependencies, status, version and verification method.

| Group | Requirements | MVP |
|---|---|---|
| Login, roles and access | SR-01 – SR-04 | Yes |
| Ticket creation and requester view | SR-05 – SR-10 | Yes (SR-05 partly) |
| Classification and assignment | SR-11 – SR-16 | Yes |
| Status workflow | SR-17 – SR-32 | Yes (SR-30 partly) |
| Hold, cancel, release, direct closing, deputy | SR-36 – SR-41 | SR-36 only |
| Deadlines and notifications | SR-42 – SR-46 | SR-42, SR-46 |
| Dashboard and reports | SR-33 – SR-35, SR-47 | Yes |

Related detail:

- Status transitions and who may make them: [ticket-status-rules.md](rules/ticket-status-rules.md) and [decision-table-status-change.md](requirements/decision-table-status-change.md).
- Scenarios S1 – S3: [scenarios.md](requirements/scenarios.md).
- Which requirements are implemented and tested: [traceability.md](requirements/traceability.md).

---

## 7. Interfaces

### 7.1 User interface

- Web interface in a browser, usable on a mobile phone browser (SR-04, UR-01).
- Interface language: **English** in the first version (R24, decided by the Product Owner; the client's request for Turkish is recorded as a change request candidate).
- The dashboard shows its sections on one screen (SR-33; NFR-07 deferred).

### 7.2 Application programming interface (HelpDesk.Api)

The API is documented with Swagger (`/swagger`) when the API runs ([README.md – Run locally](../README.md#run-locally)).

| Endpoint | Purpose | Requirements |
|---|---|---|
| `GET /health` | Health check including the database | NFR-04, IHD-59 |
| `POST /tickets` | Create a ticket | SR-05 – SR-08 |
| `GET /tickets/{id}` | Read a ticket | SR-09 |
| `PATCH /tickets/{id}/status` | Change ticket status | SR-17 – SR-21 (FS-01) |
| `POST /tickets/{id}/take` | IT staff take a ticket | SR-13, SR-14 |
| `POST /tickets/{id}/answer` | Requester answers a Resolved ticket | SR-23 – SR-28 (FS-02) |
| `GET /tickets/mine` | Requester's own tickets | SR-09, SR-10 |
| `GET /tickets/held` | Tickets held by an IT staff member | SR-15 |
| `POST /tickets/{id}/reassign` | IT Manager reassigns a ticket | SR-16 |

### 7.3 Other interfaces

| Interface | Description | Requirements |
|---|---|---|
| Database | SQLite through Entity Framework Core ([README.md – Database](../README.md#database)) | SR-08, SR-31 |
| Simulated SMS service | Stores SMS notifications instead of sending them | SR-22, SR-42, R7 |
| Test environment | Docker image and `docker-compose.yml` ([README.md – Run with Docker](../README.md#run-with-docker-test-environment)) | NFR-04 |

---

## 8. System models

| Model | Shows | File |
|---|---|---|
| Use case diagram | Actors (Requester, Technician, IT Manager) and what each may do | [use-case.png](diagrams/use-case.png) ([source](diagrams/use-case.drawio)) |
| Class diagram | Ticket, users and their relations | [class.png](diagrams/class.png) ([source](diagrams/class.drawio)) |
| State diagram | Ticket statuses and allowed transitions | [ticket-state.png](diagrams/ticket-state.png) ([source](diagrams/ticket-state.drawio)) |
| Status rules | Allowed and forbidden transitions with roles | [ticket-status-rules.md](rules/ticket-status-rules.md) |
| Decision table | Outcome of every status change by status, role and condition | [decision-table-status-change.md](requirements/decision-table-status-change.md) |
| Scenarios | Create and resolve, invalid change, reopening | [scenarios.md](requirements/scenarios.md) |

Sequence diagrams are added in IHD-64 and linked here in the next SRS version.

---

## 9. Non-functional requirements

Full rows: [requirements.md § 3](requirements/requirements.md#3-non-functional-requirements). Each NFR states a measure, a threshold and the test conditions.

| ID | Requirement (measure, threshold, conditions) | Classification | Source | Priority | Status | Verification method |
|---|---|---|---|---|---|---|
| NFR-01 | 5 of 5 first-time test users create a ticket from a mobile phone browser without help in ≤ 60 s ("report a broken barcode scanner"); participants are non-technical and include people who do not speak English (R19, R24) | Non-functional – usability | Baseline; Q3, Q4; F3 | Must | Approved | Usability test |
| NFR-02 | 95% of 200 ticket creation and status change requests answered within 500 ms, local Docker environment, 5,000 synthetic tickets | Non-functional – performance | Baseline | Must | Approved | Performance test (IHD-63) |
| NFR-03 | 100% of stored user passwords are salted hashes, checked by an automated test over all user records | Non-functional – security | Baseline | Must | Approved | Unit test |
| NFR-04 | Started by a team member other than the author, using the setup guide, in ≤ 15 minutes on a clean machine with Docker | Non-functional – portability; also organisational (R10) | Baseline | Must | Approved | Inspection |
| NFR-05 | Dashboard loads within 1,000 ms in 95% of 20 loads, 5,000 synthetic tickets of which 200 open | Non-functional – performance | Q15; F12 | Should | Deferred | Performance test |
| NFR-06 | Session ends after inactivity in 100% of 10 test runs (timeout value open, R20) | Non-functional – security | Q4; A2; R20 | Should | Deferred | Integration test |
| NFR-07 | All dashboard sections visible without scrolling on 1366 × 768 in the latest Chrome and Edge, 50 open tickets (R21) | Non-functional – usability | Q15; R21 | Should | Deferred | UI test |

---

## 10. Organisational development requirements

These requirements describe **how the team develops the product**, not features the client uses. They are kept apart from the product requirements in sections 5, 6 and 9 (R10). Source for OR-01 – OR-05: [definition-of-done.md](definition-of-done.md).

| ID | Requirement | Classification | Source | Priority | Status | Verification method |
|---|---|---|---|---|---|---|
| OR-01 | Every change to code or documents shall be made on a branch and merged into `main` only through a pull request. | Organisational – process | Definition of Done; README working agreement | Must | Approved | Inspection of GitHub history |
| OR-02 | Every pull request shall be reviewed and approved by another team member, with at least one meaningful comment. | Organisational – process | Definition of Done | Must | Approved | Inspection of pull requests |
| OR-03 | Every change shall be verified by CI: the build and all automated tests pass on the pull request before merging. | Organisational – quality | Definition of Done; [ci.yml](../.github/workflows/ci.yml) | Must | Approved | CI result on each pull request |
| OR-04 | Business rules shall be developed with TDD; Red, Green and Refactor commits shall be visible. | Organisational – process | Definition of Done | Must | Approved | Inspection of commits and Red evidence |
| OR-05 | Every change to the requirements shall be recorded in the change log and decided by the Product Owner. | Organisational – requirements management | [change-log.md](requirements/change-log.md) | Must | Approved | Inspection of change log |
| OR-06 | All date and time calculations shall use one clock source that tests can set (SR-32). | Organisational – testability | SR-32; R10 | Must | Approved | Unit test |

---

## 11. Form-based specifications

### FS-01 – Change ticket status

| Field | Specification |
|---|---|
| Function | Change the status of an existing ticket. |
| Description | An IT staff member moves a ticket to the next status in the workflow. Only allowed transitions by an allowed role succeed; every other request is rejected without changing the ticket. |
| Inputs | Ticket number; requested status (New, In Progress, On Hold, Resolved, Closed, Cancelled); user and role; hold reason when the requested status is On Hold (SR-36). |
| Source of inputs | IT staff through the user interface (`PATCH /tickets/{id}/status`). |
| Outputs | The updated ticket (number, status, holder); on rejection, an error message. |
| Destination | The user who made the request; the ticket history (SR-31). |
| Action | Check the transition against the allowed list (SR-18) and the role (SR-21). If allowed, set the new status and record the change. Otherwise reject. |
| Requires | The ticket exists. The user is logged in with a role (SR-03). |
| Pre-condition | The ticket is not Closed or Cancelled (SR-20). For In Progress, On Hold and Resolved, the user holds the ticket; the IT Manager may also move it to Resolved (SR-21). The requested transition is in SR-18. |
| Post-condition | The ticket has the requested status. A history entry records old status, new status, user and time from the single clock (SR-31, SR-32). When the new status is Resolved, a simulated SMS is created for the requester (SR-22). |
| Error outcomes | **E1** – Ticket not found: error, nothing changes. **E2** – Transition not in SR-18 (for example New → Resolved, On Hold → Closed): rejected, status unchanged, message states the current status and the allowed next statuses (SR-19). **E3** – User does not hold the ticket: rejected, status unchanged (SR-21). **E4** – Ticket Closed: rejected with "Current status: Closed. Allowed next statuses: none." (SR-20). **E5** – On Hold without a hold reason: rejected (SR-36). In every error case no history entry is written (SR-31). |
| Side effects | History entry; simulated SMS on Resolved. |
| Related | SR-17 – SR-22, SR-31, SR-32, SR-36; scenario S2; [decision table](requirements/decision-table-status-change.md) |

### FS-02 – Answer a resolved ticket

| Field | Specification |
|---|---|
| Function | Record the requester's answer to a Resolved ticket. |
| Description | After IT resolves a ticket, the requester confirms the fix, reports that it is not solved, or says it is not tested yet. The answer decides whether the ticket closes, returns to the holder or is escalated to the IT Manager. |
| Inputs | Ticket number; answer (Confirm, Not solved, Not tested yet); user and role; short explanation when the answer is Not solved (SR-25). |
| Source of inputs | The requester through the user interface (`POST /tickets/{id}/answer`). |
| Outputs | The updated ticket (status, holder, reopen count, flag); on rejection, an error message. |
| Destination | The requester; the holder or the IT Manager; the dashboard (SR-33); the ticket history (SR-31). |
| Action | **Confirm:** set Closed (SR-24). **Not tested yet:** keep Resolved; the automatic closing period continues and is not restarted (SR-27). **Not solved:** increase the reopen count and set In Progress. While the reopen count is within the limit, the holder stays; on the next Not solved (3rd for Normal, 2nd for Urgent) remove the holder, assign the ticket to the IT Manager and flag it (SR-25, SR-26, CR-02). |
| Requires | The ticket exists and has a requester. |
| Pre-condition | Status is Resolved (SR-23). The user is the ticket's own requester with the Requester role (SR-23). |
| Post-condition | Confirm → Closed. Not tested yet → still Resolved. Not solved within the limit → In Progress, same holder, reopen count + 1. Not solved over the limit → In Progress, no IT staff holder, assigned to the IT Manager, flagged, reopen count + 1. Each status change is recorded (SR-31). |
| Error outcomes | **E1** – Ticket not found. **E2** – Ticket Closed: answer rejected (SR-28). **E3** – Ticket not Resolved: answer rejected. **E4** – User is not the ticket's requester (another requester, IT staff, IT Manager): rejected, ticket unchanged (SR-23). **E5** – Unknown answer value: rejected. **E6** – Not solved without an explanation: rejected (SR-25; not implemented yet, see traceability). In every error case the status, holder and reopen count do not change. |
| Side effects | Flag on the dashboard when escalated (SR-33); history entry. |
| Related | SR-23 – SR-28, SR-31, SR-33; CR-02; scenario S3; implemented in IHD-54, IHD-55, IHD-61 |

---

## 12. Resolving ambiguous and conflicting client expectations

### 12.1 Ambiguous statement – the reopen limit (R8)

**Statement:** SR-26 said "return a ticket to its holder after at most 2 'Not solved' answers". In the requirements review the client read this as "the ticket goes to the IT Manager after the 2nd answer", while the team meant "the 3rd answer escalates".

**Why it mattered:** the boundary decides the behaviour and the tests; two readings would produce two different systems.

**Resolution:** the requirement was reworded to name each answer: the 1st and 2nd "Not solved" return the ticket to the same holder; the 3rd moves it to In Progress, removes the holder, assigns it to the IT Manager and flags it. The client confirmed this wording (R8). IHD-55 tested the boundary with one test each for the 1st, 2nd and 3rd answer.

**Later change:** in Sprint 2 Planning the client asked for a priority-based rule (CR-02, approved): an Urgent ticket is escalated on the 2nd "Not solved". SR-26 was updated through the change log and implemented in IHD-61.

### 12.2 Conflicting expectations – taking a ticket (R6)

**Conflict:** scenarios S1 and S2 said a taken ticket stays "New" until the technician starts work; the status rules (IHD-15), the user stories and the client expected the ticket to show "In Progress" and the handler's name as soon as it is taken.

**Resolution:** the client's expectation was accepted: taking a ticket moves it to In Progress (SR-13). IHD-51 implemented this. Scenarios S1 and S2 in [scenarios.md](requirements/scenarios.md) still show the old behaviour and are to be corrected by Elif Sude (R6).

### 12.3 Conflicting expectations – interface language (R24)

**Conflict:** the client wants a Turkish interface because most employees do not speak English; the project rules require English.

**Resolution:** the Product Owner decided that the first version is in English. The client's objection is recorded, a Turkish interface is kept as a change request candidate, and the NFR-01 usability test includes participants who do not speak English.

---

## 13. Assumptions and constraints

| # | Assumption or constraint | Source |
|---|---|---|
| AC-01 | "Open" in the client's words means the status "New". | A1 |
| AC-02 | The system is a web application reachable from outside the company network with the same login. | A3 |
| AC-03 | "New employee / request" tickets follow the same status flow; the person who asked for the work confirms. | A5 |
| AC-04 | Cancelled tickets do not count in response or resolution times. | A6 |
| AC-05 | SMS is simulated; notifications are stored and shown on screen, not sent. | A7, R7 |
| AC-06 | Response targets count from ticket creation to the first move to In Progress, in working hours only. | A8 |
| AC-07 | Only synthetic data is used; no real employee or company data. | [proposal.md](proposal.md) |
| AC-08 | The project ends with Sprint 3 (1 January 2027); deferred requirements are not planned. | CR-01 |
| AC-09 | Until login is implemented (IHD-72), the user and role are sent with each API request. | IHD-58 |
| AC-10 | Open decision: the session timeout for shared PCs (R20) is not decided yet. | R20 |

---

## 14. Change history

Requirement changes are recorded in **[change-log.md](requirements/change-log.md)** (Baseline v1, CR-01 MVP scope, CR-02 priority-based escalation) and in the version column of [requirements.md](requirements/requirements.md#5-change-log).

| SRS version | Change | Author | Reviewer |
|---|---|---|---|
| 1.0 | First version of the SRS: Chapter 4 structure, links to the requirements, models and rules; form-based specifications FS-01 and FS-02; resolution of R8, R6 and R24; organisational development requirements OR-01 – OR-06. | Naciye Nur Akkuş | Sema Erol |
