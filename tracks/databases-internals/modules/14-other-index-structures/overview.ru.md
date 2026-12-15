---
title: "Другие индексные структуры"
lang: ru
track: databases-internals
kind: module
doc: overview
slug: 14-other-index-structures
part: 3
levels: [1, 2, 3, 4]
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Другие индексные структуры

🌐 **Русский** · [English](overview.en.md)

## Коротко

B-дерево не отвечает на все вопросы. Хеш-индекс — только равенство; bitmap — маска на значение для столбцов с малым числом значений; GIN — инвертированный индекс для массивов, `jsonb` и полнотекстового поиска; GiST и R-дерево — диапазоны, геометрия и ближайшие соседи; BRIN — крошечный индекс по границам диапазонов страниц; bloom — равенство по произвольным подмножествам столбцов. Всё проверено на моделях Python и в PostgreSQL 17.5.

## Ключевые идеи

- Хеш-индекс — только равенство, диапазоны ему недоступны.
- Bitmap: маска на значение, условия AND/OR — побитовые операции.
- GIN: инвертированный индекс; запись дороже (очередь `fastupdate`), поиск быстрее.
- Полнотекстовый поиск оперирует лексемами (`tsvector`), а не словами.
- GiST/R-дерево: ограничивающие области; ближайшие соседи и исключающие ограничения.
- BRIN: min/max на диапазон страниц; в ~450 раз меньше B-дерева, но только при физическом порядке.
- Неточные индексы требуют перепроверки (`Recheck Cond`).

## Минимальный пример

```sql
CREATE INDEX posts_tags_gin ON posts USING gin (tags);
SELECT count(*) FROM posts WHERE tags @> ARRAY['rust','tips'];
```

```text
CREATE INDEX
 count
-------
 16667
(1 row)
```

## Когда применять, а когда нет

- ✅ Чтобы выбрать индекс под запрос, который B-дерево не обслуживает.
- ✅ Для понимания, как работают поиск по тексту, геоданные и журналы.
- ❌ Как справочник по SP-GiST, RUM, Elasticsearch и колоночным индексам других СУБД: они упомянуты по литературе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | хеш-индекс, bitmap, инвертированный индекс, GIN, полнотекстовый поиск |
| [2. Продвинутая](advanced.ru.md) | очередь GIN, триграммы, GiST, R-дерево, ограничения исключения, BRIN, bloom |
| [3. Экспертная](expert.ru.md) | устройство хеш-индекса, SP-GiST, фильтр Блума, сжатие posting list, код-ревью, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: распределённые транзакции](../13-distributed-transactions/overview.ru.md)
- [Следующий модуль: игрушечная база данных](../15-toy-database/overview.ru.md)
- [B-деревья](../02-btree/overview.ru.md)
- [LSM-деревья](../03-lsm/overview.ru.md)
- [Колоночное хранение](../10-columnar-storage/overview.ru.md)
- [Оптимизатор и соединения](../09-joins-and-optimizer/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [SQL](../../../sql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
