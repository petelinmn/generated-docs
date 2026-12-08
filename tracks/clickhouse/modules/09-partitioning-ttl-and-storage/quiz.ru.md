---
title: "Квиз: партиции, TTL и хранение"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Квиз: партиции, TTL и хранение

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Главное назначение партиций в MergeTree?

a) ускорять любой запрос / speeding up any query
b) управлять данными крупными кусками / managing data in large chunks
c) обеспечивать уникальность / ensuring uniqueness

<details><summary>Ответ</summary>

**b.** Скорость запросов обеспечивает в первую очередь ключ сортировки.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```sql
CREATE TABLE q (d Date, note String TTL d + INTERVAL 1 DAY) ENGINE = MergeTree ORDER BY d;
INSERT INTO q VALUES ('2020-01-01', 'secret');
OPTIMIZE TABLE q FINAL;
SELECT count() AS rows, countIf(note = '') AS empty_notes FROM q;
```

<details><summary>Ответ</summary>

`1, 1`: TTL колонки очищает значение, но не удаляет строку.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какое партиционирование разумно для событий с хранением год?

a) `PARTITION BY user_id`
b) `PARTITION BY toYYYYMM(ts)`
c) `PARTITION BY ts`

<details><summary>Ответ</summary>

**b.** Около 12 партиций; остальные варианты дают огромное их число.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `DETACH PARTITION`?

a) удаляет безвозвратно / deletes for good
b) убирает из таблицы, оставляя на диске / removes from the table, keeping it on disk
c) переносит на другой сервер / moves to another server

<details><summary>Ответ</summary>

**b.** Партицию можно присоединить обратно командой `ATTACH`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что нужно для TTL с прореживанием?

a) `GROUP BY` — префикс первичного ключа / `GROUP BY` is a prefix of the primary key
b) движок `SummingMergeTree` / the `SummingMergeTree` engine
c) материализованное представление / a materialized view

<details><summary>Ответ</summary>

**a.** Прореживание работает и в обычном `MergeTree`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какие условия для `REPLACE PARTITION … FROM`? (несколько)

a) одинаковые колонки / the same columns
b) одинаковые ключи партиционирования и сортировки / the same partition and sorting keys
c) одинаковое число строк / the same number of rows

<details><summary>Ответ</summary>

**a, b.** Количество строк может быть любым.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: таблица логов `PARTITION BY (toDate(ts), service)`, 300 сервисов, хранение 2 года.

<details><summary>Ответ</summary>

Около 219 000 партиций: гора мелких частей и ошибки «too many parts». Достаточно партиции по месяцу, а `service` поставить в `ORDER BY`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему TTL не удалил строки сразу после наступления срока?

<details><summary>Ответ</summary>

TTL применяется при слияниях, а слияния по TTL запускаются не чаще, чем раз в `merge_with_ttl_timeout`. Нужна точность — фильтруй в запросе.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Диск заканчивается, а `system.parts` показывает мало данных. Где искать? (несколько)

a) `system.detached_parts`
b) снимки `FREEZE` в `shadow` / `FREEZE` snapshots in `shadow`
c) неактивные части / inactive parts
d) словари / dictionaries

<details><summary>Ответ</summary>

**a, b, c.** Словари живут в памяти; всё остальное занимает диск и не видно при фильтре `active`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: метрики 100 000 точек в секунду. Нужны: сырые 7 дней, по минутам — 90 дней, по часам — 3 года. Спроектируй хранение.

<details><summary>Ключевые пункты ответа</summary>

- Сырая таблица: партиция по дню, TTL 7 дней, `ttl_only_drop_parts = 1`.
- Две таблицы `AggregatingMergeTree`, заполняемые материализованными представлениями: минутная (TTL 90 дней) и часовая (TTL 3 года), партиции по месяцу.
- Для старых часовых — том `cold` или объектное хранилище с кешем.
- Отдельные таблицы надёжнее прореживающего TTL: они свежи сразу и не зависят от слияний.
- Мониторинг числа частей и места.

→ [Экспертная теория](expert.ru.md)

</details>
