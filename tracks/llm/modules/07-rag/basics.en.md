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
updated: 2026-12-24
---

# RAG: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 06](../06-embeddings/overview.en.md) and [module 02](../02-prompt-engineering/overview.en.md). Retrieval in the examples is a toy lexical one, no model is called; the code was run on Python 3.15.

## What this module is about

A model does not know the rules of a specific shop and retraining it on every policy change is expensive. RAG (retrieval-augmented generation) solves this: a program finds the needed document fragments, inserts them into the prompt as sources and the model answers from them. The module shows a four-step pipeline, a prompt with sources and a "do not know" refusal, a relevance threshold and a separate check of retrieval. The running example is the shop help desk from [module 06](../06-embeddings/basics.en.md). It builds on [module 06](../06-embeddings/basics.en.md) (chunks and search by closeness), [module 02](../02-prompt-engineering/basics.en.md) (rules in a prompt) and [module 01](../01-how-llms-work/basics.en.md) (the window is limited so only the best chunks go into a prompt).

By the end of the module the reader can:

- name the four RAG steps and what happens at each;
- assemble a prompt with sources, identifiers and a refusal rule;
- not call the model if search found nothing;
- check retrieval separately from the answer (hit@k);
- tell the cases where RAG is needed from those where another approach is better.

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

## An analogy: an open-book exam

A student at an open-book exam does not memorize everything but quickly finds the right page and answers from it naming the page. Search is the ability to find the page, the model is the ability to read and retell. If the page is chosen wrongly even the best student answers wrongly; if the needed page is not in the book the honest answer is "the book does not say". So RAG quality consists of two parts: the quality of search and the quality of the answer.

```mermaid
flowchart LR
    subgraph prepare[1. Preparation]
      D[documents] --> C[chunks] --> I[(index)]
    end
    Q[question] --> R[2. Retrieval top-k]
    I --> R
    R -->|none found| N[refusal, no model call]
    R --> P[3. Prompt with sources]
    P --> M[4. Generation]
    M --> A[answer with ids]
```

## A scenario: a help desk with sources

The four help desk documents are in the dictionary `DOCS`. `retrieve` ranks them and drops entirely unsuitable ones; `build_prompt` assembles a prompt with `<sources>` tags and identifiers; `answer` does not call the model if there are no sources. Instead of a model there is the stub `stub_model` which quotes a suitable source line: this makes the run reproducible without a network. Search is a toy lexical one (shared words normalized by dropping the ending `s`); in a real system it is replaced by embeddings or BM25. The script `rag.py` uses only the standard library (Python 3.13):

```python
import math
import re
from collections import Counter

DOCS = {
    "d1": "Refunds are issued within 14 days of purchase.",
    "d2": "Shipping takes 3 to 5 business days inside the EU.",
    "d3": "To reset your password use the link on the login page.",
    "d4": "Gift cards cannot be refunded after activation.",
}

def tokens(text):
    return re.findall(r"[a-z0-9]+", text.lower())

STOP = {"how", "many", "the", "a", "to", "for", "of", "do", "i", "my", "can", "is", "are", "in", "on", "after"}

def score(query, doc):
    # toy lexical score over stems; a real system would use embeddings or BM25
    q = Counter(t.rstrip("s") for t in tokens(query) if t not in STOP)
    d = Counter(t.rstrip("s") for t in tokens(doc))
    return sum(min(q[t], d[t]) for t in q) / math.sqrt(len(tokens(doc)))

def retrieve(query, k=2, threshold=0.0):
    ranked = sorted(DOCS, key=lambda i: -score(query, DOCS[i]))
    return [i for i in ranked[:k] if score(query, DOCS[i]) > threshold]

def build_prompt(query, ids):
    sources = "\n".join(f"[{i}] {DOCS[i]}" for i in ids)
    return ("Answer using only the sources. Cite ids like [d1]. "
            "If they do not contain the answer, say you do not know.\n"
            f"<sources>\n{sources}\n</sources>\nQuestion: {query}")

def stub_model(prompt):
    # stands in for a model: quotes the first source sentence that shares words with the question
    question = prompt.rsplit("Question:", 1)[1]
    for line in prompt.split("<sources>")[1].split("</sources>")[0].strip().splitlines():
        sid, body = line.split("] ", 1)
        if score(question, body) > 0:
            return f"{body} {sid}]"
    return "I do not know."

def answer(query, calls):
    ids = retrieve(query)
    if not ids:
        return "No sources found.", ids          # skip the model call entirely
    calls.append(query)
    return stub_model(build_prompt(query, ids)), ids

calls = []
for q in ["How many days for refunds?", "Can I refund a gift card?", "quantum physics"]:
    a, ids = answer(q, calls)
    print(f"{q!r} -> {ids} -> {a}")
print("model calls:", len(calls))

# evaluate retrieval separately from the answer: did the right chunk reach the top-k?
CASES = [("How many days for refunds?", "d1"), ("reset password", "d3"),
         ("Shipping time in the EU", "d2"), ("Can I refund a gift card?", "d4")]
for k in (1, 2):
    hits = sum(want in retrieve(q, k) for q, want in CASES)
    print(f"hit@{k}: {hits}/{len(CASES)}")
```

