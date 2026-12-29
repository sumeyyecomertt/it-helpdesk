# Ticket Status Transition Rules (v1.1)

**Source of truth for:** TDD unit/integration tests (`Core` & `Tests`), state diagram (`docs/diagrams/ticket-state.drawio`), and decision table (`docs/requirements/decision-table-status-change.md`).
**Based on:** `docs/requirements/requirements.md` (`SR-06`–`SR-08`, `SR-13`–`SR-32`, `SR-36`–`SR-46`) and `requirements_review_with_the_client.md` (`IHD-32`: `R1`, `R6`, `R7`, `R8`, `R9`, `R11`, `R12`, `R13`, `R15`).

> **Final code (release v1.0.0, IHD-85):** this file defines the agreed target rules. The code implements them except for the parts below; details are in [traceability.md](../requirements/traceability.md).
> - **Not in the code:** `Cancelled` and cancelling (`SR-38`), direct closing by the IT Manager or deputy (`SR-40`, `SR-41`), the automatic return from `On Hold` (`SR-37`), the explanation for `Not solved` (`SR-25`), the closing reminder (`SR-44`), a closing period that can be changed without code (`SR-27`), overdue notifications by SMS or to a deputy (`SR-42`; they are on screen only).
> - **History (`SR-31`):** in memory only, without the user, and not for reopening or closing.
> - **Holder set by the IT Manager:** a `New` ticket that was assigned (`SR-16`) stays `New` until its holder starts work.
> - **Deviations D1 and D2 (fixed, IHD-93 and IHD-94):** only a `New` ticket can be taken, and only the ticket's requester can close a `Resolved` ticket.

## 1. Valid States (`SR-17`)

A ticket is always in exactly one of these six statuses:
- `New`
- `In Progress`
- `On Hold`
- `Resolved`
- `Closed` (terminal)
- `Cancelled` (terminal)

> **Note on `Assigned` and `Reopened`:**
> `Assigned` and `Reopened` are **not** separate statuses (`SR-17`, `SR-18`).
> - Taking an untaken `New` ticket sets its single IT staff holder and moves it to `In Progress` (`SR-13`, `SR-18`, `IHD-32 R6`).
> - Reopening moves a `Resolved` ticket back to `In Progress` and increments `ReopenCount` (`SR-25`, `SR-26`).

---

## 2. Allowed Transitions (`SR-18`)

| From | To | Allowed role | Condition & side effects |
| --- | --- | --- | --- |
| *(None — Creation)* | `New` | Requester | Required fields `what happened` and `where` are non-empty (`SR-06`); priority is `Urgent` or `Normal` (defaults to `Normal`, `SR-07`). Saved with a short sequential ticket number and creation timestamp (`SR-08`, `IHD-32 R3`). |
| `New` | `In Progress` | IT staff (holder) | IT staff member takes the untaken `New` ticket (becomes the sole holder and moves it to `In Progress` immediately, `SR-13`, `SR-21`, `IHD-32 R6`). Only one IT staff member can hold a ticket at a time; on concurrent take requests, only the first succeeds (`SR-14`). |
| `New` | `Cancelled` | Requester (ticket owner) | Requester cancels their own ticket while it is still `New` (before IT starts work, `SR-38`). `Cancelled` tickets are excluded from response-time and resolution-time metrics (`SR-35`). |
| `In Progress` | `On Hold` | IT staff (holder) | Only the IT staff member currently holding the ticket (`SR-21`). Requires a hold reason visible to the requester: `waiting for part`, `waiting for user`, or `waiting for external company` (`SR-36`). Time `On Hold` does not count toward response or resolution time (`SR-46`). |
| `On Hold` | `In Progress` | IT staff (holder) | Holder manually resumes work (`SR-21`, `SR-37`). Required path for `waiting for part` and `waiting for external company`. |
| `On Hold` | `In Progress` | System (automatic, triggered by Requester owner) | Hold reason is `waiting for user` **and** the requester adds a note or photo (`SR-37`, `IHD-32 R1/R11`). Moves automatically to `In Progress` and notifies the holder. |
| `In Progress` | `Resolved` | IT staff (holder) or IT Manager | Holder or IT Manager marks the ticket resolved (`SR-21`). Side effect: creates a simulated SMS notification and an on-screen notification for the requester (`SR-22`, `IHD-32 R7`). |
| `Resolved` | `Closed` | Requester (ticket owner) | Requester answers `Confirm` (`SR-23`, `SR-24`). For `New employee / request` tickets, the person who requested the work confirms (`SR-24`). |
| `Resolved` | `Closed` | System (automatic) | Configurable closing period (default **2 business days**, Mon–Fri 08:30–17:30 excluding public holidays) has elapsed since `Resolved` with no answer or `Not tested yet` (`SR-27`, `SR-30`, `SR-32`, `IHD-32 R9`). `Not tested yet` does **not** restart the timer. A reminder is sent after 1 business day (`SR-44`). |
| `New`, `In Progress`, `On Hold`, or `Resolved` | `Closed` | IT Manager or Fixed Deputy (Murat) | Direct closing without requester confirmation (`SR-18`, `SR-40`, `SR-41`, `IHD-32 R12/R13`). Allowed only for duplicates, requesters who have left the company, or tickets opened by mistake. Requires a reason shown to the requester; for duplicates, the reason must name the original ticket number (`IHD-32 R12`). |
| `Resolved` | `In Progress` | Requester (ticket owner) | Requester answers `Not solved` with a required short explanation (`SR-23`, `SR-25`).<br>• **Up to the limit (Normal: 1st & 2nd `Not solved`, `ReopenCount < 2`; Urgent: 1st `Not solved`, `ReopenCount < 1`):** returns to `In Progress` with the **same holder** and increments `ReopenCount` by 1 (`SR-25`, `SR-26`, `IHD-32 R8`, `CR-02`).<br>• **Next `Not solved` (Normal: 3rd; Urgent: 2nd):** **not rejected** — moves to `In Progress`, **removes the current holder**, **assigns to the IT Manager**, **flags** the ticket on the dashboard, and increments `ReopenCount` (`SR-26`, `SR-33`, `IHD-32 R8`, `CR-02`). The priority at the time of the answer decides the limit. |

