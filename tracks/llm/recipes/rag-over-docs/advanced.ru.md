---
title: "RAG по документации: продвинутая теория"
lang: ru
track: llm
kind: recipe
doc: advanced
slug: rag-over-docs
part: 2
tags: [rag, retrieval, chunking, embeddings, citations]
versions: "sentence-transformers 6.3.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# RAG по документации: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Проверка ссылок и отказ

```python
import re
from docs import DOCS
from rag import build, prompt, search

index = build(DOCS)


def answer(question, model):
    hits = search(index, question)
    if not hits:
        return "I don't know.", []           # no model call at all
    text = model(prompt(question, hits))
    known = {c["source"] for _, c in hits}
    cited = re.findall(r"\[([\w.#-]+)\]", text)
    invalid = [s for s in cited if s not in known]
    return text, invalid


print(answer("how do I run the tests?", lambda p: "Use uv run pytest [testing.md#running-tests]."))
print(answer("how do I run the tests?", lambda p: "Use npm test [testing.md#npm]."))
print(answer("what is the weather in Oslo?", lambda p: "never called"))
```

```text
('Use uv run pytest [testing.md#running-tests].', [])
('Use npm test [testing.md#npm].', ['testing.md#npm'])
("I don't know.", [])
```

Второй ответ сослался на несуществующий раздел — это ловится кодом. Но настоящая ссылка ещё не гарантирует, что утверждение из неё следует.

## Инкрементальное обновление

```python
import hashlib
from docs import DOCS
from rag import split


def digest(chunk):
    return hashlib.sha256(chunk["text"].encode()).hexdigest()[:8]


def plan(stored, docs):
    current = {c["source"]: digest(c) for name, text in docs.items() for c in split(name, text)}
    embed = sorted(s for s, h in current.items() if stored.get(s) != h)
    delete = sorted(set(stored) - set(current))
    return current, embed, delete


stored, embed, delete = plan({}, DOCS)
print("first run:", len(embed), "to embed")
changed = dict(DOCS)
changed["setup.md"] = changed["setup.md"].replace("uv sync", "uv sync --all-groups")
del changed["release.md"]
_, embed, delete = plan(stored, changed)
print("embed:", embed)
print("delete:", delete)
```

```text
first run: 6 to embed
embed: ['setup.md#install']
delete: ['release.md#publishing', 'release.md#versioning']
```

Хэш содержимого показывает, что пересчитать, а исчезнувшие разделы нужно удалить из индекса, иначе ответы будут по устаревшему.

## Гибридный поиск

```python
import re
from docs import DOCS
from rag import build, search

index = build(DOCS)


def keyword(question):
    stop = {"what", "does", "the", "do", "how", "a", "is"}      # function words match everything
    words = set(re.findall(r"[a-z_.]+", question.lower())) - stop
    scored = [(len(words & set(re.findall(r"[a-z_.]+", c["text"].lower()))), c["source"]) for c in index[0]]
    return [s for n, s in sorted(scored, key=lambda p: -p[0]) if n]


def fuse(*rankings, k=60):
    score = {}
    for ranking in rankings:
        for rank, item in enumerate(ranking, 1):
            score[item] = score.get(item, 0) + 1 / (k + rank)
    return sorted(score, key=lambda i: -score[i])


question = "what does the integration marker do"
semantic = [c["source"] for _, c in search(index, question, k=6, threshold=0)]
print("semantic:", semantic[:3])
print("keyword: ", keyword(question)[:3])
print("fused:   ", fuse(semantic, keyword(question))[:3])
```

```text
semantic: ['testing.md#integration-tests', 'setup.md#configuration', 'release.md#publishing']
keyword:  ['testing.md#integration-tests']
fused:    ['testing.md#integration-tests', 'setup.md#configuration', 'release.md#publishing']
```

Поиск по словам находит точные термины, семантический — перефразировки; объединение по рангам не требует сравнивать их оценки.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [06 · Эмбеддинги](../../modules/06-embeddings/overview.ru.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.ru.md)
- [Qdrant](../../libraries/qdrant/overview.ru.md)
- [RAG с Claude](../../../claude/recipes/rag-with-claude/overview.ru.md)

## Источники

- [Semantic search](https://sbert.net/examples/sentence_transformer/applications/semantic-search/README.html)
- [Contextual Retrieval](https://www.anthropic.com/news/contextual-retrieval)
- [Retrieval-Augmented Generation paper](https://arxiv.org/abs/2005.11401)
