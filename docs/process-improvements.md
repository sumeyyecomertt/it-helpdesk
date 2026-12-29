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

## Improvement 2 – Fixed merge order

| Item | Detail |
| --- | --- |
| Source | Sprint 2 Retrospective, action A2 ([sprint-2-retrospective.md](meetings/sprint-2-retrospective.md)) |
| Jira task | [IHD-84](https://salihasumeyyecomert.atlassian.net/browse/IHD-84) |
| Owner | Saliha Sümeyye Cömert (Scrum Master) |
| Change made | 18 December 2026, agreed at the Sprint 2 Retrospective and applied from the start of Sprint 3 |

### Before

In Sprint 2, many pull requests were open at the same time and were merged at the end of the Sprint (15–18 December). Two problems followed:

- **Approvals were lost.** The `main` protection dismisses an approval when the branch changes. On [PR #60](https://github.com/sumeyyecomertt/it-helpdesk/pull/60) (IHD-60) three approvals were dismissed with "The merge-base changed after approval" after the branch was updated with `main`, and the pull request had to be approved again before it could be merged.
- **Done before merge.** Even after Improvement 1, [IHD-56](https://salihasumeyyecomert.atlassian.net/browse/IHD-56) and [IHD-57](https://salihasumeyyecomert.atlassian.net/browse/IHD-57) were moved to Done 30 and 4 minutes before their pull requests were merged (see the table in Improvement 1).

### Change

A fixed order for finishing every task, announced at the Sprint 2 Retrospective:

1. The author updates the branch with `main` (if needed).
2. The author waits for green CI.
3. The reviewer approves.
4. The author merges **right away**, without updating the branch again.
5. Only then the task is moved to Done in Jira.

### After

Sprint 3 tasks with a pull request, checked against the Jira history and the merge commits in `main` (Istanbul time, 19–28 December 2026). "–" means the task was not moved through In Review.

| Task | Moved to In Review | PR merged | Moved to Done | Done after merge? |
| --- | --- | --- | --- | --- |
| [IHD-69](https://salihasumeyyecomert.atlassian.net/browse/IHD-69) | – | [#69](https://github.com/sumeyyecomertt/it-helpdesk/pull/69), 22 Dec 19:14 | 22 Dec 19:16 | Yes |
| [IHD-70](https://salihasumeyyecomert.atlassian.net/browse/IHD-70) | 22 Dec 21:43 | [#70](https://github.com/sumeyyecomertt/it-helpdesk/pull/70), 22 Dec 22:20 | 22 Dec 22:20 | Yes |
| [IHD-71](https://salihasumeyyecomert.atlassian.net/browse/IHD-71) | 23 Dec 11:38 | [#71](https://github.com/sumeyyecomertt/it-helpdesk/pull/71), 23 Dec 11:42 | 23 Dec 11:42 | Yes |
| [IHD-72](https://salihasumeyyecomert.atlassian.net/browse/IHD-72) | 23 Dec 12:33 | [#72](https://github.com/sumeyyecomertt/it-helpdesk/pull/72), 24 Dec 01:42 | 24 Dec 01:42 | Yes |
| [IHD-73](https://salihasumeyyecomert.atlassian.net/browse/IHD-73) | – | [#73](https://github.com/sumeyyecomertt/it-helpdesk/pull/73), 25 Dec 14:03 | 25 Dec 14:09 | Yes |
| [IHD-74](https://salihasumeyyecomert.atlassian.net/browse/IHD-74) | – | [#74](https://github.com/sumeyyecomertt/it-helpdesk/pull/74), 25 Dec 17:30 | 25 Dec 17:30 | Yes |
| [IHD-75](https://salihasumeyyecomert.atlassian.net/browse/IHD-75) | 25 Dec 17:56 | [#77](https://github.com/sumeyyecomertt/it-helpdesk/pull/77), 25 Dec 17:55 | 25 Dec 17:56 | Yes |
| [IHD-76](https://salihasumeyyecomert.atlassian.net/browse/IHD-76) | – | [#78](https://github.com/sumeyyecomertt/it-helpdesk/pull/78), 25 Dec 18:42 | 25 Dec 18:43 | Yes |
| [IHD-77](https://salihasumeyyecomert.atlassian.net/browse/IHD-77) | – | [#79](https://github.com/sumeyyecomertt/it-helpdesk/pull/79), 27 Dec 15:13 | 27 Dec 15:17 | Yes |
| [IHD-82](https://salihasumeyyecomert.atlassian.net/browse/IHD-82) | – | [#80](https://github.com/sumeyyecomertt/it-helpdesk/pull/80), 27 Dec 15:54 | 27 Dec 15:59 | Yes |
| [IHD-78](https://salihasumeyyecomert.atlassian.net/browse/IHD-78) | 27 Dec 13:55 | [#82](https://github.com/sumeyyecomertt/it-helpdesk/pull/82), 27 Dec 16:17 | 27 Dec 16:17 | Yes |
| [IHD-79](https://salihasumeyyecomert.atlassian.net/browse/IHD-79) | – | [#84](https://github.com/sumeyyecomertt/it-helpdesk/pull/84), 27 Dec 19:16 | 27 Dec 19:16 | Yes |
| [IHD-80](https://salihasumeyyecomert.atlassian.net/browse/IHD-80) | – | [#85](https://github.com/sumeyyecomertt/it-helpdesk/pull/85), 27 Dec 21:10 | 27 Dec 21:11 | Yes |
| [IHD-81](https://salihasumeyyecomert.atlassian.net/browse/IHD-81) | 27 Dec 15:44 | [#83](https://github.com/sumeyyecomertt/it-helpdesk/pull/83), 27 Dec 21:12 | 27 Dec 21:12 | Yes |
| [IHD-83](https://salihasumeyyecomert.atlassian.net/browse/IHD-83) | – | [#86](https://github.com/sumeyyecomertt/it-helpdesk/pull/86), 28 Dec 11:06 | 28 Dec 11:06 | Yes |

**Measures:**

| Measure | Sprint 2 | Sprint 3 |
| --- | --- | --- |
| Tasks moved to Done before their pull request was merged | 2 of 7 checked (IHD-56, IHD-57) | 0 of 15 |
| Branch updates with `main` after a pull request was opened (merge commits "Merge branch 'main' into …") | 1 (PR #60, which then lost its approvals) | 0 |

Source: `git log --merges` on `main` and the status history of each Jira task.

**Result: effective.** Every Sprint 3 task was moved to Done in the same minute as its merge or a few minutes after it, and no pull request branch was updated with `main` after it was opened, so no approval was dismissed for that reason.

**Remaining issue:** 9 of the 15 tasks went straight from To Do or In Progress to Done without passing through In Review (marked "–" above). The rule "merge first, then Done" was followed, but the In Review column from Improvement 1 was skipped when the review was quick. This will be raised at the Sprint 3 Retrospective (IHD-90).
