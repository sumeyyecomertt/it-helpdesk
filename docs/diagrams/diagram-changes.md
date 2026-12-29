# How the diagrams changed during the project

| Item | Detail |
|---|---|
| Jira task | IHD-85 – Final update of SRS, UML and traceability |
| Checked against | Code of [#90](https://github.com/sumeyyecomertt/it-helpdesk/pull/90), commit `da17229` (29 December 2026) |

Each diagram has a `.drawio` source and a `.png` export with the same name.

## Use case diagram ([use-case.png](use-case.png))

- **First version (IHD-12, 9 December):** three actors and nine use cases, drawn before the client interview. A ticket could be reopened fewer than 2 times.
- **Final version (IHD-85):**
  - Added: register, log in and out (IHD-72), view open tickets (IHD-74), view simulated SMS (IHD-71), automatic closing by a timer (IHD-70), and a general "Logged-in user" actor.
  - Reopening is no longer refused at a limit. The 3rd "Not solved" (2nd for Urgent) escalates the ticket to the IT Manager (IHD-55, CR-02).
  - The IT Manager can also view open tickets and resolve a ticket (IHD-92).
  - Added after the client decisions of 29 December: view overdue notifications (SR-42) and view management report (SR-47).
  - Classify Ticket is grey: its rules are in Core, but no API endpoint or page uses them yet (SR-11, SR-12).

## Class diagram ([class.png](class.png))

- **First version (IHD-27, 10 December):** User, Ticket with two methods, and four enumerations, as a plan before most of the code.
- **Final version (IHD-85):**
  - Ticket has the fields and methods of the final code: take, answer, reassign, automatic closing, escalation, overdue check, On Hold time.
  - Added: StatusChange (IHD-56), BusinessCalendar (IHD-69), the SMS classes (IHD-71), CompanyEmail (IHD-72), DashboardSummary (IHD-73), RequesterAnswer (IHD-54) and the type NewEmployeeRequest (IHD-57).
  - Added after the client decisions of 29 December: OnHoldReason and PutOnHold (SR-36), the overdue notification rule (SR-42), ManagementReport with TakenAt and ClosedAutomatically (SR-47), closing by the requester only (IHD-94) and UseClock (SR-32).
  - User became UserAccount with a password hash (IHD-72). A ticket stores the email of its requester and holder, not a User object.

## State diagram ([ticket-state.png](ticket-state.png))

- **First version (IHD-28, 10 December):** the same five statuses. IT staff started work in a separate step, and a ticket could be reopened only twice.
- **Final version (IHD-85):**
  - Taking a ticket moves it to In Progress at once (IHD-51, R6). Starting work separately remains only for a ticket that the IT Manager assigned (IHD-58).
  - A second "Not solved" transition shows the escalation, with different limits for Normal and Urgent (IHD-55, IHD-61).
  - The IT Manager can also resolve (IHD-92). "Not tested yet" and the 15-minute check for automatic closing are shown (IHD-70).
  - Putting a ticket On Hold needs a reason, which is removed when work continues (SR-36).
- The two deviations from these rules, D1 and D2, are fixed ([traceability.md](../requirements/traceability.md#deviations-between-the-code-and-the-rules)), so the diagram and the code agree.

## Sequence 1 – create and take ([sequence-create-and-take.png](sequence-create-and-take.png))

- **First version (IHD-64, 16 December):** the requester, the IT staff member and the role were sent in the request.
- **Final version (IHD-85):** the API reads the user's email and role from the login cookie (IHD-72), so the requests no longer carry them. The history entry of Take is shown (IHD-56), and Take checks that the ticket is New (IHD-93).

## Sequence 2 – concurrent take ([sequence-concurrent-take.png](sequence-concurrent-take.png))

- **First version (IHD-64, 16 December):** two IT staff take the same ticket; the `Version` column lets only the first save succeed.
- **Final version (IHD-85):** the same rule and result. The requests use the login cookie (IHD-72), and the log entry for the rejected take is shown (IHD-59).
