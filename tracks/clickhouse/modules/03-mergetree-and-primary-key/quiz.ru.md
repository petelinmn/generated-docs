---
title: "Квиз: mergeTree и первичный ключ"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Квиз: mergeTree и первичный ключ

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько строк в грануле по умолчанию?

a) 1024
b) 8192
c) 65 536

<details><summary>Ответ</summary>

**b.** `index_granularity = 8192`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что происходит с частью после записи?

a) в неё дописываются строки / rows are appended to it
b) она не меняется, но может быть слита в новую / it never changes but may be merged into a new one
c) она пересортировывается по запросам / it is re-sorted by queries

<details><summary>Ответ</summary>

**b.** Части неизменяемы.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Таблица с `ORDER BY (country, user_id)`. Какой фильтр использует префикс ключа?

a) `country = 'NO'`
b) `user_id = 7`
c) `ts > now()`

<details><summary>Ответ</summary>

**a.** `user_id` — вторая колонка (поможет слабее), `ts` в ключе нет.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Сколько активных частей покажет код?

```sql
CREATE TABLE q (d Date) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
INSERT INTO q VALUES ('2026-01-01'), ('2026-02-01'), ('2026-02-02');
OPTIMIZE TABLE q FINAL;
SELECT count() FROM system.parts WHERE database = currentDatabase() AND table = 'q' AND active;
```

<details><summary>Ответ</summary>

`2`: слияния не пересекают партиции, поэтому остаётся по части на месяц.

→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какой порядок ключа лучше, если фильтруют и по `site` (5 значений), и по `user_id` (миллионы)?

a) `(user_id, site)`
b) `(site, user_id)`
c) без разницы / no difference

<details><summary>Ответ</summary>

**b.** Колонка с малым числом значений впереди сохраняет пользу индекса и для второй.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что верно про партиции? Выбери все.

a) их можно быстро удалить целиком / a whole one can be dropped quickly
b) чем их больше, тем быстрее запросы / the more of them, the faster the queries
c) части разных партиций не сливаются / parts of different partitions are not merged

<details><summary>Ответ</summary>

**a, c.** Множество партиций означает множество мелких частей и замедляет работу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: `PARTITION BY user_id` на таблице с миллионом пользователей.

<details><summary>Ответ</summary>

Будет миллион наборов частей: вставки упираются в `max_partitions_per_insert_block`, части не сливаются. `user_id` место в `ORDER BY`, а партиционировать — по месяцу или никак.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 В `SummingMergeTree` после двух вставок `SELECT` вернул две строки с одним ключом. Это ошибка?

<details><summary>Ответ</summary>

Нет: суммирование происходит при слиянии, которое ещё не случилось. Запрашивать нужно с `sum` и `GROUP BY`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Какие изменения ключа разрешает `ALTER TABLE … MODIFY ORDER BY`?

a) любые / any
b) переставить колонки / reordering columns
c) дописать в конец колонки, добавленные тем же `ALTER` / appending columns added in the same `ALTER`

<details><summary>Ответ</summary>

**c.** Существующие части уже отсортированы, переставить колонки без переписывания нельзя.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: таблица событий `ORDER BY event_id` (UUID). Дашборд фильтрует по `tenant_id` и времени и тормозит. Что делать?

<details><summary>Ключевые пункты ответа</summary>

- Подтвердить `EXPLAIN indexes = 1`: читаются все гранулы.
- Новая таблица `ORDER BY (tenant_id, ts)`, возможно с партиционированием по месяцу.
- Перенести данные `INSERT … SELECT`, направить туда запись, поменять имена `EXCHANGE TABLES`.
- Поиск по `event_id`, если нужен, — проекцией или индексом пропуска.
- Сравнить прочитанные строки и время до и после.

→ [Экспертная теория](expert.ru.md)

</details>
