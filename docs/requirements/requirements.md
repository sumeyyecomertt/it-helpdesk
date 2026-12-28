# Requirements – IT Help Desk

| Item | Detail |
|---|---|
| Jira task | IHD-24 – Requirements table |
| Due | 30 November 2026 |
| Works with | Sema Erol (Product Owner), Murad Maharramlı (status rules) |
| Inputs | `docs/elicitation/interview-notes.md` (IHD-19, Q1–Q15); `docs/elicitation/document-analysis.md` (IHD-11, RC-01 – RC-08); user stories (IHD-9); `Ticket Status Transition Rules` (IHD-15); *IT Help Desk – System Requirements* (SR-01 – SR-35, NFR-01 – NFR-04) |
| Counts | 8 user requirements, 47 system requirements, 7 non-functional requirements |

**What is in the final code:** this table says what was agreed, not what was built. The state of each requirement in release v1.0.0 is in [traceability.md](traceability.md).

## Legend

| Column | Values |
|---|---|
| Level | User, System |
| Type | Functional, Non-functional |
| Priority | Must, Should, Could (MoSCoW) |
| Status | **Approved** – in the earlier requirements baseline and unchanged after the interview. **Proposed** – new or changed after the interview; waits for Product Owner approval. **Deferred** – not in the first version (MVP); stays in the backlog for after Sprint 3 (Sprint 2 Planning, IHD-47). **Partly deferred** – in the MVP except the part named in the change log. |
| Version | 1.0 – as in the earlier baseline or first written here. 1.1 – changed after the client interview (see the change log). 1.2 – MVP scope decision in Sprint 2 Planning. 1.3 – approved change request CR-02. 1.4 – final update (IHD-85). |
| Verification method | Unit test, Integration test, UI test, Performance test, Usability test, Inspection, Demo |
| Source codes | Q1–Q15 = interview questions and answers (IHD-19); F = interview finding; A = interview assumption; O = open question; RC = document analysis candidate (IHD-11); IHD-15 = status transition rules |

---

## 1. User requirements

| ID | Statement | Level | Type | Source | Rationale | Priority | Dependencies | Status | Version | Verification method |
|---|---|---|---|---|---|---|---|---|---|---|
| UR-01 | The system shall allow employees to report an IT problem from a desktop PC, a shared warehouse PC or a mobile phone, also from outside the company network. | User | Functional | Q1, Q3, Q4; F1, F4; IHD-9 ticket creation stories | Requests now arrive by phone, email, WhatsApp and in person and get lost or handled twice; one place to report removes this. | Must | – | Proposed | 1.0 | Demo |
| UR-02 | The system shall allow requesters to follow their own tickets: status, the IT person handling them and short notes from IT. | User | Functional | Q2, Q4; F2; IHD-9 ticket creation stories | Requesters phone IT repeatedly because they cannot see progress. | Must | UR-01 | Proposed | 1.0 | Demo |
| UR-03 | The system shall allow requesters to confirm that a problem is solved or to report that it is not solved. | User | Functional | Q10, Q11, Q12; IHD-9 status workflow stories | Only the requester can tell whether the fix works; this decides when a ticket is closed. | Must | UR-02 | Proposed | 1.0 | Demo |
| UR-04 | The system shall allow IT staff to take, classify and work on tickets without the IT Manager distributing them. | User | Functional | Q5, Q7; F5; IHD-9 classification and assignment stories | The manager is the bottleneck today; with type and location visible, staff can take tickets themselves. | Must | UR-01 | Proposed | 1.0 | Demo |
| UR-05 | The system shall allow the IT Manager to assign and reassign tickets and, in exceptional cases, to close them. | User | Functional | Q7, Q8, Q10; F7; IHD-9 assignment stories | Hard tickets may stay untaken and staff may be absent; the manager needs control without losing the record. | Must | UR-04 | Proposed | 1.0 | Demo |
| UR-06 | The system shall allow the IT Manager to see overdue, untaken and escalated tickets and the team's workload on one screen. | User | Functional | Q15; F12; IHD-9 dashboard story | The manager plans the day from one morning screen and has no numbers today. | Must | UR-04 | Proposed | 1.0 | Demo |
| UR-07 | The system shall warn the IT team when a ticket is not taken within its target time. | User | Functional | Q13, Q14; F10, F11 | Late tickets are noticed only when the requester phones; Topic 4 requires response times. | Must | UR-04 | Proposed | 1.0 | Demo |
| UR-08 | The system shall give the IT Manager basic numbers about the team's work to report to senior management. | User | Functional | Q2, Q15; F12 | The manager has no figures when management asks what IT does. Weekly and monthly reports stay out of scope; the client named three numbers for the first version. | Must | UR-06 | Proposed | 1.4 | Demo |

