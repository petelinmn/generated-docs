---
title: "Упражнения: продуктовая аналитика"
lang: ru
track: clickhouse
kind: recipe
doc: exercises
slug: product-analytics
part: 2
tags: [clickhouse, product-analytics]
status: draft
updated: 2026-12-10
---

# Упражнения: продуктовая аналитика

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются в `clickhouse-client` на сервере из [обзора трека](../../overview.ru.md), в отдельной базе. Подсказки и решения — под спойлерами.

Заготовка — таблица и две недели событий из [базовой теории](basics.ru.md#данные):

```sql
CREATE TABLE events
(
    ts       DateTime('UTC'),
    user_id  UInt32,
    event    LowCardinality(String),
    platform LowCardinality(String),
    revenue  Decimal(10, 2)
)
ENGINE = MergeTree
PARTITION BY toYYYYMM(ts)
ORDER BY (event, ts);

INSERT INTO events
SELECT
    toDateTime('2026-11-23 00:00:00', 'UTC') + toIntervalDay(day) + toIntervalSecond(user_id * 37 % 36000 + step * 60) AS ts,
    user_id,
    event,
    ['web', 'ios', 'android'][user_id % 3 + 1] AS platform,
    if(event = 'purchase', toDecimal64(10 + user_id % 50, 2), 0) AS revenue
FROM (SELECT number + 1 AS user_id, arrayJoin(range(14)) AS day FROM numbers(1000))
ARRAY JOIN
    ['signup', 'session_start', 'view_item', 'add_to_cart', 'checkout', 'purchase'] AS event,
    range(6) AS step
WHERE day >= user_id % 7
  AND (day = user_id % 7 OR cityHash64(user_id, day, 'active') % 100 < greatest(15, 60 - 5 * (day - user_id % 7)))
  AND multiIf(event = 'signup', day = user_id % 7,
              event IN ('session_start', 'view_item'), 1,
              event = 'add_to_cart', cityHash64(user_id, day) % 100 < 40,
              event = 'checkout', cityHash64(user_id, day) % 100 < 25,
              cityHash64(user_id, day) % 100 < 15);
```

## 1. Выручка по платформам

Для каждой платформы выведите число пользователей, число платящих и выручку.

<details><summary>Подсказка</summary>

`uniqExact`, `uniqExactIf` и `sum` с `GROUP BY platform`. См. [конверсию и выручку](basics.ru.md#конверсия-и-выручка).

</details>

<details><summary>Решение</summary>

```sql
SELECT
    platform,
    uniqExact(user_id) AS users,
    uniqExactIf(user_id, event = 'purchase') AS payers,
    sum(revenue) AS revenue
FROM events
GROUP BY platform
ORDER BY revenue DESC;
```

```text
┌─platform─┬─users─┬─payers─┬─revenue─┐
│ web      │   333 │    165 │    8163 │
│ ios      │   334 │    157 │    7587 │
│ android  │   333 │    155 │    7090 │
└──────────┴───────┴────────┴─────────┘
```

</details>

## 2. WAU по неделям

Посчитайте число активных пользователей за каждую неделю (неделя начинается в понедельник).

<details><summary>Подсказка</summary>

`toMonday(ts)` и `uniqExact`. Не складывайте DAU — см. [подвох](expert.ru.md#1-сумма-dau--это-не-wau).

</details>

<details><summary>Решение</summary>

```sql
SELECT toMonday(ts) AS week, uniqExact(user_id) AS wau
FROM events
GROUP BY week
ORDER BY week;
```

```text
┌───────week─┬──wau─┐
│ 2026-11-23 │ 1000 │
│ 2026-11-30 │  881 │
└────────────┴──────┘
```

</details>

## 3. Конверсия между шагами воронки

Для воронки «просмотр → корзина → оформление → покупка» с окном в час выведите, сколько пользователей дошли до каждого шага и какой процент от предыдущего шага это составляет.

<details><summary>Подсказка</summary>

`windowFunnel` по пользователю, затем `countIf(level >= N)` для каждого шага. См. [воронку](basics.ru.md#воронка).

</details>

<details><summary>Решение</summary>

```sql
SELECT
    countIf(level >= 1) AS viewed,
    countIf(level >= 2) AS carted,
    countIf(level >= 3) AS checked_out,
    countIf(level >= 4) AS purchased,
    round(100 * carted / viewed, 1) AS cart_pct,
    round(100 * checked_out / carted, 1) AS checkout_pct,
    round(100 * purchased / checked_out, 1) AS purchase_pct
FROM
(
    SELECT user_id,
           windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart', event = 'checkout', event = 'purchase') AS level
    FROM events
    GROUP BY user_id
);
```

```text
┌─viewed─┬─carted─┬─checked_out─┬─purchased─┬─cart_pct─┬─checkout_pct─┬─purchase_pct─┐
│   1000 │    869 │         682 │       477 │     86.9 │         78.5 │         69.9 │
└────────┴────────┴─────────────┴───────────┴──────────┴──────────────┴──────────────┘
```

</details>

## 4. Удержание третьего дня

Для когорты, зарегистрировавшейся 25 ноября, посчитайте долю пользователей, активных через три дня после регистрации.

<details><summary>Подсказка</summary>

`retention`, где первое условие — регистрация **в этот день**. См. [удержание](basics.ru.md#удержание) и [подвох с когортой](expert.ru.md#2-когорта-задаётся-первым-условием-retention).

</details>

<details><summary>Решение</summary>

```sql
SELECT sum(r[1]) AS cohort, sum(r[2]) AS day_3, round(100 * day_3 / cohort, 1) AS day_3_pct
FROM
(
    SELECT user_id,
           retention(event = 'signup' AND toDate(ts) = '2026-11-25', toDate(ts) = '2026-11-28') AS r
    FROM events
    GROUP BY user_id
);
```

```text
┌─cohort─┬─day_3─┬─day_3_pct─┐
│    143 │    66 │      46.2 │
└────────┴───────┴───────────┘
```

Ответ совпадает со строкой когорты 25 ноября в [таблице удержания](advanced.ru.md#когорты-удержания).

</details>

## 5. Брошенные корзины

Сколько пользователей хотя бы раз добавили товар в корзину, но ни разу ничего не купили? И сколько из них делали это три раза и больше?

<details><summary>Подсказка</summary>

Сгруппируйте по пользователю и посчитайте `countIf` по каждому событию; условие — в `HAVING` или во внешнем запросе.

</details>

<details><summary>Решение</summary>

```sql
SELECT count() AS abandoned, countIf(carts >= 3) AS abandoned_3_plus
FROM
(
    SELECT user_id, countIf(event = 'add_to_cart') AS carts, countIf(event = 'purchase') AS purchases
    FROM events
    GROUP BY user_id
    HAVING carts > 0 AND purchases = 0
);
```

```text
┌─abandoned─┬─abandoned_3_plus─┐
│       392 │               55 │
└───────────┴──────────────────┘
```

</details>
