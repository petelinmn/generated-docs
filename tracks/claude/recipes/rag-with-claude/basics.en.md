---
title: "RAG with Claude: basics"
lang: en
track: claude
kind: recipe
doc: basics
slug: rag-with-claude
part: 3
tags: [claude-api, rag, retrieval, citations, prompt-caching]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# RAG with Claude: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The documents are three short texts; `FakeAPI` replaces the network.

## Documents and retrieval

```python
DOCS = {
    "vacation": "Vacation policy\n\nEmployees get 25 days of paid vacation per year.\n\nUnused days carry over until 31 March of the next year.",
    "remote": "Remote work\n\nRemote work is allowed up to three days per week.\n\nWorking from abroad needs approval from your manager.",
    "salary": "Salary bands\n\nBand C starts at 70000 per year.",
}
```

```python
import math
import re
from collections import Counter


def tokens(text):
    return re.findall(r"[a-z0-9]+", text.lower())


def chunk(doc_id, text):
    """One chunk per paragraph; the title is repeated so a chunk is understandable alone."""
    title, *paragraphs = text.strip().split("\n\n")
    return [{"id": f"{doc_id}#{i}", "title": title, "text": p} for i, p in enumerate(paragraphs, 1)]


class Index:
    """A tiny BM25 index: enough to show retrieval without external services."""

    def __init__(self, chunks, k1=1.5, b=0.75):
        self.chunks, self.k1, self.b = chunks, k1, b
        self.docs = [Counter(tokens(c["title"] + " " + c["text"])) for c in chunks]
        self.avg = sum(sum(d.values()) for d in self.docs) / len(self.docs)
        self.df = Counter(t for d in self.docs for t in d)

    def search(self, query, k=2, allowed=None):
        scored = []
        for c, d in zip(self.chunks, self.docs):
            if allowed is not None and c["id"].split("#")[0] not in allowed:
                continue  # access control happens before the model sees anything
            score = 0.0
            for t in set(tokens(query)):
                if t not in d:
                    continue
                idf = math.log(1 + (len(self.docs) - self.df[t] + 0.5) / (self.df[t] + 0.5))
                norm = 1 - self.b + self.b * sum(d.values()) / self.avg
                score += idf * d[t] * (self.k1 + 1) / (d[t] + self.k1 * norm)
            if score > 0:
                scored.append((score, c))
        return [c for _, c in sorted(scored, key=lambda p: -p[0])[:k]]
```

```python
from docs import DOCS
from rag import Index, chunk

index = Index([c for key, text in DOCS.items() for c in chunk(key, text)])
for q in ("how many vacation days", "can I work from abroad", "lunch menu"):
    print(q, "->", [c["id"] for c in index.search(q)])
```

```text
how many vacation days -> ['vacation#1', 'vacation#2']
can I work from abroad -> ['remote#2', 'remote#1']
lunch menu -> []
```

For an off-topic question nothing is found, which is a result too.

## An answer with sources

```python
def answer(client, index, question, allowed=None):
    found = index.search(question, allowed=allowed)
    if not found:
        return "I don't know: nothing relevant was found.", []
    blocks = [{"type": "document", "title": c["id"], "citations": {"enabled": True},
               "source": {"type": "text", "media_type": "text/plain", "data": c["text"]}} for c in found]
    reply = client.messages.create(
        model="claude-sonnet-5-5", max_tokens=1024,
        system="Answer only from the documents. If they do not contain the answer, say you don't know.",
        messages=[{"role": "user", "content": blocks + [{"type": "text", "text": question}]}])
    text = "".join(b.text for b in reply.content if b.type == "text")
    sources = sorted({c.document_title for b in reply.content if b.type == "text" for c in (b.citations or [])})
    return text, sources
```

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

The found passages are passed as `document` blocks with citations enabled; when there is nothing to search the model is not called.

## Access rights

```python
from docs import DOCS
from rag import Index, chunk

index = Index([c for key, t in DOCS.items() for c in chunk(key, t)])
print([c["id"] for c in index.search("salary band per year")])
print([c["id"] for c in index.search("salary band per year", allowed={"vacation", "remote"})])
```

```text
['salary#1', 'vacation#1']
['vacation#1', 'remote#1']
```

A document the user may not see must not enter the request: an instruction "do not reveal" is no protection.

## Related materials

- [Advanced theory](advanced.en.md)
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
