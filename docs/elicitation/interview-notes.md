# Client Interview Notes – IT Help Desk

| Item | Detail |
|---|---|
| Jira task | IHD-19 – Interview notes |
| Due | 26 November 2026 |
| Format | Text interview in Turkish; notes in English |
| Interviewer | Sema Erol (Product Owner) |
| Note-taker | Naciye Nur Akkuş |
| Client | Kemal Aydın, IT Manager, Aydın Lojistik A.Ş. – simulated client, role-played by Claude (AI assistant). No real company or person is involved. |
| Questions used | `docs/elicitation/interview-questions.md` (IHD-10, Q1–Q15) |
| Shared with | Sema Erol (user stories, IHD-9), Murad (status rules, IHD-15) |

**Status.** Everything below records what the client said. Requirement candidates are **Not approved** until the Product Owner accepts them and they are entered in the requirements table.

---

## 1. Context the client gave at the start

This morning at 07:40 a warehouse shift supervisor phoned the IT Manager's mobile because a barcode scanner would not start. The manager was in traffic, Okan was at the other warehouse, and Selin only saw the WhatsApp message at 08:30. Okan arrived around 09:15. The cause was an empty battery and a broken charging station: a 5-minute fix took 1.5 hours, shipping slowed down, and nobody knew who was handling it. This happens several times a week.

---

## 2. Questions and answers

### Current process

**Q1. Walk us through what happens today from the moment an employee notices an IT problem until it is fixed. Who is involved at each step, and where does time get lost?**

- Steps today: the employee notices the problem → often tries to fix it or asks a colleague (in the warehouses they tell the shift supervisor first; up to 30 minutes lost) → reports it by phoning the IT Manager's mobile (most common), the shared email address, walking to the IT room, or WhatsApp to a known IT person → whoever receives it fixes it or passes it to the IT Manager, who assigns it by phone or WhatsApp (no record) → IT goes on site or connects remotely; if a part is needed, a purchase request is made (2–5 days) and the request becomes invisible → when it is done, IT usually tells the user verbally, sometimes not at all.
- Where time is lost: (1) reaching the right person (biggest); (2) missing information and call-backs; (3) waiting for parts, request forgotten; (4) shift hours: the warehouses work 06:00–22:00 in two shifts, IT works 08:30–17:30, so problems outside IT hours reach the manager's mobile or wait until the next morning.

**Q2. Which problems with the current way of reporting and following IT requests cause you the most trouble? Can you give a recent example?**

- Requests get lost: HR asked for a laptop for a new employee via the shared email; for two weeks everyone assumed someone else was handling it, and the employee started without a computer.
- Two people work on the same request: an accounting employee wrote to the shared email and to Selin; both Selin and Murat reset the password, the account locked, and a 5-minute job took an hour.
- Requesters do not know the status and phone repeatedly (the shift supervisor called three times this morning).
- The IT Manager has no numbers when management asks what IT does.

### Ticket information

**Q3. What information do you need from an employee to start working on a problem without calling them back, and what do people usually leave out?**

- Required: what happened (specific, not just "doesn't work"); where (head office / warehouse 1 / warehouse 2, floor, line or desk).
- Useful but optional: device asset tag (every device has a label such as BT-0123); a photo of the error message; whether others nearby have the same problem (if yes, probably network → Murat).
- Requester name and phone should come from the login, not be asked again.
- Most often left out: location, asset tag, error message.
- Keep "what happened" and "where" required; asset tag and photo optional. Making the asset tag required would make warehouse staff abandon the form.

**Q4. From which devices and places should employees be able to report a problem, and what should they be able to see about their request afterwards?**

- Devices and places: desktop PCs at head office; warehouse staff mainly on mobile phones (company or personal); a shared PC at each warehouse shift supervisor's desk (risk: users forget to log out and the next person reports in their name); 10–15 field sales staff need access from outside the company network.
- Requesters should see: status; name of the IT person handling it; short IT notes (e.g. "part ordered, arrives Thursday"); the hold reason while waiting; time of the last update; their past tickets.
- Requesters should be able to: add information or a photo later; cancel their own ticket before IT starts work (not after; then they should tell IT).

