---
title: "Harness engineering"
lang: en
track: llm
kind: module
doc: overview
slug: 12a-harness-engineering
part: 2
levels: [1, 2, 3, 4]
tags: [llm, harness-engineering, agents, context-engineering, guardrails, evals]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Harness engineering

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **harness** is everything in an agent except the model: instructions, tools, the file system and sandbox, the loop, permissions, checks, memory. **Harness engineering** is designing it so that the [agent](../08-agents/overview.en.md) does its work reliably and with less supervision. In short: agent = model + harness.

## Key ideas

- **The same model in different harnesses gives different results.**
- **Guides** act before a step: instructions, examples, tool descriptions.
- **Sensors** act after a step: tests, linters, a reviewing model.
- **What code can check is checked by code:** it is cheap and repeatable.
- **A repeating mistake is a reason to change the harness**, not to ask the model again.
- **The state of long work lives outside the context:** files, git, a task list.
- **A harness is simplified** when a new model no longer needs a crutch.

## Minimal example

An agent changes code and keeps forgetting to update the documentation.

| Measure | Type | Reliability |
|---|---|---|
| Remind it in chat | a one-off hint | lasts one session |
| Write the rule into the instruction file | guide | usually followed, not always |
| A CI check: the API changed and the docs did not — an error saying what to do | sensor | always fires |

## When to use and when not

- ✅ The agent works for long, changes something real, mistakes repeat.
- ❌ A one-off question to a model or a one-evening prototype: a harness will not pay off.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | what a harness consists of, guides and sensors, the improvement loop |
| [2. Advanced](advanced.en.md) | long tasks, isolation, splitting roles, measurement |
| [3. Expert](expert.en.md) | reference, published experience, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn llm 12a-harness-engineering level 5` |
| 6. Tests | not generated yet — `/learn llm 12a-harness-engineering level 6` |

## Related materials

- Earlier: [08 · Agents](../08-agents/overview.en.md), [12 · Context engineering](../12-context-engineering/overview.en.md)
- [Agentic RAG](../08a-agentic-rag/overview.en.md), [16 · Security](../16-security/overview.en.md)
- In the Claude track: [Skills and hooks](../../../claude/modules/11-skills-and-hooks/overview.en.md), [CLAUDE.md and memory](../../../claude/modules/10-memory/overview.en.md)
