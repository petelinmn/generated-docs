---
title: "Agents: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 08-agents
part: 2
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-03
---

# Agents: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Frameworks change quickly: consult their documentation.

## Reference

| Element | What matters |
|---|---|
| The loop | stop condition, limits, error handling |
| Tools | narrow, with clear descriptions ([module 05](../05-tool-use/expert.en.md)) |
| Memory | working context, summaries, external storage |
| Planning | an explicit plan, revising on failure |
| Observability | step trace, tokens, cost |
| Security | rights, confirmations, execution isolation |

## Internals

- An agent is an ordinary loop around stateless model calls ([module 03](../03-llm-apis/basics.en.md#stateless)); the agent's "state" is what you pass in each call.
- Cost grows with the number of steps because each call sends the history again ([token economics](../01-how-llms-work/advanced.en.md#token-economics)).
- An error at an early step distorts all later ones: reliability falls with trajectory length.

## Gotchas

### 1. The step limit is behavior

Verified on the stub: after `finish` the loop stopped at step 3; without `finish` a `RuntimeError` would fire.

### 2. Loss in the summary

Verified: of six messages the last two and a summary are kept; everything else is unavailable.

### 3. Error cascade

A wrong observation at step 1 spoils the plan at steps 2–N.

### 4. Nondeterminism

The same goal may give different trajectories ([module 01](../01-how-llms-work/advanced.en.md#nondeterminism)).

## Trade-offs and alternatives

- **An agent or a chain:** flexibility against predictability and price.
- **One agent or several:** simplicity against separate contexts.
- **Autonomy or a human in the loop:** speed against safety.

## Interview questions

<details><summary>1. What is an agent?</summary>

A loop in which the model picks actions and looks at results until the goal or a limit.

→ [Basics](basics.en.md#the-agent-loop)

</details>

<details><summary>2. How does an agent differ from a chain?</summary>

In a chain the steps are fixed, in an agent the model picks the path.

→ [Advanced theory](advanced.en.md#patterns)

</details>

<details><summary>3. Why a trace?</summary>

It is the main way to debug an agent's path.

→ [Basics](basics.en.md#the-agent-loop)

</details>

<details><summary>4. How is memory implemented?</summary>

The working context plus summaries of old turns; in the example 6 messages became 3.

→ [Basics](basics.en.md#memory)

</details>

<details><summary>5. Which limits are needed?</summary>

On steps, time and cost.

→ [Advanced theory](advanced.en.md#limits-and-security)

</details>

<details><summary>6. When is multi-agent justified?</summary>

When separate contexts or parallel tasks are needed.

→ [Advanced theory](advanced.en.md#multi-agent-systems)

</details>

<details><summary>7. Gotcha: is a memory summary safe?</summary>

No: lost details are unavailable to the model.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>8. How do you detect a loop?</summary>

Watch for repeated actions with the same arguments.

→ [Advanced theory](advanced.en.md#limits-and-security)

</details>

<details><summary>9. How do you evaluate an agent?</summary>

Outcome and trajectory on a scenario set with repeats.

→ [Advanced theory](advanced.en.md#evaluation)

</details>

<details><summary>10. Where to start?</summary>

With a single model call; complicate only when necessary.

→ [Advanced theory](advanced.en.md#patterns)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [09 · MCP](../09-mcp/overview.en.md)

## Sources

- [Building effective agents — Anthropic](https://www.anthropic.com/engineering/building-effective-agents)
- [ReAct: Synergizing Reasoning and Acting in Language Models (Yao et al., 2022)](https://arxiv.org/abs/2210.03629)
