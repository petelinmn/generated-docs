---
title: "Продуктовая аналитика: экспертная теория"
lang: ru
track: clickhouse
kind: recipe
doc: expert
slug: product-analytics
part: 2
tags: [clickhouse, product-analytics, funnel, retention, hyperloglog]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Продуктовая аналитика: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md); [10 · Производительность запросов](../../modules/10-query-performance/overview.ru.md) · **Время:** ~1,5 ч

Масштаб, пограничные случаи и альтернативы. Запросы выполнены на ClickHouse 26.8 на данных из [базовой теории](basics.ru.md#данные):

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

## Справочник функций

| Функция | Что считает | Замечания |
|---|---|---|
| `uniqExact(x)` | точное число различных | память растёт с числом значений |
| `uniq(x)` | приближённо, адаптивная выборка | выборка не больше 65 536 хешей; ошибка — доли процента |
| `uniqCombined(x)`, `uniqCombined64(x)` | массив → хеш-таблица → HyperLogLog | меньше памяти, чем `uniq`; `64` — для более 2³² значений |
| `uniqHLL12(x)` | HyperLogLog, 2¹² ячеек | ошибка больше, чем у `uniq` (в [примере](advanced.ru.md#приближённые-уникальные) — 2,7%); документация советует `uniq` или `uniqCombined` |
| `windowFunnel(окно[, режимы])(время, у1, …)` | максимальный пройденный шаг цепочки | режимы `strict_deduplication`, `strict_order`, `strict_increase` |
| `retention(у1, у2, …)` | массив флагов: у1 и у1 вместе с уN | первое условие задаёт когорту |
| `sequenceMatch(шаблон)(время, у1, …)`, `sequenceCount` | есть ли / сколько раз последовательность | `(?N)`, `.`, `.*`, `(?t<=секунды)` |
| `groupBitmap(x)`, `groupBitmapAnd/Or` | точные множества пользователей в Roaring bitmap | пересечения аудиторий, сегменты |
| `-If`, `-State`, `-Merge` | комбинаторы: условие, промежуточное состояние, объединение | работают с любой агрегатной функцией |

## Внутреннее устройство

- **`uniq`** хранит выборку хешей значений — не больше 65 536. Когда выборка переполняется, функция оставляет только хеши, делящиеся на растущую степень двойки, и при подсчёте умножает их число обратно. Пока различных значений мало, в выборке лежат все хеши, и результат практически точный — как DAU в [сводной таблице](advanced.ru.md#сводная-таблица-для-дашбордов).
- **`windowFunnel`** для каждого пользователя собирает события, подходящие под условия, сортирует их по времени и проходит по ним, запоминая для каждого шага время начала цепочки. Шаг засчитывается, если с начала цепочки прошло не больше окна.
- **Состояния** `-State` — сериализованное промежуточное значение агрегата. `AggregatingMergeTree` хранит их и объединяет при слияниях, поэтому поздние события того же дня просто добавляют ещё одно состояние, а итог остаётся верным.

## Подвохи

### 1. Сумма DAU — это не WAU

```sql
SELECT
    sum(dau) AS sum_of_dau,
    (SELECT uniqExact(user_id) FROM events WHERE toDate(ts) BETWEEN '2026-11-30' AND '2026-12-06') AS wau
FROM
(
    SELECT toDate(ts) AS day, uniqExact(user_id) AS dau
    FROM events
    WHERE day BETWEEN '2026-11-30' AND '2026-12-06'
    GROUP BY day
);
```

```text
┌─sum_of_dau─┬─wau─┐
│       1930 │ 881 │
└────────────┴─────┘
```

**Почему:** один человек, активный пять дней из семи, входит в сумму DAU пять раз, а в WAU — один. Уникальные значения не складываются — их объединяют: заново по сырым данным или через `uniqMerge` из состояний.

### 2. Когорта задаётся первым условием `retention`

```sql
SELECT sum(r[1]) AS base, sum(r[2]) AS active_next_day
FROM
(
    SELECT user_id, retention(event = 'signup', toDate(ts) = '2026-11-24') AS r
    FROM events
    GROUP BY user_id
);
```

```text
┌─base─┬─active_next_day─┐
│ 1000 │             216 │
└──────┴─────────────────┘
```

**Почему:** в первом условии нет даты регистрации, поэтому «базой» стали все 1000 пользователей, а «вернувшимися на следующий день» — все, кто был активен 24 ноября, включая зарегистрировавшихся в этот день. Отсюда 216 вместо 73 из [правильного запроса](basics.ru.md#удержание). Первое условие должно описывать когорту целиком: событие **и** дату.

### 3. Одинаковое время и окно в воронке

```sql
CREATE TABLE funnel_demo (user_id UInt32, ts DateTime('UTC'), event String) ENGINE = Memory;
INSERT INTO funnel_demo VALUES
    (1, '2026-12-01 10:00:00', 'view_item'), (1, '2026-12-01 10:00:00', 'add_to_cart'),
    (2, '2026-12-01 10:00:00', 'view_item'), (2, '2026-12-01 12:00:00', 'add_to_cart');

SELECT
    user_id,
    windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart') AS default_mode,
    windowFunnel(3600, 'strict_increase')(ts, event = 'view_item', event = 'add_to_cart') AS strict_increase
FROM funnel_demo
GROUP BY user_id
ORDER BY user_id;
```

```text
┌─user_id─┬─default_mode─┬─strict_increase─┐
│       1 │            2 │               1 │
│       2 │            1 │               1 │
└─────────┴──────────────┴─────────────────┘
```

**Почему:** у пользователя 1 оба события в одну секунду. По умолчанию шаг засчитан, хотя порядок внутри секунды неизвестен; `strict_increase` требует, чтобы время строго росло. У пользователя 2 корзина через два часа после просмотра — за пределами окна в час, поэтому он остался на шаге 1. Окно считается от **первого** шага цепочки, а не между соседними шагами.

### 4. Анонимные пользователи и вход в аккаунт

До входа события пишутся с идентификатором устройства, после — с `user_id`. Если не связать их, один человек считается дважды, а воронка «просмотр → покупка» рвётся на входе. Обычное решение — таблица соответствий `device_id → user_id` на `ReplacingMergeTree` и словарь поверх неё: в запросах идентификатор приводят через `dictGetOrDefault` ([07 · JOIN и словари](../../modules/07-joins-and-dictionaries/overview.ru.md)).

### 5. Ключ сортировки и запросы «по пользователю»

`ORDER BY (event, ts)` хорош для отчётов по типам событий, но лента событий одного пользователя читает всю таблицу. Если нужны оба вида запросов, добавляют проекцию с сортировкой по `user_id` ([06 · Материализованные представления и проекции](../../modules/06-materialized-views-and-projections/overview.ru.md)) или ставят `user_id` в ключ после типа события.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| Свои запросы в ClickHouse | гибкость, сырые события под рукой, дёшево на больших объёмах | дашборды, когорты и воронки нужно строить самим |
| PostHog (хранит события в ClickHouse) | готовые воронки, удержание, записи сессий | меньше контроля над схемой |
| Amplitude, Mixpanel | готовый продукт, удобные отчёты | стоимость растёт с объёмом событий, данные у вендора |
| BigQuery, Snowflake | SQL, интеграция с хранилищем данных | задержка и стоимость интерактивных запросов выше |

## Вопросы с собеседований

<details><summary>1. Как посчитать WAU, если есть таблица DAU?</summary>

Никак, если хранятся только числа: уникальные не складываются. Нужны сырые события или состояния `uniqState` по дням, которые объединяет `uniqMerge`.

</details>

<details><summary>2. Чем `uniq` отличается от `uniqExact`?</summary>

`uniqExact` хранит все значения и точен; `uniq` хранит выборку не больше 65 536 хешей, поэтому память ограничена, а на больших множествах ошибка — доли процента.

</details>

<details><summary>3. Как построить воронку без JOIN?</summary>

`windowFunnel(окно)(ts, условие1, …)` по `GROUP BY user_id` даёт максимальный пройденный шаг; затем `countIf(level >= N)` для каждого шага.

</details>

<details><summary>4. Что значит окно в `windowFunnel` и от чего оно отсчитывается?</summary>

Максимальное время в секундах от первого шага цепочки до последнего засчитанного. Шаг позже окна не засчитывается.

</details>

<details><summary>5. Ловушка: удержание дня 1 — 100%. Что не так?</summary>

Скорее всего, первое условие `retention` не ограничивает когорту датой, и «вернувшимися» считаются все активные в нужный день, включая только что зарегистрированных.

</details>

<details><summary>6. Как посчитать сессии, если клиент их не размечает?</summary>

Оконные функции: `lagInFrame(ts)` по пользователю, флаг «пауза больше 30 минут», накопительная `sum` флагов — номер сессии.

</details>

<details><summary>7. Как сделать быстрый дашборд DAU по платформам?</summary>

Материализованное представление в `AggregatingMergeTree` с `uniqState(user_id)` по дню и платформе; дашборд читает `uniqMerge` с нужной группировкой.

</details>

<details><summary>8. Что делать с событиями, пришедшими с опозданием на день?</summary>

Хранить состояния, а не готовые числа: позднее событие добавит своё состояние в нужный день, и `-Merge` учтёт его. Готовые числа пришлось бы пересчитывать.

</details>

<details><summary>9. Как связать анонимные события с пользователем после входа?</summary>

Таблица соответствий `device_id → user_id` (`ReplacingMergeTree`) и словарь; в запросах идентификатор нормализуют через `dictGetOrDefault`.

</details>

<details><summary>10. Как найти пользователей, которые положили товар в корзину и купили в течение 10 минут?</summary>

`sequenceMatch('(?1)(?t<=600)(?2)')(ts, event = 'add_to_cart', event = 'purchase')` по `GROUP BY user_id`.

</details>

<details><summary>11. Почему в воронке события в одну секунду дают неожиданный результат?</summary>

По умолчанию `windowFunnel` засчитывает шаги с одинаковым временем, хотя их порядок неизвестен. `strict_increase` требует строго растущего времени.

</details>

<details><summary>12. Когда считать продуктовую аналитику самим, а когда взять готовый продукт?</summary>

Самим — когда событий много, нужны нестандартные метрики и соединение с другими данными. Готовый продукт — когда важнее скорость появления отчётов, чем контроль и стоимость.

</details>

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [06 · Материализованные представления и проекции](../../modules/06-materialized-views-and-projections/overview.ru.md); [07 · JOIN и словари](../../modules/07-joins-and-dictionaries/overview.ru.md); [10 · Производительность запросов](../../modules/10-query-performance/overview.ru.md).

## Источники

- [Parametric aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions)
- [uniq](https://clickhouse.com/docs/sql-reference/aggregate-functions/reference/uniq)
- [uniqCombined](https://clickhouse.com/docs/sql-reference/aggregate-functions/reference/uniqcombined)
- [Aggregate function combinators](https://clickhouse.com/docs/sql-reference/aggregate-functions/combinators)
- [groupBitmap](https://clickhouse.com/docs/sql-reference/aggregate-functions/reference/groupbitmap)
