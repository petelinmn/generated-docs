---
title: "pgvector: экспертная теория"
lang: ru
track: llm
kind: library
doc: expert
slug: pgvector
part: 2
tags: [pgvector, postgresql, vector-database, semantic-search, hnsw]
versions: "pgvector 0.8, PostgreSQL 17, psycopg 3.3.9"
status: draft
updated: 2026-12-07
---

# pgvector: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Типы и индексы

| Тип | Для чего | Предел индекса HNSW |
|---|---|---|
| `vector` | float32 | 2000 измерений |
| `halfvec` | float16, вдвое меньше | 4000 |
| `bit` | бинарные векторы | 64 000 |
| `sparsevec` | разреженные | 1000 ненулевых |

| | HNSW | IVFFlat |
|---|---|---|
| Построение | медленнее, больше памяти | быстрее |
| Пустая таблица | можно | строить после загрузки данных |
| Параметры | `m`, `ef_construction`, `hnsw.ef_search` | `lists`, `ivfflat.probes` |
| Скорость/точность | обычно лучше | зависит от `probes` |

> ⚠️ Проверить: пределы измерений взяты из README pgvector; IVFFlat, `halfvec` и `sparsevec` здесь не запускались.

## Эксплуатация

```python
import big
from common import q

print(q("SELECT pg_size_pretty(pg_table_size('items')), pg_size_pretty(pg_relation_size('items_embedding_idx'))")[0])
print(q("SELECT extversion FROM pg_extension WHERE extname = 'vector'")[0][0])
print(q("SHOW maintenance_work_mem")[0][0], q("SHOW hnsw.ef_search")[0][0])
```

```text
('3488 kB', '8504 kB')
0.8.7
64MB 40
```

- Индекс HNSW сопоставим с таблицей или больше неё (здесь больше вдвое) и должен помещаться в память.
- Перед построением увеличьте `maintenance_work_mem`; стройте `CREATE INDEX CONCURRENTLY` на живой таблице.
- Массовую загрузку делайте через `COPY`, индекс — после.
- Обновления и удаления оставляют мёртвые кортежи — следите за VACUUM.
- Храните имя модели и версию рядом с вектором.

## Подвохи

- Индекс используется только с `ORDER BY оператор LIMIT` по возрастанию: `ORDER BY 1 - (a <=> b) DESC` его не задействует.
- Индекс `vector_l2_ops` не ускорит запрос с `<=>`.
- `<#>` возвращает отрицательное значение.
- На маленькой таблице планировщик выберет последовательный просмотр — это нормально.
- Колонку `vector` без размерности нельзя проиндексировать напрямую.

## Вопросы с собеседований

<details><summary>1. Что делает `ORDER BY embedding <=> q LIMIT 5`?</summary>

Возвращает 5 ближайших по косинусному расстоянию.

→ [основы](basics.ru.md#поиск-ближайших)

</details>

<details><summary>2. Что возвращает `<#>`?</summary>

Скалярное произведение со знаком минус.

→ [основы](basics.ru.md#операторы-расстояния)

</details>

<details><summary>3. Что регулирует `hnsw.ef_search`?</summary>

Число кандидатов: точность против скорости.

→ [продвинутая](advanced.ru.md#hnsw-и-точность)

</details>

<details><summary>4. Почему с фильтром вернулось мало строк?</summary>

Фильтр применяется к ограниченному набору кандидатов индекса.

→ [продвинутая](advanced.ru.md#фильтр-и-приближённый-поиск)

</details>

<details><summary>5. Как объединить векторный и полнотекстовый поиск?</summary>

Например, RRF по рангам.

→ [продвинутая](advanced.ru.md#гибридный-поиск-в-sql)

</details>

<details><summary>6. Чем `halfvec` полезен?</summary>

Вдвое меньше памяти и выше предел измерений.

→ [эксперт](expert.ru.md#типы-и-индексы)

</details>

<details><summary>7. Когда строить IVFFlat?</summary>

После загрузки данных.

→ [эксперт](expert.ru.md#типы-и-индексы)

</details>

<details><summary>8. Как строить индекс без блокировки записи?</summary>

`CREATE INDEX CONCURRENTLY`.

→ [эксперт](expert.ru.md#эксплуатация)

</details>

<details><summary>9. Почему `ORDER BY 1 - distance DESC` плох?</summary>

Индекс не используется.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Почему на маленькой таблице нет index scan?</summary>

Последовательный дешевле.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [06 · Эмбеддинги и векторный поиск](../../modules/06-embeddings/overview.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [Qdrant](../../libraries/qdrant/overview.ru.md)
- [PostgreSQL: индексы](../../../postgresql/modules/05-indexes/overview.ru.md)

## Источники

- [pgvector README](https://github.com/pgvector/pgvector)
- [pgvector-python](https://github.com/pgvector/pgvector-python)
- [PostgreSQL full-text search](https://www.postgresql.org/docs/17/textsearch.html)
- [CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
