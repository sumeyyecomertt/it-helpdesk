# Client Interview – Raw Notes

|Item|Detail|
|-|-|
|Date|25 November 2026, about 14:56–15:12|
|Format|Text interview, in Turkish; notes in English|
|Interviewer|Sema Erol (Product Owner)|
|Note-taker|Naciye Nur Akkuş|
|Client role-player|Kemal Aydın, IT Manager, Aydın Lojistik A.Ş. |
|Questions|IHD-10 interview questions Q1–Q15|

These are raw notes: the client's answers, question by question. They are not approved requirements.

## Context the client gave at the start

* Recent example (this morning): at 07:40 a warehouse shift supervisor phoned the IT Manager's mobile because a barcode scanner would not start. The manager was in traffic, Okan was at the other warehouse, Selin saw the WhatsApp message at 08:30. Okan arrived around 09:15. Cause: empty battery and a broken charging station. A 5-minute fix took 1.5 hours; shipping slowed and nobody knew who was handling it. This happens several times a week.

## Answers

### Q1 – Current process and where time is lost

* Steps today: employee notices problem → often tries to fix it or asks a colleague (in warehouses, tells the shift supervisor first; up to 30 minutes lost) → reports by phoning the IT Manager's mobile (most common), the shared email address, walking to the IT room, or WhatsApp to a known IT person → whoever receives it fixes it or passes it to the IT Manager, who assigns by phone/WhatsApp (no record) → IT goes on site or connects remotely; if a part is needed, a purchase request is made (2–5 days) and the ticket becomes invisible → when done, IT usually tells the user verbally, sometimes not at all.
* Time lost: (1) reaching the right person (biggest); (2) missing information, call-backs; (3) waiting for parts, ticket forgotten; (4) shift hours: warehouses work 06:00–22:00 in two shifts, IT works 08:30–17:30; problems outside IT hours reach the manager's mobile or wait until the next morning.

### Q2 – Biggest problems, recent examples

* Requests get lost: HR requested a laptop for a new employee via the shared email; for two weeks everyone assumed someone else handled it; the employee started without a computer.
* Two people work on the same request: an accounting employee wrote to the shared email and to Selin; both Selin and Murat reset the password; the account locked; a 5-minute job took an hour.
* Requesters do not know the status and phone repeatedly (the shift supervisor called three times this morning).
* The IT Manager has no numbers when management asks what IT does.

### Q3 – Information needed to start without calling back

* Required: what happened (specific, not just "doesn't work"); where (head office / warehouse 1 / warehouse 2, floor, line or desk).
* Useful but optional: device asset tag (every device has a label such as BT-0123); a photo of the error message; whether others nearby have the same problem (if yes, probably network → Murat).
* Requester name and phone should come from the login, not be asked again.
* Most often left out: location, asset tag, error message.
* Client: keep "what happened" and "where" required; asset tag and photo optional. Making the asset tag required would make warehouse staff abandon the form.

### Q4 – Devices and places; what requesters see afterwards

* Devices/places: head office desktop PCs; warehouse staff mainly on mobile phones (company or personal); a shared PC at each warehouse shift supervisor's desk (risk: users forget to log out, the next person reports in their name); 10–15 field sales staff need access from outside the company network.
* Requesters should see: status; name of the IT person handling it; short IT notes (e.g., "part ordered, arrives Thursday"); the hold reason when waiting; time of the last update; their past tickets.
* Requesters should be able to: add information or a photo later; cancel their own ticket before IT starts work (not after; then they should tell IT).

### Q5 – Most common problems and grouping

* Client estimates (no records exist): password/account about half; printer \~15%; hardware (PC, scanner, screen) 10–15%; network/internet \~10%; software (warehouse management system, Office, email) \~10%; new employee setup and access requests: few but long.
* Usual handlers: password – whoever is free (fastest Selin); printer and hardware – Selin at head office, Okan at warehouses; network – Murat; software – Selin if simple, Murat for the warehouse system; new employee/requests – the IT Manager distributes.
* Client accepts the type list password, printer, network, hardware, software, other, **and asks to add "New employee / request"**, because planned work should not count as faults in reports.
* Routing needs both **type and location**; with both visible, self-taking works.

### Q6 – Urgency

* Urgent if the problem stops work (shipping, warehouse system, invoicing) or affects many people; otherwise Normal. Job title should not decide urgency.
* The requester proposes urgency; all IT staff (not only the manager) may change it.
* When IT lowers urgency (Urgent → Normal), a short reason is required and the requester sees it.
* Every change records who and when; the manager wants to review how often urgency is lowered.

### Q7 – Dividing work

* Today: on paper the IT Manager assigns; in practice whoever is reached does it. Rough split: Murat network/server, Selin head office desktops, Okan warehouses, passwords whoever is free.
* Wanted: IT staff take tickets themselves (confirmed). Concerns from the team: hard tickets may be left untaken → the IT Manager must be able to see untaken tickets and assign them. Selin's idea: limit of 5 open tickets per person at a time (nice to have, not required).
* The handler's name must appear to the requester as soon as the ticket is taken.

### Q8 – Moving a ticket to another person

