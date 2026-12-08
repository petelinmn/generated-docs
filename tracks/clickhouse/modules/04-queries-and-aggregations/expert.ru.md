---
title: "Запросы и агрегации: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Запросы и агрегации: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Каждый поток строит свою [хеш-таблицу](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md) «ключ → состояния агрегатов», затем таблицы объединяются. Поэтому всякая агрегатная функция умеет три вещи: добавить строку в состояние, слить два состояния и получить из состояния результат. Комбинаторы `State` и `Merge` открывают это наружу и лежат в основе предагрегации.

```sql
SELECT uniqMerge(part) AS merged_states,
       sum(finalizeAggregation(part)) AS added_counts
FROM
(
    SELECT uniqState(number) AS part FROM numbers(0, 600)
    UNION ALL
    SELECT uniqState(number) AS part FROM numbers(400, 600)
);
```

```text
┌─merged_states─┬─added_counts─┐
│          1000 │         1200 │
└───────────────┴──────────────┘
```

Состояния объединяются без повторного счёта общих значений: из диапазонов 0–599 и 400–999 получилось 1000. Просто сложить два готовых числа различных значений было бы ошибкой.

Когда ключ группировки совпадает с префиксом ключа сортировки, агрегацию можно вести потоково с малой памятью (`optimize_aggregation_in_order`). Если памяти не хватает, `max_bytes_before_external_group_by` позволяет сбрасывать промежуточные данные на диск.

## Справочник

### Агрегатные функции по задачам

| Задача | Функции |
|---|---|
| Базовые | `count`, `sum`, `min`, `max`, `avg`, `avgWeighted`, `any`, `anyLast` |
| Из лучшей строки | `argMin`, `argMax` |
| Различные | `uniq`, `uniqExact`, `uniqCombined`, `uniqHLL12`, `uniqTheta` |
| Распределение | `quantile*`, `median`, `stddevPop`, `varPop`, `histogram` |
| Сбор | `groupArray`, `groupUniqArray`, `groupArraySorted`, `groupBitmap` |
| Частые | `topK`, `topKWeighted` |
| Последовательности событий | `windowFunnel`, `retention`, `sequenceMatch`, `sequenceCount` |
| Карты | `sumMap`, `minMap`, `maxMap` |

### Расширения SELECT

| Конструкция | Назначение |
|---|---|
| `PREWHERE` | фильтр до чтения остальных колонок |
| `GROUP BY ALL`, `ORDER BY ALL` | все подходящие колонки |
| `WITH TOTALS`, `ROLLUP`, `CUBE`, `GROUPING SETS` | итоги |
| `QUALIFY` | фильтр по окну |
| `ORDER BY … WITH FILL` | заполнение пропусков |
| `LIMIT n BY …`, `LIMIT n WITH TIES` | топ по группам, равные значения |
| `ARRAY JOIN` | массив в строки |
| `SAMPLE` | чтение доли данных (нужен `SAMPLE BY`) |
| `FINAL` | слить строки на лету |
| `SETTINGS …` | настройки одного запроса |

## Подвохи

### NULL пропускается агрегатами

```sql
SELECT count() AS rows, count(x) AS not_null, sum(x) AS sum, avg(x) AS avg,
       uniqExact(x) AS distinct_values, arraySort(groupArray(x)) AS collected
FROM values('x Nullable(UInt8)', 1, NULL, 3);
```

```text
┌─rows─┬─not_null─┬─sum─┬─avg─┬─distinct_values─┬─collected─┐
│    3 │        2 │   4 │   2 │               2 │ [1,3]     │
└──────┴──────────┴─────┴─────┴─────────────────┴───────────┘
```

`count()` считает строки, остальные функции — только значения. Среднее равно 2, а не 1.33.

### lag на первой строке даёт не NULL

```sql
SELECT number AS value,
       lag(number) OVER (ORDER BY number) AS previous,
       lag(toNullable(number)) OVER (ORDER BY number) AS previous_or_null
FROM numbers(1, 3)
ORDER BY value;
```

```text
┌─value─┬─previous─┬─previous_or_null─┐
│     1 │        0 │             ᴺᵁᴸᴸ │
│     2 │        1 │                1 │
│     3 │        2 │                2 │
└───────┴──────────┴──────────────────┘
```

Вне окна возвращается значение по умолчанию типа. Чтобы отличить «нет предыдущей строки», сделай аргумент `Nullable` или передай третьим аргументом своё значение.

