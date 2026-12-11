# Requirements Review with the Client

|Item|Detail|
|-|-|
|Jira task|IHD-32 – Requirements review with the client|
|Review date| 28 November 2026, about 20:30–23:41|
|Format|Text session in Turkish; notes in English|
|Participants|Sema Erol (Product Owner, led the review), Naciye Nur Akkuş (notes)|
|Client|Kemal Aydın, IT Manager, Aydın Lojistik A.Ş.|
|Reviewed documents|`docs/requirements/requirements.md` (UR-01 – UR-08, SR-01 – SR-47, NFR-01 – NFR-07), `docs/requirements/scenarios.md` (S1 – S3)|
|Checks|Validity, consistency, completeness, realism, verifiability (testability), comprehensibility|

**How the review was run.** The Product Owner went through the requirements in eight groups and then the three scenarios. For each group the client said which requirements were acceptable and raised the issues below. Before the session the Product Owner also checked the documents for internal consistency; those issues are marked "PO preparation".

* 24 issues found.
* 4 decided in the session: R18, R24, the Sprint Review invitation, and the client's answers to open questions O1, O5, O6 and O7 (R13 – R16).
* The other issues have a proposed decision that the Product Owner confirms before the requirements table is updated.
* Accepted without change: UR-01, UR-03 – UR-06; SR-01 – SR-07, SR-11, SR-14 – SR-21, SR-23 – SR-25, SR-27 – SR-29, SR-31, SR-35, SR-36, SR-38, SR-39, SR-44, SR-46; NFR-02, NFR-03, NFR-05; scenario S3.

## Issues and decisions

