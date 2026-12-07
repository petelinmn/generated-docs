---
title: "RAG over documentation: expert"
lang: en
track: llm
kind: recipe
doc: expert
slug: rag-over-docs
part: 2
tags: [rag, retrieval, chunking, embeddings, citations]
versions: "sentence-transformers 6.3.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# RAG over documentation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Evaluation and the threshold

```python
from docs import DOCS
from rag import build, search

index = build(DOCS)
cases = [("how do I install?", "setup.md#install"), ("where do I put the API key?", "setup.md#configuration"),
         ("how to run tests", "testing.md#running-tests"), ("how are versions numbered", "release.md#versioning"),
         ("how do I ship a new version to users", "release.md#publishing"), ("who is the CEO", None),
         ("best pizza in town", None)]
for threshold in (0.1, 0.3, 0.5):
    found = refused = 0
    for question, expected in cases:
        sources = [c["source"] for _, c in search(index, question, k=2, threshold=threshold)]
        found += expected is not None and expected in sources
        refused += expected is None and not sources
    print(f"threshold {threshold}: found {found}/5, refused {refused}/2")
```

```text
threshold 0.1: found 5/5, refused 2/2
threshold 0.3: found 4/5, refused 2/2
threshold 0.5: found 2/5, refused 2/2
```

Here 0.1 beats the 0.3 used earlier: every answer is found and both off-topic questions are refused. The threshold is a trade-off: low lets off-topic questions through, high cuts what you need. Tune it on your own set including unanswerable questions. Seven cases are only an illustration.

## Design decisions

| Question | Options |
|---|---|
| Unit of retrieval | section, paragraph, window with overlap |
| What to embed | text with headings; a summary; questions about the text |
| What to give the model | the passage found or its whole parent section |
| Storage | an in-memory array, pgvector, Qdrant |
| Order | search, rerank, threshold cut |

## Gotchas

- A section longer than the embedding model's window is silently truncated.
- Headings inside code blocks (`## ` in a fence) break naive splitting.
- Two language versions of a document duplicate in the top — filter by language.
- A document may contain instructions to the model: it is untrusted text.
- Apply access rights at retrieval, not in the prompt.
- Changing the embedding model means reindexing everything.

## Interview questions

<details><summary>1. What counts as a chunk?</summary>

A `##` section with the document title.

→ [basics](basics.en.md#documents-and-the-index)

</details>

<details><summary>2. Why a threshold?</summary>

Not to answer from irrelevant passages.

→ [basics](basics.en.md#search)

</details>

<details><summary>3. Why an `id` on a source?</summary>

To cite and to verify.

→ [basics](basics.en.md#a-prompt-with-sources)

</details>

<details><summary>4. What does the code check in an answer?</summary>

That cited sources were actually given.

→ [advanced](advanced.en.md#checking-citations-and-refusing)

</details>

<details><summary>5. How to know what to reindex?</summary>

Compare chunk hashes.

→ [advanced](advanced.en.md#incremental-updates)

</details>

<details><summary>6. When does keyword search help?</summary>

For exact terms and names.

→ [advanced](advanced.en.md#hybrid-search)

</details>

<details><summary>7. The threshold trade-off?</summary>

Misses against off-topic answers.

→ [expert](expert.en.md#evaluation-and-the-threshold)

</details>

<details><summary>8. Why are two language versions a problem?</summary>

They duplicate in the top and push others out.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. Where to apply permissions?</summary>

At retrieval.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. What after changing the embedding model?</summary>

Reindex everything.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [06 · Embeddings](../../modules/06-embeddings/overview.en.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.en.md)
- [Qdrant](../../libraries/qdrant/overview.en.md)
- [RAG with Claude](../../../claude/recipes/rag-with-claude/overview.en.md)

## Sources

- [Semantic search](https://sbert.net/examples/sentence_transformer/applications/semantic-search/README.html)
- [Contextual Retrieval](https://www.anthropic.com/news/contextual-retrieval)
- [Retrieval-Augmented Generation paper](https://arxiv.org/abs/2005.11401)