### Categories and priorities

**Q5. What kinds of problems does your team handle most often, and how would you group them so that the right person picks them up?**

- Estimated share (no records exist): password/account about half; printer about 15%; hardware (PC, scanner, screen) 10–15%; network/internet about 10%; software (warehouse management system, Office, email) about 10%; new employee setup and access requests few but long.
- Usual handlers: password – whoever is free (fastest Selin); printer and hardware – Selin at head office, Okan at the warehouses; network – Murat; software – Selin if simple, Murat for the warehouse system; new employee / requests – the IT Manager distributes them.
- The client accepts the types password, printer, network, hardware, software, other, and asks to add **"New employee / request"**, because planned work should not count as faults in reports.
- Routing needs both **type and location**; with both visible, IT staff can take tickets themselves.

**Q6. How do you decide that one problem is more urgent than another? Who should be allowed to set the urgency, and who should be allowed to change it?**

- Urgent if the problem stops work (shipping, warehouse system, invoicing) or affects many people; otherwise Normal. Job title should not decide urgency.
- The requester proposes urgency; all IT staff (not only the manager) may change it.
- When IT lowers urgency (Urgent → Normal), a short reason is required and the requester sees it.
- Every change records who and when; the manager wants to review how often urgency is lowered.

### Assignment

**Q7. How is work divided within your team today, and how should it be decided who handles a new request?**

- Today: on paper the IT Manager assigns; in practice whoever is reached does it. Rough split: Murat network/server, Selin head office desktops, Okan warehouses, passwords whoever is free.
- Wanted: IT staff take tickets themselves (confirmed). The team's concern: hard tickets may be left untaken, so the IT Manager must be able to see untaken tickets and assign them.
- Selin's idea: a limit of 5 open tickets per person at a time (nice to have, not required).
- The handler's name must appear to the requester as soon as the ticket is taken.

**Q8. When a request needs to move to another team member, for example because of workload or absence, how should that happen and who should be allowed to do it?**

- The IT Manager can reassign any ticket to anyone.
- Murat is the manager's deputy and needs the same right when the manager is absent ("deputy" concept or a way to grant the right).
- The current holder may release their ticket back to the pool with a short note, but may not assign it directly to a colleague.
- Notes and history move with the ticket; the requester sees the new name; every transfer is recorded (who, to whom, when).
- Nice to have: move all open tickets of a person on leave in one step; not needed in the first version.

### Status steps, closing and reopening

**Q9. Which steps does a request go through from being reported until it is finished, including times when your team is waiting for a part or for the user? How would you name these steps?**

- Open → In Progress → On Hold → Resolved → Closed, plus **Cancelled** (the requester cancels before work starts).
- On Hold requires a reason that the requester can see: waiting for part, waiting for user, waiting for external company (software vendor, internet provider).
- The requester should see "Resolved, waiting for your confirmation".
- The client prefers the name **"Closed"** over "Completed".
- If a ticket is On Hold for "waiting for user" and the user adds a note or photo, it returns to In Progress automatically and the holder sees it. For part and external-company waits, IT moves it back manually.

**Q10. Who should be able to say that a problem is solved, and who should decide that a request is finally closed? Why?**

- Resolved: the IT staff member holding the ticket; the IT Manager can too.
- Closed: normally the requester, by confirming; otherwise the system after the automatic closing period.
- Exceptions: the IT Manager (and deputy Murat only) may close directly without requester confirmation for duplicates, requesters who have left the company and tickets opened by mistake; a reason is required. Selin and Okan must not have this right.
- For "New employee / request" tickets, the person who asked for it (e.g. HR) confirms.

**Q11. What should happen when a requester says the problem is still there after your team marked it as solved? How many times should a request be reopened before someone else steps in, and who should that be?**

- "Not solved" returns the ticket to In Progress with the same IT person; the requester must write a short explanation.
- Up to **2** reopens are acceptable.
- On the **third** "Not solved" the answer must **not be rejected**: the ticket reopens, is removed from the current holder and goes to the IT Manager, who reassigns it or takes it.
- A Closed ticket cannot be reopened; the requester opens a new ticket and can link it to the old one.

