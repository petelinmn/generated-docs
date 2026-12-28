---
title: "RAG over documentation"
lang: en
track: llm
kind: recipe
doc: overview
slug: rag-over-docs
part: 2
levels: [1, 2, 3, 4]
tags: [rag, retrieval, chunking, embeddings, citations]
versions: "sentence-transformers 6.3.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-28
---

# RAG over documentation

🌐 [Русский](overview.ru.md) · **English**

> Recipe: answer questions over your markdown documentation and show where the answer came from.

## In short

RAG means retrieving the relevant passages and generating an answer from them. For markdown documentation the natural unit is a section: it is meaningful and has an anchor to link to. The retrieval here is real (`all-MiniLM-L6-v2` on a CPU) over three small sample documents; a function stands for the language model. The embedding model is English — a Russian knowledge base needs a multilingual one.

## Key ideas

- Split by document structure.
- A passage's source is part of the data.
- Nothing relevant — do not call the model.
- Check that cited sources exist.
- Reindex only what changed.
- Measure retrieval separately from answers.

## Minimal example

```text
markdown -> sections -> embeddings -> index
question -> embedding -> top k -> prompt with sources -> answer with citations
```

## When to use and when not

| Situation | Solution |
|---|---|
| Large changing documentation | RAG |
| Everything fits the context | pass it whole and cache it |
| Exact search for function names | full-text or hybrid search |
| Computations over data | database queries, not RAG |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | splitting markdown, an index, search and a prompt with sources |
| [2. Advanced theory](advanced.en.md) | incremental updates, hybrid search, evaluation, refusing to answer |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm rag-over-docs level 5` |
| 6. Tests | not created yet — `/learn llm rag-over-docs level 6` |

## Related materials

- [07 · RAG](../../modules/07-rag/overview.en.md)
- [06 · Embeddings](../../modules/06-embeddings/overview.en.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.en.md)
- [Qdrant](../../libraries/qdrant/overview.en.md)
- [RAG with Claude](../../../claude/recipes/rag-with-claude/overview.en.md)
- [Agentic RAG](../../modules/08a-agentic-rag/overview.en.md)
