---
title: "sentence-transformers: экспертная теория"
lang: ru
track: llm
kind: library
doc: expert
slug: sentence-transformers
part: 1
tags: [embeddings, sentence-transformers, semantic-search, reranking]
versions: "sentence-transformers 6.3.0, torch 2.15.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# sentence-transformers: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Параметры encode

| Параметр | Смысл |
|---|---|
| `batch_size` | размер батча (по умолчанию 32) |
| `normalize_embeddings` | привести векторы к длине 1 |
| `convert_to_tensor` | вернуть тензор torch вместо numpy |
| `show_progress_bar` | индикатор прогресса |
| `prompt_name`, `prompt` | префикс инструкции, если модель его требует |
| `device` | `cpu`, `cuda`, `mps` |
| `truncate_dim` | укоротить вектор (для моделей Matryoshka) |

Есть методы `encode_query` и `encode_document`: они подставляют промпты модели для запросов и документов.

## Сохранение индекса

```python
import numpy as np
from common import model

vectors = model.encode(["one", "two", "three"], normalize_embeddings=True, batch_size=2)
np.save("index.npy", vectors)
loaded = np.load("index.npy")
print(loaded.shape, bool((loaded == vectors).all()))
print(np.argsort(-(loaded @ loaded[0]))[0])
```

```text
(3, 384) True
0
```

Для небольших наборов хватает массива в файле. Вместе с векторами сохраняйте имя и версию модели. Большие и изменяемые наборы — в векторную БД.

## Переранжирование и дообучение

`CrossEncoder` читает пару «запрос — документ» целиком и оценивает её точнее, но не даёт векторов, поэтому им переранжируют только первые десятки кандидатов:

```python
from sentence_transformers import CrossEncoder

ranker = CrossEncoder("cross-encoder/ms-marco-MiniLM-L6-v2")
ranked = ranker.rank("how to reset a password", ["doc one", "doc two"])
```
Модели можно дообучать на своих парах (`SentenceTransformerTrainer`).

> ⚠️ Проверить: `CrossEncoder` и обучение здесь не запускались.

## Выбор модели

| Критерий | На что смотреть |
|---|---|
| Язык | многоязычная или нет |
| Длина текста | `max_seq_length` |
| Размерность | память и скорость поиска |
| Качество | ваш набор запросов, а не только общий рейтинг MTEB |
| Лицензия | карточка модели |
| Безопасность | формат safetensors; не включайте `trust_remote_code` без проверки |

## Вопросы с собеседований

<details><summary>1. Какова длина вектора у этой модели?</summary>

384\.

→ [основы](basics.ru.md#векторы-и-сходство)

</details>

<details><summary>2. Почему найдены документы без общих слов?</summary>

Векторы отражают смысл, а не совпадение слов.

→ [основы](basics.ru.md#семантический-поиск)

</details>

<details><summary>3. Что происходит с текстом длиннее окна?</summary>

Хвост отбрасывается без ошибки.

→ [продвинутая](advanced.ru.md#длинные-тексты)

</details>

<details><summary>4. Как работать с несколькими языками?</summary>

Взять многоязычную модель.

→ [продвинутая](advanced.ru.md#другой-язык)

</details>

<details><summary>5. Зачем порог?</summary>

Поиск всегда что-то возвращает.

→ [продвинутая](advanced.ru.md#порог-и-ничего-не-найдено)

</details>

<details><summary>6. Что такое recall@k?</summary>

Доля запросов, где нужный документ в первых k.

→ [продвинутая](advanced.ru.md#оценка-качества)

</details>

<details><summary>7. Что делает `normalize_embeddings`?</summary>

Приводит векторы к единичной длине.

→ [эксперт](expert.ru.md#параметры-encode)

</details>

<details><summary>8. Что хранить вместе с векторами?</summary>

Имя и версию модели.

→ [эксперт](expert.ru.md#сохранение-индекса)

</details>

<details><summary>9. Чем cross-encoder отличается от bi-encoder?</summary>

Оценивает пару целиком, точнее и дороже, векторов не даёт.

→ [эксперт](expert.ru.md#переранжирование-и-дообучение)

</details>

<details><summary>10. Почему не доверять только рейтингу?</summary>

Ваши данные и язык могут отличаться.

→ [эксперт](expert.ru.md#выбор-модели)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
