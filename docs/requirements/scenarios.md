# Scenarios – IT Help Desk

| Item | Detail |
|---|---|
| Jira task | IHD-37 – Scenarios |
| Due | 1 December 2026 |
| Works with | Elif Sude Yılmaz |
| Based on | `docs/requirements/requirements.md` (UR, SR), `docs/rules/ticket-status-rules.md` (IHD-15), state diagram `docs/diagrams/ticket-state.png` (IHD-28) |

Each scenario lists its initial conditions, normal flow, exceptions and final state. Requirement IDs refer to `requirements.md`. Requirements marked Proposed there are shown here as they are currently written and may change after Product Owner approval.

**Updated for the final code (IHD-85):** S1 steps 3–4 and the initial conditions of S2 now follow R6 (taking a ticket moves it to In Progress at once). Text marked *(not in v1.0.0)* describes a requirement that the final code does not have; the reasons are in [traceability.md](traceability.md). The history (SR-31) is kept in memory only: it records taking and status changes by IT with the role and time, but not the user, reopening or closing.

---

## S1 – Create and resolve a ticket

| Item | Detail |
|---|---|
| Actors | Requester (Ayşe, warehouse 1), IT staff (Selin), Simulated SMS service |
| Related requirements | UR-01, UR-02, UR-03, UR-04; SR-01, SR-05 – SR-09, SR-13, SR-14, SR-18, SR-21 – SR-24, SR-27, SR-31 |

### Initial conditions

- Ayşe is logged in with her company email address as a requester (SR-01, SR-03).
- Selin is logged in as IT staff.
- Ayşe has no open ticket about this problem.

### Normal flow

1. Ayşe opens the ticket form on her phone and enters "what happened" ("Barcode scanner does not start"), "where" ("Warehouse 1, line 3") and the priority "Urgent" *(priority: not in v1.0.0, the ticket is Normal)* (SR-05, SR-07).
2. The system saves the ticket with status **New**, a unique number and the creation date and time (SR-08).
3. Selin sees the ticket in the list of open tickets and takes it. She is now its holder (SR-13).
4. Taking the ticket moves it to **In Progress** at once (SR-13, SR-18, R6). The system records the change (SR-31).
5. Ayşe sees in her ticket list that the status is In Progress and that Selin is handling it (SR-09).
6. Selin replaces the battery and moves the ticket to **Resolved** (SR-21).
7. The system creates an SMS notification for Ayşe through the simulated SMS service (SR-22).
8. Ayşe checks the scanner and answers **Confirm** (SR-23).
9. The system moves the ticket to **Closed** (SR-24) and records the change (SR-31).

### Exceptions

- **E1 – Required field missing (step 1):** If "what happened" or "where" is empty, the system does not create the ticket and shows an error naming the missing field (SR-06). Ayşe fills in the field and sends the form again.
- **E2 – Two IT staff take the ticket at the same time (step 3):** Selin and Okan try to take the ticket at the same moment. The system accepts only the first request; the second is rejected and the ticket stays assigned to one person (SR-14).
- **E3 – Requester does not confirm (step 8):** Ayşe answers "Not tested yet" or does not answer. After 2 business days from the move to Resolved, the system closes the ticket automatically; "Not tested yet" does not restart the period (SR-27).

### Final state

- The ticket status is **Closed** and the ticket can no longer be changed (SR-20).
- The ticket history shows each status change New → In Progress → Resolved → Closed with user and time (SR-31).
- Ayşe received one SMS notification when the ticket was resolved.

---

## S2 – Invalid status change (error case)

| Item | Detail |
|---|---|
| Actors | IT staff (Okan, Selin), Requester (Mehmet) |
| Related requirements | SR-17 – SR-21, SR-28, SR-31 |

### Initial conditions

- A ticket from Mehmet exists with status **New**.
- The IT Manager has assigned the ticket to Selin, so it has a holder but is still New (SR-16).
- Okan is logged in as IT staff but does not hold this ticket.

### Normal flow

