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
| CR-02 – Priority-based escalation of reopened tickets | Kemal Aydın (client, IT Manager), Sprint 2 Planning, 4 December 2026 | An Urgent ticket that comes back "Not solved" twice usually stops work (for example a warehouse scanner line); waiting for a third attempt by the same holder costs too much time. The client wants escalation to depend on priority: Urgent tickets go to the IT Manager earlier than Normal tickets. | SR-26 (changed: an Urgent ticket is escalated to the IT Manager on the 2nd "Not solved", a Normal ticket on the 3rd as before); SR-25 (the 1st "Not solved" still returns any ticket to the same holder). Already implemented rule: IHD-55. | The tests of IHD-55 for the 2nd "Not solved" are replaced for Urgent tickets (Red–Green–Refactor) and all tests run as regression; scenario S1 and the status rules (IHD-15) are updated. Small effort, no change to the Sprint 2 scope. | Approved | Done – implemented in IHD-61: SR-26 updated (requirements version 1.3), the IHD-55 tests for the 2nd and 3rd "Not solved" replaced by priority-specific tests, all tests pass as regression |