---

## 2. System requirements

### Login, roles and access

| ID | Statement | Level | Type | Source | Rationale | Priority | Dependencies | Status | Version | Verification method |
|---|---|---|---|---|---|---|---|---|---|---|
| SR-01 | The system shall allow users to log in with a company email address and a password. | System | Functional | Baseline SR-01; Q3 | Identifies every user, so name and phone come from the login and are not asked again. | Must | – | Approved | 1.0 | Integration test |
| SR-02 | The system shall reject registration with an email address outside the company domain. | System | Functional | Baseline SR-02 | Only employees may use the help desk. | Must | SR-01 | Approved | 1.0 | Unit test |
| SR-03 | The system shall support three roles: requester, IT staff and IT Manager. | System | Functional | Baseline SR-03; Q7, Q8, Q10 | Permissions for taking, changing and closing tickets differ by role. | Must | SR-01 | Approved | 1.0 | Unit test |
| SR-04 | The system shall be usable from any web browser, including a mobile phone browser, from inside and outside the company network. | System | Functional | Baseline SR-04; Q4; F4; A3 | Warehouse staff use phones and field sales staff work outside the network. | Must | SR-01 | Proposed | 1.1 | Demo |

### Ticket creation and requester view

| ID | Statement | Level | Type | Source | Rationale | Priority | Dependencies | Status | Version | Verification method |
|---|---|---|---|---|---|---|---|---|---|---|
| SR-05 | The system shall allow a requester to create a ticket with the required fields "what happened" and "where" (head office, warehouse 1 or warehouse 2, plus floor, line or desk), a proposed priority, and the optional fields asset tag and photo. | System | Functional | Baseline SR-05; Q3; F3 | Location and details cut call-backs; making the asset tag required would make warehouse staff abandon the form. | Must | SR-01 | Partly deferred | 1.2 | Unit test |
| SR-06 | If "what happened" or "where" is empty, the system shall not create the ticket and shall return an error naming the missing field. | System | Functional | Baseline SR-06; Q3; IHD-15 §2 | Guarantees the minimum information IT needs to start. | Must | SR-05 | Approved | 1.0 | Unit test |
| SR-07 | The system shall accept only "Urgent" or "Normal" as priority, shall set "Normal" when no priority is given and shall reject any other value. | System | Functional | Baseline SR-07; Q6; IHD-15 §2 | Two clear levels; urgency depends on impact, not job title. | Must | SR-05 | Approved | 1.0 | Unit test |
| SR-08 | The system shall save a new ticket with status "New", a unique number and its creation date and time. | System | Functional | Baseline SR-08; Q9; A1; IHD-15 §2 | Every request gets one record that can be found and timed. The client's "Open" is the same status (A1). | Must | SR-05, SR-32 | Approved | 1.0 | Unit test |
| SR-09 | The system shall show a requester all tickets they created, including past tickets, with the status, the IT staff member handling each ticket, short IT notes, the hold reason while on hold and the time of the last update. | System | Functional | Baseline SR-09; Q4, Q7; F2 | Visible progress stops repeated phone calls. | Must | SR-08 | Proposed | 1.1 | UI test |
| SR-10 | The system shall not show a requester tickets created by other users. | System | Functional | Baseline SR-10 | Protects other employees' information. | Must | SR-09 | Approved | 1.0 | Integration test |

