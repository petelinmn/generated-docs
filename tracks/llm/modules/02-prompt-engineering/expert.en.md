---
title: "Prompt engineering: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 02-prompt-engineering
part: 1
tags: [llm,prompt-engineering,few-shot,system-prompt,structured-output,prompt-injection,evals]
versions: "Python 3.12+ (checked on 3.15); no provider specifics"
status: draft
updated: 2026-12-03
---

# Prompt engineering: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Techniques depend on the model: check them by measuring, not by faith.

## Reference of techniques

| Technique | When it helps | Risk |
|---|---|---|
| Role | tone, terminology | does not replace facts |
| Few-shot | format, category boundaries | bias toward the examples |
| Chain-of-thought | multi-step tasks | longer and more expensive |
| Tags and delimiters | a mix of data and instructions | not a cure for injection |
| Structured output | code reads the answer | validation needed |
| An "I do not know" rule | fewer inventions | excess refusals |
| Decomposition | complex tasks | more calls |
| Self-checking the answer | finding errors | does not guarantee correctness |

## Internals

- A prompt is just the beginning of a text that the model continues ([module 01](../01-how-llms-work/basics.en.md)); techniques work because they change the likely continuation.
- Order and position matter: important things at the beginning or the end ([Lost in the Middle](../01-how-llms-work/advanced.en.md#context-length-and-attention)).
- Words in a prompt cost tokens: a long prompt is more expensive and takes up the window.

## Gotchas

### 1. Tags do not protect

Verified in the example: after removing the closing tag the block stayed whole, but this does not guarantee the model will not execute the text inside.

### 2. A metric on a stub does not measure a model

The stub in `pe_eval` gave 5 of 6; a real model will give a different number, and it fluctuates between runs.

### 3. Any "improvement" may be noise

One case proves nothing; a set and repeats are needed.

### 4. More examples are not always better

Many uniform examples bias the answers and eat the window.

## Trade-offs and alternatives

- **Prompt against fine-tuning:** a prompt is faster and cheaper, fine-tuning is steadier for a narrow task.
- **Prompt against code:** write the deterministic part in code.
- **A long prompt against a chain:** a chain is easier to check.

## Interview questions

<details><summary>1. What is few-shot for?</summary>

Examples convey the format and category boundaries better than a description.

→ [Basics](basics.en.md#examples-few-shot)

</details>

<details><summary>2. What is chain-of-thought?</summary>

A request to reason step by step before answering; helps on multi-step tasks.

→ [Advanced theory](advanced.en.md#step-by-step-reasoning)

</details>

<details><summary>3. What is prompt injection?</summary>

Text inside the data that the model takes for an instruction.

→ [Advanced theory](advanced.en.md#separating-data-from-instructions)

</details>

<details><summary>4. Gotcha: do delimiter tags fully protect against injection?</summary>

No, it is one layer; minimal privileges, output checks and human confirmation are needed.

→ [Advanced theory](advanced.en.md#separating-data-from-instructions)

</details>

<details><summary>5. How do you know a new prompt is better?</summary>

Run a set of cases and compare a metric; with a real model repeat the runs.

→ [Advanced theory](advanced.en.md#iteration-and-evaluation)

</details>

<details><summary>6. Why not trust JSON from an answer without checking?</summary>

The model may return invalid or incomplete JSON; parsing and validation are needed.

→ [Advanced theory](advanced.en.md#structured-output)

</details>

<details><summary>7. Why the rule "if there is no answer, return UNKNOWN"?</summary>

It lowers invention: the model has a legitimate way not to answer.

→ [Basics](basics.en.md#what-a-prompt-consists-of)

</details>

<details><summary>8. When is decomposition into steps better?</summary>

When the task is complex: each step is simpler, checkable and replaceable by code.

→ [Advanced theory](advanced.en.md#decomposition)

</details>

<details><summary>9. Why should examples be varied?</summary>

Identical examples bias the model toward one answer.

→ [Basics](basics.en.md#examples-few-shot)

</details>

<details><summary>10. Where should prompts be stored?</summary>

In the repository next to tests and the case set, under version control.

→ [Advanced theory](advanced.en.md#best-practices)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [03 · Working with the API](../03-llm-apis/overview.en.md)

## Sources

- [Prompt engineering overview — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/overview)
- [Chain-of-Thought Prompting Elicits Reasoning in Large Language Models (Wei et al., 2022)](https://arxiv.org/abs/2201.11903)
- [Language Models are Few-Shot Learners (Brown et al., 2020)](https://arxiv.org/abs/2005.14165)
