---
title: "RAG по документации: базовая теория"
lang: ru
track: llm
kind: recipe
doc: basics
slug: rag-over-docs
part: 2
tags: [rag, retrieval, chunking, embeddings, citations]
versions: "sentence-transformers 6.3.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# RAG по документации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Три демонстрационных документа и около пятидесяти строк кода.

## Документы и индекс

```python
# docs.py
DOCS = {
    "setup.md": """# Setup
## Install
Run `uv sync` to install the dependencies.
## Configuration
Put the API key into the `.env` file. Never commit that file.
""",
    "testing.md": """# Testing
## Running tests
Run `uv run pytest` from the code folder.
## Integration tests
Tests that call a real API are marked `integration` and are skipped without a key.
""",
    "release.md": """# Releases
## Versioning
We follow semantic versioning.
## Publishing
A release is published by pushing a tag that starts with v.
""",
}
```

```python
# rag.py
import re

from sentence_transformers import SentenceTransformer, util

model = SentenceTransformer("sentence-transformers/all-MiniLM-L6-v2", device="cpu")


def split(name, text):
    """One chunk per `##` section; the document title is kept for context."""
    title = text.splitlines()[0].lstrip("# ").strip()
    chunks = []
    for part in re.split(r"(?m)^## ", text)[1:]:
        heading, _, body = part.partition("\n")
        chunks.append({"source": f"{name}#{heading.strip().lower().replace(' ', '-')}",
                       "text": f"{title}. {heading.strip()}.\n{body.strip()}"})
    return chunks


def build(docs):
    chunks = [c for name, text in docs.items() for c in split(name, text)]
    return chunks, model.encode([c["text"] for c in chunks], normalize_embeddings=True, convert_to_tensor=True)


def search(index, question, k=2, threshold=0.3):
    chunks, vectors = index
    query = model.encode(question, normalize_embeddings=True, convert_to_tensor=True)
    hits = util.semantic_search(query, vectors, top_k=k)[0]
    return [(round(h["score"], 3), chunks[h["corpus_id"]]) for h in hits if h["score"] >= threshold]


def prompt(question, hits):
    context = "\n\n".join(f"<source id=\"{c['source']}\">\n{c['text']}\n</source>" for _, c in hits)
    return ("Answer only from the sources and cite their ids. If they do not answer, say you do not know.\n\n"
            f"{context}\n\nQuestion: {question}")
```

## Поиск

```python
from docs import DOCS
from rag import build, search

index = build(DOCS)
print(len(index[0]), "chunks")
for question in ("how do I run the tests?", "where does the secret key go?", "what is the weather in Oslo?"):
    print(question, "->", [(score, c["source"]) for score, c in search(index, question)])
```

```text
6 chunks
how do I run the tests? -> [(0.389, 'testing.md#running-tests'), (0.345, 'testing.md#integration-tests')]
where does the secret key go? -> []
what is the weather in Oslo? -> []
```

Для вопроса не по теме порог отсёк всё — но так же он отсёк и законный вопрос про секретный ключ: ответ на него есть в `setup.md`. Порог 0.3 взят наугад; как его выбирать, показано на уровне 3.

## Промпт с источниками

```python
from docs import DOCS
from rag import build, prompt, search

index = build(DOCS)
question = "how is a release published?"
print(prompt(question, search(index, question, k=1)))
```

```text
Answer only from the sources and cite their ids. If they do not answer, say you do not know.

<source id="release.md#publishing">
Releases. Publishing.
A release is published by pushing a tag that starts with v.
</source>

Question: how is a release published?
```

Тег с `id` даёт модели, что цитировать, а вам — что проверить.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [06 · Эмбеддинги](../../modules/06-embeddings/overview.ru.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.ru.md)
- [Qdrant](../../libraries/qdrant/overview.ru.md)
- [RAG с Claude](../../../claude/recipes/rag-with-claude/overview.ru.md)

## Источники

- [Semantic search](https://sbert.net/examples/sentence_transformer/applications/semantic-search/README.html)
- [Contextual Retrieval](https://www.anthropic.com/news/contextual-retrieval)
- [Retrieval-Augmented Generation paper](https://arxiv.org/abs/2005.11401)
