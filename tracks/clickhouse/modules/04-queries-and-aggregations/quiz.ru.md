---
title: "Квиз: запросы и агрегации"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Квиз: запросы и агрегации

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как посчитать число покупок и всех событий одним запросом?

a) `countIf(event = 'buy'), count()`
b) двумя запросами с `WHERE` / two queries with `WHERE`
c) `count(event = 'buy'), count()`

<details><summary>Ответ</summary>

**a.** `count(условие)` посчитал бы все строки с непустым результатом условия, то есть все.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```sql
SELECT sumIf(number, number % 2 = 0) AS a, countIf(number > 2) AS b FROM numbers(5);
```

<details><summary>Ответ</summary>

`6` и `2`: чётные 0 + 2 + 4, а больше двух — числа 3 и 4.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `argMax(name, score)`?

a) наибольшее имя / the largest name
b) имя из строки с наибольшим `score` / the name from the row with the largest `score`
c) наибольший `score` / the largest `score`

<details><summary>Ответ</summary>

**b.** Первый аргумент — что вернуть, второй — по чему выбирать.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выведет код?

```sql
SELECT count(), count(x), avg(x) FROM values('x Nullable(UInt8)', 2, NULL, 4);
```

<details><summary>Ответ</summary>

`3`, `2`, `3`: `count()` считает строки, остальные пропускают `NULL`.

→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какие функции приближённые? Выбери все.

a) `uniq`
b) `uniqExact`
c) `quantile`
d) `quantileExact`

<details><summary>Ответ</summary>

**a, c.** Функции с `Exact` считают точно и требуют больше памяти.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди проблему: уникальных пользователей за месяц считают как сумму дневных `uniqExact`.

<details><summary>Ответ</summary>

Пользователи, заходившие в разные дни, посчитаны несколько раз. Нужно считать по исходным строкам или объединять `uniqState` через `uniqMerge`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что добавит `ORDER BY day WITH FILL`?

a) пропущенные даты со значениями по умолчанию / missing dates with default values
b) значения `NULL` вместо нулей / `NULL` instead of zeros
c) итоговую строку / a totals row

<details><summary>Ответ</summary>

**a.** Недостающие ключи сортировки появляются, прочие колонки получают значения по умолчанию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт `lag(x)` для первой строки окна, если `x UInt32`?

a) `NULL`
b) `0`
c) ошибку / an error

<details><summary>Ответ</summary>

**b.** Значение по умолчанию типа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `uniqMerge` двух состояний не равен сумме двух `uniq`?

<details><summary>Ответ</summary>

Состояния хранят сведения о самих значениях, и общие значения учитываются один раз; готовые числа этой информации уже не содержат.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: дашборд за запрос считает уникальных пользователей по 5 миллиардам строк и падает по памяти. Что предложишь?

<details><summary>Ключевые пункты ответа</summary>

- Заменить `uniqExact` на `uniqCombined` или `uniq`, согласовав погрешность.
- Предагрегировать `uniqState` по дням в [материализованном представлении](../06-materialized-views-and-projections/overview.ru.md).
- Сузить чтение фильтром по ключу и партициям.
- Если нужна точность — разрешить сброс на диск и посчитать в фоне, а не по клику.

→ [Экспертная теория](expert.ru.md)

</details>