### Classification and assignment

| ID | Statement | Level | Type | Source | Rationale | Priority | Dependencies | Status | Version | Verification method |
|---|---|---|---|---|---|---|---|---|---|---|
| SR-11 | The system shall allow only IT staff to change a ticket's priority and shall require a short reason, visible to the requester, when priority is lowered from "Urgent" to "Normal". | System | Functional | Baseline SR-11; Q6; F7; RC-07 | The requester proposes urgency; IT corrects it openly so the manager can review lowered tickets. | Must | SR-07, SR-31 | Proposed | 1.1 | Unit test |
| SR-12 | The system shall allow IT staff to set a ticket type: password, printer, network, hardware, software, new employee / request, or other. | System | Functional | Baseline SR-12; Q5; F6 | Planned work must not be counted as faults in reports. | Must | SR-08 | Proposed | 1.1 | Unit test |
| SR-13 | The system shall allow IT staff to take a "New" ticket themselves, and a ticket shall be held by only one IT staff member at a time. | System | Functional | Baseline SR-13; Q7; RC-08; IHD-15 §2 | Prevents two people working on the same request. | Must | SR-08 | Approved | 1.0 | Unit test |
| SR-14 | If two IT staff members try to take the same ticket at the same time, the system shall accept only the first request and reject the second. | System | Functional | Baseline SR-14; Q2; IHD-15 T5 | The same password was reset twice and the account locked. | Must | SR-13 | Approved | 1.0 | Integration test |
| SR-15 | The system shall allow IT staff to list the tickets they hold. | System | Functional | Baseline SR-15; Q7 | Staff need to see their own workload. | Must | SR-13 | Approved | 1.0 | UI test |
| SR-16 | The system shall allow the IT Manager to assign an untaken ticket to an IT staff member and to reassign any ticket to another IT staff member, keeping its notes and history. | System | Functional | Baseline SR-16; Q7, Q8; RC-08; IHD-15 §4 | Hard tickets may stay untaken; staff may be absent. | Must | SR-13, SR-31 | Proposed | 1.1 | Unit test |

### Status workflow

