---
title: "RAG: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 07-rag
part: 2
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-03
---

# RAG: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 06](../06-embeddings/overview.en.md) and [module 02](../02-prompt-engineering/overview.en.md). Retrieval in the examples is a toy lexical one, no model is called; the code was run on Python 3.15.

## The pipeline

| Step | What happens |
|---|---|
| 1. Preparation | documents are cut into chunks, chunks are indexed |
| 2. Retrieval | the query becomes an index query, the top-k chunks are taken |
| 3. Prompt | chunks are inserted as sources with identifiers |
| 4. Generation | the model answers from the sources and cites |

```python
import math
import re
from collections import Counter

DOCS = {
    "d1": "Refunds are issued within 14 days of purchase.",
    "d2": "Shipping takes 3 to 5 business days inside the EU.",
    "d3": "To reset your password use the link on the login page.",
}

def tokens(text):
    return re.findall(r"[a-z0-9]+", text.lower())

def score(query, doc):
    # toy lexical score; a real system would use embeddings or BM25
    q, d = Counter(tokens(query)), Counter(tokens(doc))
    return sum(min(q[t], d[t]) for t in q) / math.sqrt(len(tokens(doc)))

def retrieve(query, k=2):
    ranked = sorted(DOCS, key=lambda i: -score(query, DOCS[i]))
    return [i for i in ranked[:k] if score(query, DOCS[i]) > 0]

def build_prompt(query, ids):
    sources = "\n".join(f"[{i}] {DOCS[i]}" for i in ids)
    return ("Answer using only the sources. Cite ids like [d1]. "
            "If they do not contain the answer, say you do not know.\n"
            f"<sources>\n{sources}\n</sources>\nQuestion: {query}")

q = "How many days for refunds?"
ids = retrieve(q)
print(ids)
print(build_prompt(q, ids))
print(retrieve("quantum physics"))
```

```text
['d1', 'd2']
Answer using only the sources. Cite ids like [d1]. If they do not contain the answer, say you do not know.
<sources>
[d1] Refunds are issued within 14 days of purchase.
[d2] Shipping takes 3 to 5 business days inside the EU.
</sources>
Question: How many days for refunds?
[]
```

## A prompt with sources

- Sources in tags, each with an identifier.
- A rule: answer only from the sources, cite the identifiers.
- A rule for a missing answer: "I do not know".

The query with no matches returned an empty list: in that case it is better not to call the model or to answer with a refusal.

## Toy retrieval

Here the search counts shared words. It finds `d1` by "refunds", but `d2` also got into the top 2 because of the word `days`: lexical search does not understand meaning. So in practice embeddings, BM25 or a combination are used.

## Common beginner mistakes

- ❌ Putting everything into the prompt → ✅ only the top-k.
- ❌ Not giving the "I do not know" rule → ✅ add it.
- ❌ Evaluating only the final answer → ✅ retrieval separately too.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [06 · Embeddings](../06-embeddings/overview.en.md)

## Sources

- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks (Lewis et al., 2020)](https://arxiv.org/abs/2005.11401)
- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