### Среднее средних неверно

```sql
SELECT avg(average) AS average_of_averages,
       sum(total) / sum(items) AS real_average
FROM values('average Float64, total UInt32, items UInt32', (10, 10, 1), (20, 180, 9));
```

```text
┌─average_of_averages─┬─real_average─┐
│                  15 │           19 │
└─────────────────────┴──────────────┘
```

Группы разного размера нельзя усреднять поровну. Храни сумму и количество или состояние `avgState`.

### Порог после агрегации — это HAVING

```sql
SELECT number % 3 AS g, count() AS c
FROM numbers(10)
WHERE number > 0
GROUP BY g
HAVING c > 2
ORDER BY g;
```

```text
┌─g─┬─c─┐
│ 0 │ 3 │
│ 1 │ 3 │
│ 2 │ 3 │
└───┴───┘
```

`WHERE` фильтрует строки до группировки, `HAVING` — группы после. Условие на агрегат в `WHERE` недопустимо.

## Компромиссы и альтернативы

- Точность против памяти: `uniqExact` растёт с числом значений, `uniq` ограничен.
- Массивы позволяют обойтись без соединений, но вся группа должна поместиться в память.
- Окна удобны, но сортируют данные; для топа по группам дешевле `LIMIT BY`.
- Частый тяжёлый отчёт лучше предагрегировать [материализованным представлением](../06-materialized-views-and-projections/overview.ru.md).

## Вопросы с собеседований

**1. Что такое комбинатор агрегатной функции?**

<details><summary>Ответ</summary>

Суффикс имени, меняющий поведение: `If`, `Array`, `Distinct`, `OrNull`, `State`, `Merge` и другие; их можно сочетать.

</details>

**2. Зачем нужны `State` и `Merge`?**

<details><summary>Ответ</summary>

Сохранить промежуточное состояние и объединить его позже — для предагрегации без потери точности.

</details>

**3. Почему нельзя сложить дневные уникальные, чтобы получить месячные?**

<details><summary>Ответ</summary>

Один пользователь встречается в разные дни; нужно объединять состояния `uniqState`.

</details>

**4. Что делает `argMax`?**

<details><summary>Ответ</summary>

Возвращает значение первого аргумента из строки с максимальным вторым.

</details>

**5. Чем `WHERE` отличается от `PREWHERE`?**

<details><summary>Ответ</summary>

`PREWHERE` применяется при чтении раньше, чем загружаются остальные колонки; ClickHouse обычно переносит туда условия сам.

</details>

**6. Точен ли `count(DISTINCT x)`?**

<details><summary>Ответ</summary>

Да по умолчанию: настройка `count_distinct_implementation` равна `uniqExact`.

</details>

**7. Что вернёт `windowFunnel`, если шаги шли в обратном порядке?**

<details><summary>Ответ</summary>

Только уровень, достигнутый по порядку: например, 1, если после первого шага следующий так и не наступил.

</details>

**8. Как получить топ-3 в каждой группе?**

<details><summary>Ответ</summary>

`ORDER BY группа, значение DESC LIMIT 3 BY группа` или `row_number` с `QUALIFY`.

</details>

**9. Что вернёт `sum` по `Nullable` с пропусками?**

<details><summary>Ответ</summary>

Сумму непустых значений; `NULL` пропускаются.

</details>

**10. Как заполнить дни без событий?**

<details><summary>Ответ</summary>

`ORDER BY day WITH FILL`, при необходимости с `FROM`, `TO`, `STEP`.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Посчитать по условию | `countIf`, `sumIf` |
| Последнее значение | `argMax(x, ts)` |
| Топ в группе | `LIMIT n BY g` |
| Накопительный итог | `sum(x) OVER (ORDER BY t)` |
| Пропущенные дни | `ORDER BY d WITH FILL` |
| Воронка | `windowFunnel(w)(ts, c1, c2)` |
| Приблизительно уникальные | `uniq(x)` |

## Связанные материалы

- [MergeTree и первичный ключ](../03-mergetree-and-primary-key/expert.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: Aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions)
- [ClickHouse: Aggregate function combinators](https://clickhouse.com/docs/sql-reference/aggregate-functions/combinators)
- [ClickHouse: GROUP BY](https://clickhouse.com/docs/sql-reference/statements/select/group-by)
- [ClickHouse: Parametric aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions)
- [ClickHouse: Window functions](https://clickhouse.com/docs/sql-reference/window-functions)