|#|Requirement / scenario|Check|Issue|Raised by|Decision|Status|
|-|-|-|-|-|-|-|
|R1|UR-02, SR-09, SR-37|Completeness|SR-09 shows "short IT notes" to the requester, but no requirement lets IT staff write notes. The requester's right to add information or a photo after creating a ticket (interview Q4) is also missing, and SR-37 depends on it.|Client; PO preparation|Add two system requirements: IT staff can add a note to a ticket that the requester sees; the requester can add a note or photo to their own open ticket. SR-37 then depends on the second one.|Proposed – PO to confirm|
|R2|UR-07|Comprehensibility|"Warn the IT team" suggests everyone gets every warning; the client wants the whole team for Urgent tickets and only the IT Manager (and deputy) for Normal tickets.|Client|Reword UR-07 to state both cases.|Proposed – PO to confirm|
|R3|SR-08|Validity|The unique ticket number will be said on the phone; a long code is unusable.|Client|SR-08: the ticket number is a short sequential number, shown prominently.|Proposed – PO to confirm|
|R4|SR-10|Validity / conflict|Warehouse shift supervisors want to see tickets from their warehouse, but SR-10 hides other users' tickets.|Client|Not in the first version (client agreed). Record as a backlog candidate for a later change. SR-10 stays.|Proposed – PO to confirm|
|R5|SR-05, SR-12|Consistency|Staff should take tickets by type and location (Q5, Q7), but only IT staff set the type, so untaken tickets have no type.|Client|The requester chooses a rough type (one list, including "Don't know"); IT staff can correct it. Update SR-05 and SR-12.|Proposed – PO to confirm|
|R6|SR-13, S1 steps 3–4, S2|Consistency|In S1 and S2 a taken ticket stays "New"; the status rules (IHD-15) and the user stories say taking a ticket moves it to "In Progress". The client expects "In Progress" and the handler's name as soon as the ticket is taken.|Client; PO preparation|Taking a ticket moves it to In Progress. State this in SR-13 and correct S1 and S2.|Proposed – PO to confirm|
|R7|SR-22|Validity / realism|The client did not know that "simulated SMS service" means no real SMS is sent, and plans to tell management that SMS will be sent.|Client|Tell the client clearly that the first version stores SMS notifications without sending them; the requester also sees an on-screen notification. Real SMS delivery stays deferred.|Proposed – PO to confirm|
|R8|SR-26|Comprehensibility|"Return a ticket to its holder after at most 2 'Not solved' answers" can be read the wrong way.|Client|Reword: the first and second "Not solved" return the ticket to the same holder; the third moves it to In Progress, removes the holder, assigns it to the IT Manager and flags it.|Proposed – PO to confirm|
|R9|SR-30|Realism|A holiday management screen is a lot of work for a task done once a year.|Client|First version: 2026–2027 official public holidays are pre-loaded; an editing screen is optional.|Proposed – PO to confirm|
|R10|SR-32, NFR-04|Validity (classification)|The client cannot validate these; they are development requirements, not user-visible product requirements.|Client|Keep them, classified as organisational / development requirements.|Proposed – PO to confirm|
|R11|SR-37|Completeness|Depends on the missing "requester adds a note or photo" requirement.|Client|Covered by R1.|Proposed – PO to confirm|
|R12|SR-40|Completeness|When the IT Manager closes a ticket directly, the requester does not see why; for duplicates the original ticket is not named.|Client|The closing reason is shown to the requester; for duplicates it names the original ticket number.|Proposed – PO to confirm|
|R13|SR-41, open question O5|Validity|Marking the IT Manager "absent" is impractical and easy to forget.|Client|Client answer: Murat is a fixed deputy and always has the assignment, reassignment and direct closing rights; notifications go to both the IT Manager and the deputy. Update SR-41 and SR-42; O5 closed.|Decided by client – PO to confirm wording|
|R14|SR-42, open question O1|Verifiability|The notification channel was open, so SR-42 could not be tested.|Client|Client answer: overdue Urgent tickets notify the IT staff by SMS (simulated in the first version, like SR-22); overdue Normal tickets show an on-screen warning to the IT Manager and the deputy. O1 closed.|Decided by client – PO to confirm wording|
|R15|SR-43, open question O6|Consistency|Unclear whether the 5-business-day On Hold limit uses the same calendar as response targets.|PO preparation (open question)|Client answer: same calendar (Monday–Friday, public holidays excluded). O6 closed.|Decided by client|
|R16|SR-45, open question O7|Completeness|Unclear who sees linked tickets.|PO preparation (open question)|Client answer: only IT staff see the link; SR-45 stays "Could" and can be deferred. O7 closed.|Decided by client|
|R17|SR-33, SR-34|Consistency|SR-34 repeats part of SR-33 (overdue and flagged tickets shown separately); the two could drift apart.|Client; PO preparation|Merge SR-34 into SR-33 and mark SR-34 as removed in the change log.|Proposed – PO to confirm|
|R18|UR-08, SR-47|Validity / priority|The client needs three numbers for management in the first version (opened vs closed, share taken within target time, tickets by type); the table marked them Should / "only if the PO agrees".|Client|**Decided in the session by the PO:** the three numbers are in the first version. UR-08 and SR-47 become Must.|Decided|
|R19|NFR-01|Verifiability|Testing with computer engineering students would not show whether warehouse staff can use the form.|Client|Run the usability test with non-technical participants and record who they were.|Proposed – PO to confirm|
|R20|NFR-06|Validity|15 minutes is too long on shared warehouse PCs (the next person reports in someone else's name) and too short on personal office PCs.|Client|PO to choose between a shorter timeout on shared PCs (2–3 minutes) or automatic logout after submitting a ticket on a shared PC; personal PCs keep a longer timeout.|Open – PO decision needed|
|R21|NFR-07|Validity|The company's default browser is Microsoft Edge, not Chrome.|Client|Test NFR-07 in Edge as well as Chrome.|Proposed – PO to confirm|
|R22|S1|Consistency (minor)|Ayşe works in accounting in the interview, but reports a warehouse scanner in S1.|Client; PO preparation|Use a different name for the warehouse requester in S1.|Proposed – PO to confirm|
|R23|S1 exception E3|Completeness|The reminder one business day before automatic closing (SR-44) is missing from the scenario.|Client|Add the reminder to S1 E3.|Proposed – PO to confirm|
|R24|All (user interface language)|Completeness / conflict|No requirement states the interface language. The client wants Turkish because most employees do not speak English; the error messages in S2 are English.|Client|**Decided in the session by the PO:** the first version is in English. The client's objection is recorded. A Turkish interface is kept as a change request candidate, and the NFR-01 usability test will include participants who do not speak English. Add a requirement that states the interface language.|Decided (client objection recorded)|

## Sprint 1 Review invitation

The client was invited to the **Sprint 1 Review on 4 December 2026 at 13:00** and accepted. The meeting link (Google Meet) will be sent one day before.

## Next steps

1. Sema confirms or changes every decision marked "Proposed" and decides R20.
2. Naciye updates `docs/requirements/requirements.md` and adds a change log row for each changed requirement in `docs/requirements/change-log.md`.
3. Elif Sude updates scenarios S1 and S2 (R6, R22, R23).
4. Murad checks R6, R8 and R13 against the status rules (IHD-15).
5. Sema sends the Sprint 1 Review link to the client on 15 December.
