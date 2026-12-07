---
title: "Agent frameworks: expert"
lang: en
track: llm
kind: library
doc: expert
slug: agent-frameworks
part: 2
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Agent frameworks: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Selection criteria

| Question | Why it matters |
|---|---|
| Are the exact prompt and calls visible? | otherwise no debugging |
| Where is state kept? | recovery and user data |
| Provider lock-in? | ability to change models |
| Testable without a model? | CI without keys |
| API stability? | upgrade cost |
| The team's language? | maintenance |

## Production requirements

1. Limits on steps, time and money.
2. Idempotent tools with side effects.
3. A log of every model and tool call.
4. Least privilege and isolated execution.
5. A task set for regression after changing the model or framework version.

## Gotchas

- Abstractions hide prompts, and the problem is often in them.
- Framework retries stack with SDK retries.
- State from an old version may not load in a new one.
- More agents are not better: context is lost at handoffs.
- An approval pause must be enforced server-side, not in the UI.

## Trade-offs

**Your own loop** gives full control with few dependencies, but everything else is hand-written. **A framework** gives ready mechanisms at the price of abstractions and upgrades. **A workflow engine** (Temporal, for example) gives durable execution of long processes where a model call is just one step.

## Interview questions

<details><summary>1. What makes an agent loop?</summary>

Model, tool, result, repeat, limit.

→ [basics](basics.en.md#the-whole-loop)

</details>

<details><summary>2. Why checkpoints?</summary>

To resume after a failure or pause.

→ [basics](basics.en.md#what-a-framework-adds)

</details>

<details><summary>3. How to do human approval?</summary>

Save state with the pending call and continue after the decision.

→ [advanced](advanced.en.md#pause-and-resume)

</details>

<details><summary>4. Why is a graph better than a free agent?</summary>

It is predictable and testable.

→ [advanced](advanced.en.md#a-graph-instead-of-free-choice)

</details>

<details><summary>5. The cost of several agents?</summary>

More calls, lost context, more failure points.

→ [advanced](advanced.en.md#several-agents)

</details>

<details><summary>6. The first question when choosing a framework?</summary>

Can you see what is sent to the model.

→ [expert](expert.en.md#selection-criteria)

</details>

<details><summary>7. Why idempotent tools?</summary>

Retries and resumes call them again.

→ [expert](expert.en.md#production-requirements)

</details>

<details><summary>8. Why are nested retries dangerous?</summary>

They multiply requests and actions.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. Where to enforce approval?</summary>

On the server.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. When a workflow engine instead?</summary>

For long durable processes where a model is one step.

→ [expert](expert.en.md#trade-offs)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [08 · Agents](../../modules/08-agents/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)
- [An agent with tools](../../recipes/agent-with-tools/overview.en.md)
- [Claude Agent SDK](../../../claude/libraries/agent-sdk/overview.en.md)

## Sources

- [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents)
- [LangGraph](https://docs.langchain.com/oss/python/langgraph/overview)
- [Pydantic AI](https://ai.pydantic.dev/)
- [OpenAI Agents SDK](https://openai.github.io/openai-agents-python/)
- [Claude Agent SDK](https://platform.claude.com/docs/en/agent-sdk/overview)
- [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/overview/agent-framework-overview)
