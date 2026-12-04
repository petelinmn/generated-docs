---
title: "Project: a knowledge-base assistant"
lang: en
track: llm
kind: project
doc: overview
slug: docs-assistant
part: 2
tags: [rag, embeddings, llm, citations, evals]
status: draft
updated: 2026-12-04
---

# Project: a knowledge-base assistant

🌐 [Русский](overview.ru.md) · **English**

> We build a RAG assistant over markdown documents (for example this repository): indexing, retrieval, an answer with citations and a quality check. It reinforces embeddings, RAG, evaluation and context.

**Uses modules:** [06 · Embeddings](../../modules/06-embeddings/overview.en.md), [07 · RAG](../../modules/07-rag/overview.en.md), [10 · Evals](../../modules/10-evals/overview.en.md), [12 · Context engineering](../../modules/12-context-engineering/overview.en.md)  
**Time:** ~8–10 h

## Requirements

### Mandatory

- An indexer: splits documents into chunks by headings, computes embeddings and saves the index to a file.
- Retrieval: the top-k chunks by similarity; optionally combined with keyword search.
- Answer: the model receives the question and the found chunks, answers only from them and names the sources (file and section); if there is no answer, it says so.
- A set of 15–20 questions with reference sources; metrics: whether the right document got into the top-k and whether the citation is correct.
- API keys come from the environment; without a key the indexer and the retrieval evaluation run on a local model or a stub.

### Extra

- Re-ranking the found chunks.
- Generating a quiz for a chosen module.
- Updating the index only for changed files.

## Architecture

```mermaid
flowchart LR
    D[(Markdown files)] --> I[Indexer: chunks + embeddings]
    I --> X[(Index)]
    Q[Question] --> R[Retriever top-k]
    X --> R
    R --> L[LLM with chunks]
    L --> A[Answer + citations]
    G[(Golden questions)] --> E[Retrieval eval]
    R --> E
```

Retrieval quality and answer quality are measured separately, so it is clear what breaks — retrieval or generation.

## Stages

1. Split the documents into chunks.
2. Build the index.
3. Top-k retrieval and checking on examples.
4. Generating an answer with citations.
5. A question set and a retrieval measurement.
6. Improve the chunking or retrieval and compare measurements.
7. Extra: re-ranking, a quiz.
8. A README with results.

## Definition of done

- Every answer contains links to real files and sections.
- For questions outside the base the assistant does not invent an answer.
- Retrieval measurements are recorded for at least two chunking variants.
- Indexing and retrieval tests pass without the network.

## Hints

<details><summary>Stuck on chunking</summary>

Start by splitting on headings and put the section title into the chunk text so the embedding "knows" what the chunk is about ([07 · RAG](../../modules/07-rag/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