**Q12. What should happen to a solved request if the requester never confirms the fix or does not answer at all?**

- Confirms the existing rule: with no answer or "Not tested yet", the ticket closes automatically 2 business days after Resolved; "Not tested yet" does not restart the period.
- New: a reminder to the requester after 1 business day ("will close automatically tomorrow").
- The period (2 business days) should be a setting the manager can change without a programmer.
- Reports should separate "confirmed by requester" from "closed automatically".
- Business days follow the IT team: Monday–Friday. The warehouses also work half a day on Saturday; IT does not.

### Deadlines

**Q13. How quickly should your team start working on an urgent problem and on a normal one? Which working days and hours, shifts and holidays should these times follow?**

- IT working hours: Monday–Friday **08:30–17:30**, no shifts; the lunch break is not deducted.
- Urgent: taken (In Progress) within **30 minutes** of working time. Normal: within **4 working hours**. Resolution time is not measured for now.
- Tickets created outside working hours: the clock starts at 08:30 on the next working day.
- Official public holidays are not counted; half-day holiday eves end at 13:00 (nice to have in the first version); the IT Manager enters the holiday list once a year.
- An on-call arrangement for nights is the client's own matter, not part of the system.

**Q14. When a request waits longer than it should, what should happen and who needs to know?**

- Overdue tickets appear at the top of the dashboard, highlighted.
- Urgent not taken within 30 minutes: notify the IT Manager and all IT staff. Normal not taken within 4 hours: notify the IT Manager only. When the manager is away, notifications go to Murat. The channel (SMS, on-screen) is the team's choice.
- No "your ticket is late" message to the requester.
- Time On Hold does not count towards response or resolution time.
- On Hold for more than **5 business days**: notify the IT Manager.
- Urgency must **not** rise automatically when a ticket is late; the manager decides.

### Dashboard

**Q15. What would you want to see on one screen first thing in the morning to plan the day, and which numbers do you need when senior management asks what the IT team is doing?**

- Morning screen, in this order: overdue tickets; untaken tickets (and how many are Urgent); open tickets per IT person; counts by status (In Progress, On Hold, Resolved awaiting confirmation); tickets escalated to the manager (third reopen, On Hold more than 5 business days). All on one screen without scrolling; details on click.
- Weekly/monthly management numbers: opened vs closed; share of tickets started within target time; tickets by type; average resolution time excluding On Hold; tickets solved per person (for balancing, not blame); reopened and automatically closed tickets; tickets by location.
- If only three for the first version: opened vs closed, share started within target time, tickets by type.

---

## 3. Findings

| # | Finding | Source |
|---|---|---|
| F1 | The main cost today is reaching the right person: requests arrive by phone, email, WhatsApp and in person, with no single record, so they get lost or are handled twice. | Context, Q1, Q2 |
| F2 | Requesters do not know the status and keep phoning, which interrupts IT. Showing status, handler name and short notes would remove most of these calls. | Q2, Q4 |
| F3 | Missing location, asset tag and error details cause call-backs, but too many required fields would make warehouse staff abandon the form. Only "what happened" and "where" should be required. | Q3 |
| F4 | Warehouse staff report mainly from mobile phones and shared PCs, and field sales staff work outside the company network, so the system must work on phones and from outside the network. | Q4 |
| F5 | Routing works when both type and location are visible; with these, IT staff can take tickets themselves, and the manager steps in only for untaken tickets. | Q5, Q7 |
| F6 | Planned work ("New employee / request") must be separated from faults so that fault numbers in reports are not inflated. | Q5, Q10 |
| F7 | Control over priority, closing and reassignment is shared but audited: all IT staff may change urgency with a visible reason, but only the IT Manager and the deputy may reassign or close without confirmation. | Q6, Q8, Q10 |
| F8 | The status flow needs a Cancelled status and an On Hold reason; waiting for the user should end automatically when the user responds. | Q9 |
| F9 | The third "Not solved" should escalate to the IT Manager instead of being rejected; this differs from the earlier proposal. | Q11 |
| F10 | Response targets are tighter than proposed (30 minutes / 4 working hours) and are measured in IT working hours (08:30–17:30, Monday–Friday, public holidays excluded). | Q13 |
| F11 | Late tickets should be made visible and escalated to the manager, but should not change urgency automatically or alarm the requester. | Q14 |
| F12 | The manager needs a single morning screen focused on overdue, untaken and escalated tickets, and three numbers for management in the first version. | Q15 |

