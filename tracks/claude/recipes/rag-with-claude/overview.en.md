---
title: "RAG with Claude"
lang: en
track: claude
kind: recipe
doc: overview
slug: rag-with-claude
part: 3
levels: [1, 2, 3, 4]
tags: [claude-api, rag, retrieval, citations, prompt-caching]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# RAG with Claude

🌐 [Русский](overview.ru.md) · **English**

> Recipe: answer questions about your own documents — find relevant passages, give them to Claude and show sources.

## In short

**RAG** (retrieval-augmented generation) is search plus generation: documents are split into passages, the most relevant ones are selected for a question and put into the request with the demand to answer only from them. Quality is decided first of all by **retrieval**: if the needed passage is not in the request, the model cannot answer. Here retrieval is a tiny BM25 in pure Python and the "model's" replies are scripted; in production a search engine and embeddings replace it.

## Key ideas

- First check whether RAG is needed: a small corpus can go into the context whole and be cached.
- A passage must be understandable alone (title with the paragraph).
- Access rights are filtered **before** the model.
- Allow the answer "I don't know".
- Show sources to the user.
- Evaluate retrieval and answering separately.

## Minimal example

```python
from answer import answer
from docs import DOCS
from rag import Index, chunk
from fake import FakeAPI, message, text

index = Index([c for key, t in DOCS.items() for c in chunk(key, t)])
cite = {"type": "char_location", "cited_text": "Employees get 25 days of paid vacation per year.",
        "document_index": 0, "document_title": "vacation#1", "start_char_index": 0, "end_char_index": 48}
api = FakeAPI(message([text("You get 25 days.", citations=[cite])]))
print(answer(api.client(), index, "how many vacation days"))
print([b.get("title", b.get("text")) for b in api.requests[0]["messages"][0]["content"]])
print(answer(api.client(), index, "lunch menu"))
print("requests sent:", len(api.requests))
```

```text
('You get 25 days.', ['vacation#1'])
['vacation#1', 'vacation#2', 'how many vacation days']
("I don't know: nothing relevant was found.", [])
requests sent: 1
```

## When to use and when not

| Situation | Solution |
|---|---|
| A corpus of tens of pages | put it in whole + prompt caching |
| A large or frequently changing corpus | RAG |
| Exact facts from tables | an SQL tool |
| Only document search needed | a search engine without a model |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | retrieving passages and answering with sources |
| [2. Advanced theory](advanced.en.md) | chunking, hybrid search, citations, caching, evaluation and security |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn claude rag-with-claude level 5` |
| 6. Tests | not created yet — `/learn claude rag-with-claude level 6` |

## Related materials

- [05 · Prompt caching](../../modules/05-prompt-caching/overview.en.md)
- [06 · Documents and citations](../../modules/06-documents-and-citations/overview.en.md)
- [LLM: RAG](../../../llm/modules/07-rag/overview.en.md)
- [LLM: embeddings](../../../llm/modules/06-embeddings/overview.en.md)
