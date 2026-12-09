# IT Help Desk – System Requirements

23 November 2026

The system is a web-based help desk where employees report IT problems, IT staff take and resolve them, and the IT Manager monitors the workload. The requirements below are based on the client interview held on 9 December 2026 and the decisions made after it.

## Login, roles and access

| ID | Requirement |
| --- | --- |
| SR-01 | The system shall allow users to log in with a company email address and a password. |
| SR-02 | The system shall reject registration with an email address outside the company domain. |
| SR-03 | The system shall support three roles: requester, IT staff and IT Manager. |
| SR-04 | The system shall be usable from any web browser, including a mobile phone browser. |

## Ticket creation

| ID | Requirement |
| --- | --- |
| SR-05 | The system shall allow a requester to create a ticket with three fields: what happened, where it happened and a proposed priority. |
| SR-06 | If "what happened" or "where" is empty, the system shall not create the ticket and shall return an error naming the missing field. |
| SR-07 | Priority shall be either "Urgent" or "Normal". If no priority is given, the system shall set "Normal"; any other value shall be rejected. |
| SR-08 | The system shall save a new ticket with status "New", a unique number and its creation date and time. |
| SR-09 | A requester shall be able to see the status of all tickets they created, including past tickets, and the IT staff member handling each one. |
| SR-10 | A requester shall not be able to see tickets created by other users. |

## Classification and assignment

| ID | Requirement |
| --- | --- |
| SR-11 | Only IT staff shall be able to change a ticket's priority. |
| SR-12 | IT staff shall be able to set a ticket type: password, printer, network, hardware, software or other. |
| SR-13 | IT staff shall be able to take a "New" ticket themselves. A ticket shall be held by only one IT staff member at a time. |
| SR-14 | If two IT staff members try to take the same ticket at the same time, only the first request shall succeed and the second shall be rejected. |
| SR-15 | IT staff shall be able to list the tickets they hold. |
| SR-16 | The IT Manager shall be able to reassign a ticket to another IT staff member. |

## Status workflow

| ID | Requirement |
| --- | --- |
| SR-17 | A ticket shall always be in one of these statuses: New, In Progress, On Hold, Resolved, Closed. |
| SR-18 | The system shall allow only these transitions: New → In Progress, In Progress → On Hold, On Hold → In Progress, In Progress → Resolved, Resolved → Closed, Resolved → In Progress. |
| SR-19 | The system shall reject every other transition, leave the ticket's status unchanged and state the current status and the allowed next statuses in the error message. |
| SR-20 | A ticket in "Closed" status shall not be changed. |
| SR-21 | Only the IT staff member holding the ticket shall be able to move it to In Progress, On Hold or Resolved. |
| SR-22 | When a ticket moves to "Resolved", the system shall create an SMS notification for the requester through the simulated SMS service. |
| SR-23 | The requester shall be able to give one of three answers to a "Resolved" ticket: Confirm, Not solved, Not tested yet. |
| SR-24 | If the requester answers "Confirm", the system shall set the ticket to "Closed". |
| SR-25 | If the requester answers "Not solved", the system shall move the ticket to "In Progress" with the same IT staff member and increase its reopen count by 1. |
| SR-26 | A ticket shall be reopened at most 2 times. On a third "Not solved" answer, the system shall reject the request, keep the ticket in "Resolved" and flag it for the IT Manager. |
| SR-27 | If the requester answers "Not tested yet" or does not answer, the system shall set the ticket to "Closed" 2 business days after it moved to "Resolved". A "Not tested yet" answer shall not restart this period. |
| SR-28 | Answers to a ticket in "Closed" status shall be rejected. |
| SR-29 | If a "New" ticket is not moved to "In Progress" within 1 working hour (Urgent) or 1 business day (Normal), the system shall mark it as overdue. |
| SR-30 | The system shall count business days as Monday to Friday and working hours as 09:00 to 18:00. |
| SR-31 | The system shall record each successful status change with the old status, the new status, the role of the user who made it and the date and time. Rejected changes shall not be recorded. |
| SR-32 | The system shall use a single clock source, adjustable in tests, for all date and time calculations. |

## Service dashboard

| ID | Requirement |
| --- | --- |
| SR-33 | The IT Manager and IT staff shall be able to see open tickets by status, priority and type on one screen. |
| SR-34 | The dashboard shall show overdue tickets and tickets flagged for the IT Manager separately. |
| SR-35 | The dashboard shall show the average resolution time, measured from ticket creation until the ticket is "Closed". |

## Non-functional requirements

| ID | Requirement | Measurement conditions |
| --- | --- | --- |
| NFR-01 | 5 out of 5 first-time test users shall create a ticket from a mobile phone without help in 60 seconds or less. | Mobile browser; task: report a broken barcode scanner |
| NFR-02 | 95% of ticket creation and status change requests shall be answered within 500 ms. | 200 requests; local Docker environment; database with 5,000 synthetic tickets |
| NFR-03 | 100% of stored passwords shall be salted hashes. | Verified by an automated test |
| NFR-04 | A team member other than the author shall start the system using the setup guide in 15 minutes or less. | Clean machine with Docker installed |

SR-26, SR-29 and SR-30 are awaiting client confirmation.