* The IT Manager can reassign any ticket to anyone.
* Murat is the manager's deputy and needs the same right when the manager is absent ("deputy" concept or a way to grant the right).
* The current holder may release their ticket back to the pool with a short note, but may not assign it directly to a colleague.
* Notes and history move with the ticket; the requester sees the new name; every transfer is recorded (who, to whom, when).
* Nice to have: move all open tickets of a person on leave in one step; not needed in the first version.

### Q9 – Status steps and names

* Open → In Progress → On Hold → Resolved → Closed, plus **Cancelled** (requester cancels before work starts).
* On Hold requires a reason, visible to the requester: waiting for part, waiting for user, waiting for external company (software vendor, internet provider).
* Requester should see "Resolved, waiting for your confirmation".
* Client prefers the name **"Closed"** over "Completed".
* If the ticket is On Hold for "waiting for user" and the user adds a note or photo, it should return to In Progress automatically and the holder should see it. For part and external-company waits, IT moves it back manually.

### Q10 – Who says solved, who closes

* Resolved: the IT staff member holding the ticket; the IT Manager can too.
* Closed: normally the requester, by confirming; otherwise the system after the auto-close period.
* Exceptions: the IT Manager (and deputy Murat only) may close directly without requester confirmation for duplicates, requesters who have left the company, and tickets opened by mistake; a reason is required. Selin and Okan must not have this right.
* For "New employee" tickets, the person who requested it (e.g., HR) confirms.

### Q11 – Reopening and reopen limit

* "Not solved" returns the ticket to In Progress with the same IT person; the requester must write a short explanation.
* Up to **2** reopens are acceptable.
* On the **third** "not solved": the answer must **not be rejected**. The ticket reopens, is removed from the current holder and goes to the IT Manager, who reassigns it or takes it.
* A Closed ticket cannot be reopened; the requester opens a new ticket and can link it to the old one.

### Q12 – No confirmation

* Confirms yesterday's rule: if no answer or "Not tested yet", the ticket closes automatically 2 business days after Resolved; "Not tested yet" does not restart the period.
* New: a reminder to the requester after 1 business day ("will close automatically tomorrow").
* The period (2 business days) should be a setting the manager can change without a programmer.
* Reports should separate "confirmed by requester" from "closed automatically".
* Business days follow the IT team: Monday–Friday. Warehouses also work half-day Saturday; IT does not.

### Q13 – Response times, hours, holidays

* IT working hours: Monday–Friday **08:30–17:30**, no shifts; lunch break is not deducted.
* Urgent: taken (In Progress) within **30 minutes** of working time. Normal: within **4 working hours**. Resolution time not measured for now.
* Tickets created outside working hours: the clock starts at 08:30 on the next working day.
* Official public holidays are not counted; half-day holiday eves end at 13:00 (nice to have in the first version); the IT Manager enters the holiday list once a year.
* An on-call arrangement for nights is the client's own matter, not part of the system.

### Q14 – Late tickets

* Overdue tickets appear at the top of the dashboard, highlighted.
* Urgent not taken in 30 minutes: notify the IT Manager and all IT staff. Normal not taken in 4 hours: notify the IT Manager only. When the manager is away, notifications go to Murat. Channel (SMS, on-screen) is the team's choice.
* No "your ticket is late" message to the requester.
* Time On Hold does not count towards response or resolution time.
* On Hold for more than **5 business days**: notify the IT Manager.
* Urgency must **not** rise automatically when a ticket is late; the manager decides.

### Q15 – Dashboard and management numbers

* Morning screen, in order: overdue tickets; untaken tickets (and how many are Urgent); open tickets per IT person; counts by status (In Progress, On Hold, Resolved awaiting confirmation); tickets escalated to the manager (third reopen, On Hold > 5 business days). All on one screen without scrolling; details on click.
* Weekly/monthly management numbers: opened vs closed; share of tickets started within target time; tickets by type; average resolution time excluding On Hold; tickets solved per person (for balancing, not blame); reopened tickets and auto-closed tickets; tickets by location.
* If only three for the first version: opened vs closed, share started within target time, tickets by type.

## Differences from the 9 December decisions (for IHD-9 and IHD-15)

|Topic|9 December|10 December answer|
|-|-|-|
|Third "not solved"|Proposed: rejected, stays Resolved, flagged|Not rejected: reopens and goes to the IT Manager|
|Response times|Proposed: Urgent 1 working hour, Normal 1 business day|Urgent 30 minutes, Normal 4 working hours|
|Working hours|Proposed: 09:00–18:00|08:30–17:30, Monday–Friday; public holidays excluded|
|Statuses|New, In Progress, On Hold, Resolved, Closed|Adds Cancelled; On Hold needs a reason; "Closed" preferred over "Completed"|
|Ticket types|Six types|Adds "New employee / request"|
|Assignment|IT staff take tickets themselves|Also: IT Manager (and deputy) assign and reassign; holder can release to pool with a note|
|Priority changes|Only IT staff|All IT staff; lowering requires a reason visible to the requester|
|Closing|Requester or auto-close|Also: IT Manager/deputy can close duplicates etc. with a reason|
|Reports|Deferred|Client named three for the first version|

## Open after this interview

* Notification channel for overdue and reminder messages (client left it to the team).
* Whether half-day holiday eves are in the first version (client: nice to have).
* Whether the 5-open-tickets-per-person limit is in scope (client: nice to have).
* Bulk reassignment for absent staff (client: not needed in the first version).
* How the deputy right is granted (fixed deputy or assignable).

