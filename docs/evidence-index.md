# Evidence Index

Single index of the project evidence for the IT Help Desk project (Topic 4).
**Release for final assessment:** [v1.0.0](https://github.com/sumeyyecomertt/it-helpdesk/releases/tag/v1.0.0) · commit [`13cdbd9`](https://github.com/sumeyyecomertt/it-helpdesk/commit/13cdbd9cc4b0165d65d7c42d25fffb1ac3285f10) (merge of PR #92, 30 December 2026) · [download the source (zip)](https://github.com/sumeyyecomertt/it-helpdesk/archive/refs/tags/v1.0.0.zip)

**Final report:** [final-report.md](reports/final-report.md)

## Project and tools

| Evidence | Link |
| --- | --- |
| Repository | [github.com/sumeyyecomertt/it-helpdesk](https://github.com/sumeyyecomertt/it-helpdesk) |
| Jira Scrum board | [IHD board](https://salihasumeyyecomert.atlassian.net/jira/software/projects/IHD/boards/3) |
| README (team, method, working agreement, setup) | [README.md](../README.md) |
| Pull requests (all, with reviews) | [Pull requests](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr) |
| CI run history | [GitHub Actions](https://github.com/sumeyyecomertt/it-helpdesk/actions) |
| CI pipeline as code | [.github/workflows](../.github/workflows) |

## Sprint 1 (20 November – 4 December 2026)

### Planning and process

| Evidence | Jira | File |
| --- | --- | --- |
| Project proposal | [IHD-6](https://salihasumeyyecomert.atlassian.net/browse/IHD-6) | [proposal.md](proposal.md) |
| Risk register | [IHD-7](https://salihasumeyyecomert.atlassian.net/browse/IHD-7) | [risk-register.md](risk-register.md) |
| Definition of Done | [IHD-17](https://salihasumeyyecomert.atlassian.net/browse/IHD-17) | [definition-of-done.md](definition-of-done.md) |
| Product backlog and user stories | [IHD-9](https://salihasumeyyecomert.atlassian.net/browse/IHD-9), [IHD-20](https://salihasumeyyecomert.atlassian.net/browse/IHD-20) | Jira backlog |
| Meeting notes | – | [meetings](meetings) |
| Sprint 1 Review and Retrospective | [IHD-36](https://salihasumeyyecomert.atlassian.net/browse/IHD-36) | [sprint-1-review.md](meetings/sprint-1-review.md) · [sprint-1-retrospective.md](meetings/sprint-1-retrospective.md) |

### Client and requirements

| Evidence | Jira | File |
| --- | --- | --- |
| Client profile and stakeholders | [IHD-8](https://salihasumeyyecomert.atlassian.net/browse/IHD-8) | [proposal.md – Client Profile, Stakeholders](proposal.md) · [interview-notes.md](elicitation/interview-notes.md) |
| Interview questions | [IHD-10](https://salihasumeyyecomert.atlassian.net/browse/IHD-10) | [questions.md](elicitation/interview/questions.md) |
| Client interview and notes | [IHD-18](https://salihasumeyyecomert.atlassian.net/browse/IHD-18), [IHD-19](https://salihasumeyyecomert.atlassian.net/browse/IHD-19) | [interview-notes.md](elicitation/interview-notes.md) · [raw notes](../Client%20interview%20raw%20notes%202026-12-10.md) |
| Document analysis | [IHD-11](https://salihasumeyyecomert.atlassian.net/browse/IHD-11) | [document-analysis.md](elicitation/document-analysis.md) |
| Requirements table (user, system, NFR) | [IHD-24](https://salihasumeyyecomert.atlassian.net/browse/IHD-24) | [requirements.md](requirements/requirements.md) |
| System requirements list (SR-01 – SR-35) | [IHD-9](https://salihasumeyyecomert.atlassian.net/browse/IHD-9) | [IT Help Desk - System Requirements.md](../IT%20Help%20Desk%20-%20System%20Requirements.md) |
| Change log | [IHD-25](https://salihasumeyyecomert.atlassian.net/browse/IHD-25) | [change-log.md](requirements/change-log.md) |
| Detailed scenarios | [IHD-37](https://salihasumeyyecomert.atlassian.net/browse/IHD-37) | [scenarios.md](requirements/scenarios.md) |
| Ticket status rules | [IHD-15](https://salihasumeyyecomert.atlassian.net/browse/IHD-15) | [ticket-status-rules.md](rules/ticket-status-rules.md) |
| Decision table | [IHD-31](https://salihasumeyyecomert.atlassian.net/browse/IHD-31) | [decision-table-status-change.md](requirements/decision-table-status-change.md) |
| Client review of requirements | [IHD-32](https://salihasumeyyecomert.atlassian.net/browse/IHD-32) | [requirements_review_with_the_client.md](../requirements_review_with_the_client.md) |
| Traceability table | [IHD-34](https://salihasumeyyecomert.atlassian.net/browse/IHD-34) | [traceability.md](requirements/traceability.md) |

### Models

| Evidence | Jira | File |
| --- | --- | --- |
| Use case diagram | [IHD-12](https://salihasumeyyecomert.atlassian.net/browse/IHD-12) | [use-case.png](diagrams/use-case.png) |
| Class diagram | [IHD-27](https://salihasumeyyecomert.atlassian.net/browse/IHD-27) | [class.png](diagrams/class.png) |
| Ticket state diagram | [IHD-28](https://salihasumeyyecomert.atlassian.net/browse/IHD-28) | [ticket-state.png](diagrams/ticket-state.png) |

### Code, TDD and CI

| Evidence | Owner | Jira | Pull request |
| --- | --- | --- | --- |
| Project skeleton | Elif Özkanat | [IHD-13](https://salihasumeyyecomert.atlassian.net/browse/IHD-13) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-13) |
| CI pipeline | Elif Özkanat | [IHD-14](https://salihasumeyyecomert.atlassian.net/browse/IHD-14) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-14) |
| Test result publishing in CI | Elif Özkanat | [IHD-21](https://salihasumeyyecomert.atlassian.net/browse/IHD-21) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-21) |
| TDD: missing "what happened" or "where" is rejected (SR-06) | Saliha Sümeyye Cömert | [IHD-22](https://salihasumeyyecomert.atlassian.net/browse/IHD-22) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-22) |
| TDD: new ticket starts with status New (SR-08) | Sema Erol | [IHD-23](https://salihasumeyyecomert.atlassian.net/browse/IHD-23) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-23) · [Red output](evidence/IHD-23-red.txt) · [Green output](evidence/IHD-23-green.txt) |
| TDD: assignment without technician is rejected | Naciye Nur Akkuş | [IHD-26](https://salihasumeyyecomert.atlassian.net/browse/IHD-26) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-26) |
| TDD: assigned ticket can move to In Progress | Elif Özkanat | [IHD-29](https://salihasumeyyecomert.atlassian.net/browse/IHD-29) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-29) |
| TDD: resolved ticket can be closed | Murad Maharramlı | [IHD-30](https://salihasumeyyecomert.atlassian.net/browse/IHD-30) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-30) |
| TDD: closed ticket cannot move to In Progress | Elif Sude Yılmaz | [IHD-38](https://salihasumeyyecomert.atlassian.net/browse/IHD-38) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-38) |
| Create ticket and change status API | Murad Maharramlı | [IHD-33](https://salihasumeyyecomert.atlassian.net/browse/IHD-33) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-33) |

## Sprint 2 (4 – 18 December 2026)

### Planning and process

| Evidence | Jira | File |
| --- | --- | --- |
| Sprint 2 Planning, MVP scope (CR-01) and CR-02 | [IHD-47](https://salihasumeyyecomert.atlassian.net/browse/IHD-47) | [sprint-2-planning.md](meetings/sprint-2-planning.md) |
| Week 3 integrated progress report | [IHD-48](https://salihasumeyyecomert.atlassian.net/browse/IHD-48) | [week-3-progress-report.md](reports/week-3-progress-report.md) |
| Process improvement 1 (In Review column) | [IHD-49](https://salihasumeyyecomert.atlassian.net/browse/IHD-49) | [process-improvements.md](process-improvements.md) |
| Sprint 2 Review and Retrospective | [IHD-67](https://salihasumeyyecomert.atlassian.net/browse/IHD-67) | [sprint-2-review.md](meetings/sprint-2-review.md) · [sprint-2-retrospective.md](meetings/sprint-2-retrospective.md) |
| Release v0.2.0 | [IHD-67](https://salihasumeyyecomert.atlassian.net/browse/IHD-67) | [v0.2.0](https://github.com/sumeyyecomertt/it-helpdesk/releases/tag/v0.2.0) |
| Requirement change CR-02 | [IHD-61](https://salihasumeyyecomert.atlassian.net/browse/IHD-61) | [change-log.md](requirements/change-log.md) · PRs [#57](https://github.com/sumeyyecomertt/it-helpdesk/pull/57), [#58](https://github.com/sumeyyecomertt/it-helpdesk/pull/58) |

### Requirements, models and architecture

| Evidence | Jira | File |
| --- | --- | --- |
| SRS (version 1, final version 2.0 in Sprint 3) | [IHD-62](https://salihasumeyyecomert.atlassian.net/browse/IHD-62) | [srs.md](srs.md) |
| Sequence diagrams | [IHD-64](https://salihasumeyyecomert.atlassian.net/browse/IHD-64) | [sequence-create-and-take.png](diagrams/sequence-create-and-take.png) · [sequence-concurrent-take.png](diagrams/sequence-concurrent-take.png) |
| Traceability (Sprint 2 update) | [IHD-64](https://salihasumeyyecomert.atlassian.net/browse/IHD-64) | [traceability.md](requirements/traceability.md) |
| Architecture description and component diagram | [IHD-65](https://salihasumeyyecomert.atlassian.net/browse/IHD-65) | [architecture.md](architecture.md) · [architecture.png](diagrams/architecture.png) |
| Defect log | [IHD-66](https://salihasumeyyecomert.atlassian.net/browse/IHD-66) | [defect-log.md](defect-log.md) |

### Code, TDD, CI and deployment

| Evidence | Owner | Jira | Pull request |
| --- | --- | --- | --- |
| Database persistence with integration tests | Elif Özkanat | [IHD-50](https://salihasumeyyecomert.atlassian.net/browse/IHD-50) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-50) |
| TDD: IT staff take a New ticket (SR-13) | Elif Sude Yılmaz | [IHD-51](https://salihasumeyyecomert.atlassian.net/browse/IHD-51) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-51) |
| Simultaneous take requests (SR-14) | Elif Sude Yılmaz | [IHD-52](https://salihasumeyyecomert.atlassian.net/browse/IHD-52) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-52) |
| TDD: only the holder changes status (SR-21) | Murad Maharramlı | [IHD-53](https://salihasumeyyecomert.atlassian.net/browse/IHD-53) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-53) |
| TDD: requester confirms a resolved ticket | Sema Erol | [IHD-54](https://salihasumeyyecomert.atlassian.net/browse/IHD-54) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-54) |
| TDD: "Not solved" reopens with a limit | Naciye Nur Akkuş | [IHD-55](https://salihasumeyyecomert.atlassian.net/browse/IHD-55) | [PR](https://github.com/sumeyyecomertt/it-helpdesk/pulls?q=is%3Apr+IHD-55) |
| TDD: status history (SR-31) | Saliha Sümeyye Cömert | [IHD-56](https://salihasumeyyecomert.atlassian.net/browse/IHD-56) | [#54](https://github.com/sumeyyecomertt/it-helpdesk/pull/54) · [Red output](evidence/IHD-56-red.txt) · [Green output](evidence/IHD-56-green.txt) |
| TDD: priority and type | Murad Maharramlı | [IHD-57](https://salihasumeyyecomert.atlassian.net/browse/IHD-57) | [#56](https://github.com/sumeyyecomertt/it-helpdesk/pull/56) · [Red output](evidence/IHD-57-red.txt) · [Green output](evidence/IHD-57-green.txt) |
| API endpoints: take, answer, lists, reassign | Sema Erol | [IHD-58](https://salihasumeyyecomert.atlassian.net/browse/IHD-58) | [#55](https://github.com/sumeyyecomertt/it-helpdesk/pull/55) |
| Docker test environment and CI deployment | Elif Özkanat | [IHD-59](https://salihasumeyyecomert.atlassian.net/browse/IHD-59) | [#59](https://github.com/sumeyyecomertt/it-helpdesk/pull/59) |
| Code coverage in CI | Elif Özkanat | [IHD-60](https://salihasumeyyecomert.atlassian.net/browse/IHD-60) | [#60](https://github.com/sumeyyecomertt/it-helpdesk/pull/60) |
| First NFR-02 check | Naciye Nur Akkuş | [IHD-63](https://salihasumeyyecomert.atlassian.net/browse/IHD-63) | [#62](https://github.com/sumeyyecomertt/it-helpdesk/pull/62) · [nfr-02-response-time.md](nfr/nfr-02-response-time.md) |
| Fix of defects DEF-02, DEF-03 | Murad Maharramlı | [IHD-91](https://salihasumeyyecomert.atlassian.net/browse/IHD-91), [IHD-92](https://salihasumeyyecomert.atlassian.net/browse/IHD-92) | [#66](https://github.com/sumeyyecomertt/it-helpdesk/pull/66) |

## Sprint 3 (18 December 2026 – 1 January 2027)

### Planning, process and acceptance

| Evidence | Jira | File |
| --- | --- | --- |
| Sprint 3 Planning and scope decisions | [IHD-68](https://salihasumeyyecomert.atlassian.net/browse/IHD-68) | [sprint-3-planning.md](meetings/sprint-3-planning.md) |
| Process improvement 2 (fixed merge order) | [IHD-84](https://salihasumeyyecomert.atlassian.net/browse/IHD-84) | [process-improvements.md](process-improvements.md) |
| Analysis of three significant defects and lesson | [IHD-83](https://salihasumeyyecomert.atlassian.net/browse/IHD-83) | [defect-log.md](defect-log.md) |
| Final SRS, UML and traceability | [IHD-85](https://salihasumeyyecomert.atlassian.net/browse/IHD-85) | [srs.md](srs.md) · [traceability.md](requirements/traceability.md) · [diagram-changes.md](diagrams/diagram-changes.md) |
| Client acceptance session | [IHD-86](https://salihasumeyyecomert.atlassian.net/browse/IHD-86) | [client-acceptance.md](meetings/client-acceptance.md) |
| Release v1.0.0 | [IHD-87](https://salihasumeyyecomert.atlassian.net/browse/IHD-87) | [v1.0.0](https://github.com/sumeyyecomertt/it-helpdesk/releases/tag/v1.0.0) |
| Final report | [IHD-88](https://salihasumeyyecomert.atlassian.net/browse/IHD-88) | [final-report.md](reports/final-report.md) |

### Code and TDD

| Evidence | Owner | Jira | Pull request |
| --- | --- | --- | --- |
| TDD: overdue tickets with business hours (SR-29, SR-30) | Naciye Nur Akkuş | [IHD-69](https://salihasumeyyecomert.atlassian.net/browse/IHD-69) | [#69](https://github.com/sumeyyecomertt/it-helpdesk/pull/69) |
| TDD: automatic closing after 2 business days (SR-27) | Elif Sude Yılmaz | [IHD-70](https://salihasumeyyecomert.atlassian.net/browse/IHD-70) | [#70](https://github.com/sumeyyecomertt/it-helpdesk/pull/70) · [#75](https://github.com/sumeyyecomertt/it-helpdesk/pull/75) |
| Simulated SMS when resolved (SR-22) | Sema Erol | [IHD-71](https://salihasumeyyecomert.atlassian.net/browse/IHD-71) | [#71](https://github.com/sumeyyecomertt/it-helpdesk/pull/71) |
| Login, roles and hashed passwords (SR-01 – SR-03, NFR-03) | Elif Özkanat | [IHD-72](https://salihasumeyyecomert.atlassian.net/browse/IHD-72) | [#72](https://github.com/sumeyyecomertt/it-helpdesk/pull/72) |
| Service dashboard (SR-33 – SR-35) | Murad Maharramlı | [IHD-73](https://salihasumeyyecomert.atlassian.net/browse/IHD-73) | [#73](https://github.com/sumeyyecomertt/it-helpdesk/pull/73) |
| Web pages for requesters and IT staff | Saliha Sümeyye Cömert | [IHD-74](https://salihasumeyyecomert.atlassian.net/browse/IHD-74) | [#74](https://github.com/sumeyyecomertt/it-helpdesk/pull/74) |
| On Hold reason, overdue notifications, management report (SR-36, SR-42, SR-47); fix of DEF-04, DEF-05 | Sema Erol | [IHD-93](https://salihasumeyyecomert.atlassian.net/browse/IHD-93), [IHD-94](https://salihasumeyyecomert.atlassian.net/browse/IHD-94) | [#90](https://github.com/sumeyyecomertt/it-helpdesk/pull/90) |

### Quality checks

| Evidence | Jira | File |
| --- | --- | --- |
| Automated acceptance tests for scenarios S1 – S3 | [IHD-75](https://salihasumeyyecomert.atlassian.net/browse/IHD-75) | [ScenarioAcceptanceTests.cs](../HelpDesk.Tests/Acceptance/ScenarioAcceptanceTests.cs) · [scenarios.md](requirements/scenarios.md) · [#77](https://github.com/sumeyyecomertt/it-helpdesk/pull/77) |
| Core line coverage (target 80%) | [IHD-76](https://salihasumeyyecomert.atlassian.net/browse/IHD-76) | 99.2% on the release (CI run #297, tag `v1.0.0`): "Code coverage (HelpDesk.Core)" in the summary of each [CI run](https://github.com/sumeyyecomertt/it-helpdesk/actions) · [README, Code coverage](../README.md#code-coverage) · [#78](https://github.com/sumeyyecomertt/it-helpdesk/pull/78) |
| Controlled fault-injection check | [IHD-77](https://salihasumeyyecomert.atlassian.net/browse/IHD-77) | [fault-injection.md](testing/fault-injection.md) · [experiment branch (not merged)](https://github.com/sumeyyecomertt/it-helpdesk/tree/IHD-77-fault-injection-experiment) |
| Failed pipeline and its fix | [IHD-78](https://salihasumeyyecomert.atlassian.net/browse/IHD-78) | [failed-pipeline.md](ci/failed-pipeline.md) |
| NFR-01 usability test | [IHD-79](https://salihasumeyyecomert.atlassian.net/browse/IHD-79) | [nfr-01-usability.md](nfr/nfr-01-usability.md) |
| NFR-02 final response time | [IHD-80](https://salihasumeyyecomert.atlassian.net/browse/IHD-80) | [nfr-02-response-time.md](nfr/nfr-02-response-time.md) · [raw results](nfr/nfr-02-raw-results-final.csv) |
| Deployment recovery and rollback rehearsal | [IHD-81](https://salihasumeyyecomert.atlassian.net/browse/IHD-81) | [recovery-rehearsal.md](ci/recovery-rehearsal.md) |
| Independent setup attempt (NFR-04) | [IHD-82](https://salihasumeyyecomert.atlassian.net/browse/IHD-82) | [independent-setup.md](ci/independent-setup.md) |

## Use of AI assistance

An AI assistant (Claude) was used for planning, task descriptions, document drafts and code suggestions. Team members reviewed, ran and corrected the outputs; details are noted in the relevant pull requests and documents.
