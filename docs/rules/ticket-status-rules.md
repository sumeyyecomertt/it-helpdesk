# Ticket Status Transition Rules

**Source of truth for:** TDD unit/integration tests (`Core` & `Tests`), state diagram (Elif Sude Yılmaz), and decision table.  
**Based on:** System Requirements (`SR-08`, `SR-13`–`SR-32`), Client Interview Questions (`Q7`–`Q14`), and Document Analysis (`RC-01`–`RC-08`, all currently unapproved).

## 1. Valid States (SR-17)

A ticket is always in exactly one of these five statuses:
- `New`
- `In Progress`
- `On Hold`
- `Resolved`
- `Closed`

> **Note on `Assigned` and `Reopened` (to be confirmed with client):**  
> `Assigned` and `Reopened` are **not** separate statuses in the current approved requirements (`SR-17`, `SR-18`). Instead:
> - Taking/assigning a ticket sets its holder (`SR-13`, `SR-16`) while the ticket moves from `New` to `In Progress` (`SR-18`, `SR-21`).
> - Reopening moves a ticket from `Resolved` back to `In Progress` with the same holder and increments `ReopenCount` (`SR-25`).  
> Whether `Assigned` or `Reopened` should become explicit statuses is **to be confirmed with client**.

---

## 2. Allowed Transitions

| From | To | Allowed role | Condition |
| --- | --- | --- | --- |
| *(None — Creation)* | `New` | Requester | Required fields `what happened` and `where` are non-empty (`SR-06`); priority is `Urgent` or `Normal` (defaults to `Normal`, `SR-07`). Saved with unique number and creation timestamp (`SR-08`). |
| `New` | `In Progress` | IT staff (holder) | IT staff member holds the ticket (`SR-13`, `SR-21`). Only one IT staff member can hold a ticket at a time; on concurrent take requests, only the first succeeds (`SR-14`). |
| `In Progress` | `On Hold` | IT staff (holder) | Only the IT staff member currently holding the ticket can perform this transition (`SR-21`). *Whether a hold reason is mandatory (`RC-01`, `Q9`) is to be confirmed with client.* |
| `On Hold` | `In Progress` | IT staff (holder) | Only the IT staff member currently holding the ticket can resume work (`SR-21`). |
| `In Progress` | `Resolved` | IT staff (holder) | Only the IT staff member currently holding the ticket can resolve it (`SR-21`). Side effect: creates a simulated SMS notification for the requester (`SR-22`). |
| `Resolved` | `Closed` | Requester (ticket owner) | Requester answers `Confirm` (`SR-23`, `SR-24`). |
| `Resolved` | `Closed` | System (automatic) | 2 business days (`SR-30`, **to be confirmed with client**) have elapsed since moving to `Resolved` with either no answer or `Not tested yet` (`SR-27`). `Not tested yet` does **not** restart the 2-business-day timer (`SR-27`). |
| `Resolved` | `In Progress` | Requester (ticket owner) | Requester answers `Not solved` **and** `ReopenCount < 2` (`SR-25`, `SR-26`). Keeps the same IT staff holder and increments `ReopenCount` by 1 (`SR-25`). *Reopen limit of 2 (`SR-26`) is to be confirmed with client.* |

---

## 3. Forbidden Transitions

Every transition not listed in Section 2 is **rejected**. On rejection, the ticket's status remains unchanged, no history entry is recorded (`SR-31`), and the error message states the current status and the allowed next statuses (`SR-19`).

| From | To | Allowed role | Condition |
| --- | --- | --- | --- |
| `Closed` | Any state (`New`, `In Progress`, `On Hold`, `Resolved`, `Closed`) | None (forbidden for all roles) | `Closed` is a terminal state. A closed ticket cannot be changed (`SR-20`) and requester answers to it are rejected (`SR-28`). |
| `New` | `On Hold`, `Resolved`, `Closed` | None (forbidden for all roles) | Cannot skip `In Progress` (`SR-18`, `SR-19`). *Requester cancellation of a `New` ticket (`RC-02`) is not approved — to be confirmed with client.* |
| `On Hold` | `Resolved`, `Closed`, `New` | None (forbidden for all roles) | Must return to `In Progress` before resolving or closing (`SR-18`, `SR-19`). |
| `In Progress` | `Closed`, `New` | None (forbidden for all roles) | Must move to `Resolved` for requester confirmation before closing (`SR-18`, `SR-19`). *Direct closing by IT Manager/IT staff (`Q10`) is to be confirmed with client.* |
| `Resolved` | `On Hold`, `New` | None (forbidden for all roles) | Only `Closed` or `In Progress` are valid next states from `Resolved` (`SR-18`, `SR-19`). |
| `Resolved` | `In Progress` | Requester (ticket owner) | **Forbidden when `ReopenCount >= 2`** (3rd `Not solved` answer). Request is rejected, status stays `Resolved`, and ticket is flagged for the IT Manager (`SR-26`, **to be confirmed with client**). |
| `New`, `In Progress`, `On Hold` | `In Progress`, `On Hold`, `Resolved` | Requester, IT Manager, or non-holding IT staff | Forbidden: only the IT staff member currently holding the ticket may move it to `In Progress`, `On Hold`, or `Resolved` (`SR-21`). *(IT Manager may reassign the holder per `SR-16`, which does not change status.)* |
| `Resolved` | `Closed` or `In Progress` | IT staff, IT Manager, or other requesters | Forbidden: only the ticket's own requester can submit `Confirm`, `Not solved`, or `Not tested yet` (`SR-23`, `SR-24`, `SR-25`). *(Automatic closing by System after 2 business days is allowed per `SR-27`.)* |

