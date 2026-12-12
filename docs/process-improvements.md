# Process Improvements

The project guide requires at least two process improvements with before-and-after evidence.

## Improvement 1 – "In Review" column on the Jira board

| Item | Detail |
| --- | --- |
| Source | Sprint 1 Retrospective, action A1 ([sprint-1-retrospective.md](meetings/sprint-1-retrospective.md)) |
| Jira task | [IHD-49](https://salihasumeyyecomert.atlassian.net/browse/IHD-49) |
| Owner | Saliha Sümeyye Cömert (Scrum Master) |
| Change made | 12 December 2026 |

### Before

The board had three columns: To Do, In Progress, Done. There was no place for work that was finished but still waiting for review. In Sprint 1, tasks were moved to Done while their pull requests were still open, which goes against our [Definition of Done](definition-of-done.md):

- [IHD-13](https://salihasumeyyecomert.atlassian.net/browse/IHD-13) (project skeleton) was marked Done before its pull request was reviewed and merged.
- [IHD-16](https://salihasumeyyecomert.atlassian.net/browse/IHD-16) (review of skeleton and CI) was marked Done while the CI pull request (IHD-14) was still in progress.

![Board before the change](evidence/board-before.png)

### Change

An **In Review** column was added between In Progress and Done. The rule, announced to the team on 12 December 2026:

1. Starting a task → **In Progress**
2. Pull request opened → **In Review**
3. Pull request merged → **Done**

No task moves to Done before its pull request is merged.

![Board after the change](evidence/board-after.png)

### After

*To be completed during Sprint 2 with real examples:*

| Task | Moved to In Review (PR opened) | PR merged | Moved to Done |
| --- | --- | --- | --- |
| | | | |

**Measure:** number of Sprint 2 tasks that reached Done without a merged pull request (Sprint 1: 2). Result: *to be checked at the Sprint 2 Retrospective.*

## Improvement 2

*To be decided at the Sprint 2 Retrospective (Jira task IHD-84).*
