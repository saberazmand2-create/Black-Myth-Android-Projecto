# AI Agent Coordination Plan

## Project status

- GitHub repository access: read and write verified.
- Repository: saberazmand2-create/Black-Myth-Android-Projecto
- Current implementation status: planning and coordination setup only.
- No game build, APK, automated agent network, or tested Unity project has been created by this document.

## Goal

Create a low-cost coordination workflow for the project using GitHub as the shared source of truth. Start with free/manual workflows. Add API-driven automation only when a provider offers an accessible integration within the approved budget.

## Roles

| Agent | Proposed responsibility | Expected deliverable |
|---|---|---|
| ChatGPT | Project coordination, task breakdown, integration review, documentation | Approved task definitions, integration notes, review summaries |
| DeepSeek | Unity and C# implementation support | Small, documented code changes and implementation notes |
| Mistral | Story, quests, level and progression design | Design documents and level briefs |
| Grok | Character, creature, enemy and environment concepts | Concept briefs and asset specifications |
| Hoosha | Visual, animation and combat-media support | Generated media where supported, animation briefs and references |

These are proposed responsibilities, not evidence that the services are connected to one another.

## Workflow

1. Record each task as a GitHub Issue with a clear title, scope, owner, acceptance criteria and dependencies.
2. Assign one agent to prepare the first proposal.
3. Ask a separate reviewer to check the proposal when practical.
4. Keep source files and final decisions in this repository.
5. Integrate changes through a branch and pull request where possible.
6. Do not mark a task complete until its acceptance criteria are checked.
7. Record blockers and unresolved assumptions in the issue instead of silently guessing.

## Task states

- Backlog
- Ready
- In progress
- Review
- Blocked
- Done

## Automation boundaries

- GitHub is the shared record; it does not automatically connect the AI services.
- ChatGPT app access and a provider's API access are different.
- Do not store passwords, API keys, access tokens, or private personal data in repository files or issues.
- Do not enable paid API usage or subscriptions without explicit approval.
- Any automation must use least-privilege permissions and must be tested before relying on it.

## First milestone

Create and validate a central task board and a small set of starter issues. Only after that, investigate which providers can be integrated safely and at no additional cost.

## Definition of done for the coordination setup

- [ ] This plan is committed to the repository.
- [ ] A GitHub task board or equivalent issue workflow is available.
- [ ] Starter tasks have clear acceptance criteria.
- [ ] Provider/API availability and costs are checked before automation.
- [ ] No secrets are committed.
