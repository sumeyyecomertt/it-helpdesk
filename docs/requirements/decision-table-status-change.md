# Decision Table – Ticket Status Change

| Item | Detail |
| --- | --- |
| Jira task | IHD-31 – Decision table for status change |
| Depends on | IHD-15 (`docs/rules/ticket-status-rules.md` v1.1) |
| Works with | Naciye Nur Akkuş |
| Source of truth | `docs/rules/ticket-status-rules.md` (v1.1), `docs/requirements/requirements.md` (`SR-13`–`SR-46`), `requirements_review_with_the_client.md` (`IHD-32`) |

> **Final code (release v1.0.0, IHD-85):** this file defines the agreed target rules. The code implements them except for the parts below; details are in [traceability.md](traceability.md).
> - **Not in the code:** `Cancelled` and cancelling (`SR-38`), direct closing by the IT Manager or deputy (`SR-40`, `SR-41`), the automatic return from `On Hold` (`SR-37`), the explanation for `Not solved` (`SR-25`), the closing reminder (`SR-44`), a closing period that can be changed without code (`SR-27`), overdue notifications by SMS or to a deputy (`SR-42`; they are on screen only).
> - **History (`SR-31`):** in memory only, without the user, and not for reopening or closing.
> - **Holder set by the IT Manager:** a `New` ticket that was assigned (`SR-16`) stays `New` until its holder starts work.
> - **Deviations D1 and D2 (fixed, IHD-93 and IHD-94):** only a `New` ticket can be taken, and only the ticket's requester can close a `Resolved` ticket.

## 1. Scope and Conditions

This decision table defines the outcome of the **change status** operation on an existing ticket for every combination of four conditions:

1. **Current status (`SR-17`):** `New`, `In Progress`, `On Hold`, `Resolved`, `Closed`, `Cancelled` (6 valid statuses).
2. **Requested status (`SR-17`):** `New`, `In Progress`, `On Hold`, `Resolved`, `Closed`, `Cancelled` (all 6 × 6 = 36 status pairs covered).
3. **User role (`SR-03`, `SR-13`, `SR-21`, `SR-23`, `SR-27`, `SR-38`, `SR-40`, `SR-41`, `IHD-32 R13`):**
   - **IT staff (holder):** The single IT staff member taking or holding the ticket.
   - **IT staff (non-holder):** Another IT staff member who does not hold the ticket.
   - **Requester (owner):** The employee who created the ticket (for `New employee / request` tickets, the person who requested the work, `SR-24`).
   - **Requester (other):** A requester who did not create the ticket.
   - **IT Manager:** Can resolve (`SR-21`) and direct-close with reason (`SR-40`), in addition to assigning/reassigning (`SR-16`).
   - **Fixed Deputy (Murat):** Always holds assignment, reassignment, and direct-closing rights (`SR-41`, `IHD-32 R13`).
   - **System (automatic):** Scheduled or event-driven transitions using the single adjustable clock (`SR-27`, `SR-32`, `SR-37`).
4. **Required field / precondition:**
   - **Assigned technician (`SR-13`, `SR-14`, `SR-21`, `IHD-32 R6`):** Technician must be present (caller takes the untaken `New` ticket or matches the current holder; on concurrent take, only the first succeeds).
   - **Hold reason (`SR-36`):** Required when moving `In Progress -> On Hold` (`waiting for part`, `waiting for user`, or `waiting for external company`).
   - **Direct closing reason (`SR-40`, `IHD-32 R12`):** Required when IT Manager or Fixed Deputy closes without requester confirmation (duplicate — must include original ticket number, requester left the company, or opened by mistake).
   - **Requester answer & reopen explanation (`SR-23`, `SR-24`, `SR-25`, `SR-26`):** `Confirm`, `Not solved` (with required short explanation), or `Not tested yet` on a `Resolved` ticket; `ReopenCount` and the priority determine whether a reopen stays with the holder (Normal `< 2`, Urgent `< 1`) or escalates to the IT Manager (Normal `>= 2`, 3rd `Not solved`; Urgent `>= 1`, 2nd `Not solved`; `CR-02`).
   - **Auto-close timer (`SR-27`, `SR-30`, `SR-32`, `IHD-32 R9`):** Configurable period (default 2 business days, Mon–Fri 08:30–17:30 excluding 2026–2027 public holidays) elapsed since `Resolved` with no answer or `Not tested yet`.
   - **Requester note/photo (`SR-37`, `IHD-32 R1/R11`):** Triggers automatic `On Hold -> In Progress` when hold reason is `waiting for user`.
   - *Note on resolution note:* `SR-21` does not require a mandatory resolution note to move `In Progress -> Resolved`. Ticket creation (`None -> New`, requiring `what happened` and `where`, `SR-06`–`SR-08`) and non-status holder changes (`SR-16` reassign, `SR-39` release to pool with short note) are separate operations.

