# NFR-01 – Usability Test

| Item | Detail |
|---|---|
| Jira task | IHD-79 – NFR check: usability |
| Requirement | NFR-01 ([requirements.md](../requirements/requirements.md#3-non-functional-requirements)) |
| Test led by | Sema Erol |
| Test date | 27 December 2026, 12:00 – 15:00 |
| Reviewer | Murad Maharramlı |
| Setup script | [`scripts/nfr/nfr-01-setup.ps1`](../../scripts/nfr/nfr-01-setup.ps1) |
| Page under test | Requester web page from IHD-74 (`HelpDesk.Api/wwwroot/index.html`) |

## 1. Requirement

> NFR-01: The system shall allow 5 out of 5 first-time test users to create a ticket from a mobile phone browser without help in 60 seconds or less, for the task "report a broken barcode scanner".

| Measure | Threshold | Conditions |
|---|---|---|
| Participants who create the ticket without help in ≤ 60 s | 5 of 5 | First-time users from outside the team; mobile phone browser; task "report a broken barcode scanner" |

The requirement comes from the client interview (Q3, Q4): warehouse staff mainly use phones and give up on long forms. The client wants "what happened" and "where" to be required and the asset tag and photo to stay optional (SR-05). The page under test asks only for these two required fields.

## 2. Method

### Participants

- 5 classmates from the same course who are **not members of the project team** and had **never used the system** before the test. They are called P1 – P5; no names or other personal data are recorded.

### What is measured

- **Start:** the participant has read the task card and says "start". The timer starts. The phone already shows the "Report a problem" form, logged in with that participant's account.
- **End:** the page shows "Ticket #… was created." and the ticket appears under "My tickets". The timer stops.
- **Success:** the ticket was created **without help** in **60 seconds or less**, and its text describes the broken barcode scanner.
- **Help:** if the participant asks a question, the facilitator answers only "Please do what you think is right". If the participant cannot go on and the facilitator has to explain anything, the attempt counts as **failed (help given)**, even if the time is under 60 seconds.

**Why login is not timed:** NFR-01 measures creating a ticket. Login is a separate step that a requester does once and is kept in a cookie. The facilitator logs the participant in before the timer starts.

### Steps for each participant

1. On the phone, open the address printed by the setup script and log in as that participant (`p1@logistics.example` for P1, and so on).
2. Give the participant the task card (below) and let them read it. Do not show or explain the page.
3. When the participant says "start", start the stopwatch.
4. Watch without helping. Note where the participant hesitates, taps the wrong place or makes a mistake.
5. Stop the stopwatch when the success message appears and the ticket is in "My tickets".
6. Record the time, the result and the problems seen. Ask one question: "Was anything unclear?"
7. Log out before the next participant.

### Task card (read by the participant)

> You work in the warehouse. The barcode scanner at packing station 3 is broken: it does not read any barcodes. Report this problem to the IT help desk with this phone.

## 3. Conditions (environment)

| Item | Value |
|---|---|
| Application | `helpdesk-api:local` built from `main` with `docker compose up --build -d`, port 8080. `main` at the time of the test: `46147b6` (merge of PR #78, 25 December). The page under test was last changed in IHD-74 (PR #74). |
| Database | Fresh SQLite database with the seed data and the participant accounts from the setup script |
| Server | Team laptops: HP Victus and Monster |
| Network | Phone and laptop on the same Wi-Fi network |
| Phone(s) | Not recorded |
| Place | Not recorded |
| Timing | Stopwatch, started and stopped by the facilitator |
| Participants | 5 first-time users: classmates who are not members of the project team |

**Setup commands** (repository root, Windows PowerShell):

```
docker compose down -v
docker compose up --build -d
powershell -ExecutionPolicy Bypass -File scripts/nfr/nfr-01-setup.ps1
```

The script checks `GET /health`, registers `p1@logistics.example` … `p5@logistics.example` with a synthetic test password and prints the address for the phone (`http://<laptop IP>:8080`). If the phone cannot open the page, allow inbound TCP port 8080 in Windows Defender Firewall.

## 4. Results

### Time per participant

| Participant | Time (s) | Within 60 s? |
|---|---|---|
| P1 | 32 | Yes |
| P2 | 38 | Yes |
| P3 | 44 | Yes |
| P4 | 51 | Yes |
| P5 | 57 | Yes |

### Observations

The observations were recorded as counts for the whole group, not per participant.

| Observation | Participants |
|---|---|
| Created the ticket **without help** | **1 of 5** |
| Needed help to create the ticket (counts as failed) | 4 of 5 |
| Did not know what to write in the description ("What happened?") | 3 of 5 |
| Wrote a correct description of the broken barcode scanner | 2 of 5 |
| Answer to "Was anything unclear?" | 5 of 5 said nothing was unclear |

| Summary | Value |
|---|---|
| Participants within 60 s **without help** | **1 of 5** |
| Fastest / slowest time | 32 s / 57 s |
| Median time | 44 s |

All five times are under 60 seconds, but four participants needed help, so only one attempt counts as a success.

## 5. Conclusion

**NFR-01 is not met.** Only 1 of 5 first-time participants created the ticket without help; the requirement asks for 5 of 5. Speed is not the problem: every participant finished within 57 seconds. The problem is that most participants could not complete the form on their own.

The main issue seen is the description field: 3 of 5 participants did not know what to write under "What happened?". The page gives no example or hint for this field.

All five participants said afterwards that nothing was unclear, although four needed help. What the participants did is a stronger sign than what they said, so the follow-up is based on the observations.

### Limits of this test

- **Small group.** Five participants are enough to find the main problems, but not to give a reliable average time.
- **Not real warehouse staff.** The participants are classmates, not the client's employees, and were not working in a warehouse.
- **Observations recorded as counts.** Help and description problems were noted for the group, not for each participant, so it is not known which participant needed help or how long the help took.
- **Phone, browser and place not recorded.** The results cannot be tied to a specific phone or browser.
- **Login not timed.** The participants started on the form, already logged in (see section 2).

## 6. Follow-up

| Problem | Seen by | Planned change | Jira |
|---|---|---|---|
| Participants did not know what to write in "What happened?" | 3 of 5 | Add a short hint and an example to the description field, e.g. "Describe the problem, e.g. The barcode scanner does not read any barcodes." | New task to be created |
| 4 of 5 participants needed help to complete the form | 4 of 5 | Add a hint to "Where?" with the expected format from SR-05 (site plus floor, line or desk, e.g. "Warehouse 1, packing station 3"), and make the "Send ticket" step clear on a phone screen | New task to be created |
| NFR-01 not met | – | Repeat the test with 5 new first-time participants after the change, record help and problems **per participant**, and record the phone and browser | IHD-79 follow-up |