---

## 4. Assumptions

These are the team's assumptions, not statements by the client. Each needs confirmation.

| # | Assumption | Related |
|---|---|---|
| A1 | The status the client calls "Open" is the same as "New" in our earlier notes; we use one name in the system. | Q9 |
| A2 | The shared PCs at the warehouse supervisor desks need automatic logout after a period of inactivity to stop people reporting in someone else's name. | Q4 |
| A3 | The system is a web application reachable from outside the company network with the same login, so no VPN is needed for field sales staff. | Q4 |
| A4 | There is one deputy (Murat) at a time, and the deputy has the same rights as the IT Manager only while the manager is marked absent. | Q8, Q10, Q14 |
| A5 | "New employee / request" tickets follow the same status flow and response times as other tickets, except that the person who asked for them confirms. | Q5, Q10 |
| A6 | Cancelled tickets are excluded from response-time and resolution-time numbers. | Q9, Q15 |
| A7 | Until the team chooses the notification channel, overdue alerts and reminders are shown on screen; SMS remains simulated. | Q12, Q14 |
| A8 | The 30-minute and 4-hour targets count from ticket creation to the first move to In Progress, using IT working hours only. | Q13 |

---

## 5. Open questions

| # | Question | Owner | Status |
|---|---|---|---|
| O1 | Which channel should overdue alerts and confirmation reminders use (on-screen, SMS or both)? The client left it to the team. | Team | Open |
| O2 | Are half-day holiday eves (ending at 13:00) in the first version? The client called it nice to have. | Sema | Open |
| O3 | Is the limit of 5 open tickets per person in scope? The client called it nice to have. | Sema | Open |
| O4 | Is bulk reassignment for absent staff left out of the first version? The client said it is not needed now. | Sema | Open |
| O5 | How is the deputy right granted: a fixed deputy, or a right the IT Manager can give to someone? | Murad | Open |
| O6 | Should the On Hold limit of 5 business days use the same business-day calendar and holiday list as the response targets? | Murad | Open |
| O7 | Who can see linked tickets when a requester opens a new ticket that refers to a closed one? | Sema | Open |

---

## 6. Requirement candidates

All candidates are **Not approved**. "For" shows who takes each candidate forward: Sema for user stories (IHD-9), Murad for status rules (IHD-15).

