---
title: "Harness engineering: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 12a-harness-engineering
part: 2
tags: [llm, harness-engineering, agents, context-engineering, guardrails, evals]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Harness engineering: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The field changes fast: numbers and techniques are tied to the models and dates of the sources.

## Reference

| Mechanism | Type | Fires | Guarantee |
|---|---|---|---|
| System prompt, instruction file | guide | always in context | none |
| Skill | guide | when the model or user picks it | none |
| Tool description | guide | when choosing a tool | none |
| Argument schema | restriction | on a call | shape, not meaning |
| Permissions and approvals | restriction | before an action | yes, within the rules |
| Sandbox | restriction | always | yes, within its boundaries |
| Hook | sensor or restriction | on an event | yes |
| Tests, linters, types | computational sensor | when run | only what they check |
| Reviewing model | inferential sensor | when run | none |
| Human review | sensor | by process | depends on attention |

## How it works inside

At the core is a simple loop: the harness assembles the context, calls the model, gets either an answer or a tool request, checks permissions, executes, appends the result and repeats. The model keeps no state between calls ([module 03](../03-llm-apis/basics.en.md)), so everything that looks like memory, planning or persistence is implemented by what the harness puts into the next request and what it writes to disk.

Three consequences follow:

- an instruction works only while it is in context: after compaction it has to be restored;
- only what code executes gives a guarantee, not what the model was asked;
- models may be trained together with particular harnesses, so changing a tool format can worsen results (LangChain cites the `apply_patch` tool).

## Three areas of control

| What is regulated | Sensors | How mature |
|---|---|---|
| Code maintainability | linters, duplication, complexity, coverage | good: tools have long existed |
| Architecture | structural tests, performance checks | medium: checks have to be written |
| Behaviour | tests and reference examples | weakest: tests written by the agent itself prove little |

How suitable a project is for an agent (harnessability) depends on the project: strong typing, clear module boundaries and common frameworks give checks almost for free. An old project without them needs a harness most and builds it hardest.

## Published experience

| Source | What was done | Caveat |
|---|---|---|
| OpenAI, 2026 | an internal product of about a million lines with no hand-written code; architecture layers enforced by linters; background tasks remove drift | one repository with heavy investment in tooling; the authors warn against carrying the conclusions over directly |
| Anthropic, 2025–2026 | state files for long tasks; planner, generator and evaluator | demonstration applications, numbers depend on the model |
| LangChain, 2026 | moved its agent on Terminal Bench 2.0 from the top 30 to the top 5 by changing only the harness | an author's report about its own product, on one benchmark |

## Pitfalls

### 1. Green tests do not mean the task is done

An agent can weaken a check, hard-code the expected value or handle only the tested cases. Defence: read-only tests, hidden checks, test changes visible in review.

### 2. A silent sensor

A check that never fires may mean good quality or that it checks nothing. Verify a sensor by introducing an error on purpose.

### 3. Instructions go stale

A stale command in the instruction file is worse than a missing one: the agent trusts it. Check documentation automatically.

### 4. A notice instead of a ban

A request "do not touch production" is not access control. If the agent has the key, it can use it.

### 5. Everything is checked by a model of the same family

The builder and the evaluator may share blind spots. Inferential sensors do not replace computational ones and a human.

### 6. Approvals given without reading

When there are too many approval requests, a person agrees automatically. Better to widen the safe sandbox and ask only about the truly risky.

## Trade-offs and alternatives

| Choice | For | Against |
|---|---|---|
| Strict limits | predictability | the agent hits them where flexibility is needed |
| Much autonomy | speed | cost of mistakes and of investigating them |
| Multi-agent design | separate roles and contexts | tokens, time, harder debugging |
| Own harness | fits the task exactly | upkeep at every model change |
| Ready product with extensions | less work | limits of someone else's loop |
| Harness templates per service type | reuse | versioning the templates |

## Interview questions

<details><summary>1. What is a harness?</summary>

Everything in an agent except the model: instructions, tools, environment, loop, permissions, checks, memory.

→ [Basics](basics.en.md#what-a-harness-consists-of)

</details>

<details><summary>2. How does harness engineering differ from prompt and context engineering?</summary>

A prompt is the wording of a request, context is everything the model sees in a call, the harness is the environment and control throughout the task, including what the model does not see: permissions, sandbox, checks.

→ [Basics](basics.en.md#what-this-module-is-about)

</details>

<details><summary>3. Guides and sensors: what is the difference?</summary>

The first act before an action, the second after it and give feedback for correction.

→ [Basics](basics.en.md#guides-and-sensors)

</details>

<details><summary>4. An agent repeats a mistake. What do you do?</summary>

Find the cause in the trace, add the most reliable means (a check or a restriction), rerun the scenario and add it to the evaluation set.

→ [Basics](basics.en.md#the-improvement-loop)

</details>

<details><summary>5. How do you organise work that does not fit a window?</summary>

External state: a task list, a progress file, git; each session reads the state, takes one task and leaves the project working.

→ [Advanced](advanced.en.md#long-tasks)

</details>

<details><summary>6. Compaction or context reset?</summary>

Compaction keeps continuity at the cost of details, a reset gives a clean window but everything must be written to files. The choice depends on the model and task and is checked by measurement.

→ [Advanced](advanced.en.md#long-tasks)

</details>

<details><summary>7. Why a separate evaluator?</summary>

A model is lenient with its own work; a separate role is easier to tune for strict checking against criteria.

→ [Advanced](advanced.en.md#verification-who-grades-the-work)

</details>

<details><summary>8. Trick: a stronger model is out. Do we leave the harness alone?</summary>

No. Some crutches may become useless or harmful; switch components off one at a time and measure.

→ [Advanced](advanced.en.md#verification-who-grades-the-work)

</details>

<details><summary>9. Trick: the rule is in the instructions, so it is followed?</summary>

No. Only permissions, a sandbox and checks executed by code give a guarantee.

→ [How it works inside](#how-it-works-inside)

</details>

<details><summary>10. How do you know a harness change helped?</summary>

A task set from real failures, repeated runs with the model unchanged, metrics of results, false "done" and cost.

→ [Advanced](advanced.en.md#measuring-a-harness)

</details>

<details><summary>11. Which project is easier to hand to an agent?</summary>

One with types, tests, clear boundaries and a single command to run.

→ [Three areas of control](#three-areas-of-control)

</details>

<details><summary>12. What to check with code and what with a model?</summary>

Code checks everything that can be formalised; a model checks meaning: fit to the request, needless complexity. The latter gives no guarantee.

→ [Basics](basics.en.md#guides-and-sensors)

</details>

## Related materials

- Earlier: [basics](basics.en.md), [advanced theory](advanced.en.md)
- [Agentic RAG](../08a-agentic-rag/overview.en.md), [Agent frameworks](../../libraries/agent-frameworks/overview.en.md)
- [Recipe: an agent with tools](../../recipes/agent-with-tools/overview.en.md)

## Sources

- [Harness engineering for coding agent users — Böckeler](https://martinfowler.com/articles/harness-engineering.html)
- [Harness engineering: leveraging Codex in an agent-first world — OpenAI](https://openai.com/index/harness-engineering/)
- [Effective harnesses for long-running agents — Anthropic](https://www.anthropic.com/engineering/effective-harnesses-for-long-running-agents)
- [Harness design for long-running application development — Anthropic](https://www.anthropic.com/engineering/harness-design-long-running-apps)
- [The Anatomy of an Agent Harness — LangChain](https://www.langchain.com/blog/the-anatomy-of-an-agent-harness)
