---
title: "RAG: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 07-rag
part: 2
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-03
---

# RAG: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Reranking

Fast retrieval takes many candidates (for example 20–50), then a more precise model reorders them and the best few go into the prompt. This costs more per query but improves precision.

## Evaluating retrieval

Retrieval is evaluated separately from the answer: for a set of questions with a known correct document, count how often it is in the top-k (recall@k):

```python
def recall_at_k(retrieve, cases, k):
    hits = sum(1 for q, gold in cases if gold in retrieve(q)[:k])
    return hits / len(cases)

CORPUS_ANSWERS = {"refund": "d1", "ship": "d2", "password": "d3"}

def fake_retrieve(q):
    # deterministic stand-in ranking: right doc is first for 2 of 3 queries
    order = {"refund": ["d1", "d2"], "ship": ["d3", "d2"], "password": ["d3", "d1"]}
    return order[q]

cases = [(q, d) for q, d in CORPUS_ANSWERS.items()]
print("recall@1:", round(recall_at_k(fake_retrieve, cases, 1), 2))
print("recall@2:", round(recall_at_k(fake_retrieve, cases, 2), 2))
```

```text
recall@1: 0.67
recall@2: 1.0
```

At `k=1` the correct document was found in two cases out of three, at `k=2` in all. If recall is low, improve the chunks, the embedding model or the search, not the prompt. The answer is evaluated separately: faithfulness to sources, completeness, correct citations ([module 02](../02-prompt-engineering/advanced.en.md#iteration-and-evaluation)).

## Typical failures

| Failure | Cause | Remedy |
|---|---|---|
| The needed chunk is not in the top-k | poor chunks or embeddings | change splitting, hybrid search |
| The chunk is there, the answer is wrong | the model ignored the source | explicit rules, citations |
| An answer from outdated data | the index is not updated | reindexing |
| Leak of other people's data | no rights filter | filters during retrieval |
| Contradicting chunks | different document versions | metadata and dates |

## How much to put into the context

More chunks raise the chance of finding the needed one but dilute the context and cost tokens ([module 01](../01-how-llms-work/advanced.en.md#context-length-and-attention)). Tune `k` by the metric.

## Best practices

- Keep the source, date and rights in metadata.
- Citations with a link to the source.
- A refusal when nothing is found.
- Regular evaluation on a question set.

## Common mistakes

- ❌ Fixing a retrieval problem with the prompt → ✅ recall first.
- ❌ A large `k` "just in case" → ✅ tune by the metric.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks (Lewis et al., 2020)](https://arxiv.org/abs/2005.11401)
- [Lost in the Middle (Liu et al., 2023)](https://arxiv.org/abs/2307.03172)
