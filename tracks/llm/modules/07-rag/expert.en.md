---
title: "RAG: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 07-rag
part: 2
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-03
---

# RAG: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Concrete numbers (chunk sizes, `k`) are tuned on data.

## Reference

| Component | Options |
|---|---|
| Splitting | by size, by structure (headings, paragraphs), with overlap |
| Retrieval | vector, lexical (for example BM25), hybrid |
| Reordering | a reranker model, rules on metadata |
| Context assembly | order, token limit, deduplication |
| Generation | citation rules, refusal when there are no sources |
| Evaluation | recall@k, faithfulness to sources, completeness, citations |

## Internals

- The index stores the vectors and metadata of chunks; the query is encoded by the same model ([module 06](../06-embeddings/expert.en.md)).
- The model sees the sources as ordinary prompt text: nothing forces it to follow them except the instructions and training.
- The order of sources affects usage ([module 01](../01-how-llms-work/advanced.en.md#context-length-and-attention)).

## Gotchas

### 1. Lexical search is deceptive

Verified: `d2` got into the top 2 for the refund query because of the shared word `days`.

### 2. An empty result

Verified: a query with no matches gave `[]`; without handling, the prompt would have no sources and the model would answer from memory.

### 3. Recall at k=1 and k=2

Verified: 0.67 and 1.0; the metric depends on `k`, compare at the same `k`.

### 4. A source in the prompt is not a guarantee

The model may mix the source and memory; citations and checking are needed.

## Trade-offs and alternatives

- **RAG or long context:** simplicity against price and reliability.
- **RAG or fine-tuning:** RAG for facts and updates, fine-tuning for style and skills.
- **Vector or hybrid search:** meaning against exact terms.
- **A reranker or a larger `k`:** precision against cost.

## Interview questions

<details><summary>1. What is RAG?</summary>

Retrieving relevant fragments and inserting them into the prompt so the model answers from sources.

→ [Basics](basics.en.md#the-pipeline)

</details>

<details><summary>2. What stages does RAG consist of?</summary>

Index preparation, retrieval, prompt assembly, generation.

→ [Basics](basics.en.md#the-pipeline)

</details>

<details><summary>3. Why the "I do not know" rule?</summary>

So the model does not invent when the sources have no answer.

→ [Basics](basics.en.md#a-prompt-with-sources)

</details>

<details><summary>4. What is reranking?</summary>

Reordering candidates with a more precise model before inserting into the prompt.

→ [Advanced theory](advanced.en.md#reranking)

</details>

<details><summary>5. What is recall@k?</summary>

The share of questions for which the correct document got into the top-k; in the example 0.67 and 1.0.

→ [Advanced theory](advanced.en.md#evaluating-retrieval)

</details>

<details><summary>6. If recall is low, what to fix?</summary>

Chunks, embeddings, search; not the prompt.

→ [Advanced theory](advanced.en.md#evaluating-retrieval)

</details>

<details><summary>7. Gotcha: a chunk was found — is the answer correct?</summary>

No: the model may ignore the source.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>8. How not to expose other people's documents?</summary>

Filter by rights during retrieval.

→ [Advanced theory](advanced.en.md#typical-failures)

</details>

<details><summary>9. RAG or long context?</summary>

Long context is simpler for small bases, RAG is cheaper and more precise for large ones.

→ [Expert theory](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>10. How to choose `k`?</summary>

By the metric on a question set: a balance of completeness and context dilution.

→ [Advanced theory](advanced.en.md#how-much-to-put-into-the-context)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [08 · Agents](../08-agents/overview.en.md)

## Sources

- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks (Lewis et al., 2020)](https://arxiv.org/abs/2005.11401)
- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
