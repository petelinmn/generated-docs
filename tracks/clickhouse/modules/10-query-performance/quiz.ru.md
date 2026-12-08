---
title: "Квиз: производительность запросов"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Квиз: производительность запросов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где посмотреть, сколько байт прочитал выполненный запрос?

a) `system.parts`
b) `system.query_log`
c) `EXPLAIN`

<details><summary>Ответ</summary>

**b.** `EXPLAIN` не выполняет запрос, а `system.parts` описывает части.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код (гранула — 8192 строки)?

```sql
CREATE TABLE q (id UInt64, flag UInt8, INDEX flag_mm flag TYPE minmax GRANULARITY 1)
ENGINE = MergeTree ORDER BY id;
INSERT INTO q SELECT number, number < 8192 FROM numbers(1000000);
SELECT sum(rows) AS rows_to_read FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM q WHERE flag = 1);
```

<details><summary>Ответ</summary>

`8192`: все строки с `flag = 1` лежат в первой грануле, и `minmax` отсеивает остальные.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `PREWHERE`?

a) фильтрует после агрегации / filters after aggregation
b) читает колонки условия первыми / reads condition columns first
c) строит индекс / builds an index

<details><summary>Ответ</summary>

**b.** После агрегации фильтрует `HAVING`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой индекс подходит для поиска `request_id = …` по случайным значениям?

a) `minmax`
b) `set(100)`
c) `bloom_filter`

<details><summary>Ответ</summary>

**c.** Минимум и максимум случайных значений покрывают всё, а в блоке их больше 100.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что нужно после `ADD INDEX` для старых данных?

a) `OPTIMIZE`
b) `MATERIALIZE INDEX`
c) ничего / nothing

<details><summary>Ответ</summary>

**b.** Иначе индекс есть только у новых и заново слитых частей.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какие меры уменьшают память `GROUP BY`? (несколько)

a) меньше ключей группировки / fewer grouping keys
b) сброс на диск / spilling to disk
c) `uniq` вместо `uniqExact` / `uniq` instead of `uniqExact`
d) больше потоков / more threads

<details><summary>Ответ</summary>

**a, b, c.** Больше потоков обычно увеличивает память: у каждого своя хеш-таблица.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: `ORDER BY (service, ts)`, дашборд фильтрует только по `ts` за последний час.

<details><summary>Ответ</summary>

Фильтр не по префиксу ключа: отсев по `ts` слаб, особенно при многих сервисах. Помогут партиция по времени, проекция `ORDER BY ts` или пересмотр ключа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Добавили `set(100)` на `country`, быстрее не стало. Почему?

<details><summary>Ответ</summary>

Страны перемешаны, и искомая встречается почти в каждом блоке — отсеивать нечего. Нужен другой порядок (ключ, проекция).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Запрос быстрый в первый раз после изменения и «ещё быстрее» во второй. Как честно сравнить два варианта?

<details><summary>Ответ</summary>

Выполнить несколько раз каждый, выключить кеш результатов и кеш условий, сравнивать `read_bytes` и память из `query_log`, а не только время; использовать `clickhouse-benchmark`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: поиск по `trace_id` в таблице логов (50 млрд строк, `ORDER BY (service, ts)`) занимает минуты. Что предложишь?

<details><summary>Ключевые пункты ответа</summary>

- Измерить: сколько гранул читается сейчас.
- `bloom_filter` по `trace_id`: значения одного трейса сгруппированы во времени, отсев будет хорошим.
- Или проекция / отдельная таблица `trace_id → (service, ts)` и запрос по диапазону.
- Ограничивать запрос по времени (партиции).
- Сравнить место, цену вставки и фактический отсев.

→ [Экспертная теория](expert.ru.md)

</details>
