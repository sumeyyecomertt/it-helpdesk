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

Sprint 2 tasks checked against the Jira history and the merge commits in `main` (times are Istanbul time):

| Task | Moved to In Review | PR merged | Moved to Done | Done after merge? |
| --- | --- | --- | --- | --- |
| [IHD-56](https://salihasumeyyecomert.atlassian.net/browse/IHD-56) | 15 Dec 12:48 | [#54](https://github.com/sumeyyecomertt/it-helpdesk/pull/54), 15 Dec 14:32 | 15 Dec 14:02 | No (30 min early) |
| [IHD-58](https://salihasumeyyecomert.atlassian.net/browse/IHD-58) | 15 Dec 23:35 | [#55](https://github.com/sumeyyecomertt/it-helpdesk/pull/55), 16 Dec 10:12 | 16 Dec 10:13 | Yes |
| [IHD-57](https://salihasumeyyecomert.atlassian.net/browse/IHD-57) | 16 Dec 04:01 | [#56](https://github.com/sumeyyecomertt/it-helpdesk/pull/56), 16 Dec 10:14 | 16 Dec 10:10 | No (4 min early) |
| [IHD-59](https://salihasumeyyecomert.atlassian.net/browse/IHD-59) | 16 Dec 11:06 | [#59](https://github.com/sumeyyecomertt/it-helpdesk/pull/59), 16 Dec 11:57 | 16 Dec 12:02 | Yes (an early Done at 11:06 was moved back to In Review) |
| [IHD-60](https://salihasumeyyecomert.atlassian.net/browse/IHD-60) | 16 Dec 11:44 | [#60](https://github.com/sumeyyecomertt/it-helpdesk/pull/60), 16 Dec 19:42 | 18 Dec 02:06 | Yes |
| [IHD-65](https://salihasumeyyecomert.atlassian.net/browse/IHD-65) | 17 Dec 00:40 | [#64](https://github.com/sumeyyecomertt/it-helpdesk/pull/64), 18 Dec 16:06 | 18 Dec 16:06 | Yes |
| [IHD-66](https://salihasumeyyecomert.atlassian.net/browse/IHD-66) | 17 Dec 00:43 | [#65](https://github.com/sumeyyecomertt/it-helpdesk/pull/65), 18 Dec 16:05 | 18 Dec 16:06 | Yes |

**Measure:** tasks that reached Done without a merged pull request. Sprint 1: 2 (IHD-13, IHD-16). Sprint 2: 2 of 7 checked (IHD-56, IHD-57), both merged shortly afterwards.

**Result: partly effective.** Every checked task went through In Review and no task stayed in Done without a merged pull request, but the move to Done was still sometimes made before the merge. Follow-up: action A2 in the [Sprint 2 Retrospective](meetings/sprint-2-retrospective.md).

## Improvement 2

Decided at the Sprint 2 Retrospective: action A2, a fixed merge order (update branch → green CI → approve → merge → Done). Before-and-after evidence will be added during Sprint 3 (Jira task IHD-84).