```text
'How many days for refunds?' -> ['d1', 'd2'] -> Refunds are issued within 14 days of purchase. [d1]
'Can I refund a gift card?' -> ['d4', 'd1'] -> Gift cards cannot be refunded after activation. [d4]
'quantum physics' -> [] -> No sources found.
model calls: 2
hit@1: 4/4
hit@2: 4/4
```

### Walkthrough

- The question about a refund: `d1` and `d2` got into the top-2. The needed document is first and `d2` ("Shipping...") passed on the shared word `days` — lexical search does not understand meaning. The model stub chose the `d1` line and quoted it with the identifier `[d1]`. In a real system an extra source in the prompt costs tokens and can mislead the model so a threshold is set (see "Try it yourself").
- The question about a gift card found `d4` first and the answer quoted exactly the exception rule: the general refund document `d1` is below. This is what several sources are for: a model sees both the rule and the exception.
- The query "quantum physics" found nothing. `answer` returned a refusal without calling a model: the output shows `model calls: 2` for three questions. This saves money and excludes inventions and if a model were called without sources it would answer from its general knowledge — exactly what RAG tries to avoid.
- The last lines check retrieval separately from the answer: for a set of "question — needed document" pairs the share of cases where the needed document got into the top-k (hit@k) is counted. Here on four cases both `hit@1` and `hit@2` are 4/4; on real data the metric grows with `k` but the noise in the prompt grows too. If the answer is bad and retrieval is good the prompt is fixed; if retrieval is bad — the index, chunking or the embedding model.

## When to use what

| Approach | Suits | Does not suit |
|---|---|---|
| RAG | knowledge changes, sources and citations are needed | a new style or skill is needed |
| everything in the prompt | there are few documents and they fit the window | the corpus is large, expensive each time |
| fine-tuning ([module 14](../14-fine-tuning/basics.en.md)) | format, tone, a narrow task | facts that change often |
| a tool ([module 05](../05-tool-use/basics.en.md)) | data by identifier from a system | search by meaning in texts |
| plain search without a model | a list of links is enough for a user | a coherent answer is needed |

Comparison: RAG is "knowledge outside", fine-tuning is "skills inside". To update knowledge in RAG a document is replaced and reindexed; in fine-tuning the training is repeated. So one often starts with RAG and a prompt and moves to fine-tuning only for a persistent format problem.

## Try it yourself

1. Call `retrieve("How many days for refunds?", k=2, threshold=0.4)`. What changes?
2. Replace "14 days" with "30 days" in `d1` and repeat the question. What does the system answer and what does it say about updating knowledge?
3. Run `retrieve("gift refunds", k=2)`. Which document is first?

<details>
<summary>Answers</summary>

1. `['d1']` is returned: the scores were 0.707 for `d1` and 0.316 for `d2` and the threshold 0.4 cut the noise. A threshold is chosen on a test set.
2. "Refunds are issued within 30 days of purchase. [d1]": the answer follows the source without retraining. It is enough to replace a document and reindex (this stub has no index and search goes over the dictionary directly).
3. `['d4', 'd1']`: the word `gift` occurs only in `d4`, `refunds` — in `d1`; `d4` is higher because more words match.

</details>

## Summary

- RAG is four steps: preparation, retrieval, a prompt with sources, generation.
- Sources get identifiers and the prompt demands citing and refusing if there is no answer.
- If search found nothing the model is not called.
- Retrieval is evaluated separately from the answer (hit@k).
- RAG adds knowledge and not skills: format and style need other means.

**Next:** in RAG the steps are rigidly set by the program. What if a model itself decides whether to search again and which tool to call — in the module [Agents](../08-agents/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [06 · Embeddings](../06-embeddings/overview.en.md)

## Sources

- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks (Lewis et al., 2020)](https://arxiv.org/abs/2005.11401)
- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
