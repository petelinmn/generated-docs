---
title: "Qdrant: экспертная теория"
lang: ru
track: llm
kind: library
doc: expert
slug: qdrant
part: 2
tags: [qdrant, vector-database, semantic-search, embeddings, hnsw]
versions: "qdrant-client 1.20.0 (local mode)"
status: draft
updated: 2026-12-07
---

# Qdrant: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Метрики и параметры

| Метрика | Когда |
|---|---|
| `COSINE` | большинство текстовых эмбеддингов |
| `DOT` | модель обучена на скалярное произведение |
| `EUCLID`, `MANHATTAN` | расстояния; меньше — ближе |

| Параметр HNSW | Влияние |
|---|---|
| `m` | связей на узел: точность и память |
| `ef_construct` | качество построения индекса |
| `hnsw_ef` (в запросе) | точность против скорости |
| `exact=True` | точный перебор для проверки качества индекса |

## Эксплуатация

- **Payload-индексы** (`create_payload_index`) для полей фильтров, лучше до загрузки данных.
- **Квантизация** (scalar, binary, product) уменьшает память; оригиналы можно держать на диске.
- **Шарды и реплики** задаются у коллекции.
- **Snapshots** — резервные копии.
- **API-ключ и TLS**: по умолчанию сервер открыт без аутентификации.
- **Multitenancy**: одна коллекция и поле арендатора обычно лучше тысяч коллекций.

> ⚠️ Проверить: эксплуатационные возможности описаны по документации и не проверялись запуском.

## Подвохи

```python
from common import client

try:
    client.query_points("docs", query=[1.0, 0.0], limit=1)
except Exception as e:
    print(type(e).__name__)
```

```text
ValueError
```

- Неверная размерность — ошибка; чужая модель той же размерности — молча бессмысленный поиск.
- id — целое без знака или UUID, а не произвольная строка.
- Смена модели эмбеддингов требует новой коллекции; переключайтесь через alias.
- Локальный режим не заменяет сервер в нагрузочных тестах.
- Приближённый поиск может пропустить результат — это цена скорости.

## Вопросы с собеседований

<details><summary>1. Из чего состоит точка?</summary>

id, вектор, payload.

→ [основы](basics.ru.md#коллекция-и-точки)

</details>

<details><summary>2. Что больше для косинуса — ближе или дальше?</summary>

Ближе.

→ [основы](basics.ru.md#поиск)

</details>

<details><summary>3. Чем фильтр в поиске лучше постфильтрации?</summary>

Не теряет результаты из-за отсечения топа.

→ [основы](basics.ru.md#фильтры)

</details>

<details><summary>4. Что делает `upsert` с существующим id?</summary>

Заменяет точку целиком.

→ [продвинутая](advanced.ru.md#обновление-и-удаление)

</details>

<details><summary>5. Почему вектор читается изменённым?</summary>

Нормализуется для косинусной метрики.

→ [продвинутая](advanced.ru.md#порог-и-нормализация)

</details>

<details><summary>6. Что объединяет RRF?</summary>

Списки результатов по рангам.

→ [продвинутая](advanced.ru.md#гибридный-поиск)

</details>

<details><summary>7. Как проверить качество приближённого поиска?</summary>

Сравнить с `exact=True`.

→ [эксперт](expert.ru.md#метрики-и-параметры)

</details>

<details><summary>8. Зачем payload-индекс?</summary>

Быстрые фильтры.

→ [эксперт](expert.ru.md#эксплуатация)

</details>

<details><summary>9. Защищён ли сервер по умолчанию?</summary>

Нет.

→ [эксперт](expert.ru.md#эксплуатация)

</details>

<details><summary>10. Как переехать на новую модель без простоя?</summary>

Построить новую коллекцию и переключить alias.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [06 · Эмбеддинги и векторный поиск](../../modules/06-embeddings/overview.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [pgvector](../../libraries/pgvector/overview.ru.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.ru.md)

## Источники

- [Collections](https://qdrant.tech/documentation/concepts/collections/)
- [Points](https://qdrant.tech/documentation/concepts/points/)
- [Filtering](https://qdrant.tech/documentation/concepts/filtering/)
- [Hybrid queries](https://qdrant.tech/documentation/concepts/hybrid-queries/)
- [Indexing](https://qdrant.tech/documentation/concepts/indexing/)
- [Python client](https://github.com/qdrant/qdrant-client)
