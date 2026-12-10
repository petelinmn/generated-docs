---
title: "Продуктовая аналитика: базовая теория"
lang: ru
track: clickhouse
kind: recipe
doc: basics
slug: product-analytics
part: 2
tags: [clickhouse, product-analytics, funnel, retention, dau]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Продуктовая аналитика: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Запросы и агрегации](../../modules/04-queries-and-aggregations/overview.ru.md) · **Время:** ~45 мин

Минимальное рабочее решение: таблица событий, активные пользователи по дням, воронка, удержание и конверсия в покупку. Все запросы выполнены в `clickhouse-client` на ClickHouse 26.8 (контейнер из [обзора трека](../../overview.ru.md)) в отдельной базе.

## Таблица событий

Продуктовая аналитика строится на потоке событий: кто, что и когда сделал.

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
```

- **`ORDER BY (event, ts)`** — большинство отчётов начинаются с типа события и интервала: «покупки за неделю», «регистрации вчера».
- **`PARTITION BY toYYYYMM(ts)`** — партиция на месяц: событий меньше, чем логов, а хранят их годами.
- **`LowCardinality`** для названия события и платформы — их десятки, а не миллионы.

## Данные

Две недели жизни продукта: 1000 пользователей регистрируются в течение первой недели, часть возвращается в следующие дни. В день активности пользователь открывает приложение и смотрит товар; часть добавляет его в корзину, оформляет заказ и платит. Решения «вернулся ли» и «дошёл ли до шага» принимает детерминированный хеш `cityHash64`, поэтому данные одинаковы при каждом запуске:

```sql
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

SELECT event, count() AS events, uniqExact(user_id) AS users
FROM events
GROUP BY event
ORDER BY events DESC, event;
```

```text
┌─event─────────┬─events─┬─users─┐
│ session_start │   4338 │  1000 │
│ view_item     │   4338 │  1000 │
│ add_to_cart   │   1758 │   869 │
│ checkout      │   1074 │   682 │
│ signup        │   1000 │  1000 │
│ purchase      │    645 │   477 │
└───────────────┴────────┴───────┘
```

`count()` — сколько раз событие произошло, `uniqExact(user_id)` — сколько разных пользователей его совершили. Это разные вопросы: 645 покупок сделали 477 человек.

## Активные пользователи

DAU (daily active users) — число уникальных пользователей за день:

```sql
SELECT toDate(ts) AS day, uniqExact(user_id) AS dau
FROM events
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─dau─┐
│ 2026-11-23 │ 142 │
│ 2026-11-24 │ 216 │
│ 2026-11-25 │ 305 │
│ 2026-11-26 │ 354 │
│ 2026-11-27 │ 414 │
│ 2026-11-28 │ 466 │
│ 2026-11-29 │ 511 │
│ 2026-11-30 │ 397 │
│ 2026-12-01 │ 358 │
│ 2026-12-02 │ 327 │
│ 2026-12-03 │ 247 │
│ 2026-12-04 │ 230 │
│ 2026-12-05 │ 192 │
│ 2026-12-06 │ 179 │
└────────────┴─────┘
```

Первую неделю аудитория растёт за счёт регистраций, затем убывает: вернувшихся пользователей становится меньше с каждым днём. Так же считают WAU и MAU — по `toMonday(ts)` и `toStartOfMonth(ts)`.

## Воронка

Воронка отвечает на вопрос: сколько пользователей прошли шаги по порядку. Функция `windowFunnel(окно)` для каждого пользователя находит самую длинную цепочку шагов в заданном порядке, уложившуюся в окно (в секундах):

```sql
SELECT level, count() AS users
FROM
(
    SELECT
        user_id,
        windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart', event = 'checkout', event = 'purchase') AS level
    FROM events
    GROUP BY user_id
)
GROUP BY level
ORDER BY level;
```

```text
┌─level─┬─users─┐
│     1 │   131 │
│     2 │   187 │
│     3 │   205 │
│     4 │   477 │
└───────┴───────┘
```

`level` — номер последнего пройденного шага. Чтобы получить классическую воронку «сколько дошли хотя бы до шага N», числа суммируют с конца: до покупки дошли 477, до оформления — 477 + 205 = 682 и так далее.

## Удержание

Удержание (retention): какая доля пользователей возвращается через N дней после регистрации. Функция `retention(условие1, условие2, …)` возвращает для пользователя массив: первое условие выполнено, и для каждого следующего — выполнено ли оно вместе с первым:

```sql
SELECT
    sum(r[1]) AS signed_up,
    sum(r[2]) AS day_1,
    sum(r[3]) AS day_7,
    round(100 * day_1 / signed_up, 1) AS day_1_pct,
    round(100 * day_7 / signed_up, 1) AS day_7_pct
FROM
(
    SELECT
        user_id,
        retention(
            event = 'signup' AND toDate(ts) = '2026-11-23',
            toDate(ts) = '2026-11-24',
            toDate(ts) = '2026-11-30') AS r
    FROM events
    GROUP BY user_id
);
```

```text
┌─signed_up─┬─day_1─┬─day_7─┬─day_1_pct─┬─day_7_pct─┐
│       142 │    73 │    33 │      51.4 │      23.2 │
└───────────┴───────┴───────┴───────────┴───────────┘
```

Это удержание одной когорты — зарегистрировавшихся 23 ноября. Таблица по всем когортам сразу разобрана в [продвинутой теории](advanced.ru.md#когорты-удержания).

## Конверсия и выручка

```sql
SELECT
    uniqExact(user_id) AS users,
    uniqExactIf(user_id, event = 'purchase') AS payers,
    round(100 * payers / users, 1) AS conversion_pct,
    sum(revenue) AS revenue,
    round(revenue / users, 2) AS arpu,
    round(revenue / payers, 2) AS arppu
FROM events;
```

```text
┌─users─┬─payers─┬─conversion_pct─┬─revenue─┬──arpu─┬─arppu─┐
│  1000 │    477 │           47.7 │   22840 │ 22.84 │ 47.88 │
└───────┴────────┴────────────────┴─────────┴───────┴───────┘
```

Комбинатор `-If` превращает любую агрегатную функцию в условную: `uniqExactIf`, `sumIf`, `countIf`. ARPU — выручка на пользователя, ARPPU — на платящего.

## Частые ошибки

- ❌ `count()` вместо `uniqExact(user_id)` для «сколько пользователей» → ✅ события и пользователи — разные метрики.
- ❌ Воронка через `JOIN` таблицы событий самой с собой → ✅ `windowFunnel` за один проход.
- ❌ Удержание как отношение DAU разных дней → ✅ удержание считается по когорте: те же пользователи.
- ❌ Сумма DAU за неделю как WAU → ✅ `uniqExact` за неделю: один человек активен в несколько дней ([экспертная теория](expert.ru.md#1-сумма-dau--это-не-wau)).
- ❌ Деньги во `Float64` → ✅ `Decimal`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — когорты, сессии, приближённые уникальные, сводные таблицы, последовательности.
- [04 · Запросы и агрегации](../../modules/04-queries-and-aggregations/overview.ru.md); [06 · Материализованные представления и проекции](../../modules/06-materialized-views-and-projections/overview.ru.md).
- Рядом: [аналитика логов](../log-analytics/overview.ru.md).
