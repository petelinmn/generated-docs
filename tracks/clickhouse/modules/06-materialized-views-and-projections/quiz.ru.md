---
title: "Квиз: материализованные представления и проекции"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Квиз: материализованные представления и проекции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Когда выполняется запрос инкрементального представления?

a) при каждом `SELECT`
b) при вставке в источник
c) раз в минуту

<details><summary>Ответ</summary>

**b.** Это триггер вставки. На каждый `SELECT` работает обычное представление, по расписанию — обновляемое.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```sql
CREATE TABLE s (v UInt8) ENGINE = MergeTree ORDER BY v;
CREATE TABLE t (v UInt8) ENGINE = MergeTree ORDER BY v;
INSERT INTO s VALUES (1), (2);
CREATE MATERIALIZED VIEW m TO t AS SELECT v FROM s;
INSERT INTO s VALUES (3);
SELECT count() FROM t;
```

<details><summary>Ответ</summary>

`1`: строки, вставленные до создания представления, не обработаны.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как читать приёмник `SummingMergeTree`?

a) `SELECT *`
b) `sum(...)` с `GROUP BY`
c) `count()`

<details><summary>Ответ</summary>

**b.** Слияние могло ещё не объединить строки с одним ключом.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой функцией записывают уникальных в приёмник?

a) `uniq`
b) `uniqState`
c) `uniqMerge`

<details><summary>Ответ</summary>

**b.** `uniqState` пишет состояние, `uniqMerge` читает; `uniq` дал бы число, которое нельзя объединить.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что запускает представление `FROM orders LEFT JOIN customers`? 

a) вставка в любую из двух
b) только вставка в `orders`
c) только вставка в `customers`

<details><summary>Ответ</summary>

**b.** Срабатывает левая (первая) таблица запроса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что нужно после `ADD PROJECTION`, чтобы она работала на старых данных?

a) ничего
b) `MATERIALIZE PROJECTION`
c) перезапуск сервера

<details><summary>Ответ</summary>

**b.** Без этого проекция строится только для новых частей.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: приёмник `SummingMergeTree ORDER BY day`, а представление группирует по `day, city`.

<details><summary>Ответ</summary>

При слиянии строки с одной датой и разными городами сложатся в одну, а город станет произвольным. `ORDER BY` приёмника должен включать все измерения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Вставка вернула ошибку из-за представления. Пусто ли в источнике?

a) да, всё отменено
b) не обязательно
c) да, если таблица `MergeTree`

<details><summary>Ответ</summary>

**b.** Источник и приёмник не объединены транзакцией: строки могли уже записаться.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему агрегат в представлении расходится с источником после исправления данных?

<details><summary>Ответ</summary>

Мутации и удаления не вызывают представление: оно реагирует только на вставки. Приёмник нужно исправить или пересобрать.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: дашборд по 2 млрд событий показывает просмотры и уникальных по дням и странам. Спроектируй ускорение.

<details><summary>Ключевые пункты ответа</summary>

- Приёмник `AggregatingMergeTree` с `ORDER BY (country, day)`, `SimpleAggregateFunction(sum)` и `AggregateFunction(uniq)`.
- Представление `TO` этот приёмник; история — с границей по времени.
- Дашборд читает приёмник с `sum` и `uniqMerge`.
- Продумать исправления и повторы (дедупликация, пересборка партиции).
- Сверять агрегат с источником выборочно.

→ [Экспертная теория](expert.ru.md)

</details>