---

## 3. Forbidden Transitions (`SR-19`, `SR-20`, `SR-28`)

Every transition not listed in Section 2 is **rejected**. On rejection, the ticket's status remains unchanged, no history entry is recorded (`SR-31`), and the error message states the current status and the allowed next statuses (`SR-19`).

| From | To | Role | Reason |
| --- | --- | --- | --- |
| `Closed` | Any state | All roles | `Closed` is terminal (`SR-20`). Requester answers to a closed ticket are rejected (`SR-28`). A returning issue must be opened as a new ticket (optionally linked, `SR-45`). |
| `Cancelled` | Any state | All roles | `Cancelled` is terminal (`SR-20`). |
| `New` | `New`, `On Hold`, `Resolved` | All roles | Cannot skip `In Progress` (`SR-18`, `SR-19`). |
| `In Progress` | `New`, `In Progress`, `Cancelled` | All roles | Cannot return to `New` via status change or cancel after IT starts work (`SR-18`, `SR-38`). |
| `On Hold` | `New`, `On Hold`, `Resolved`, `Cancelled` | All roles | Must return to `In Progress` before resolving; cannot cancel after work started (`SR-18`, `SR-19`, `SR-38`). |
| `Resolved` | `New`, `On Hold`, `Resolved`, `Cancelled` | All roles | Only `Closed` or `In Progress` are valid next states from `Resolved` (`SR-18`, `SR-19`). |
| `New`, `In Progress`, `On Hold` | `In Progress` or `On Hold` | Non-holding IT staff, Requester, IT Manager, Fixed Deputy, System (except `SR-37` auto-resume) | Only the holding IT staff member moves a ticket to `In Progress` or `On Hold` (`SR-21`), except automatic return from `On Hold (waiting for user)` (`SR-37`). |
| `In Progress` | `Resolved` | Non-holding IT staff, Requester, Fixed Deputy (unless holder), System | Only the holding IT staff member or the IT Manager may resolve a ticket (`SR-21`). |
| `In Progress` | `On Hold` | IT staff (holder) | Missing or invalid hold reason (`SR-36`). |
| `New`, `In Progress`, `On Hold`, `Resolved` | `Closed` | IT Manager or Fixed Deputy | Missing direct-closing reason, or duplicate without original ticket number (`SR-40`, `IHD-32 R12`). |
| `New`, `In Progress`, `On Hold` | `Closed` | Requester, regular IT staff, System | Direct closing without confirmation is restricted to IT Manager and Fixed Deputy (`SR-40`, `SR-41`, `IHD-32 R13`). |
| `Resolved` | `Closed` | Regular IT staff or other requesters | Only the ticket owner (`Confirm`), System (auto-close), or IT Manager/Fixed Deputy (direct close with reason) may close (`SR-23`, `SR-24`, `SR-27`, `SR-40`). |
| `Resolved` | `In Progress` | Requester (owner) | Missing short explanation on `Not solved`, or answer is missing / not `Not solved` (`SR-23`, `SR-25`). |
| `Resolved` | `In Progress` | IT staff, IT Manager, Fixed Deputy, other requesters, System | Only the ticket owner may reopen a `Resolved` ticket via `Not solved` (`SR-23`, `SR-25`). |

---

## 4. Cross-Cutting Rules (Audit, Clock, Deadlines & Non-Status Operations)

