---
title: "Агрегация: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 04-aggregation
part: 1
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Агрегация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Выполнение.** Агрегация — отдельный шаг: строки после `WHERE` группируются (хеш-агрегация или сортировка), для каждой группы вычисляются агрегаты, затем применяется `HAVING`. Планы: `HashAggregate`, `GroupAggregate` (по отсортированному входу), `MixedAggregate` для `ROLLUP`/`GROUPING SETS`.

**NULL.** Все агрегаты, кроме `count(*)`, пропускают `NULL`; `sum`/`avg` по набору без непустых значений дают `NULL`, `count` — 0. `GROUP BY` считает все `NULL` одной группой.

**Функциональная зависимость.** Если группировка идёт по первичному ключу, можно выбирать остальные столбцы этой таблицы без агрегата (PostgreSQL знает, что они зависят от ключа).

**DISTINCT-агрегаты.** `count(DISTINCT x)` требует сортировки или хеша значений внутри группы — дороже обычного `count`.

**Упорядоченные агрегаты.** `percentile_cont`, `percentile_disc`, `mode` используют `WITHIN GROUP (ORDER BY ...)`; `percentile_cont` интерполирует (медиана 3.5 для 8 значений).

**Точность.** `sum` по `numeric` точен, по `float8` накапливает ошибки округления; для денег — `numeric`.

## Справочник

| Функция | Назначение | `NULL` |
|---|---|---|
| `count(*)` | число строк | считает все |
| `count(x)` | непустые значения | пропускает |
| `sum`, `avg` | сумма, среднее | пропускают; пусто → `NULL` |
| `min`, `max` | экстремумы | пропускают |
| `string_agg`, `array_agg` | сбор значений | `NULL` в массиве сохраняется |
| `bool_and`, `bool_or` | логические | пропускают |
| `percentile_cont` | перцентиль с интерполяцией | `WITHIN GROUP` |
| `mode` | самое частое | `WITHIN GROUP` |
| `FILTER (WHERE)` | условие агрегата | — |
| `GROUPING()` | признак итоговой строки | 1 = агрегированный столбец |

## Подвохи

### Подвох 1. Столбец вне GROUP BY

Ошибка `must appear in the GROUP BY clause or be used in an aggregate function` (проверено).

### Подвох 2. Агрегат по пустому набору

Без `GROUP BY` возвращает строку с `NULL`, с `GROUP BY` — ноль строк (проверено).

### Подвох 3. `avg` пропускает `NULL`

0.1167 против 0.04375 с `COALESCE` (проверено).

### Подвох 4. `count(*)` и `count(x)`

8 и 3 в примере (проверено).

### Подвох 5. `NULL` в итогах `ROLLUP`

Итоговый `NULL` неотличим от настоящего без `GROUPING()`.

### Подвох 6. `HAVING` вместо `WHERE`

Фильтр по неагрегированному столбцу лучше в `WHERE`: меньше строк на группировку.

## Чек-лист code review

- [ ] Фильтры по строкам — в `WHERE`, по агрегатам — в `HAVING`.
- [ ] Для денег используется `numeric`, а не `float`.
- [ ] `NULL` в агрегатах осознанно обработаны (`COALESCE`).
- [ ] Итоги `ROLLUP` различают `GROUPING()`, а не `NULL`.
- [ ] Агрегаты после соединений не раздуты размножением строк.
- [ ] Тяжёлые `count(DISTINCT)` оправданы.

## Вопросы с собеседований

**1. Чем `count(*)` отличается от `count(col)`?**

<details><summary>Ответ</summary>

`count(*)` считает строки, `count(col)` — непустые значения (8 и 3, проверено).

</details>

**2. (Подвох) (Подвох) Что вернёт `sum(qty)` по пустому набору без `GROUP BY`?**

<details><summary>Ответ</summary>

Одну строку со значением `NULL` (проверено).

</details>

**3. А с `GROUP BY` по пустому набору?**

<details><summary>Ответ</summary>

Ноль строк (проверено).

</details>

**4. В чём разница `WHERE` и `HAVING`?**

<details><summary>Ответ</summary>

`WHERE` — строки до группировки, `HAVING` — группы после.

</details>

**5. (Подвох) (Подвох) Почему `avg(discount)` не равен сумме, делённой на 8?**

<details><summary>Ответ</summary>

Агрегат пропускает `NULL`: делится на число непустых (3).

</details>

**6. Что делает `FILTER (WHERE ...)`?**

<details><summary>Ответ</summary>

Применяет агрегат только к строкам, удовлетворяющим условию.

</details>

**7. Что даёт `ROLLUP (a, b)`?**

<details><summary>Ответ</summary>

Итоги по `(a,b)`, `(a)` и общий.

</details>

**8. (Подвох) (Подвох) Как отличить итоговый `NULL` в `ROLLUP` от настоящего?**

<details><summary>Ответ</summary>

Функцией `GROUPING()`.

</details>

**9. Для чего `WITHIN GROUP`?**

<details><summary>Ответ</summary>

Для упорядоченных агрегатов: `percentile_cont`, `mode`.

</details>

**10. Почему для денег `numeric`, а не `float8`?**

<details><summary>Ответ</summary>

`numeric` точен; `float8` накапливает ошибки округления.

</details>

## Шпаргалка

```text
count(*) все строки, count(x) непустые
WHERE до группы, HAVING после
FILTER (WHERE …)   ROLLUP/CUBE/GROUPING SETS + GROUPING()
пустой набор: без GROUP BY → 1 строка NULL; с ним → 0
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: GROUPING SETS, CUBE, and ROLLUP](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-GROUPING-SETS)
- [PostgreSQL: Aggregate Expressions](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-AGGREGATES)