---

## 4. Cross-Cutting Rules (Audit, Clock & Deadlines)

- **Audit history (`SR-31`):** Every successful status change records `old status`, `new status`, `role`, and `date/time`. Rejected transitions are **not** recorded.
- **Adjustable clock (`SR-32`):** All timestamps, business-day calculations, overdue checks, and auto-close timers must use a single injectable/adjustable clock source.
- **Overdue rule (`SR-29`, `SR-30` — to be confirmed with client):** A `New` ticket not moved to `In Progress` within **1 working hour** (`Urgent`) or **1 business day** (`Normal`) is marked overdue. Business days are currently Monday–Friday, working hours 09:00–18:00.
- **Reassignment (`SR-16`):** The IT Manager can reassign a ticket to another IT staff member; this changes the holder without performing a status transition.

---

## 5. Testable Rules for TDD & Decision Table

1. **T1 — Valid happy-path transitions (`SR-18`, `SR-21`, `SR-24`):** Holding IT staff moves `New → In Progress → On Hold → In Progress → Resolved` (SMS triggered on `Resolved`, `SR-22`), and requester answers `Confirm` to move `Resolved → Closed`.
2. **T2 — Invalid transition rejection & error format (`SR-19`, `SR-31`):** Attempting any unlisted transition (e.g., `New → Resolved` or `On Hold → Closed`) is rejected, leaves the status unchanged, writes no history entry, and returns an error stating the current status and allowed next statuses.
3. **T3 — Terminal `Closed` state (`SR-20`, `SR-28`):** Any status change attempt or requester answer (`Confirm`, `Not solved`, `Not tested yet`) on a `Closed` ticket is rejected.
4. **T4 — Holder-only permission (`SR-21`):** An IT staff member who does **not** hold the ticket (or a requester / IT Manager) is rejected when trying to move the ticket to `In Progress`, `On Hold`, or `Resolved`.
5. **T5 — Concurrent take protection (`SR-13`, `SR-14`):** When two IT staff members attempt to take the same `New` ticket simultaneously, only the first succeeds and the second is rejected.
6. **T6 — Reopen limit and manager flag (`SR-25`, `SR-26` — limit to be confirmed with client):** The 1st and 2nd `Not solved` answers move `Resolved → In Progress` with the same holder and increment `ReopenCount` (`1`, then `2`). A 3rd `Not solved` answer is rejected, keeps the ticket in `Resolved`, and flags it for the IT Manager.
7. **T7 — Auto-close timer and `Not tested yet` (`SR-27`, `SR-30`, `SR-32`):** A `Resolved` ticket with no answer closes automatically after 2 business days (Mon–Fri, 09:00–18:00). Submitting `Not tested yet` before the deadline does **not** reset the 2-business-day timer.
8. **T8 — Overdue detection (`SR-29`, `SR-30`, `SR-32` — targets to be confirmed with client):** A `New` ticket remaining unstarted past 1 working hour (`Urgent`) or 1 business day (`Normal`) is marked overdue using the adjustable clock.

---

## 6. Open Points (To Be Confirmed with Client)

| Item | Related Ref | Current Assumption | Status |
| --- | --- | --- | --- |
| Reopen limit | `SR-26`, `Q11` | Max 2 reopens; 3rd `Not solved` rejected & flagged to IT Manager | To be confirmed with client |
| Response time targets (overdue) | `SR-29`, `Q13` | 1 working hour (`Urgent`), 1 business day (`Normal`) | To be confirmed with client |
| Business days, working hours & public holidays | `SR-30`, `RC-04`, `Q13` | Mon–Fri, 09:00–18:00; public holiday exclusions not yet in baseline | To be confirmed with client |
| Separate `Assigned` / `Reopened` statuses | `SR-17`, `IHD-15` | Not separate statuses (handled via holder field and `ReopenCount`) | To be confirmed with client |
| Mandatory `On Hold` reason & timer pause | `RC-01`, `RC-03`, `Q9` | Not required in baseline; `On Hold` pause on resolution time not approved | To be confirmed with client |
| Direct closing by IT Manager / IT staff | `Q10` | Only requester (`Confirm`) or System (auto-close) can close | To be confirmed with client |
| Requester cancel on `New` / `Not solved` reason / configurable auto-close / Manager direct assign | `RC-02`, `RC-05`, `RC-06`, `RC-08`, `Q7`, `Q12` | All candidate requirements (`RC-01`–`RC-08`) are currently **Not approved** | To be confirmed with client |
