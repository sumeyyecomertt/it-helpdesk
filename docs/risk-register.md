# Risk Register

Risks are reviewed at every checkpoint (Sprint Review and Retrospective). The highest risks are discussed first; changes are recorded in the review log below.

**Scale:** Likelihood and Impact are rated Low, Medium or High.

| ID | Risk | Owner | Likelihood | Impact | Mitigation |
| --- | --- | --- | --- | --- | --- |
| R1 | The planned scope (35 system requirements) does not fit the remaining time. | Sema Erol | High | High | Agree the MVP with the client; implement core rules first (creation, status workflow, confirmation); move optional requirements to later Sprints or defer them. |
| R2 | Team members are unfamiliar with C#, xUnit, Git or GitHub Actions, which slows development. | Elif Özkanat | Medium | High | Step-by-step setup guide in the README; pair on the first TDD cycles; ask in the team group when blocked. |
| R3 | The client is available for discussions, evaluations, or Sprint Reviews. | Sema Erol | Medium | Medium | Schedule meeting dates well in advance; document any unanswered questions and the underlying assumptions.
| R4 | Exams and other courses reduce team availability. | Saliha Sümeyye Cömert | High | Medium | Small tasks with clear due dates; short online meetings every two days; written updates between meetings; redistribute work when someone is blocked. |
| R5 | Unconfirmed rules (SR-26, SR-29, SR-30) change after implementation and cause rework. | Murad Maharramlı | Medium | Medium | Confirm with the client before implementing; record changes in the change log; keep rules isolated in the Core project so changes affect few places. |
| R6 | Time-based rules (overdue tickets, automatic closing, business days) are hard to test reliably. | Naciye Nur Akkuş | Medium | Medium | Use a single adjustable clock (SR-32); write boundary tests for exact limits (e.g. 09:00, 18:00, Friday to Monday). |
| R7 | Two IT staff taking the same ticket at the same time leads to inconsistent data (SR-14). | Elif Sude Yılmaz | Low | High | Define the expected behaviour in tests first; add an integration test with simultaneous requests; use a concurrency check in the data layer. |
| R8 | Broken builds or merge conflicts block the team. | Elif Özkanat | Medium | Medium | Protected main branch with required review and CI; small pull requests; pull the latest `main` before starting work; fixed merge order (update branch → green CI → approve → merge right away, action A2). |

## Review log

| Review | Changes |
| --- | --- |
| Initial version | R1–R8 identified |
| Sprint 2 Retrospective (18 Dec 2026) | All risks reviewed. R7 likelihood Medium → Low (concurrency check and integration test, IHD-52). R8 mitigation extended with action A2 (approvals dismissed after branch updates). R1 stays High. Others unchanged. |