| # | Requirement candidate | Source | For | Status |
|---|---|---|---|---|
| RC-I01 | The ticket form shall require "what happened" and "where" (head office, warehouse 1, warehouse 2, plus floor/line/desk) and shall offer asset tag and photo as optional fields. | Q3 | Sema | Not approved |
| RC-I02 | The requester's name and phone shall be filled in from the login and not asked again. | Q3 | Sema | Not approved |
| RC-I03 | The system shall work on mobile phones and be reachable from outside the company network. | Q4 | Sema | Not approved |
| RC-I04 | The requester shall see the status, handler name, short IT notes, hold reason, time of last update and their past tickets, and shall be able to add information or a photo later. | Q4, Q7 | Sema | Not approved |
| RC-I05 | The ticket types shall be password, printer, network, hardware, software, other and "New employee / request"; the ticket list shall show type and location. | Q5 | Sema | Not approved |
| RC-I06 | The requester shall propose urgency (Urgent or Normal); any IT staff member may change it, and lowering it shall require a reason visible to the requester. Every change shall record who and when. | Q6 | Sema, Murad | Not approved |
| RC-I07 | IT staff shall take untaken tickets themselves; the IT Manager shall see untaken tickets and assign them. | Q7 | Sema | Not approved |
| RC-I08 | The IT Manager, and the deputy while the manager is absent, shall be able to reassign any ticket. The holder may release a ticket to the pool with a note but may not assign it to a colleague. Every transfer shall be recorded. | Q8 | Sema, Murad | Not approved |
| RC-I09 | The statuses shall be Open, In Progress, On Hold, Resolved, Closed and Cancelled. | Q9 | Murad | Not approved |
| RC-I10 | The requester shall be able to cancel their own ticket only before IT starts work. | Q4, Q9 | Murad | Not approved |
| RC-I11 | Moving a ticket to On Hold shall require a reason (waiting for part, waiting for user, waiting for external company) that the requester can see. A ticket on hold for "waiting for user" shall return to In Progress automatically when the user adds a note or photo; other holds end manually. | Q9 | Murad | Not approved |
| RC-I12 | Only the ticket holder or the IT Manager shall set a ticket to Resolved. | Q10 | Murad | Not approved |
| RC-I13 | A ticket shall be closed by the requester's confirmation or automatically after the closing period. The IT Manager and the deputy may close a ticket directly, with a reason, for duplicates, requesters who have left and tickets opened by mistake. | Q10 | Murad | Not approved |
| RC-I14 | For "New employee / request" tickets, the person who asked for the work shall confirm it. | Q10 | Murad | Not approved |
| RC-I15 | "Not solved" shall require a short explanation and return the ticket to In Progress with the same holder, up to 2 times. On the third "Not solved" the ticket shall reopen, be removed from the holder and go to the IT Manager. | Q11 | Murad | Not approved |
| RC-I16 | A Closed ticket shall not be reopened; the requester may open a new ticket linked to the old one. | Q11 | Murad | Not approved |
| RC-I17 | A Resolved ticket shall close automatically after a configurable period (default 2 business days) if the requester does not answer or answers "Not tested yet"; "Not tested yet" shall not restart the period. A reminder shall be sent after 1 business day. | Q12 | Murad | Not approved |
| RC-I18 | Urgent tickets shall be taken within 30 minutes and Normal tickets within 4 working hours, counted in IT working hours (Monday–Friday 08:30–17:30) without public holidays; the IT Manager shall maintain the holiday list. | Q13 | Sema, Murad | Not approved |
| RC-I19 | An Urgent ticket not taken in time shall notify the IT Manager and all IT staff; a Normal ticket not taken in time shall notify the IT Manager only (the deputy when the manager is away). A ticket on hold for more than 5 business days shall notify the IT Manager. Urgency shall not change automatically. | Q14 | Murad | Not approved |
| RC-I20 | Time on hold shall not count towards response or resolution time. | Q14 | Murad | Not approved |
| RC-I21 | The dashboard shall show, on one screen and in this order: overdue tickets, untaken tickets (with the number of Urgent ones), open tickets per IT person, counts by status, and tickets escalated to the manager. | Q15 | Sema | Not approved |
| RC-I22 | The first version shall report opened vs closed tickets, the share of tickets taken within the target time, and tickets by type, and shall separate "confirmed by requester" from "closed automatically". | Q12, Q15 | Sema | Not approved |

---

## 7. Changes from the earlier decisions

For IHD-9 (user stories) and IHD-15 (status rules).

| Topic | Earlier decision | Interview answer |
|---|---|---|
| Third "Not solved" | Proposed: rejected, stays Resolved, flagged | Not rejected: reopens and goes to the IT Manager |
| Response times | Proposed: Urgent 1 working hour, Normal 1 business day | Urgent 30 minutes, Normal 4 working hours |
| Working hours | Proposed: 09:00–18:00 | 08:30–17:30, Monday–Friday; public holidays excluded |
| Statuses | New, In Progress, On Hold, Resolved, Closed | Adds Cancelled; On Hold needs a reason; "Closed" preferred over "Completed" |
| Ticket types | Six types | Adds "New employee / request" |
| Assignment | IT staff take tickets themselves | Also: IT Manager (and deputy) assign and reassign; holder can release to pool with a note |
| Priority changes | Only IT staff | All IT staff; lowering requires a reason visible to the requester |
| Closing | Requester or automatic closing | Also: IT Manager/deputy can close duplicates etc. with a reason |
| Reports | Deferred | Client named three for the first version |
