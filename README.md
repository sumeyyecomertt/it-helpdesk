# IT Help Desk and Service Request Workflow

Software Engineering semester project (Topic 4).
A small system for a university IT unit to create, classify, assign and track support tickets.

## Client
Simulated client: University IT Unit manager.

## Method
Scrum – three Sprints:
- Sprint 1: 8 – 16 December 2026
- Sprint 2: 17 – 24 December 2026
- Sprint 3: 25 December 2026 – 1 January 2027

## Team
| Name | Role |
| --- | --- |
| Saliha Sümeyye Cömert | Scrum Master, Developer |
| Sema Erol | Product Owner, Developer |
| Naciye Nur Akkuş | Developer |
| Elif Sude Yılmaz | Developer |
| Elif Özkanat | Developer |
| Murad Maharramlı | Developer |

## MVP Scope
1. Ticket creation
2. Ticket classification (category, priority)
3. Ticket assignment to technicians
4. Ticket status workflow
5. Basic service dashboard

Deferred: email integration, automatic machine diagnosis.

## Tools
- Work management: Jira – https://salihasumeyyecomert.atlassian.net
- Version control: GitHub
- CI: GitHub Actions
- Stack: C#

## Working Agreement
- Every change goes through a branch and a pull request with the Jira ID (e.g. `IHD-13-project-skeleton`).
- Every pull request is reviewed by another team member before merging.
- Core business rules are developed with TDD (Red – Green – Refactor).
- The author merges the pull request after approval (and a green CI run), then deletes the branch.

  ## Product Goal

Deliver a web-based IT help desk where employees report IT problems from any device and follow their status, and the IT team takes, tracks and closes every request under clear rules and response times, so that no request is lost and the IT Manager sees the workload at a glance.