| ID | Statement | Level | Type | Source | Rationale | Priority | Dependencies | Status | Version | Verification method |
|---|---|---|---|---|---|---|---|---|---|---|
| SR-17 | The system shall keep every ticket in exactly one of these statuses: New, In Progress, On Hold, Resolved, Closed, Cancelled. | System | Functional | Baseline SR-17; Q9; F8; IHD-15 §1 | The client added Cancelled for tickets the requester withdraws. | Must | – | Proposed | 1.1 | Unit test |
| SR-18 | The system shall allow only these transitions: New → In Progress, In Progress → On Hold, On Hold → In Progress, In Progress → Resolved, Resolved → Closed, Resolved → In Progress, New → Cancelled (SR-38), and New, In Progress, On Hold or Resolved → Closed by the IT Manager or deputy (SR-40). | System | Functional | Baseline SR-18; Q9, Q10; IHD-15 §2 | Defines the full status workflow; IHD-15 must add the two new transitions. | Must | SR-17 | Proposed | 1.1 | Unit test |
| SR-19 | The system shall reject every other transition, leave the ticket's status unchanged and state the current status and the allowed next statuses in the error message. | System | Functional | Baseline SR-19; IHD-15 §3, T2 | Keeps tickets consistent and tells the user what is possible. | Must | SR-18 | Approved | 1.0 | Unit test |
| SR-20 | The system shall not change a ticket in "Closed" or "Cancelled" status. | System | Functional | Baseline SR-20; Q9, Q11; IHD-15 T3 | Both are final; a later problem becomes a new ticket. | Must | SR-17 | Proposed | 1.1 | Unit test |
| SR-21 | The system shall allow only the IT staff member holding a ticket to move it to In Progress, On Hold or Resolved; the IT Manager may also move it to Resolved. | System | Functional | Baseline SR-21; Q10; IHD-15 T4 | Only the person doing the work changes its progress; the client allows the manager to resolve. | Must | SR-13 | Proposed | 1.1 | Unit test |
| SR-22 | When a ticket moves to "Resolved", the system shall create an SMS notification for the requester through the simulated SMS service. | System | Functional | Baseline SR-22; Q1 | Requesters are often not told that the work is done. | Must | SR-21 | Approved | 1.0 | Integration test |
| SR-23 | The system shall allow the requester to give one of three answers to a "Resolved" ticket: Confirm, Not solved, Not tested yet. | System | Functional | Baseline SR-23; Q9, Q12 | The requester decides whether the fix works. | Must | SR-21 | Approved | 1.0 | Unit test |
| SR-24 | If the requester answers "Confirm", the system shall set the ticket to "Closed". | System | Functional | Baseline SR-24; Q10 | Confirmation by the requester is the normal way to close. For "New employee / request" tickets the requester is the person who asked for the work. | Must | SR-23 | Approved | 1.0 | Unit test |
| SR-25 | If the requester answers "Not solved", the system shall require a short explanation, move the ticket to "In Progress" with the same IT staff member and increase its reopen count by 1. | System | Functional | Baseline SR-25; Q11; RC-05 | The holder needs to know what is still wrong. | Must | SR-23, SR-31 | Proposed | 1.1 | Unit test |
| SR-26 | The system shall return a ticket to its holder after at most 2 "Not solved" answers for a Normal ticket and at most 1 "Not solved" answer for an Urgent ticket; on the next "Not solved" answer (the 3rd for Normal, the 2nd for Urgent) it shall move the ticket to "In Progress", remove the current holder, assign it to the IT Manager and flag it for the IT Manager. The priority at the time of the answer decides the limit. | System | Functional | Baseline SR-26; Q11; F9; CR-02 | The client does not want the last answer rejected; the manager reassigns or takes the ticket. An Urgent problem that fails twice usually stops work, so it reaches the IT Manager one answer earlier (CR-02). Replaces the earlier proposal (reject and keep Resolved). | Must | SR-25, SR-34 | Approved | 1.3 | Unit test |
| SR-27 | If the requester answers "Not tested yet" or does not answer, the system shall set the ticket to "Closed" after the automatic closing period (default 2 business days) from the time it moved to "Resolved"; a "Not tested yet" answer shall not restart this period, and the IT Manager shall be able to change the period without changing code. | System | Functional | Baseline SR-27; Q12; RC-06 | Tickets must not stay open forever; the period should be adjustable by the manager. | Must | SR-23, SR-30, SR-32 | Proposed | 1.1 | Unit test |
| SR-28 | The system shall reject answers to a ticket in "Closed" status. | System | Functional | Baseline SR-28; IHD-15 T3 | Closed is final. | Must | SR-20 | Approved | 1.0 | Unit test |
| SR-29 | If a "New" ticket is not moved to "In Progress" within 30 working minutes (Urgent) or 4 working hours (Normal), the system shall mark it as overdue; for a ticket created outside working hours, the time shall start at the beginning of the next working day. | System | Functional | Baseline SR-29; Q13; F10; A8 | Targets confirmed by the client; replace the earlier 1 working hour and 1 business day. | Must | SR-30, SR-32, SR-46 | Approved | 1.4 | Unit test |
| SR-30 | The system shall count business days as Monday to Friday and working hours as 08:30 to 17:30, without deducting a lunch break, and shall not count public holidays from a holiday list that the IT Manager maintains. | System | Functional | Baseline SR-30; Q12, Q13; RC-04 | Confirmed IT working hours; replaces the earlier 09:00–18:00. Half-day holiday eves are open (O2). | Must | SR-32 | Partly deferred | 1.4 | Unit test |
| SR-31 | The system shall record each successful change of status, priority, type or holder with the old value, the new value, the user who made it and the date and time, and shall not record rejected changes. | System | Functional | Baseline SR-31; Q6, Q8; RC-07; IHD-15 §4 | The manager wants to review lowered priorities and transfers. | Must | SR-32 | Proposed | 1.1 | Unit test |
| SR-32 | The system shall use a single clock source, adjustable in tests, for all date and time calculations. | System | Functional | Baseline SR-32; IHD-15 §4 | Makes deadlines and automatic closing testable. | Must | – | Approved | 1.0 | Unit test |

