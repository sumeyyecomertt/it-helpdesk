# Sprint 3 Review

| Item | Detail |
| --- | --- |
| Date | 30 December 2026, 21:20 – about 21:50 |
| Place | Online, Microsoft Teams |
| Facilitator | Saliha Sümeyye Cömert (Scrum Master) |
| Team | Saliha Sümeyye Cömert, Sema Erol (Product Owner), Naciye Nur Akkuş, Elif Sude Yılmaz, Elif Özkanat, Murad Maharramlı |
| Client | Kemal Aydın, IT Manager (online) |
| Release shown | [v1.0.0](https://github.com/sumeyyecomertt/it-helpdesk/releases/tag/v1.0.0), commit `13cdbd9` |
| Jira task | [IHD-90](https://salihasumeyyecomert.atlassian.net/browse/IHD-90) |

## Sprint Goal

Requesters, IT staff and the IT Manager log in with their own role and use simple web pages to create, take, resolve and answer tickets; overdue tickets and automatic closing follow business hours, requesters get a simulated SMS when a ticket is resolved, the IT Manager sees the service dashboard, and release v1.0.0 is accepted by the client, backed by automated acceptance tests, 80% core coverage and the NFR checks.

**Outcome: met.** The client accepted every user story of v1.0.0 on 29 December 2026 ([client-acceptance.md](client-acceptance.md)). Two NFR checks did not reach their target (NFR-01, NFR-04); the client accepted them as limitations of v1.0.0.

| Part of the goal | Delivered in | Evidence |
| --- | --- | --- |
| Login with roles, hashed passwords | IHD-72 | [#72](https://github.com/sumeyyecomertt/it-helpdesk/pull/72) |
| Web pages for requesters and IT staff | IHD-74 | [#74](https://github.com/sumeyyecomertt/it-helpdesk/pull/74) |
| Overdue tickets and automatic closing with business hours | IHD-69, IHD-70 | [#69](https://github.com/sumeyyecomertt/it-helpdesk/pull/69), [#70](https://github.com/sumeyyecomertt/it-helpdesk/pull/70), [#75](https://github.com/sumeyyecomertt/it-helpdesk/pull/75) |
| Simulated SMS when resolved | IHD-71 | [#71](https://github.com/sumeyyecomertt/it-helpdesk/pull/71) |
| Service dashboard | IHD-73 | [#73](https://github.com/sumeyyecomertt/it-helpdesk/pull/73) |
| Release v1.0.0 accepted by the client | IHD-86, IHD-87 | [client-acceptance.md](client-acceptance.md) · [v1.0.0](https://github.com/sumeyyecomertt/it-helpdesk/releases/tag/v1.0.0) |
| Automated acceptance tests | IHD-75 | [#77](https://github.com/sumeyyecomertt/it-helpdesk/pull/77) |
| 80% core coverage | IHD-76 | 99.2% in CI run #297 on `v1.0.0` |
| NFR checks | IHD-79, IHD-80, IHD-82 | NFR-02 and NFR-03 met; NFR-01 and NFR-04 not met ([final-report.md, section 5](../reports/final-report.md#5-testing-outcomes)) |

## Demonstration

The final release was shown from the `v1.0.0` tag with Docker, following the order in [demo-plan.md](../reports/demo-plan.md): the normal workflow on the web page (create → take → resolve → SMS → confirm), invalid actions refused, a TDD cycle, a requirement-to-test trace, CI run #297, the requirement change CR-02 and the process improvements.

## Completed in Sprint 3

- **Code:** overdue rules (IHD-69), automatic closing (IHD-70), simulated SMS (IHD-71), login and roles (IHD-72), dashboard (IHD-73), web pages (IHD-74); On Hold reason, overdue notifications and management report (SR-36, SR-42, SR-47, [#90](https://github.com/sumeyyecomertt/it-helpdesk/pull/90)).
- **Quality checks:** acceptance tests (IHD-75), coverage (IHD-76), fault injection (IHD-77), failed pipeline (IHD-78), NFR-01 (IHD-79), NFR-02 (IHD-80), recovery rehearsal (IHD-81), independent setup (IHD-82).
- **Defects:** DEF-04 and DEF-05 (IHD-93, IHD-94) found in the final document check and fixed; analysis of three defects (IHD-83).
- **Documents and process:** Sprint 3 Planning (IHD-68), second process improvement (IHD-84), final SRS, UML and traceability (IHD-85), client acceptance (IHD-86), release v1.0.0 (IHD-87), evidence index and final report (IHD-88), demo plan and rehearsal (IHD-89).

## Client feedback

- The client said that he liked the final release overall.
- He asked to see the system working; after the demonstration he said he found it successful.

## Unfinished work

None. All Sprint 3 tasks are Done. The known limitations of v1.0.0 are listed in [final-report.md, section 6](../reports/final-report.md#6-unresolved-limitations).
