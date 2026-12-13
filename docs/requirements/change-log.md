# Requirements Change Log – IT Help Desk

| Item | Detail |
|---|---|
| Jira task | IHD-25 – Requirements change log |
| Due | 30 November 2026 |
| Works with | Sema Erol (Product Owner) |
| Requirements file | `docs/requirements/requirements.md` |

Every change to `docs/requirements/requirements.md` gets a row here, made through a new branch and pull request. The Product Owner decides each request.

| Request ID | Requester | Reason | Affected requirements | Impact | Decision | Implementation status |
|---|---|---|---|---|---|---|
| Baseline v1 | Product Owner (Sema Erol) | First version of the requirements, based on the client interview notes (IHD-19), the document analysis (IHD-11), the user stories (IHD-9) and the status transition rules (IHD-15). | UR-01 – UR-08, SR-01 – SR-47, NFR-01 – NFR-07 | Sets the scope of the first version: 8 user, 47 system and 7 non-functional requirements. Later changes are measured against this baseline. | Pending – becomes the approved baseline when the IHD-24 pull request is approved and merged. | Not started |
| CR-01 – MVP scope | Product Owner (Sema Erol), Sprint 2 Planning with the client | 47 system requirements do not fit Sprint 2 and Sprint 3 (risk R1). The MVP keeps every Must requirement plus SR-47 (made Must by the client, R18); Should and Could requirements are deferred. | Deferred: SR-37 – SR-41, SR-43 – SR-45, NFR-05 – NFR-07. Partly deferred: SR-05 (photo), SR-30 (holiday editing screen). | Smaller scope; the deferred items stay in the Jira backlog below the Sprint 3 line. SR-17, SR-18, SR-33, SR-42 lose the parts that depend on deferred rows. | Approved in Sprint 2 Planning (client agreed) | Requirements file updated to version 1.2 |
| CR-02 – Priority-based escalation policy | Kemal Aydın (client, IT Manager), raised in Sprint 2 Planning | The overdue warning (SR-29, SR-42) is sent once; if nobody takes the ticket after that, it can stay unnoticed. The client wants a second step that depends on priority and brings the ticket to the IT Manager, without raising its priority automatically. | New: SR-48. Changed: SR-33 / SR-34 (flagged section also shows escalated tickets), SR-31 (escalation recorded in history). Related: SR-29, SR-30, SR-32, SR-42, UR-07; status rules (IHD-15); scenario S1. | One new Must requirement and about one TDD cycle with the adjustable clock; it reuses the working-time calculation of SR-29 / SR-30, so that calculation moves from Sprint 3 to Sprint 2. No deferred requirement comes back. Requirements file goes to version 1.3. | Approved | Not started – implementation in IHD-61 |