### Hold, cancel, release, direct closing and deputy

| ID | Statement | Level | Type | Source | Rationale | Priority | Dependencies | Status | Version | Verification method |
|---|---|---|---|---|---|---|---|---|---|---|
| SR-36 | When a ticket moves to "On Hold", the system shall require a reason (waiting for part, waiting for user, waiting for external company) and shall show this reason to the requester. | System | Functional | Q4, Q9; F8; RC-01 | Requests became invisible while waiting for parts. | Must | SR-18 | Proposed | 1.0 | Unit test |
| SR-37 | If a ticket is "On Hold" with the reason "waiting for user" and the requester adds a note or photo, the system shall move it to "In Progress" and notify the holder; other holds shall end only manually. | System | Functional | Q9; F8; RC-01 | The holder should not have to check for the user's answer. | Should | SR-36 | Deferred | 1.2 | Unit test |
| SR-38 | The system shall allow a requester to cancel their own ticket only while it is "New", and shall set it to "Cancelled". | System | Functional | Q4, Q9; RC-02 | Requests that are no longer needed should not stay open. | Should | SR-17, SR-18 | Deferred | 1.2 | Unit test |
| SR-39 | The system shall allow the IT staff member holding a ticket to release it back to the untaken list with a short note, but not to assign it to another staff member. | System | Functional | Q8 | Staff can hand back work without bypassing the manager. | Should | SR-13, SR-31 | Deferred | 1.2 | Unit test |
| SR-40 | The system shall allow only the IT Manager or the deputy to close a ticket without the requester's confirmation, with a required reason, for duplicates, requesters who have left the company and tickets opened by mistake. | System | Functional | Q10; F7 | Some tickets can never be confirmed; other IT staff must not have this right. | Should | SR-18, SR-41 | Deferred | 1.2 | Unit test |
| SR-41 | The system shall give one deputy named by the IT Manager the IT Manager's assignment, reassignment, closing and notification rights while the IT Manager is marked absent. | System | Functional | Q8, Q10, Q14; A4 | Murat acts for the manager when the manager is away. How the right is granted is open (O5). | Should | SR-16, SR-40 | Deferred | 1.2 | Unit test |

### Deadlines and notifications

| ID | Statement | Level | Type | Source | Rationale | Priority | Dependencies | Status | Version | Verification method |
|---|---|---|---|---|---|---|---|---|---|---|
| SR-42 | When a ticket becomes overdue, the system shall notify the IT Manager and all IT staff for an Urgent ticket and only the IT Manager (the deputy when the manager is absent) for a Normal ticket; it shall not notify the requester and shall not change the priority. | System | Functional | Q14; F11; A7 | Late tickets must reach someone who can act, without alarming the requester. The channel is open (O1); on-screen until decided. | Must | SR-29, SR-41 | Proposed | 1.0 | Unit test |
| SR-43 | If a ticket stays "On Hold" for more than 5 business days, the system shall notify the IT Manager and flag the ticket for the IT Manager. | System | Functional | Q14, Q15 | Long waits for parts were forgotten. | Should | SR-30, SR-36 | Deferred | 1.2 | Unit test |
| SR-44 | One business day after a ticket moves to "Resolved" without a requester answer, the system shall remind the requester that the ticket will close automatically. | System | Functional | Q12 | Gives the requester a chance to answer before automatic closing. | Should | SR-27 | Deferred | 1.2 | Unit test |
| SR-45 | The system shall allow a requester to link a new ticket to one of their closed tickets. | System | Functional | Q11; RC-05 | A returning problem becomes a new ticket but keeps the history. Who sees the link is open (O7). | Could | SR-20 | Deferred | 1.2 | UI test |
| SR-46 | The system shall not count time a ticket spends "On Hold" towards response or resolution time. | System | Functional | Q14; RC-03 | Waiting for parts or users is not IT's delay. | Must | SR-30, SR-32 | Proposed | 1.0 | Unit test |

