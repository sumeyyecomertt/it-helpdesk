# Sprint 2 Retrospective

| Item | Detail |
| --- | --- |
| Date | 18 December 2026, after the Sprint 2 Review |
| Place | Campus (in person) |
| Facilitator | Saliha Sümeyye Cömert (Scrum Master) |
| Participants | Saliha Sümeyye Cömert, Sema Erol, Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Jira task | IHD-67 |

## What went well

- All other 20 Sprint 2 tasks were finished and the Sprint Goal was met.
- TDD was followed with separate Red, Green and Refactor commits, and the Red and Green outputs were saved as evidence (for example IHD-56 and IHD-57).
- The traceability review (IHD-64) found two real defects before the client did; they were logged as Jira bugs and fixed with TDD (PR #66).
- CI now also builds the Docker image, checks `/health` and reports code coverage on every run.

## What did not go well

1. **Approvals were lost after branch updates.** The `main` protection dismisses approvals when a branch is updated. Several pull requests had to be approved again after "Update branch" (for example PR #60), which delayed merging.
2. **Some tasks still moved to Done before the merge.** The In Review column worked for most tasks, but IHD-56 and IHD-57 were moved to Done 30 and 4 minutes before their pull requests were merged (see the table in [process-improvements.md](../process-improvements.md)).
3. **Many pull requests were merged at the end.** Most Sprint 2 pull requests were merged on 15–18 December, so pull requests waited for each other and needed updates.

## Check of the Sprint 1 improvement (A1, IHD-49)

All 7 Sprint 2 tasks checked went through the In Review column. Tasks that reached Done before their pull request was merged: Sprint 1: 2 (IHD-13, IHD-16); Sprint 2: 2 of the 7 tasks checked (IHD-56, IHD-57), 30 and 4 minutes before the merge. **Result: partly effective.** Every task went through In Review, but moving to Done is still done by hand and sometimes too early. Details: [process-improvements.md](../process-improvements.md).

## Improvement action

| ID | Action | Owner | Jira | How we check it |
| --- | --- | --- | --- | --- |
| A2 | **Merge order rule:** (1) the author updates the branch with `main`, (2) waits for green CI, (3) the reviewer approves, (4) the author merges right away, and (5) only then moves the task to Done. | Saliha Sümeyye Cömert | IHD-84 | At the Sprint 3 Retrospective, count pull requests whose approval was dismissed and tasks moved to Done before the merge (Sprint 2: 2 tasks moved early). |

## Risk register

Reviewed all risks (R1–R8). Changes are recorded in the review log of [risk-register.md](../risk-register.md):

- **R7** (simultaneous takes): mitigated. IHD-52 added a concurrency check and an integration test; likelihood lowered to Low.
- **R8** (broken builds and merge conflicts): still relevant; approvals dismissed after branch updates added delay. Mitigation extended with action A2.
- **R1** (scope): still High; Sprint 3 keeps the MVP scope agreed in Sprint 2 Planning.
- Other risks unchanged.
