# Agent Task Template

Use this template for every task assigned to an AI agent.

## 1. Task identity

- Task ID:
- Short title:
- Status: Backlog / Ready / In progress / Review / Blocked / Done
- Priority: Low / Normal / High / Critical
- Created:
- Due date (optional):

## 2. Assignment

- Primary agent:
- Reviewer:
- Human approval required before merge: Yes / No
- Related GitHub Issue or Pull Request:

## 3. Objective

Describe the single outcome this task must produce.

## 4. Context and constraints

- Relevant project documents:
- Target platform/device:
- Engine and version (if known):
- Performance or memory constraints:
- Budget constraints:
- Legal/licensing constraints:
- Explicitly out of scope:

Do not assume missing technical details. List them under Open questions.

## 5. Required deliverables

For each deliverable, specify its exact repository path and format.

| Deliverable | Expected path or format | Required |
|---|---|---|
| Implementation / design artifact |  | Yes / No |
| Explanation and usage notes |  | Yes / No |
| Test evidence |  | Yes / No |

## 6. Acceptance criteria

Write observable checks. Avoid vague criteria such as “make it good”.

- [ ] The requested files exist at the specified paths.
- [ ] The deliverable matches the objective and constraints.
- [ ] Setup or usage instructions are included.
- [ ] Tests or validation steps and their results are reported.
- [ ] Known limitations and unresolved questions are listed.
- [ ] No secrets, credentials, or unlicensed assets are included.

## 7. Dependencies and risks

- Required prior tasks:
- External tools/services:
- Risks:
- Fallback if blocked:

## 8. Agent report

The assigned agent must return:

1. Summary of work completed.
2. Exact files created or changed.
3. Tests performed and actual results.
4. Assumptions made.
5. Remaining issues or blockers.
6. Suggested next task.

## 9. Review record

- Reviewer:
- Review result: Approved / Changes requested / Rejected
- Findings:
- Required fixes:
- Final verification:

## 10. Completion rule

A task is Done only after every required acceptance criterion has been checked and the reviewer has recorded the result. A generated file or an agent's claim alone is not proof that the work runs correctly.
