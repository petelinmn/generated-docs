---
title: "RAG with Claude: advanced"
lang: en
track: claude
kind: recipe
doc: advanced
slug: rag-with-claude
part: 3
tags: [claude-api, rag, retrieval, citations, prompt-caching]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# RAG with Claude: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same index.

## Where keyword search breaks

```python
from docs import DOCS
from rag import Index, chunk

index = Index([c for key, t in DOCS.items() for c in chunk(key, t)])
print([c["id"] for c in index.search("how much holiday do we have")])
```

```text
[]
```

"Holiday" and "vacation" mean the same but share no content words. Embeddings (search by meaning), synonyms or model-based query rewriting solve this. Without a stop-word list the opposite happens too: one shared function word such as "get" is enough for a "match", so a hit does not prove relevance.

## Hybrid search

Lexical search is strong on names and codes, semantic search on paraphrases. They are combined, for example, with reciprocal rank fusion:

```python
def fuse(*rankings, k=60):
    """Reciprocal rank fusion of several result lists."""
    score = {}
    for ranking in rankings:
        for rank, item in enumerate(ranking, 1):
            score[item] = score.get(item, 0) + 1 / (k + rank)
    return sorted(score, key=lambda i: -score[i])

keyword = ["remote#1", "vacation#2"]
semantic = ["vacation#1", "vacation#2"]
print(fuse(keyword, semantic))
```

```text
['vacation#2', 'remote#1', 'vacation#1']
```

A reranker model can then reorder the candidates.

## Chunking

| Decision | Effect |
|---|---|
| Small passages | precise retrieval, little context |
| Large passages | more context, noise and cost |
| By structure (headings, paragraphs) | meaningful pieces |
| Overlap | facts on boundaries are not lost |
| A context note per passage | clearer for retrieval |

Anthropic offers no embedding model of its own; third-party ones are used.

## Cache instead of search

If the corpus fits the window, pass it whole and cache it:

```python
from fake import FakeAPI, message, text

handbook = "All policies... " * 3
api = FakeAPI(message([text("ok")]))
api.client().messages.create(model="claude-sonnet-5-5", max_tokens=100, messages=[{"role": "user", "content": [
    {"type": "document", "source": {"type": "text", "media_type": "text/plain", "data": handbook},
     "cache_control": {"type": "ephemeral"}},
    {"type": "text", "text": "Question that changes every time?"}]}])
print([(b["type"], "cached" if "cache_control" in b else "-") for b in api.requests[0]["messages"][0]["content"]])
```

```text
[('document', 'cached'), ('text', '-')]
```

The stable document goes first marked with `cache_control`, the changing question after it.

## Related materials

- [Expert theory](expert.en.md)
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
