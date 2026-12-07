---
title: "sentence-transformers: продвинутая теория"
lang: ru
track: llm
kind: library
doc: advanced
slug: sentence-transformers
part: 1
tags: [embeddings, sentence-transformers, semantic-search, reranking]
versions: "sentence-transformers 6.3.0, torch 2.15.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# sentence-transformers: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Длинные тексты

```python
from common import model

print(model.max_seq_length, model.get_embedding_dimension())
head = "Refund policy. " * 120                      # fills the whole window
a, b = model.encode([head + "Refunds are free.", head + "The office has a dog."])
print(round(float(model.similarity(a, b)), 6))
```

```text
256 384
1.0
```

Два разных текста дали одинаковый вектор: различие находится за пределом `max_seq_length` (в токенах) и было отброшено. Длинные документы режут на фрагменты.

## Другой язык

```python
from common import model

en, ru, other = model.encode(["The cat is sleeping.", "Кошка спит.", "Налоговая отчётность за год."])
print(round(float(model.similarity(en, ru)), 3), round(float(model.similarity(ru, other)), 3))
```

```text
-0.014 0.56
```

Модель обучена на английском: переводы для неё не похожи вовсе, зато две несвязанные русские фразы выглядят близкими. Для других языков берите многоязычную модель и проверяйте на своих данных.

## Порог и «ничего не найдено»

```python
from common import model, util

docs = ["How to reset your password", "Refunds take five working days"]
index = model.encode(docs, convert_to_tensor=True)
hit = util.semantic_search(model.encode("best pizza recipe", convert_to_tensor=True), index, top_k=1)[0][0]
print(docs[hit["corpus_id"]], round(hit["score"], 3))
```

```text
How to reset your password 0.114
```

Поиск всегда возвращает ближайшее, даже если оно не по теме. Порог подбирают на своих примерах: он зависит от модели.

## Оценка качества

```python
from common import model, util

docs = ["How to reset your password", "Refunds take five working days",
        "We ship to the European Union", "Changing the email of your account"]
cases = [("I forgot my login secret", 0), ("money back timing", 1), ("do you deliver to France", 2),
         ("update my contact address", 3)]
index = model.encode(docs, convert_to_tensor=True)
for k in (1, 2):
    hits = 0
    for query, expected in cases:
        found = util.semantic_search(model.encode(query, convert_to_tensor=True), index, top_k=k)[0]
        hits += expected in [h["corpus_id"] for h in found]
    print(f"recall@{k}: {hits}/{len(cases)}")
```

```text
recall@1: 4/4
recall@2: 4/4
```

Такой набор «запрос — нужный документ» позволяет сравнивать модели и способы разбиения числом, а не впечатлением. Четыре примера — лишь иллюстрация.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [06 · Эмбеддинги и векторный поиск](../../modules/06-embeddings/overview.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [Qdrant](../qdrant/overview.ru.md)
- [pgvector](../pgvector/overview.ru.md)

## Источники

- [Sentence Transformers: computing embeddings](https://sbert.net/examples/sentence_transformer/applications/computing-embeddings/README.html)
- [Semantic search](https://sbert.net/examples/sentence_transformer/applications/semantic-search/README.html)
- [Cross-encoders](https://sbert.net/docs/cross_encoder/usage/usage.html)
- [SentenceTransformer API](https://sbert.net/docs/package_reference/sentence_transformer/model.html)
- [all-MiniLM-L6-v2 model card](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2)
