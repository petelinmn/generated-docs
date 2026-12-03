---
title: "Agents: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 08-agents
part: 2
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-03
---

# Agents: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Patterns

| Pattern | Idea |
|---|---|
| Chain | fixed steps, each model call receives the previous result |
| Routing | the model picks a branch, then a fixed path |
| Parallelization | independent subtasks run simultaneously |
| Orchestrator and workers | the main model splits the task and hands it out |
| Evaluator and generator | one generates, another critiques, an improvement loop |
| Autonomous agent | the loop from the basics |

Start with the simplest pattern that solves the task.

## Multi-agent systems

Several agents with different roles and tools are useful when it is worth separating contexts (less noise) or when tasks are parallel. The price: more calls, harder debugging, the risk of divergence. Pass short structured messages between agents, not the whole context.

## Limits and security

- Limits on steps, time and cost.
- Minimal tool rights, human confirmation of irreversible actions ([module 05](../05-tool-use/advanced.en.md#security)).
- Detecting loops: repeated actions with the same arguments.
- Stopping after consecutive errors.

## Evaluation

Evaluate not only the outcome but the trajectory: how many steps, which tools, whether there were extra calls. A set of scenarios with expected results and repeated runs (nondeterminism) ([module 02](../02-prompt-engineering/advanced.en.md#iteration-and-evaluation)).

## Best practices

- A simple solution beats a complex one.
- Log the trace of every run.
- Test loops on a stub model.
- Give tools clear descriptions and short results.

## Common mistakes

- ❌ Multi-agent "for beauty" → ✅ only with real benefit.
- ❌ Passing the whole context between agents → ✅ short messages.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- In the Claude track: [Agents](../../../claude/modules/12-agents/overview.en.md)

## Sources

- [Building effective agents — Anthropic](https://www.anthropic.com/engineering/building-effective-agents)
- [OWASP Top 10 for LLM Applications](https://owasp.org/www-project-top-10-for-large-language-model-applications/)
