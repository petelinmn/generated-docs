---
title: "Context engineering: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 12-context-engineering
part: 2
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Context engineering: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Caching conditions differ among providers.

## Reference

| Technique | Effect | Risk |
|---|---|---|
| A budget with priorities | predictable size | losing the important when short |
| Trimming history | bounded growth | forgetting the beginning |
| Summaries | compactness | loss of detail |
| External memory + retrieval | unlimited volume | retrieval errors |
| Prefix caching | cheaper and faster | needs a stable beginning |
| Deduplication | less noise | false removals |
| Choosing position | better use | depends on the model |

## Internals

- Each stateless request processes the context anew ([module 03](../03-llm-apis/basics.en.md#stateless)); a prefix cache lets the common part not be recomputed.
- Cost and latency grow with the number of input tokens; the quadratic contribution of attention is eased by optimizations, but a long context is still expensive.
- Position affects the use of information ([module 01](../01-how-llms-work/advanced.en.md#context-length-and-attention)).

## Gotchas

### 1. Greedy filling

Verified: with a window of 2000 the history (600) did not fit, but the examples (300) took the remainder.

### 2. One change at the start zeroes the cache

Verified: the common prefix is 3 with a stable beginning and 0 with a changing one.

### 3. Deduplication is role-sensitive

Verified: "Hi" from user and " hi " merged, while the assistant's answer remained.

### 4. A summary does not remember

A fact that did not make it into the summary is unavailable ([module 08](../08-agents/expert.en.md#gotchas)).

## Trade-offs and alternatives

- **Long context or retrieval:** simplicity against price and accuracy.
- **Summaries or external memory:** compactness against reliability.
- **An aggressive cache or prompt flexibility:** price against change frequency.

## Interview questions

<details><summary>1. What is context engineering?</summary>

Managing what, in what order and volume goes into the model's window.

→ [Overview](overview.en.md)

</details>

<details><summary>2. What goes into the window?</summary>

Instructions, tool definitions, documents, history, examples and a reserve for the answer.

→ [Basics](basics.en.md#what-goes-into-the-window)

</details>

<details><summary>3. How does a budget with priorities work?</summary>

Parts are sorted by priority and taken while space remains.

→ [Basics](basics.en.md#budget-and-priorities)

</details>

<details><summary>4. Why may a less important part survive while a more important one does not?</summary>

Greedy filling: the larger part did not fit, the smaller fit into the remainder.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>5. What does prompt caching cache?</summary>

The processing of the common prefix of a request.

→ [Advanced theory](advanced.en.md#prompt-caching)

</details>

<details><summary>6. Why does the order of parts matter for the cache?</summary>

The gain exists only with a matching beginning: in the example the prefix is 3 against 0.

→ [Advanced theory](advanced.en.md#prompt-caching)

</details>

<details><summary>7. How to deal with history growth?</summary>

Trimming, summaries, external storage with retrieval.

→ [Basics](basics.en.md#history)

</details>

<details><summary>8. What is dangerous about a summary?</summary>

It loses detail; key facts are stored separately.

→ [Advanced theory](advanced.en.md#compression-and-deduplication)

</details>

<details><summary>9. What to measure?</summary>

Tokens per request, the cache hit rate, the window share by part.

→ [Advanced theory](advanced.en.md#measurement)

</details>

<details><summary>10. Why is "more context" not always better?</summary>

The extra dilutes attention and costs tokens.

→ [Overview](overview.en.md)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: 13 · The transformer from the inside (in the [track overview](../../overview.en.md))
- In the Claude track: [Long context](../../../claude/modules/13-long-context/overview.en.md)

## Sources

- [Prompt caching — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching)
- [Lost in the Middle (Liu et al., 2023)](https://arxiv.org/abs/2307.03172)
