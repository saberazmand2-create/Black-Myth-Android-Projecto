# Agent Task Queue

This folder is the first repository-backed task queue for the project.

## Files
- `queue.json`: the current list of tasks. It starts empty; no work is assigned by implication.
- `TASK_TEMPLATE.json`: a copyable task record with required fields.

## Workflow (human-in-the-loop)
1. The coordinator drafts a task using the template.
2. The user reviews and approves the task before it is assigned to an external agent.
3. The task is added to `queue.json` with an owner and status.
4. The assigned agent's response or deliverable is submitted for review.
5. The coordinator records the review result and updates the task status.

## Status values
- `draft`: being prepared; not approved for assignment.
- `ready`: approved and ready for a person to send to an agent.
- `in_progress`: an agent is working on it outside this repository.
- `review`: a response or deliverable has arrived and needs review.
- `blocked`: progress depends on missing information or a decision.
- `done`: reviewed and accepted.
- `rejected`: reviewed and not accepted; record the reason.

## Safety and cost rules
- Do not put passwords, API keys, access tokens, private personal data, or other secrets in task records.
- Do not call paid APIs or enable billing as part of this queue.
- Record an estimated cost before any task that could consume credits or paid usage.
- The queue is data only. It does not run agents, send messages, execute code, or provide automatic orchestration.
- External agents do not communicate with one another through this file. A person must relay their work until a separately reviewed automation system exists.

## Updating the queue
Keep task IDs unique (for example, `AGENT-0001`). Update `updated_at` using an ISO 8601 UTC timestamp whenever the queue changes. Preserve completed task history rather than silently deleting records.
