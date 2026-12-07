---
title: "RAG with Claude: expert"
lang: en
track: claude
kind: recipe
doc: expert
slug: rag-with-claude
part: 3
tags: [claude-api, rag, retrieval, citations, prompt-caching]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# RAG with Claude: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## The production pipeline

1. Loading and text extraction (keeping structure and rights).
2. Chunking and metadata: source, version, date, access.
3. Embeddings and a lexical index; incremental updates and deletion.
4. The query: rewriting, filters by rights and metadata.
5. Hybrid search, reranking, a threshold cut.
6. Building the request: passages, then the question; citations.
7. Checking the answer and logging for evaluation.

An alternative to a fixed pipeline is **agentic search**: search becomes a tool and the model refines queries itself; more accurate on complex questions but costlier and slower. `search_result` blocks let you pass your own search results with citations.

> ⚠️ Check: agentic search and `search_result` blocks were not run here.

## Evaluation

Measure retrieval first: is the needed passage among the top k.

```python
from docs import DOCS
from rag import Index, chunk

index = Index([c for key, t in DOCS.items() for c in chunk(key, t)])
cases = [("how many vacation days", "vacation#1"), ("until when do unused days carry over", "vacation#2"),
         ("work from abroad", "remote#2"), ("how much holiday do we have", "vacation#1")]
for k in (1, 3):
    hits = sum(expected in [c["id"] for c in index.search(q, k=k)] for q, expected in cases)
    print(f"recall@{k}: {hits}/{len(cases)}")
```

```text
recall@1: 3/4
recall@3: 3/4
```

Then answers: is the answer grounded, complete, does it refuse when there is no answer. The question set must include unanswerable ones.

## Gotchas

- **Stale documents** in the index give confident wrong answers.
- **Revoking a right or deleting a document** must reach the index and caches at once.
- **Injection from a document:** knowledge base text is untrusted, especially if users write it.
- **Too many passages** worsen the answer and cost money.
- **Citations and structured outputs** do not work together.
- **Eyeball evaluation** misses regressions.

## Interview questions

<details><summary>1. What is RAG?</summary>

Retrieving passages and generating an answer from them.

→ [basics](basics.en.md#documents-and-retrieval)

</details>

<details><summary>2. What if retrieval finds nothing?</summary>

Say "I don't know", do not invent.

→ [basics](basics.en.md#an-answer-with-sources)

</details>

<details><summary>3. Where to filter access rights?</summary>

Before passages reach the model.

→ [basics](basics.en.md#access-rights)

</details>

<details><summary>4. The weakness of keyword search?</summary>

It misses synonyms and paraphrases.

→ [advanced](advanced.en.md#where-keyword-search-breaks)

</details>

<details><summary>5. What is hybrid search?</summary>

Combining lexical and semantic search.

→ [advanced](advanced.en.md#hybrid-search)

</details>

<details><summary>6. Why overlap passages?</summary>

Not to lose facts at boundaries.

→ [advanced](advanced.en.md#chunking)

</details>

<details><summary>7. When to skip RAG?</summary>

When the corpus fits in context.

→ [advanced](advanced.en.md#cache-instead-of-search)

</details>

<details><summary>8. What does recall@k measure?</summary>

The share of questions with the needed passage in the top k.

→ [expert](expert.en.md#evaluation)

</details>

<details><summary>9. Why unanswerable questions in the set?</summary>

To check the system does not invent.

→ [expert](expert.en.md#evaluation)

</details>

<details><summary>10. Why are knowledge base documents untrusted?</summary>

They may contain instructions from outsiders.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Prompt caching](../../modules/05-prompt-caching/overview.en.md)
- [06 · Documents and citations](../../modules/06-documents-and-citations/overview.en.md)
- [LLM: RAG](../../../llm/modules/07-rag/overview.en.md)
- [LLM: embeddings](../../../llm/modules/06-embeddings/overview.en.md)

## Sources

- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Search results blocks](https://platform.claude.com/docs/en/build-with-claude/search-results)
- [Embeddings](https://platform.claude.com/docs/en/build-with-claude/embeddings)
- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Contextual Retrieval](https://www.anthropic.com/news/contextual-retrieval)
