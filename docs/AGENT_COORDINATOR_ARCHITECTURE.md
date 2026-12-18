# Agent Coordinator: Phase 5 Architecture

**Status:** Design baseline only  
**Cost target:** $0 to start  
**Runtime:** GitHub-first; Android-friendly; no server or API keys required for the initial workflow.

## Goal

Create one reliable place to define work, assign it to an agent, collect its response, and review the result. This phase does not create automatic access to other AI providers. Until provider APIs are separately approved and configured, hand-off remains copy/paste.

## Source of truth

GitHub is the canonical project record:

- Issues: task requests and status.
- Pull requests: proposed code or document changes.
- `docs/AGENT_COORDINATION.md`: agent responsibilities and review rules.
- `docs/AGENT_TASK_TEMPLATE.md`: standard task format.
- `docs/AGENT_API_AUDIT.md`: provider API and cost findings.
- `tasks/`: optional task payloads and result summaries when a task needs a durable file.

## Task lifecycle

1. **Draft** — coordinator writes a task with goal, context, constraints, acceptance criteria, and expected deliverables.
2. **Ready** — human confirms the task is suitable to assign.
3. **Assigned** — one agent is selected as the owner; other agents may be reviewers.
4. **In progress** — agent works outside the repository and does not receive secrets.
5. **Submitted** — agent response and files are attached to the GitHub issue or proposed in a branch/PR.
6. **Review** — coordinator checks requirements, consistency, and tests; a second agent can review when available.
7. **Accepted / Changes requested** — human-visible decision with reasons.
8. **Closed** — only after acceptance criteria are met.

## Task record format

Each task should record:

- Unique GitHub issue number.
- Short title and one-sentence objective.
- Owner agent and reviewer.
- Inputs and constraints.
- Explicit out-of-scope items.
- Deliverables and file paths.
- Test / evidence requirements.
- Status and decision history.
- Cost class: `none`, `free-tier-unverified`, or `paid-needs-approval`.

## Safety and spending rules

- Never store provider API keys, passwords, recovery codes, or tokens in GitHub files, issues, or browser code.
- Do not enable paid APIs, billing, subscriptions, or auto top-ups without explicit user approval.
- Treat a free chat interface as separate from API access.
- Do not send private repository content to an external provider until the user approves that provider and data sharing.
- No agent may merge its own work without review.
- Keep changes small and use pull requests for code changes.
- If an agent's identity or response cannot be verified, label it as unverified.

## Initial operating mode

**Mode: Human-in-the-loop.**

The coordinator prepares an assignment prompt, the user sends it to the chosen agent, and the response is returned here for review and recording. This is intentionally not described as autonomous or real-time multi-agent communication.

## Upgrade gates

Automatic orchestration may be considered only when all are true:

1. A provider offers an accessible API or approved integration.
2. Current pricing and account eligibility are checked.
3. A hard spending limit and disabled auto top-up are confirmed.
4. Secrets can be stored server-side.
5. The user explicitly approves the provider and data sharing.
6. A test call is run within the approved budget.

## Next implementation step

Create a small task intake and hand-off template that works from a phone. Do not deploy a cloud worker or configure billing until the manual workflow is proven useful.