- **Audit history (`SR-31`):** Every successful change of status, priority, type, or holder records `old value`, `new value`, `user`, and `date/time`. Rejected changes are **not** recorded.
- **Adjustable clock (`SR-32`):** All timestamps, business-day calculations, overdue checks, hold alerts, and auto-close timers use a single injectable/adjustable clock source.
- **Working hours & calendar (`SR-30`, `IHD-32 R9`):** Business days are **Monday–Friday**, working hours **08:30–17:30** (lunch break not deducted). Official 2026–2027 public holidays are pre-loaded and excluded. Tickets created outside working hours start their clock at 08:30 on the next working day (`SR-29`).
- **Overdue rule & alerts (`SR-29`, `SR-42`, `IHD-32 R14`):** A `New` ticket not moved to `In Progress` within **30 working minutes** (`Urgent`) or **4 working hours** (`Normal`) is marked overdue. Urgent overdue notifies IT Manager, deputy, and all IT staff (simulated SMS); Normal overdue shows an on-screen warning to IT Manager and deputy. Requester is not notified; priority does not rise automatically.
- **Long hold escalation (`SR-43`, `IHD-32 R15`):** A ticket staying `On Hold` for **more than 5 business days** (using the same Mon–Fri, public-holidays-excluded calendar; closes `O6`) notifies and flags the IT Manager and deputy.
- **Fixed deputy (`SR-41`, `IHD-32 R13`):** Murat is a **fixed deputy** who always holds assignment, reassignment, and direct closing rights and receives manager notifications (closes `O5`).
- **Non-status holder operations (`SR-16`, `SR-39`):**
  - **Assign / Reassign (`SR-16`, `SR-41`):** IT Manager or Fixed Deputy assigns an untaken ticket or reassigns any ticket to another IT staff member while keeping notes and history.
  - **Release to pool (`SR-39`):** The holding IT staff member may release a ticket back to the untaken list with a short note, but may not assign it directly to a colleague.

---

## 5. Testable Rules for TDD & Decision Table

1. **T1 — Valid happy-path transitions (`SR-18`, `SR-21`, `SR-24`, `SR-36`):** Holding IT staff moves `New -> In Progress -> On Hold` (with valid hold reason) `-> In Progress -> Resolved` (simulated SMS + on-screen notification, `SR-22`), and requester answers `Confirm` to move `Resolved -> Closed`. IT Manager may also move `In Progress -> Resolved`.
2. **T2 — Invalid transition rejection & error format (`SR-19`, `SR-31`):** Any unlisted transition is rejected, leaves status unchanged, writes no audit entry, and returns an error stating the current status and allowed next statuses.
3. **T3 — Terminal `Closed` and `Cancelled` states (`SR-20`, `SR-28`):** Any status change or requester answer on a `Closed` or `Cancelled` ticket is rejected.
4. **T4 — Role & holder permissions (`SR-21`, `SR-38`, `SR-40`, `SR-41`):** Non-holding IT staff cannot move a ticket to `In Progress`, `On Hold`, or `Resolved`; only the ticket owner can cancel a `New` ticket; only IT Manager or Fixed Deputy can direct-close with a required reason (and original ticket number for duplicates).
5. **T5 — Concurrent take protection (`SR-13`, `SR-14`, `IHD-32 R6`):** When two IT staff members take the same `New` ticket simultaneously, only the first succeeds and the second is rejected.
6. **T6 — Reopen explanation & 3rd-reopen escalation (`SR-25`, `SR-26`, `IHD-32 R8`):** `Not solved` without a short explanation is rejected. For a Normal ticket the 1st and 2nd `Not solved` move `Resolved -> In Progress` with the same holder (`ReopenCount` becomes `1`, then `2`), and the 3rd `Not solved` moves `Resolved -> In Progress`, removes the current holder, assigns the ticket to the IT Manager, and flags it on the dashboard. For an Urgent ticket this already happens on the 2nd `Not solved` (`CR-02`).
7. **T7 — Auto-close timer, reminder & `Not tested yet` (`SR-27`, `SR-30`, `SR-32`, `SR-44`):** After 1 business day without an answer, a reminder is sent. After the configurable closing period (default 2 business days, Mon–Fri 08:30–17:30 excluding public holidays) with no answer or `Not tested yet`, System moves `Resolved -> Closed`. `Not tested yet` does not reset the timer.
8. **T8 — Overdue & long-hold detection (`SR-29`, `SR-30`, `SR-32`, `SR-43`, `SR-46`):** A `New` ticket unstarted past 30 working minutes (`Urgent`) or 4 working hours (`Normal`) is marked overdue; `On Hold` time is excluded from timers; staying `On Hold` more than 5 business days flags the IT Manager.
9. **T9 — Automatic resume from `On Hold` (`SR-36`, `SR-37`):** Moving to `On Hold` requires a valid reason. When reason is `waiting for user` and the requester adds a note or photo, System moves `On Hold -> In Progress` and notifies the holder; `waiting for part` and `waiting for external company` resume only manually by the holder.
