# Document Analysis – Real University IT Help Desk Pages

| Item | Detail |
| --- | --- |
| Jira task | IHD-11 – Document analysis of real IT help desk pages |
| Technique | Document analysis (second elicitation technique) |
| Due | 25 November 2026 |
| Works with | Sema Erol (Product Owner) |

**Purpose.** Learn how real university IT service desks handle ticket statuses, priorities, assignment, closing, reopening and response times, and turn what we learn into requirement candidates for our help desk.

**Status of candidates.** All requirement candidates below are **Not approved**. They are input for the client interview and the requirements table. None of them becomes a requirement until the Product Owner and the client approve it.

## Sources studied

| ID | Institution | Page | Link |
| --- | --- | --- | --- |
| S1 | Ohio University (OIT) | Getting Started: Ticketing Statuses | https://help.ohio.edu/TDClient/30/Portal/KB/ArticleDet?ID=1477 |
| S2 | University of Michigan (ITS) | ITS General Service Level Expectations | https://its.umich.edu/services/general-service-level-expectations |
| S3 | University of Wisconsin–Madison (WiscIT) | WiscIT – Reopening an Incident | https://kb.wisc.edu/wiscit/164383 |
| S4 | University of Arkansas (ITS) | Issue Resolution Time Guidelines | https://its.uark.edu/about/policies/incident-response-resolution.php |
| S5 | Fleming College (ITS) | SLA-1 – IT Ticket Triage & Dispatch | https://tdx.flemingcollege.ca/TDClient/178/Portal/KB/PrintArticle?ID=11304 |

## Findings and requirement candidates

| # | Source (link) | Finding | Requirement candidate | Interview question | Status |
| --- | --- | --- | --- | --- | --- |
| F1 | [S1 – Ohio University](https://help.ohio.edu/TDClient/30/Portal/KB/ArticleDet?ID=1477) | Ohio uses two on-hold statuses, "Waiting for Customer" and "Waiting for Vendor". The technician handling the ticket sets them by hand. They pause the service timers, and an update from the requester moves the ticket back to its previous status. | RC-01: The system shall provide an "On Hold" status. When IT staff put a ticket on hold, the system shall require a hold reason (waiting for part, waiting for requester, waiting for supplier) and shall show this reason to the requester. | Q9 | Not approved |
| F2 | [S1 – Ohio University](https://help.ohio.edu/TDClient/30/Portal/KB/ArticleDet?ID=1477) | A resolved ticket gives the requester a set number of days to confirm the fix. Without an answer it closes automatically. Problems reported after closing become a new ticket. Requesters can also cancel their own ticket from "View my tickets" when they no longer need help. | RC-02: The system shall allow a requester to cancel their own ticket before IT staff start working on it, with a short reason. Cancelled tickets shall not count towards resolution time. | Q4, Q9 | Not approved |
| F3 | [S2 – University of Michigan](https://its.umich.edu/services/general-service-level-expectations) | Michigan does not count time spent waiting for the customer towards its response and resolution targets. | RC-03: Time a ticket spends on hold shall not count towards response time, resolution time or the average resolution time shown on the dashboard. | Q14, Q15 | Not approved |
| F4 | [S2 – University of Michigan](https://its.umich.edu/services/general-service-level-expectations) | Michigan measures response and resolution only within business hours, Monday to Friday 08:00–17:00, and leaves university holidays out. | RC-04: The system shall count deadlines in business days and working hours, and shall keep a list of company public holidays that are not counted. | Q13 | Not approved |
| F5 | [S3 – University of Wisconsin–Madison](https://kb.wisc.edu/wiscit/164383) | WiscIT lets an incident be reopened only while it is resolved; a closed incident cannot be reopened. Reopening clears the resolution details and records the reason for backing out the resolution in the ticket journal. | RC-05: A ticket shall be reopened only while it is resolved, not after it is closed. When the requester reports that the problem is not solved, the system shall require a short explanation and store it in the ticket history together with a reopen count. | Q11 | Not approved |
| F6 | [S3 – University of Wisconsin–Madison](https://kb.wisc.edu/wiscit/164383) | WiscIT closes a resolved incident automatically after 10 business days. Other desks use shorter periods, so the right period differs between organisations. | RC-06: The system shall close a resolved ticket automatically when the requester does not answer within a set number of business days. This period shall be a configuration setting that can be changed without changing code. | Q12 | Not approved |
| F7 | [S4 – University of Arkansas](https://its.uark.edu/about/policies/incident-response-resolution.php) | The help desk, not the reporter, sets severity from an urgency and impact table. Severity may be changed before assignment, and every change is logged in the ticket journal. Urgent issues get a response within 30 minutes; normal issues within 4 hours and a fix within 1 business day. | RC-07: Only IT staff shall be able to set or change a ticket's priority. The system shall record every priority, type and status change with the old value, the new value, the user who made it and the date and time. | Q6 | Not approved |
| F8 | [S5 – Fleming College](https://tdx.flemingcollege.ca/TDClient/178/Portal/KB/PrintArticle?ID=11304) | Triage at Fleming means accepting the ticket, moving it from "New" to an in-process status, setting priority and either taking the ticket or assigning it to someone, all within a time target (2 business days). | RC-08: IT staff shall be able to take a new ticket themselves, and the IT Manager shall be able to assign or reassign a ticket to an IT staff member. Taking or assigning a ticket shall count as the first response. | Q7, Q8 | Not approved |

## Common practice across sources

- **Closed is final** (S1, S3): a closed ticket is not reopened; any later problem is logged as a new ticket.
- **Automatic closing after resolution** (S1, S3): resolved tickets close automatically when the requester does not answer.
- **Response time measured to first action** (S4, S5): response targets end when the ticket is taken or set in progress.
- **Business-hours clock** (S2, S4): deadlines are counted in business hours and business days.

## Next steps

1. Sema reviews RC-01 – RC-08.
2. The candidates are checked with the client using the interview questions listed in the table (`docs/elicitation/interview-questions.md`).
3. Approved candidates are added to the requirements table with source "Document analysis".
