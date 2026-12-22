# Agent Collaboration Protocol

Project: Original Android third-person action game (Unity)
Repository: saberazmand2-create/Black-Myth-Android-Projecto
Status: Coordination plan; no external agent has been connected to another agent or authorized by this document.

## 1. Ground rules

- The project must remain an original work. Do not copy proprietary characters, story, maps, code, models, animations, audio, UI, or other protected assets from existing games.
- Prefer free tools and workflows. Do not start a paid plan, purchase an asset, or spend generation credits without the user's explicit approval.
- Never share passwords, API keys, access tokens, or private account data with an agent.
- Do not claim a change is tested unless it has actually been built and tested in the relevant environment.
- Unity Editor, scene wiring, Animator setup, profiling, and Android device testing still require a compatible Unity environment. Phone-only GitHub edits do not replace those checks.

## 2. Current proposed roles and boundaries

| Role | Responsibility | Must deliver |
| --- | --- | --- |
| ChatGPT — technical coordinator/reviewer | Break work into tasks, check architecture, review changes, verify repository contents, report risks and test status. | Task brief, review notes, acceptance decision. |
| DeepSeek — Unity/C# implementation candidate | Implement only assigned Unity scripts or technical documentation. | Changed file list, design explanation, assumptions, test evidence, known limitations. |
| Vibe — narrative and level-design candidate (replaces Mistral) | Propose original story structure, quests, level flow, objectives, and progression. Confirm the exact Vibe app/service and its capabilities before assigning work. | Original design document with gameplay purpose, dependencies, and scope. |
| Grok — visual-design candidate | Propose original character, creature, prop, and environment concepts. | Original concept brief and production constraints; no copied/reference assets without permission. |
| Hoosha — animation-workflow research candidate | Research animation workflows and technical requirements. | Research report and implementation recommendations. No media generation or credit use without explicit approval. |

Mistral is no longer a separate active agent in this roster; Vibe is the intended replacement. These are proposed roles, not proof that the services are connected to one another or can access the repository. Confirm each service's actual identity, capabilities, and access separately.

## 3. Task hand-off template

Every assignment should state:
1. Task ID and one-sentence objective.
2. Exact files or folders allowed to change.
3. Interfaces and existing systems that must remain compatible.
4. Explicit exclusions (for example: no scene edits, no asset generation, no paid services).
5. Acceptance criteria that can be checked.
6. Required report: files changed, summary, dependencies, tests actually run, and unresolved risks.

Do not give two agents write access to the same file for the same task.

## 4. Repository workflow

1. ChatGPT creates and reviews a task brief before work begins.
2. The assigned agent works on a dedicated branch or provides a patch for review; do not make unreviewed direct changes to main.
3. Before merging, inspect the diff and verify that only approved files changed.
4. Check naming, namespaces, references, null handling, and compatibility with current scripts.
5. Fetch the committed files from GitHub and verify their contents.
6. Merge only after review. Keep a rollback point for significant changes.
7. Record Unity compile, Play Mode, and Android tests separately. If they were not run, mark them as not tested.

## 5. Acceptance checklist

A task is accepted only when:
- Its scope matches the task brief.
- No copied or unlicensed assets are introduced.
- No secrets or personal account information are included.
- New references and dependencies are documented.
- Relevant files are fetched from GitHub and inspected after commit.
- Known limitations and actual test status are reported.
- The user approves any paid service, credit use, or consequential account permission.

## 6. Initial connection sequence

1. Confirm each agent's exact identity, account, and available free capabilities.
2. Check whether it can read repository content and whether it can submit a branch or patch.
3. Grant the minimum permissions required; avoid broad repository access when a patch or limited access is enough.
4. Run a harmless read-only test first.
5. Assign one small, non-overlapping pilot task.
6. Review the output manually before allowing further work.

## 7. Current project readiness and limits

The repository contains gameplay scripts and technical setup documents, but it is not yet a complete Unity project with scenes, prefabs, final character assets, animation clips, or a tested Android build. Code and documentation work has begun; visual integration and device validation remain pending.

This protocol is a coordination document. It does not connect agents, create automation, grant repository permissions, or start any external agent task.
