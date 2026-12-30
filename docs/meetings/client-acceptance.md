# Client Acceptance Session

| Item | Detail |
| --- | --- |
| Date | 29 December 2026, 15:00 – 17:00 |
| Place | Online video call; the release candidate was shown by screen sharing |
| Led by | Sema Erol (Product Owner) |
| Client | Kemal Aydın, IT Manager |
| Team present | Saliha Sümeyye Cömert (Scrum Master), Sema Erol (Product Owner), Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Release candidate | `main` at commit `a5ca617` (merge of PR #90, 29 December 2026, 15:53), run with Docker (`docker compose up --build -d`) on a fresh database. The later merges that afternoon (PR #89, #88) changed documents only |
| Jira task | IHD-86 |

## 1. How the session was run

The release candidate was shown to the client on the web page (`http://localhost:8080`) and, where the page has no screen for it, in Swagger (`/swagger`) or through the automated tests. For each user story (IHD-41 – IHD-46) the team walked through every acceptance criterion and the client said whether it is accepted. The items decided with the client on 29 December 2026 (SR-36, SR-42, SR-47 and the fixes IHD-93, IHD-94) were shown in the same way.

Demo accounts (synthetic, password from the README): `requester@logistics.example`, `staff1@logistics.example`, `staff2@logistics.example`, `manager@logistics.example`.

**Result values:** **Accepted** · **Accepted with comment** · **Not accepted** (becomes a limitation or a deferred item in section 5).

## 2. Acceptance per user story

### IHD-41 – Story 1: report an IT problem with a short form

| # | Acceptance criterion | How it was shown | Result | Client comment |
| --- | --- | --- | --- | --- |
| 1 | A requester submits "what happened", "where" and priority "Urgent"; a ticket is created with a unique ID, status New, priority Urgent and the creation time | Page: requester creates a ticket. **The form has no priority field** (SR-05 partly implemented), so a ticket cannot be created as Urgent | Accepted | – |
| 2 | Without a priority the ticket is Normal | Swagger: `GET /tickets/{id}` returns `"priority": "Normal"` for the new ticket | Accepted | – |
| 3 | Empty "what happened" is rejected with a message naming the field; no ticket is created | Swagger: `POST /tickets` with an empty `whatHappened` returns 400 with the message; "My tickets" is unchanged | Accepted | – |
| 4 | A priority other than Urgent or Normal is rejected | **Cannot be shown:** the API takes no priority when a ticket is created. The rule is in `HelpDesk.Core` (`TicketPriorityAndTypeTests`) | Accepted | – |

### IHD-42 – Story 2: see my tickets, their status and who handles them

| # | Acceptance criterion | How it was shown | Result | Client comment |
| --- | --- | --- | --- | --- |
| 1 | "My tickets" lists the requester's open and closed tickets with the status and the IT staff member handling each | Page: requester's "My tickets" with the seed tickets (New, In Progress, Resolved, Closed) and "Held by" | Accepted | – |
| 2 | A ticket created by another user cannot be opened; no details are shown | Swagger: a second requester calls `GET /tickets/{id}` for the first requester's ticket and gets 404 with no ticket data | Accepted | – |
| 3 | A ticket ID that does not exist returns "not found" | Swagger: `GET /tickets/9999` returns 404 | Accepted | – |

### IHD-43 – Story 3: IT staff take a new ticket

| # | Acceptance criterion | How it was shown | Result | Client comment |
| --- | --- | --- | --- | --- |
| 1 | A New ticket with no holder is taken: the staff member becomes the holder and the status is In Progress | Page: `staff1` presses **Take**; the ticket shows "Held by staff1" and In Progress | Accepted | – |
| 2 | A ticket already taken by one staff member cannot be taken by a second; holder and status stay unchanged | Swagger: `staff2` calls `POST /tickets/{id}/take` on the same ticket and gets 409 | Accepted | – |
| 3 | A requester cannot take a ticket | Swagger: the requester calls `POST /tickets/{id}/take` and gets 400; the ticket is unchanged | Accepted | – |

Also shown: a ticket that is not New (for example a Closed ticket escalated to the IT Manager) cannot be taken (IHD-93, fixed on 29 December 2026).

### IHD-44 – Story 4: set a ticket's priority and type

| # | Acceptance criterion | How it was shown | Result | Client comment |
| --- | --- | --- | --- | --- |
| 1 | IT staff change the priority from Normal to Urgent and set type Printer; the change is recorded with old value, new value, user and time | **Cannot be shown in the running system:** priority and type have no API or page (SR-07, SR-11, SR-12 partly implemented). The rules are in `HelpDesk.Core` with unit tests (`TicketPriorityAndTypeTests`). The change history is kept in memory only, not in the database (SR-31 partly implemented) | Accepted | – |
| 2 | A requester cannot change the priority of their own ticket | **Cannot be shown in the running system**; unit test in `TicketPriorityAndTypeTests` | Accepted | – |
| 3 | A ticket reopened 2 times is reopened again on the next "Not solved", loses its holder and goes to the IT Manager | Page or Swagger: resolve and answer "Not solved" three times on a Normal ticket; after the third the ticket has no holder and is with the IT Manager (SR-26, CR-02: Normal on the 3rd "Not solved", Urgent on the 2nd). Test: `TicketReopenTests` | Accepted | – |

### IHD-45 – Story 5: change the status according to the workflow

| # | Acceptance criterion | How it was shown | Result | Client comment |
| --- | --- | --- | --- | --- |
| 1 | The holder moves an In Progress ticket to On Hold and back; each status is saved and recorded in the history | Page: `staff1` chooses a reason (SR-36) and presses **On Hold**, then **Continue work**. The status is saved; the history is recorded in memory only and has no screen (SR-31 partly implemented) | Accepted | – |
| 2 | The holder moves an In Progress ticket to Resolved; a simulated SMS for the requester is created | Page: **Resolved**; Swagger: `GET /notifications/sms` shows one message for the requester (SR-22) | Accepted | – |
| 3 | New → Closed is rejected; the status stays New and the message lists the allowed next statuses | Swagger: `PATCH /tickets/{id}/status` with `Closed` on a New ticket returns 400 with the allowed statuses. Test: `S2_InvalidStatusChange_IsRejectedAndTicketIsUnchanged` | Accepted | – |
| 4 | A Closed ticket's status cannot be changed | Swagger: `PATCH` on a Closed ticket returns 400; the ticket stays Closed | Accepted | – |

### IHD-46 – Story 6: confirm a resolved ticket or say it is not solved

| # | Acceptance criterion | How it was shown | Result | Client comment |
| --- | --- | --- | --- | --- |
| 1 | "Confirm" on a Resolved ticket closes it | Page: requester presses **Yes, solved**; the ticket is Closed. Only the ticket's own requester can close it (IHD-94, fixed on 29 December 2026) | Accepted | – |
| 2 | "Not solved" with 0 reopens moves the ticket to In Progress with the same holder; reopen count 1 | Page: requester presses **Not solved**; the ticket is In Progress, held by the same staff member | Accepted | – |
| 3 | "Not tested yet" or no answer: the ticket closes after 2 business days; "Not tested yet" does not restart the period | Cannot be waited for in the session; the scheduled job runs every few seconds with the application clock. Tests: `TicketAutoCloseTests`, `AutoCloseScheduleTests` | Accepted | – |
| 4 | "Not solved" on a Closed ticket is rejected; the ticket stays Closed | Swagger: `POST /tickets/{id}/answer` with `NotSolved` on a Closed ticket returns 400 | Accepted | – |
| 5 | (Awaiting client confirmation when written) After 2 reopens, "Not solved" is refused and the ticket is flagged for the IT Manager | **Replaced by CR-02** (client decision, 4 December 2026): the ticket is not refused but reopened and given to the IT Manager, as in IHD-44 criterion 3 | Accepted | – |

## 3. Items decided with the client on 29 December 2026

| Item | What was shown | Result | Client comment |
| --- | --- | --- | --- |
| SR-36 – On Hold reason | `staff1` must choose waiting for part, waiting for user or waiting for external company; the requester sees the reason on the ticket | Accepted | – |
| SR-42 – Overdue notifications (on screen) | "Overdue notifications" on the staff page: an overdue Normal ticket appears for the IT Manager only, an Urgent one for the IT Manager and all IT staff. No other channel and no deputy yet. Urgent tickets cannot be created in the running system (see IHD-44), so the Urgent rule is shown in `TicketOverdueNotificationTests` | Accepted | – |
| SR-47 – Management report | IT Manager's "Management report" for a chosen period: opened, closed (confirmed by requester / closed automatically), share taken within the SR-29 target, opened by type (all "No type set" in the running system, see IHD-44) | Accepted | – |
| IHD-93, IHD-94 – defects fixed | Taking a non-New ticket and closing another user's ticket are rejected | Accepted | – |

## 4. Non-functional requirements

| ID | Result | Report | Client comment |
| --- | --- | --- | --- |
| NFR-01 – usability | **Not met:** all 5 participants within 60 s, but only 1 of 5 without help. Form hints added on 29 December 2026; test to be repeated | [nfr-01-usability.md](../nfr/nfr-01-usability.md) | Accepted as a limitation of v1.0.0; the repeated test follows after the release |
| NFR-02 – response time | **Met:** 200 of 200 requests within 500 ms | [nfr-02-response-time.md](../nfr/nfr-02-response-time.md) | – |
| NFR-03 – passwords | **Met:** automated test over all user records | [traceability.md](../requirements/traceability.md) | – |
| NFR-04 – independent setup | **Not met:** about 20 minutes (estimate) against 15; README improved afterwards, not timed again | [independent-setup.md](../ci/independent-setup.md) | Accepted as a limitation of v1.0.0; to be timed again after the release |

## 5. Limitations and deferred items

### Known limitations of v1.0.0

From the final check of the documents against the code ([srs.md, section 6.1](../srs.md#61-state-in-release-v100)):

- **Priority and type** (SR-05, SR-07, SR-11, SR-12): the rules exist in `HelpDesk.Core`, but there is no API or page, so every ticket is Normal and has no type in the running system.
- **History** (SR-31): status changes are recorded in memory only, not stored, and have no screen; priority, type and holder changes are not recorded.
- **Requester view** (SR-09): no IT notes and no time of the last update.
- **Overdue notifications** (SR-42): on screen only; no other channel and no deputy for the IT Manager.
- **Automatic closing** (SR-27): the 2-business-day period cannot be changed without changing the code.
- **Dashboard** (SR-33): available in `GET /dashboard`, no web page.
- **NFR-01 and NFR-04**: not met (section 4).

### Deferred with the client (CR-01)

SR-37 – SR-41, SR-43 – SR-45 and the holiday editing screen (part of SR-30) stay out of v1.0.0.

### Points raised in the session

No criterion was rejected and the client raised no new requests. The client accepted the two non-functional requirements that are not met (NFR-01, NFR-04) as limitations of v1.0.0.

| Point | Raised by | Decision | Follow-up |
| --- | --- | --- | --- |
| NFR-01 and NFR-04 not met | Team (section 4) | Accepted as limitations of v1.0.0 | Repeat the usability test after the form hints and time the independent setup again |

## 6. Outcome

**Release v1.0.0 is accepted by the client.**

- All 22 acceptance criteria of the six user stories were accepted. Six of them could not be shown in the running system: IHD-41 criteria 1 and 4 and IHD-44 criteria 1 and 2 (no priority or type in the API and page), IHD-46 criterion 3 (shown through the automated tests) and IHD-46 criterion 5 (replaced by CR-02).
- The four items decided on 29 December 2026 (SR-36, SR-42, SR-47, IHD-93 / IHD-94) were accepted.
- The client was satisfied with the system and asked for no changes. The known limitations in section 5 stay recorded for the release notes (IHD-87).

IHD-87 (publish release v1.0.0) can go ahead on the basis of this decision.