### Service dashboard and reports

| ID | Statement | Level | Type | Source | Rationale | Priority | Dependencies | Status | Version | Verification method |
|---|---|---|---|---|---|---|---|---|---|---|
| SR-33 | The system shall show the IT Manager and IT staff, on one screen and in this order: overdue tickets, untaken tickets with the number of Urgent ones, open tickets per IT staff member, open tickets by status, priority and type, and tickets flagged for the IT Manager. | System | Functional | Baseline SR-33; Q15; F12 | Matches the order the manager uses to plan the day. | Must | SR-29, SR-34 | Proposed | 1.1 | UI test |
| SR-34 | The dashboard shall show overdue tickets and tickets flagged for the IT Manager separately. | System | Functional | Baseline SR-34; Q14, Q15 | These need action first. | Must | SR-26, SR-29, SR-43 | Approved | 1.0 | UI test |
| SR-35 | The dashboard shall show the average resolution time, measured from ticket creation until the ticket is "Closed", without time spent "On Hold" and without cancelled tickets. | System | Functional | Baseline SR-35; Q14, Q15; RC-03; A6 | Waiting time and withdrawn tickets would distort the number. | Must | SR-46 | Proposed | 1.1 | Unit test |
| SR-47 | The system shall show the IT Manager, for a chosen period, the number of tickets opened and closed, the share of tickets taken within the target time, and the number of tickets by type, separating "confirmed by requester" from "closed automatically". | System | Functional | Q12, Q15; F12 | The three numbers the client chose for senior management in the first version. The Product Owner put it in scope (R18). | Must | SR-27, SR-29, SR-31 | Proposed | 1.4 | Unit test |

---

## 3. Non-functional requirements

Each NFR states its measure, threshold and test conditions.

| ID | Statement | Level | Type | Source | Rationale | Priority | Dependencies | Status | Version | Verification method |
|---|---|---|---|---|---|---|---|---|---|---|
| NFR-01 | The system shall allow 5 out of 5 first-time test users to create a ticket from a mobile phone browser without help in 60 seconds or less, for the task "report a broken barcode scanner". | System | Non-functional | Baseline NFR-01; Q3, Q4; F3 | Warehouse staff abandon long forms. | Must | SR-04, SR-05 | Approved | 1.0 | Usability test |
| NFR-02 | The system shall answer 95% of 200 ticket creation and status change requests within 500 ms, in the local Docker environment with a database of 5,000 synthetic tickets. | System | Non-functional | Baseline NFR-02 | Staff on phones and on site need immediate feedback. | Must | SR-05, SR-18 | Approved | 1.0 | Performance test |
| NFR-03 | The system shall store 100% of user passwords as salted hashes, checked by an automated test over all stored user records. | System | Non-functional | Baseline NFR-03 | Protects accounts if the database is exposed. | Must | SR-01 | Approved | 1.0 | Unit test |
| NFR-04 | The system shall be startable by a team member other than the author, using the setup guide, in 15 minutes or less on a clean machine with Docker installed. | System | Non-functional | Baseline NFR-04 | Every team member and the reviewer must be able to run the system. | Must | – | Approved | 1.0 | Inspection |
| NFR-05 | The system shall load the dashboard within 1,000 ms in 95% of 20 consecutive loads, in the local Docker environment with 5,000 synthetic tickets of which 200 are open. | System | Non-functional | Q15; F12 | The manager opens the dashboard every morning and expects it on one screen at once. | Should | SR-33 | Deferred | 1.2 | Performance test |
| NFR-06 | The system shall end a user session after 15 minutes without activity in 100% of 10 test runs, measured with the adjustable test clock. | System | Non-functional | Q4; A2 | Shared warehouse PCs let the next person report in someone else's name. The 15-minute value is a team assumption. | Should | SR-01, SR-32 | Deferred | 1.2 | Integration test |
| NFR-07 | The system shall show all five dashboard sections of SR-33 without scrolling on a 1366 × 768 screen in the latest Chrome browser, with 50 open tickets. | System | Non-functional | Q15 | The client asked for everything on one screen, details on click. | Should | SR-33 | Deferred | 1.2 | UI test |

