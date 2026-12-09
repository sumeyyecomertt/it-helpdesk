# Use Case Diagram – IT Help Desk System

![Use case diagram](use-case.png)

## Explanation

The diagram shows the IT Help Desk System boundary with three actors outside it: the Requester, who creates tickets, follows their own tickets and answers a resolved ticket; the Technician (IT staff), who classifies, takes, works on and resolves tickets; and the IT Manager, who reassigns tickets and monitors the dashboard. Each actor is connected only to the use cases its role may perform under the system requirements: for example, only Technicians change priority, type and status (SR-11, SR-12, SR-21), and only the IT Manager reassigns a ticket (SR-16). Reopen Ticket extends Respond to Resolved Ticket because it happens only when the requester answers "Not solved" and the ticket has been reopened fewer than two times (SR-25, SR-26); Log In is a precondition of every use case and is not drawn, and automatic closing, overdue marking and the simulated SMS are system behaviour triggered by the clock or by status changes rather than by an actor. Out of scope are the weekly and monthly management reports, real SMS sending, single sign-on, a native mobile app, external email integration and automatic machine diagnosis; senior management and warehouse operations are stakeholders but not actors, because they do not use the system.

## Traceability to user stories and requirements

| Use case | Actor(s) | MVP capability (user stories) | Requirements |
|---|---|---|---|
| Create Ticket | Requester | 1 – Ticket creation (US-01 – US-03, US-16) | SR-05 – SR-08 |
| View Own Tickets | Requester | 1 – Ticket creation (US-01 – US-03, US-16) | SR-09, SR-10 |
| Respond to Resolved Ticket | Requester | 4 – Status workflow (US-04 – US-06, US-13 – US-15, US-19, US-20) | SR-23, SR-24, SR-27, SR-28 |
| Reopen Ticket («extend») | Requester | 4 – Status workflow | SR-25, SR-26 |
| Classify Ticket | Technician | 2 – Classification (US-07, US-08) | SR-11, SR-12 |
| Take Ticket | Technician | 3 – Assignment (US-09 – US-12) | SR-13, SR-14 |
| View Assigned Tickets | Technician | 3 – Assignment (US-09 – US-12) | SR-15 |
| Change Ticket Status | Technician | 4 – Status workflow | SR-17 – SR-22 |
| Reassign Ticket | IT Manager | 3 – Assignment (US-09 – US-12) | SR-16 |
| View Dashboard | Technician, IT Manager | 5 – Service dashboard (US-17) | SR-33 – SR-35 |
