# Sprint 1 Retrospective

| Item | Detail |
| --- | --- |
| Date | 4 December 2026, after the Sprint 1 Review |
| Place | Campus (in person) |
| Facilitator | Saliha Sümeyye Cömert (Scrum Master) |
| Participants | Saliha Sümeyye Cömert, Sema Erol, Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Jira task | IHD-36 |

## What went well

Every pull request was reviewed by another member and CI ran on every change.
Each member completed at least one TDD cycle, and the first working API was ready by the end of the Sprint.
The Jira task descriptions made it clear what each member had to deliver and where.
The client interview gave concrete rules that were turned into requirements and tests.

## What did not go well

1. **Repeated merge conflicts in `Ticket.cs`.** Several members changed the same class at the same time. Pull requests waiting for review fell behind `main` and had to be updated more than once (for example IHD-22).
2. **Tasks marked Done before their pull request was merged.** IHD-13 and IHD-16 were moved to Done while the related pull requests were still waiting for review, which goes against our Definition of Done.
3. **Local setup problems.** Members lost time installing the .NET 8 SDK, and an automatic update of a VS Code extension broke the build in the editor's terminal.

## Improvement action

| ID | Action | Owner | Jira | How we check it |
| --- | --- | --- | --- | --- |
| A1 | Add an **In Review** column to the Jira board. A task moves to In Review when its pull request is opened and to Done only after the pull request is merged. | Saliha Sümeyye Cömert | IHD-49 | At the Sprint 2 Retrospective, count tasks that reached Done without a merged pull request (before: IHD-13, IHD-16). |

The merge conflicts and setup problems were discussed; no separate action was agreed for them in this Sprint. They will be reviewed again at the Sprint 2 Retrospective.

## Risk register

Reviewed: R2 (unfamiliar tools) and R8 (broken builds and merge conflicts) occurred in Sprint 1.
