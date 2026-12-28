---
title: "Agentic RAG"
lang: en
track: llm
kind: module
doc: overview
slug: 08a-agentic-rag
part: 2
levels: [1, 2, 3, 4]
tags: [llm, agentic-rag, rag, agents, retrieval]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Agentic RAG

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**Agentic RAG** is [RAG](../07-rag/overview.en.md) in which the model controls retrieval: it decides whether to search at all, where to search, what to ask, whether the results are enough and whether to search again. Plain RAG always does the same thing: one search for the user's question, then one answer. Agentic RAG turns search into a tool of an [agent](../08-agents/overview.en.md).

## Key ideas

- **Decisions at run time:** the path depends on the question and on what has already been found.
- **Routing:** different questions go to different sources or need no search.
- **Rewriting and splitting:** a question becomes one or several search queries.
- **Checking the results:** irrelevant fragments are dropped, and search is repeated when something is missing.
- **Multi-step retrieval:** the next query is built from the previous result.
- **Limits are mandatory:** steps, time, cost and an honest "not enough data" answer.
- **It does not replace plain RAG:** plain RAG is cheaper, faster and easier to debug.

## Minimal example

Question: "Can I return the headphones from order A-101?"

| Step | Model's decision | What it got |
|---|---|---|
| 1 | the order data is needed | the order contains headphones delivered 20 days ago |
| 2 | search the rules for "headphone returns" | the general return period is 30 days; hygiene goods have an exception |
| 3 | not enough: are headphones covered by the exception? | in-ear headphones are, over-ear ones are not |
| 4 | check the headphone type in the order | over-ear |
| 5 | answer and cite both rules | the return is allowed |

A single search for the original question would find the general rule and might miss the exception.

## When to use and when not

- ✅ The answer is assembled from several documents, there are several sources, questions vary in difficulty.
- ❌ Routine questions answered by one fragment; strict latency and cost limits.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the difference from RAG, the loop, main techniques, a scenario |
| [2. Advanced](advanced.en.md) | architectures, Self-RAG, CRAG, Adaptive-RAG, evaluation, security |
| [3. Expert](expert.en.md) | reference, cost and reliability, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn llm 08a-agentic-rag level 5` |
| 6. Tests | not generated yet — `/learn llm 08a-agentic-rag level 6` |

## Related materials

- Earlier: [07 · RAG](../07-rag/overview.en.md), [08 · Agents](../08-agents/overview.en.md)
- Next: [12a · Harness engineering](../12a-harness-engineering/overview.en.md)
- [Recipe: RAG over documentation](../../recipes/rag-over-docs/overview.en.md)
