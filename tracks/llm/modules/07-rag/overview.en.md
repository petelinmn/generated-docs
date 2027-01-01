---
title: "RAG"
lang: en
track: llm
kind: module
doc: overview
slug: 07-rag
part: 2
levels: [1, 2, 3, 4]
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-28
---

# RAG

🌐 [Русский](overview.ru.md) · **English**

> RAG puts the needed document fragments into the model's context so it answers from sources, not from memory.

## In short

**RAG** (retrieval-augmented generation) is a scheme: find relevant fragments in your knowledge base, insert them into the prompt and ask the model to answer only from them, with citations. This lowers hallucinations and lets you work with data that was not in training. Quality depends on retrieval as much as on the model.

## Key ideas

- **Two stages:** retrieval and generation; even a good model cannot fix retrieval errors.
- **Indexing in advance:** chunks and their vectors ([module 06](../06-embeddings/overview.en.md)).
- **A prompt with sources** and a rule "if there is no answer, say so".
- **Citations** let you verify the answer.
- **Reranking** refines the order of candidates.
- **Evaluate separately:** retrieval quality and answer quality.
- **Access rights** are checked during retrieval.

## Minimal example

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

The simplest lexical search returned `d1` and `d2`; for a query with no matches the result is empty and the prompt gets no sources. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| A large or frequently changing knowledge base | RAG |
| Everything fits in the window | it can be put into the context whole |
| The style or skill of the model must change | [fine-tuning](../14-fine-tuning/overview.en.md) |

- ❌ Do not treat RAG as a guarantee of correctness: the model may ignore the sources.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the pipeline, a prompt with sources |
| [2. Advanced theory](advanced.en.md) | reranking, evaluation, typical failures |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 07-rag level 5` |
| 6. Tests | not created yet — `/learn llm 07-rag level 6` |

## Related materials

- Before: [06 · Embeddings](../06-embeddings/overview.en.md), [01 · How LLMs work](../01-how-llms-work/overview.en.md)
- In the Claude track: [Documents and citations](../../../claude/modules/06-documents-and-citations/overview.en.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.en.md)
- [Qdrant](../../libraries/qdrant/overview.en.md)
- [pgvector](../../libraries/pgvector/overview.en.md)
- [Recipe: RAG over documentation](../../recipes/rag-over-docs/overview.en.md)
- Next: [08a · Agentic RAG](../08a-agentic-rag/overview.en.md)
- [06 · Answers from your own data (RAG) (.NET AI)](../../../dotnet-ai/modules/06-rag/overview.en.md)
