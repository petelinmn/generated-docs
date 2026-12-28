---
title: "Harness engineering: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 12a-harness-engineering
part: 2
tags: [llm, harness-engineering, agents, context-engineering, guardrails, evals]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Harness engineering: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Context as a resource

The longer the context, the worse the model finds what it needs in it (context rot). The harness manages this by several means.

| Means | What it does | Price |
|---|---|---|
| A short instruction file with links | details are read when needed | needs a maintained document structure |
| Just-in-time loading | paths and queries in context, not contents | extra calls |
| Trimming tool output | head and tail in context, full output in a file | the agent must be able to read the rest |
| Skills | the description is visible up front, the instructions on use | a skill may not be picked |
| Compaction | history is replaced with a digest | details are lost |
| Subagents | search in a separate context, a short result back | extra tokens |

The OpenAI team reports that a huge instruction file did not work: it takes up context, goes stale and is hard to verify. A file of about 100 lines replaced it — a table of contents of a documentation directory whose freshness is checked automatically. Context selection techniques are in [module 12](../12-context-engineering/advanced.en.md).

## Long tasks

A task of many hours does not fit one window. Anthropic described two typical failures: the agent tries to do everything at once and abandons it midway; the next session sees part of the work and declares the task complete. Their solution:

1. **An initializer session** creates a startup script, a progress file, an initial commit and a feature list with every feature marked as not working.
2. **Each following session** reads the git log and progress file, takes one unfinished feature, checks that the application starts, builds the feature, verifies it as a user would, commits and records progress.

```mermaid
flowchart TD
    I[initialize: feature list, progress, git] --> A[a new session reads the state]
    A --> B[one feature]
    B --> C{verified as a user?}
    C -->|no| B
    C -->|yes| D[commit and record progress]
    D --> E{features left?}
    E -->|yes| A
    E -->|no| F[done]
```

The feature list is kept in JSON: in their experience the model was less likely to rewrite it on its own than Markdown. The agent is explicitly forbidden to remove or edit tests.

**Reset or compaction.** Compaction keeps the same session with a digest of the history. A reset starts a clean session and passes the state through files. With Sonnet 4.5 Anthropic observed "context anxiety" — a tendency to wrap up near the believed limit — and compaction was not enough. That is a property of a particular model, not a law.

## Verification: who grades the work

A model tends to praise its own result. A separate **evaluator** with strict criteria is easier to tune than a self-critical builder.

| Role | Does |
|---|---|
| Planner | expands a short request into a description of the result |
| Generator | implements |
| Evaluator | checks the running product against criteria agreed in advance |

A useful technique is to agree on the definition of done **before** the work. In a published example (a game maker, Opus 4.5) a solo run took 20 minutes and cost 9 dollars, but the game did not work; the full harness took 6 hours and 200 dollars with a playable result. With a stronger model part of the construction could be removed.

Hence a rule: every component of a harness encodes an assumption about what the model cannot do by itself. Assumptions go stale, so when the model changes, components are switched off one at a time to see what changes.

## When to run checks

| Moment | What to run |
|---|---|
| Right after a change | formatting, types, fast tests |
| Before commit or integration | linters, tests, a brief model review |
| After integration | expensive checks: broad review, mutation testing |
| Continuously | codebase drift, dependencies, logs and metrics of the running system |

## Isolation and permissions

- Sandbox: a separate file system, network by allowlist, no production secrets.
- Permissions by action: reading is free, changes inside the project follow rules, irreversible and external actions need approval.
- Hooks run code before or after an action regardless of what the model wants: for Claude Code see [skills and hooks](../../../claude/modules/11-skills-and-hooks/overview.en.md).
- Protection against injection is in [module 16](../16-security/basics.en.md).

## Measuring a harness

A harness change is a program change, and it is checked with a set of tasks.

| Metric | What it shows |
|---|---|
| Share of solved tasks | the main result |
| False "done" | sensor quality |
| Steps, tokens, time per task | price |
| Share of human interventions | autonomy |
| Spread across repeats | stability |

The set is built from real failures, and runs are repeated ([module 10](../10-evals/basics.en.md)). When comparing models, fix the harness; when comparing harnesses, fix the model.

## Best practices

- The repository is the source of truth: what is not in the environment the agent can reach does not exist for it.
- Express rules as checks with a message saying how to fix.
- One application instance per working copy, so the agent can run and observe it.
- Regularly clear accumulated clutter with separate small tasks.

## Common mistakes

- ❌ A multi-agent design before a single agent was measured → ✅ the simple one first.
- ❌ An evaluator without criteria → ✅ concrete checkable conditions.
- ❌ A harness that only grows → ✅ remove what is no longer needed.

## Related materials

- Earlier: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [Agents: advanced](../08-agents/advanced.en.md)

## Sources

- [Harness engineering: leveraging Codex in an agent-first world — OpenAI](https://openai.com/index/harness-engineering/)
- [Effective harnesses for long-running agents — Anthropic](https://www.anthropic.com/engineering/effective-harnesses-for-long-running-agents)
- [Harness design for long-running application development — Anthropic](https://www.anthropic.com/engineering/harness-design-long-running-apps)
- [Effective context engineering for AI agents — Anthropic](https://www.anthropic.com/engineering/effective-context-engineering-for-ai-agents)
- [Harness engineering for coding agent users — Böckeler](https://martinfowler.com/articles/harness-engineering.html)