1. Selin tries to move the ticket directly from **New** to **Resolved** without starting work.
2. The system checks the transition against the allowed list (SR-18). New → Resolved is not allowed.
3. The system rejects the change. The ticket stays **New** (SR-19).
4. The system shows an error that states the current status and the allowed next status: "Current status: New. Allowed next statuses: In Progress." (SR-19).
5. The system does not record the rejected change in the ticket history (SR-31).
6. Selin starts work; the ticket moves to In Progress through the allowed transition.

### Exceptions

- **E1 – Change by someone who does not hold the ticket:** Okan tries to move Selin's ticket to In Progress or On Hold. The system rejects the change because only the IT staff member holding the ticket may do this (SR-21). The status does not change and no history entry is written.
- **E2 – Change to a closed ticket:** The ticket is already **Closed** and someone tries to change its status, or Mehmet tries to answer it. The system rejects the request with "Current status: Closed. Allowed next statuses: none." (SR-20, SR-28).
- **E3 – Skipping In Progress from On Hold:** A ticket in **On Hold** is moved directly to Resolved or Closed. The system rejects it; the ticket must first return to In Progress (SR-18, SR-19).

### Final state

- After the rejected attempt the ticket is still **New**, with Selin as the assigned technician; nothing about the ticket has changed.
- The history contains no entry for the rejected change.
- In the normal flow, the ticket is **In Progress** after step 6, through an allowed transition only.

---

## S3 – Reopening a resolved ticket

| Item | Detail |
|---|---|
| Actors | Requester (Zeynep, head office), IT staff (Selin), IT Manager (Kemal) |
| Related requirements | UR-03, UR-05; SR-16, SR-23, SR-25, SR-26, SR-28, SR-31, SR-34 |

### Initial conditions

- A ticket from Zeynep ("Printer prints blank pages", head office, 2nd floor) is held by Selin.
- The ticket status is **Resolved** and its reopen count is 0.
- Zeynep received the SMS that the ticket was resolved.

### Normal flow

1. Zeynep tries the printer; it still prints blank pages.
2. Zeynep answers **Not solved** and writes a short explanation: "Still prints blank pages after the fix" *(explanation: not in v1.0.0)* (SR-23, SR-25).
3. The system moves the ticket back to **In Progress** with the same technician, Selin, and increases the reopen count to 1 (SR-25).
4. The system records the change with the old status, new status, user and time (SR-31).
5. Selin replaces the toner cartridge and moves the ticket to **Resolved** again.
6. Zeynep tests the printer and answers **Confirm**. The ticket moves to **Closed** (SR-24).

### Exceptions

- **E1 – No explanation given (step 2, not in v1.0.0):** Zeynep answers "Not solved" but leaves the explanation empty. The system does not reopen the ticket and asks for the explanation (SR-25).
- **E2 – Third "Not solved" answer:** The ticket has already been reopened twice (reopen count 2) and Zeynep answers "Not solved" again. The system moves the ticket to In Progress, removes Selin as the holder, assigns it to the IT Manager, Kemal, and flags it on the dashboard (SR-26, SR-34). Kemal either reassigns the ticket to a technician (SR-16) or moves it to Resolved himself (SR-21).
- **E2b – Urgent ticket, second "Not solved" answer (CR-02):** The ticket is Urgent and has already been reopened once (reopen count 1). Zeynep answers "Not solved" again. Because the ticket is Urgent, the system already moves it to In Progress, removes Selin, assigns it to Kemal and flags it on the dashboard (SR-26, CR-02).
- **E3 – Answer to a closed ticket:** The ticket is already **Closed** when Zeynep tries to answer "Not solved". The system rejects the answer (SR-28). Zeynep opens a new ticket for the problem.

### Final state

- The ticket status is **Closed**, its reopen count is 1 and Selin is still the holder.
- The history shows Resolved → In Progress (reopen with Zeynep's explanation) → Resolved → Closed.
- In exception E2, the ticket is instead **In Progress**, without an IT staff holder, assigned to the IT Manager, reopen count 3, and flagged on the dashboard.
