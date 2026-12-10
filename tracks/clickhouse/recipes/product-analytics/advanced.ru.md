---
title: "Продуктовая аналитика: продвинутая теория"
lang: ru
track: clickhouse
kind: recipe
doc: advanced
slug: product-analytics
part: 2
tags: [clickhouse, product-analytics, cohort, sessionization, window-functions, materialized-view]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Продуктовая аналитика: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md); [06 · Материализованные представления и проекции](../../modules/06-materialized-views-and-projections/overview.ru.md) · **Время:** ~1,5 ч

Решение для продакшена: удержание по всем когортам, сессии через оконные функции, приближённые уникальные, сводная таблица для дашбордов, последовательности событий и разрезы воронки. Запросы выполнены на ClickHouse 26.8 на данных из [базовой теории](basics.ru.md#данные):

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

## Когорты удержания

Когорта — пользователи, зарегистрировавшиеся в один день. Таблица удержания показывает для каждой когорты долю вернувшихся на 1-й, 3-й и 7-й день. Без `JOIN`: для каждого пользователя за один проход находим дату регистрации и множество дней активности, затем переводим дни в смещения от регистрации:

```sql
SELECT
    cohort,
    count() AS users,
    round(100 * countIf(has(offsets, 1)) / users, 1) AS d1_pct,
    round(100 * countIf(has(offsets, 3)) / users, 1) AS d3_pct,
    round(100 * countIf(has(offsets, 7)) / users, 1) AS d7_pct
FROM
(
    SELECT
        user_id,
        minIf(toDate(ts), event = 'signup') AS cohort,
        arrayMap(d -> dateDiff('day', cohort, d), groupUniqArray(toDate(ts))) AS offsets
    FROM events
    GROUP BY user_id
)
GROUP BY cohort
ORDER BY cohort;
```

```text
┌─────cohort─┬─users─┬─d1_pct─┬─d3_pct─┬─d7_pct─┐
│ 2026-11-23 │   142 │   51.4 │   42.3 │   23.2 │
│ 2026-11-24 │   143 │   53.1 │   45.5 │   25.9 │
│ 2026-11-25 │   143 │   51.7 │   46.2 │   24.5 │
│ 2026-11-26 │   143 │   56.6 │   39.9 │   21.7 │
│ 2026-11-27 │   143 │   60.1 │   44.1 │   27.3 │
│ 2026-11-28 │   143 │   53.1 │   41.3 │   29.4 │
│ 2026-11-29 │   143 │   53.1 │   42.7 │   25.9 │
└────────────┴───────┴────────┴────────┴────────┘
```

Когорты одного размера удерживаются похоже: около половины возвращается на следующий день и около четверти — через неделю. На реальных данных такая таблица показывает, как изменение продукта повлияло на новых пользователей.

## Сессии

Событие не несёт номер сессии — его вычисляют: новая сессия начинается, если с предыдущего события пользователя прошло больше 30 минут. Оконные функции делают это за один проход:

```sql
SELECT count() AS sessions, round(avg(duration_s)) AS avg_s, max(duration_s) AS max_s
FROM
(
    SELECT user_id, session_n, dateDiff('second', min(ts), max(ts)) AS duration_s
    FROM
    (
        SELECT user_id, ts, sum(new_session) OVER (PARTITION BY user_id ORDER BY ts) AS session_n
        FROM
        (
            SELECT
                user_id,
                ts,
                if(dateDiff('second', lagInFrame(ts) OVER (PARTITION BY user_id ORDER BY ts), ts) > 1800, 1, 0) AS new_session
            FROM events
        )
    )
    GROUP BY user_id, session_n
);
```

```text
┌─sessions─┬─avg_s─┬─max_s─┐
│     4338 │   122 │   300 │
└──────────┴───────┴───────┘
```

`lagInFrame(ts)` возвращает время предыдущего события пользователя, для первого события — значение по умолчанию (1970 год), поэтому разница огромна и сессия начинается. Накопительная сумма флагов `new_session` даёт номер сессии. Здесь сессий 4338 — по одной на каждый день активности, как в данных.

## Приближённые уникальные

`uniqExact` хранит все значения и на сотнях миллионов пользователей требует гигабайты памяти. Приближённые функции хранят компактный «отпечаток» множества:

```sql
SELECT
    uniqExact(number % 3000000) AS exact,
    uniq(number % 3000000) AS uniq,
    uniqCombined(number % 3000000) AS combined,
    uniqHLL12(number % 3000000) AS hll12
FROM numbers(10000000);
```

```text
┌───exact─┬────uniq─┬─combined─┬───hll12─┐
│ 3000000 │ 3008683 │  3020008 │ 3080882 │ -- 3.08 million
└─────────┴─────────┴──────────┴─────────┘
```

Здесь ошибка `uniq` — 0,3%, `uniqCombined` — 0,7%, `uniqHLL12` — 2,7%. Для дашбордов обычно берут `uniq` или `uniqCombined`, для отчётов, которые сверяют с бухгалтерией, — `uniqExact`. Подпись `-- 3.08 million` добавляет сам `clickhouse-client` для больших чисел.

## Сводная таблица для дашбордов

DAU по платформам на дашборде не должен каждый раз читать все события. Материализованное представление складывает состояния `uniq` по дням:

```sql
CREATE TABLE dau
(
    day      Date,
    platform LowCardinality(String),
    users    AggregateFunction(uniq, UInt32)
)
ENGINE = AggregatingMergeTree
ORDER BY (platform, day);

CREATE MATERIALIZED VIEW dau_mv TO dau AS
SELECT toDate(ts) AS day, platform, uniqState(user_id) AS users
FROM events
GROUP BY day, platform;

INSERT INTO dau SELECT toDate(ts), platform, uniqState(user_id) FROM events GROUP BY 1, 2;

SELECT day, uniqMerge(users) AS dau
FROM dau
WHERE day >= '2026-11-30'
GROUP BY day
ORDER BY day;

SELECT uniqMerge(users) AS wau_nov30_dec6 FROM dau WHERE day BETWEEN '2026-11-30' AND '2026-12-06';
```

```text
┌────────day─┬─dau─┐
│ 2026-11-30 │ 397 │
│ 2026-12-01 │ 358 │
│ 2026-12-02 │ 327 │
│ 2026-12-03 │ 247 │
│ 2026-12-04 │ 230 │
│ 2026-12-05 │ 192 │
│ 2026-12-06 │ 179 │
└────────────┴─────┘
┌─wau_nov30_dec6─┐
│            881 │
└────────────────┘
```

Состояние `uniq` можно объединять: из дневных состояний по платформам получаются DAU по всем платформам и **правильный** WAU — уникальные за неделю, а не сумма дневных значений. На 1000 пользователях `uniq` совпал с точными значениями из [базовой теории](basics.ru.md#активные-пользователи): на малых множествах приближение не нужно.

## Последовательности

`sequenceMatch(шаблон)(время, условие1, условие2, …)` проверяет, есть ли у пользователя события в заданном порядке; в шаблоне можно ограничить время между шагами:

```sql
SELECT
    countIf(any_gap) AS cart_then_purchase,
    countIf(within_1m) AS within_1_min,
    countIf(within_2m) AS within_2_min
FROM
(
    SELECT
        user_id,
        sequenceMatch('(?1).*(?2)')(ts, event = 'add_to_cart', event = 'purchase') AS any_gap,
        sequenceMatch('(?1)(?t<=60)(?2)')(ts, event = 'add_to_cart', event = 'purchase') AS within_1m,
        sequenceMatch('(?1)(?t<=120)(?2)')(ts, event = 'add_to_cart', event = 'purchase') AS within_2m
    FROM events
    GROUP BY user_id
);
```

```text
┌─cart_then_purchase─┬─within_1_min─┬─within_2_min─┐
│                477 │            0 │          477 │
└────────────────────┴──────────────┴──────────────┘
```

В данных между корзиной и покупкой ровно 2 минуты (шаг `checkout` посередине), поэтому ограничение в минуту не выполняется ни у кого. События, не подходящие ни под одно условие (`checkout`), функция пропускает: `(?1)(?2)` означает «следующее из учитываемых событий». `sequenceCount` с тем же шаблоном считает, сколько раз последовательность повторилась.

## Разрезы воронки

```sql
SELECT
    platform,
    count() AS users,
    countIf(level >= 2) AS carted,
    countIf(level = 4) AS purchased,
    round(100 * purchased / users, 1) AS conversion_pct
FROM
(
    SELECT
        user_id,
        any(platform) AS platform,
        windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart', event = 'checkout', event = 'purchase') AS level
    FROM events
    GROUP BY user_id
)
GROUP BY platform
ORDER BY platform;
```

```text
┌─platform─┬─users─┬─carted─┬─purchased─┬─conversion_pct─┐
│ android  │   333 │    283 │       155 │           46.5 │
│ ios      │   334 │    295 │       157 │             47 │
│ web      │   333 │    291 │       165 │           49.5 │
└──────────┴───────┴────────┴───────────┴────────────────┘
```

`countIf(level >= N)` сразу даёт «дошли хотя бы до шага N». Разрез по платформе, стране или версии приложения — это поле в `GROUP BY` внешнего запроса.

## Частые ошибки

- ❌ Удержание через `JOIN` событий с регистрациями на больших данных → ✅ один проход: `minIf` для даты регистрации и `groupUniqArray` для дней.
- ❌ Номер сессии от клиента как единственный источник → ✅ вычислять сессии на сервере по паузе между событиями.
- ❌ `uniqExact` на дашбордах по миллиардам событий → ✅ `uniq`/`uniqCombined` и состояния в сводной таблице.
- ❌ Хранить в сводной таблице готовые числа DAU и складывать их в WAU → ✅ хранить состояния `uniqState` и объединять `uniqMerge`.
- ❌ Ждать, что материализованное представление посчитает старые данные → ✅ перенести их `INSERT ... SELECT`.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [04 · Запросы и агрегации](../../modules/04-queries-and-aggregations/overview.ru.md); [06 · Материализованные представления и проекции](../../modules/06-materialized-views-and-projections/overview.ru.md).

## Источники

- [windowFunnel](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions#windowfunnel)
- [retention](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions#retention)
- [sequenceMatch](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions#sequencematch)
- [uniq](https://clickhouse.com/docs/sql-reference/aggregate-functions/reference/uniq)
- [Window functions](https://clickhouse.com/docs/sql-reference/window-functions)
