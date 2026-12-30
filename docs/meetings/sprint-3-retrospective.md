# Sprint 3 Retrospective

This is the last Retrospective of the project. It looks back at Sprint 3 and at what the team learned across all three Sprints.

| Item | Detail |
| --- | --- |
| Date | 30 December 2026, after the Sprint 3 Review |
| Place | Online, Microsoft Teams |
| Facilitator | Saliha Sümeyye Cömert (Scrum Master) |
| Participants | Saliha Sümeyye Cömert, Sema Erol, Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Jira task | [IHD-90](https://salihasumeyyecomert.atlassian.net/browse/IHD-90) |

## Sprint 3

### What went well

- All Sprint 3 tasks were finished and the client accepted release v1.0.0.
- The fixed merge order (improvement 2) worked: 0 of 15 checked tasks were moved to Done before their merge, and no pull request needed a branch update after it was opened ([process-improvements.md](../process-improvements.md)).
- The quality checks were done with real measurements: 258 tests, 99.2% Core coverage, a fault that the tests detected, a real failed pipeline and a rollback rehearsal.
- Checking the documents against the code found two more defects (DEF-04, DEF-05) before the acceptance session.

### What did not go well

1. **In Review was skipped.** 9 of 15 tasks went straight to Done without passing through In Review.
2. **Work outside a Jira task.** SR-36, SR-42 and SR-47 were implemented on the last day in one large pull request ([#90](https://github.com/sumeyyecomertt/it-helpdesk/pull/90)) without their own Jira task and without separate Red, Green and Refactor commits.
3. **Two NFRs not met.** NFR-01 (only 1 of 5 users without help) and NFR-04 (about 20 minutes instead of 15) were measured late, so there was no time to improve and measure again.
4. **Small delivery mistakes.** A file was uploaded to the wrong folder (IHD-84, fixed in [#91](https://github.com/sumeyyecomertt/it-helpdesk/pull/91)) and the coverage report of IHD-76 was attached in Jira instead of being committed.

## Across the three Sprints

### What the team learned

- **Small tasks with a clear "how to deliver" work.** Every Jira task said what to do, who reviews it and which branch and pull request to use, so members could work alone and still meet the Definition of Done.
- **TDD finds mistakes early, but forbidden moves need their own tests.** Four of the five defects were missing checks for actions that should be rejected ([defect-log.md](../defect-log.md)).
- **Documents and code must be checked against each other.** The traceability review (IHD-64) and the final document check (IHD-85) found defects that the tests had missed.
- **Process rules need to be measured.** Measuring improvement 1 showed it was only partly effective, which led to improvement 2.
- **Keeping rules in one place makes changes cheap.** The client's change CR-02 only touched `HelpDesk.Core` and its tests.

### What we would do differently

- Start the NFR checks (usability, setup time) in Sprint 2, so there is time to improve and measure again.
- Spread the merges over the Sprint instead of merging most pull requests in the last days.
- Create a Jira task for every piece of work, including late changes agreed with the client.
- Add the API and page for priority and type earlier, because several stories depend on them.

## Risk register

Final review of all risks; the final state of each risk is in [risk-register.md](../risk-register.md). All eight risks are closed: R1, R2, R4, R5 and R8 occurred and were managed; R3 did not block the project; R6 and R7 were mitigated.

## Closing

Sprint 3 is completed in Jira. This is the end of the project; no improvement action is carried into a further Sprint.
