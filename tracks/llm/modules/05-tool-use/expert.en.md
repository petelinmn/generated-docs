---
title: "Tool use: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 05-tool-use
part: 1
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-03
---

# Tool use: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Field and block names depend on the provider.

## Reference

| Element | What matters |
|---|---|
| Description | determines when the model calls the tool |
| Schema | constrains the argument form, not its meaning |
| Call identifier | ties a result to a request |
| Choice mode | automatic, required or a specific tool (where supported) |
| Server tools | executed on the provider's side |
| Result | a string or a structure; errors are flagged |

## Internals

- A model generates a call as ordinary token output in a special format; it has no execution.
- Tool descriptions take up the context window and cost tokens on every request.
- The loop is ordinary stateless requests ([module 03](../03-llm-apis/basics.en.md#stateless)): the history with calls and results is sent again.

## Gotchas

### 1. An error as data

Verified: `add` without an argument returned `TypeError` as a result, the loop did not crash.

### 2. No limit — no stop

Verified: a model that never stops calling is stopped only by the step limit.

### 3. Large results

A long tool result spends window and money ([module 01](../01-how-llms-work/advanced.en.md#token-economics)).

### 4. Injection through a result

Data from the outside world is not instructions, but a model may read it that way.

## Trade-offs and alternatives

- **Many narrow tools or one universal:** narrow are more reliable, universal is more dangerous.
- **A tool or code before the call:** do the deterministic part in code beforehand.
- **A manual loop or a framework:** manual is more transparent, a framework is faster for typical cases.

## Interview questions

<details><summary>1. Who executes a tool?</summary>

Your code; the model only returns a call request.

→ [Basics](basics.en.md#the-loop)

</details>

<details><summary>2. What does a tool description consist of?</summary>

A name, a description and an argument schema.

→ [Basics](basics.en.md#a-tool-description)

</details>

<details><summary>3. Why return the error to the model?</summary>

So it fixes the arguments or picks another way.

→ [Basics](basics.en.md#results-and-errors)

</details>

<details><summary>4. Why a step limit?</summary>

Protection against an endless loop of calls; in the example it stops at 3 steps.

→ [Advanced theory](advanced.en.md#a-step-limit)

</details>

<details><summary>5. Why can't arguments be trusted?</summary>

The model produces them under the influence of context data; check them like user input.

→ [Advanced theory](advanced.en.md#argument-checking)

</details>

<details><summary>6. How does injection come through a tool?</summary>

A result (a web page, an email) contains instructions the model may follow.

→ [Advanced theory](advanced.en.md#security)

</details>

<details><summary>7. When is a human in the loop needed?</summary>

For irreversible actions: deletion, payment, sending.

→ [Advanced theory](advanced.en.md#security)

</details>

<details><summary>8. What are parallel calls?</summary>

Several independent requests in one turn that can be executed together.

→ [Advanced theory](advanced.en.md#multiple-calls)

</details>

<details><summary>9. Gotcha: is a large tool result a problem?</summary>

Yes: it takes context window and costs tokens.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. How does tool use differ from structured output?</summary>

The former requests an action and returns a result to the model, the latter only sets the answer format.

→ [Expert theory](expert.en.md#reference)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [06 · Embeddings](../06-embeddings/overview.en.md)

## Sources

- [Tool use with Claude — Anthropic](https://docs.anthropic.com/en/docs/agents-and-tools/tool-use/overview)
- [Function calling — OpenAI](https://platform.openai.com/docs/guides/function-calling)