### General Rules on Every Outcome

- **Allowed (`SR-31`):** Status updates to the requested status and an audit entry is recorded (`old value`, `new value`, `user`, `date/time` from the single clock `SR-32`).
- **Rejected (`SR-19`, `SR-31`):** Status stays unchanged, **no** audit entry is recorded, and the error message states the **current status** and the **allowed next statuses** (or the specific rule/field violation).

---

## 2. Decision Table – Change Status

| Rule | Current status | Requested status | User role | Required field / precondition | Outcome | Reason, side effects & rule ref |
| --- | --- | --- | --- | --- | --- | --- |
| **R1** | `New` | `In Progress` | IT staff (holder) | Technician present (takes untaken ticket / matches holder; first caller on concurrent take) | **Allowed** | Sets holder (if untaken), status becomes `In Progress`, audit recorded (`SR-13`, `SR-14`, `SR-18`, `SR-21`, `SR-31`, `IHD-32 R6`, `T1`, `T5`). |
| **R2** | `New` | `In Progress` | IT staff (any) | No technician given **or** ticket already taken by another IT staff member (concurrent take) | **Rejected** | Status stays `New`. A technician is required and only the first concurrent take succeeds (`SR-13`, `SR-14`, `T5`). |
| **R3** | `New` | `In Progress` | IT staff (non-holder), Requester (owner/other), IT Manager, Fixed Deputy, System | Any | **Rejected** | Status stays `New`. Only the holding IT staff member may move a ticket to `In Progress` (`SR-21`, `T4`). |
| **R4** | `New` | `Cancelled` | Requester (owner) | Ticket is `New` (work not started) | **Allowed** | Status becomes `Cancelled` (terminal); excluded from response/resolution metrics; audit recorded (`SR-18`, `SR-35`, `SR-38`, `T4`). |
| **R5** | `New` | `Cancelled` | IT staff (any), IT Manager, Fixed Deputy, Requester (other), System | Any | **Rejected** | Status stays `New`. Only the ticket's own requester may cancel a `New` ticket (`SR-38`, `T4`). |
| **R6** | `New` | `Closed` | IT Manager or Fixed Deputy | Direct closing reason present (duplicate with original ticket number, requester left, or opened by mistake) | **Allowed** | Status becomes `Closed` (terminal); closing reason shown to requester; audit recorded (`SR-18`, `SR-40`, `SR-41`, `IHD-32 R12/R13`, `T4`). |
| **R7** | `New` | `Closed` | IT Manager or Fixed Deputy | Direct closing reason missing, invalid, or duplicate without original ticket number | **Rejected** | Status stays `New`. Direct closing requires a valid reason (and original ticket number for duplicates) (`SR-40`, `IHD-32 R12`). |
| **R8** | `New` | `Closed` | Requester (owner/other), IT staff (any), System | Any | **Rejected** | Status stays `New`. Only IT Manager or Fixed Deputy may direct-close a `New` ticket (`SR-18`, `SR-40`, `SR-41`, `T4`). |
| **R9** | `New` | `New`, `On Hold`, `Resolved` | Any | Any | **Rejected** | Status stays `New`. Invalid transition (cannot skip `In Progress`). Error states `Current status: New` and allowed next statuses (`SR-18`, `SR-19`, `T2`). |
| **R10** | `In Progress` | `On Hold` | IT staff (holder) | Holder matches caller **and** valid hold reason present (`waiting for part`, `waiting for user`, or `waiting for external company`) | **Allowed** | Status becomes `On Hold`; hold reason shown to requester; response/resolution timers paused; audit recorded (`SR-18`, `SR-21`, `SR-36`, `SR-46`, `T1`, `T9`). |
| **R11** | `In Progress` | `On Hold` | IT staff (holder) | Hold reason missing or not one of the 3 valid reasons | **Rejected** | Status stays `In Progress`. Putting a ticket on hold requires a valid hold reason (`SR-36`, `T9`). |
| **R12** | `In Progress` | `On Hold` | IT staff (non-holder), Requester (owner/other), IT Manager, Fixed Deputy, System | Any | **Rejected** | Status stays `In Progress`. Only the holding IT staff member may move a ticket to `On Hold` (`SR-21`, `T4`). |
| **R13** | `In Progress` | `Resolved` | IT staff (holder) or IT Manager | Caller is the current holder or IT Manager | **Allowed** | Status becomes `Resolved`; creates simulated SMS + on-screen notification for requester; audit recorded (`SR-18`, `SR-21`, `SR-22`, `IHD-32 R7`, `T1`). |
| **R14** | `In Progress` | `Resolved` | IT staff (non-holder), Requester (owner/other), Fixed Deputy (unless holder), System | Any | **Rejected** | Status stays `In Progress`. Only the holding IT staff member or IT Manager may resolve a ticket (`SR-21`, `T4`). |
| **R15** | `In Progress` | `Closed` | IT Manager or Fixed Deputy | Direct closing reason present (duplicate with original ticket number, requester left, or opened by mistake) | **Allowed** | Status becomes `Closed` (terminal); closing reason shown to requester; audit recorded (`SR-18`, `SR-40`, `SR-41`, `IHD-32 R12/R13`, `T4`). |
| **R16** | `In Progress` | `Closed` | IT Manager or Fixed Deputy | Direct closing reason missing, invalid, or duplicate without original ticket number | **Rejected** | Status stays `In Progress`. Direct closing requires a valid reason (and original ticket number for duplicates) (`SR-40`, `IHD-32 R12`). |
| **R17** | `In Progress` | `Closed` | Requester (owner/other), IT staff (any), System | Any | **Rejected** | Status stays `In Progress`. Must move to `Resolved` for confirmation; only IT Manager/Fixed Deputy may direct-close (`SR-18`, `SR-40`, `T4`). |
| **R18** | `In Progress` | `New`, `In Progress`, `Cancelled` | Any | Any | **Rejected** | Status stays `In Progress`. Invalid transition (requester cannot cancel after work starts). Error states `Current status: In Progress` and allowed next statuses (`SR-18`, `SR-19`, `SR-38`, `T2`). |
| **R19** | `On Hold` | `In Progress` | IT staff (holder) | Holder matches caller (manual resume) | **Allowed** | Status becomes `In Progress`; audit recorded (`SR-18`, `SR-21`, `SR-37`, `T1`, `T9`). |
| **R20** | `On Hold` | `In Progress` | System (automatic, triggered by Requester owner) | Hold reason = `waiting for user` **and** requester adds a note or photo | **Allowed** | Status automatically becomes `In Progress`; holder notified; audit recorded (`SR-18`, `SR-37`, `IHD-32 R1/R11`, `T9`). |
| **R21** | `On Hold` | `In Progress` | System (automatic) | Hold reason is `waiting for part` or `waiting for external company`, **or** no requester note/photo added | **Rejected** | Status stays `On Hold`. Non-user holds end only manually by the holding IT staff member (`SR-37`, `T9`). |
| **R22** | `On Hold` | `In Progress` | IT staff (non-holder), Requester (owner/other, direct status change), IT Manager, Fixed Deputy | Any | **Rejected** | Status stays `On Hold`. Only the holding IT staff member (manually) or System (on user response for `waiting for user`) may resume (`SR-21`, `SR-37`, `T4`). |
| **R23** | `On Hold` | `Closed` | IT Manager or Fixed Deputy | Direct closing reason present (duplicate with original ticket number, requester left, or opened by mistake) | **Allowed** | Status becomes `Closed` (terminal); closing reason shown to requester; audit recorded (`SR-18`, `SR-40`, `SR-41`, `IHD-32 R12/R13`, `T4`). |
| **R24** | `On Hold` | `Closed` | IT Manager or Fixed Deputy | Direct closing reason missing, invalid, or duplicate without original ticket number | **Rejected** | Status stays `On Hold`. Direct closing requires a valid reason (and original ticket number for duplicates) (`SR-40`, `IHD-32 R12`). |
| **R25** | `On Hold` | `Closed` | Requester (owner/other), IT staff (any), System | Any | **Rejected** | Status stays `On Hold`. Must return to `In Progress` then `Resolved`; only IT Manager/Fixed Deputy may direct-close (`SR-18`, `SR-40`, `T4`). |
| **R26** | `On Hold` | `New`, `On Hold`, `Resolved`, `Cancelled` | Any | Any | **Rejected** | Status stays `On Hold`. Invalid transition (must return to `In Progress` first; cannot cancel after work starts). Error states `Current status: On Hold` and allowed next statuses (`SR-18`, `SR-19`, `SR-38`, `T2`). |
| **R27** | `Resolved` | `Closed` | Requester (owner) | Requester answer = `Confirm` | **Allowed** | Status becomes `Closed` (terminal); recorded as "confirmed by requester"; audit recorded (`SR-18`, `SR-23`, `SR-24`, `SR-47`, `T1`). |
| **R28** | `Resolved` | `Closed` | Requester (owner) | Requester answer missing, invalid, or `Not tested yet` | **Rejected** | Status stays `Resolved`. Closing by requester requires `Confirm`; `Not tested yet` keeps status `Resolved` and does **not** restart the auto-close timer (`SR-23`, `SR-27`, `T7`). |
| **R29** | `Resolved` | `Closed` | System (automatic) | Configurable auto-close period (default 2 business days) elapsed since `Resolved` with no answer or `Not tested yet` | **Allowed** | Status becomes `Closed` (terminal); recorded as "closed automatically"; audit recorded (`SR-18`, `SR-27`, `SR-30`, `SR-32`, `SR-47`, `T7`). |
| **R30** | `Resolved` | `Closed` | System (automatic) | Auto-close period has not yet elapsed | **Rejected** | Status stays `Resolved`. Automatic closing period has not elapsed (`SR-27`, `SR-30`, `T7`). *(Reminder sent after 1 business day, `SR-44`.)* |
| **R31** | `Resolved` | `Closed` | IT Manager or Fixed Deputy | Direct closing reason present (duplicate with original ticket number, requester left, or opened by mistake) | **Allowed** | Status becomes `Closed` (terminal); closing reason shown to requester; audit recorded (`SR-18`, `SR-40`, `SR-41`, `IHD-32 R12/R13`, `T4`). |
| **R32** | `Resolved` | `Closed` | IT Manager or Fixed Deputy | Direct closing reason missing, invalid, or duplicate without original ticket number | **Rejected** | Status stays `Resolved`. Direct closing requires a valid reason (and original ticket number for duplicates) (`SR-40`, `IHD-32 R12`). |
| **R33** | `Resolved` | `Closed` | IT staff (holder/non-holder), Requester (other) | Any | **Rejected** | Status stays `Resolved`. Only the ticket owner (`Confirm`), System (auto-close), or IT Manager/Fixed Deputy (direct close with reason) may close (`SR-23`, `SR-24`, `SR-27`, `SR-40`). |
| **R34** | `Resolved` | `In Progress` | Requester (owner) | Requester answer = `Not solved`, short explanation present, **and** `ReopenCount < 2` for a Normal ticket (1st or 2nd reopen) or `ReopenCount < 1` for an Urgent ticket (1st reopen) | **Allowed** | Status becomes `In Progress`; keeps the **same IT staff holder**; `ReopenCount` incremented by 1; explanation & audit recorded (`SR-18`, `SR-25`, `SR-26`, `IHD-32 R8`, `T6`). |
| **R35** | `Resolved` | `In Progress` | Requester (owner) | Requester answer = `Not solved`, short explanation present, **and** `ReopenCount >= 2` for a Normal ticket (3rd `Not solved`) or `ReopenCount >= 1` for an Urgent ticket (2nd `Not solved`, `CR-02`) | **Allowed (escalated)** | Status becomes `In Progress`; current holder **removed**; ticket **assigned to IT Manager** and **flagged** on dashboard; `ReopenCount` incremented by 1; explanation & audit recorded (`SR-18`, `SR-25`, `SR-26`, `SR-33`, `IHD-32 R8`, `T6`). |
| **R36** | `Resolved` | `In Progress` | Requester (owner) | Short explanation empty/missing, **or** requester answer missing / not `Not solved` | **Rejected** | Status stays `Resolved`. Reopening requires `Not solved` with a short explanation (`SR-23`, `SR-25`, `T6`). |
| **R37** | `Resolved` | `In Progress` | IT staff (any), IT Manager, Fixed Deputy, Requester (other), System | Any | **Rejected** | Status stays `Resolved`. Only the ticket's own requester may reopen a `Resolved` ticket via `Not solved` (`SR-23`, `SR-25`). |
| **R38** | `Resolved` | `New`, `On Hold`, `Resolved`, `Cancelled` | Any | Any | **Rejected** | Status stays `Resolved`. Invalid transition. Error states `Current status: Resolved. Allowed next statuses: Closed, In Progress.` (`SR-18`, `SR-19`, `T2`). |
| **R39** | `Closed` | `New`, `In Progress`, `On Hold`, `Resolved`, `Closed`, `Cancelled` | Any (all roles) | Any (including requester answers `Confirm`, `Not solved`, `Not tested yet`) | **Rejected** | Status stays `Closed`. Terminal state: a closed ticket cannot be changed and answers to it are rejected. Error: `Current status: Closed. Allowed next statuses: none.` (`SR-19`, `SR-20`, `SR-28`, `T3`). |
| **R40** | `Cancelled` | `New`, `In Progress`, `On Hold`, `Resolved`, `Closed`, `Cancelled` | Any (all roles) | Any | **Rejected** | Status stays `Cancelled`. Terminal state: a cancelled ticket cannot be changed. Error: `Current status: Cancelled. Allowed next statuses: none.` (`SR-19`, `SR-20`, `T3`). |

---

## 3. Completeness Check (All 36 Status Pairs)

Every cell in the 6 × 6 matrix maps to explicit rules in Section 2, confirming that every combination has a defined outcome:

| Current \ Requested | `New` | `In Progress` | `On Hold` | `Resolved` | `Closed` | `Cancelled` |
| --- | --- | --- | --- | --- | --- | --- |
| **`New`** | R9 (Reject) | R1–R3 | R9 (Reject) | R9 (Reject) | R6–R8 | R4–R5 |
| **`In Progress`** | R18 (Reject) | R18 (Reject) | R10–R12 | R13–R14 | R15–R17 | R18 (Reject) |
| **`On Hold`** | R26 (Reject) | R19–R22 | R26 (Reject) | R26 (Reject) | R23–R25 | R26 (Reject) |
| **`Resolved`** | R38 (Reject) | R34–R37 | R38 (Reject) | R38 (Reject) | R27–R33 | R38 (Reject) |
| **`Closed`** | R39 (Reject) | R39 (Reject) | R39 (Reject) | R39 (Reject) | R39 (Reject) | R39 (Reject) |
| **`Cancelled`** | R40 (Reject) | R40 (Reject) | R40 (Reject) | R40 (Reject) | R40 (Reject) | R40 (Reject) |