---

## 4. Points for the reviewers

**For Murad (IHD-15).** The status rules still follow the earlier baseline. To match this table they need:

- the Cancelled status and the transition New → Cancelled (SR-17, SR-18, SR-38),
- direct closing by the IT Manager or deputy (SR-18, SR-40),
- the IT Manager's right to move a ticket to Resolved (SR-21),
- the new third "Not solved" rule: reopen and go to the IT Manager instead of being rejected (SR-26),
- response targets of 30 minutes and 4 working hours, and working hours 08:30–17:30 with public holidays excluded (SR-29, SR-30),
- the required hold reason and the automatic return for "waiting for user" (SR-36, SR-37).

**For Sema (IHD-9).** Every row marked Proposed needs your approval. Open questions O1–O7 in the interview notes still affect SR-30, SR-41, SR-42, SR-45 and SR-47. Please check that each user story traces to at least one row here.

---

## 5. Change log

Later changes to this file go through a new branch and pull request, with a new row here.

| Version | Change | Requirements | Author |
|---|---|---|---|
| 1.0 | First version of the requirements table: earlier baseline SR-01 – SR-35 and NFR-01 – NFR-04 taken over; UR-01 – UR-08, SR-36 – SR-47 and NFR-05 – NFR-07 added from the interview notes and document analysis. | All | |
| 1.1 | Changed after the client interview: mobile and outside access, ticket fields, requester view, priority lowering reason, new ticket type, assignment of untaken tickets, Cancelled status and transitions, manager may resolve, "Not solved" explanation, third "Not solved" goes to the IT Manager, adjustable closing period, response targets 30 min / 4 h, working hours 08:30–17:30 with holidays, wider change history, dashboard order, resolution time without On Hold. | SR-04, SR-05, SR-09, SR-11, SR-12, SR-16, SR-17, SR-18, SR-20, SR-21, SR-25, SR-26, SR-27, SR-29, SR-30, SR-31, SR-33, SR-35 | |
| 1.2 | MVP scope decided in Sprint 2 Planning (`docs/meetings/sprint-2-planning.md`). Deferred: SR-37, SR-38, SR-39, SR-40, SR-41, SR-43, SR-44, SR-45, NFR-05, NFR-06, NFR-07. Partly deferred: SR-05 (photo upload; the other fields stay), SR-30 (the holiday editing screen; the 2026–2027 public holidays are pre-loaded, as agreed in R9). Consequences for MVP rows: SR-17 keeps the Cancelled status but no transition leads to it yet; SR-18 has no direct closing by the IT Manager; SR-42 notifies only the IT Manager, not a deputy; the flagged section of SR-33 / SR-34 shows only tickets flagged by SR-26. | SR-05, SR-30, SR-37 – SR-41, SR-43 – SR-45, NFR-05 – NFR-07 | Sema Erol (Product Owner) |
| 1.3 | Approved change request CR-02 (priority-based escalation of reopened tickets): an Urgent ticket goes to the IT Manager on the 2nd "Not solved" answer, a Normal ticket on the 3rd as before. Implemented in IHD-61. | SR-26 | Sema Erol (Product Owner) |
| 1.4 | Final update (IHD-85), only decisions already made: SR-29 and the MVP part of SR-30 confirmed with the client in Sprint 3 Planning (SR-29 Approved; SR-30 stays Partly deferred because of the holiday editing screen); UR-08 and SR-47 are Must, as decided in the requirements review (R18). No requirement text changed. | UR-08, SR-29, SR-30, SR-47 | Sema Erol (Product Owner; decisions of R18 and Sprint 3 Planning) |
