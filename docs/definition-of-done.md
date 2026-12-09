# Definition of Done

Version 1.0 – agreed by the whole team on November 21.

## A work item is Done when

### Code items (features, bug fixes, TDD tasks)

- [ ] The acceptance criteria of the Jira item are met.
- [ ] Business rules are developed with TDD; Red, Green and Refactor commits are visible.
- [ ] All automated tests pass locally and in CI; tests contain meaningful assertions.
- [ ] The pull request is reviewed and approved by another team member, with at least one meaningful comment.
- [ ] The CI pipeline is green on the pull request.
- [ ] The change is merged into `main` through the pull request and the branch is deleted.
- [ ] Related documentation is updated (README, requirements, diagrams, traceability table).
- [ ] No unresolved critical defect prevents the intended use.
- [ ] The Jira item contains the PR link and is moved to Done.

### Documentation items (requirements, diagrams, notes)

- [ ] The content is in English and meets the "Done when" criteria of the Jira task.
- [ ] The file is stored in `docs/` (Markdown; diagrams as `.drawio` and `.png`).
- [ ] The file is reviewed through a pull request by another team member and merged.
- [ ] The Jira item contains the file link and is moved to Done.

## Code complete vs. release ready

**Code complete:** a single work item meets the checklist above and is merged into `main`.

**Release ready (Sprint Increment):**

- [ ] All work items selected for the Sprint are code complete, or explicitly moved back to the backlog.
- [ ] All tests pass on `main` and CI is green on the release commit.
- [ ] The application builds and starts by following the setup guide in the README.
- [ ] The release is tagged in GitHub (e.g. `v0.1.0`) and linked to the completed Jira items.
- [ ] Known limitations are documented.
- [ ] From Sprint 2: the Docker image builds, deploys to the test environment and passes the health check.

## Rules

- Unfinished work is never moved to Done because a deadline has arrived; it goes back to the backlog with a note on what is missing.
- Changes to this Definition of Done are agreed in a team meeting and recorded below.

## Change history

| Version | Date | Change | Agreed by |
| --- | --- | --- | --- |
| 1.0 | 21/11/2026 | Initial version | Whole team |
