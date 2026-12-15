---
title: "Оконные функции: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Оконные функции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Выполнение.** Оконные функции вычисляются после `WHERE`, `GROUP BY` и `HAVING`, но до `DISTINCT`, `ORDER BY` и `LIMIT`. Поэтому в `WHERE` их использовать нельзя, а в них можно использовать агрегаты (`sum(sum(x)) OVER ()` после `GROUP BY`).

**WindowAgg.** Планировщик сортирует входные строки по `PARTITION BY` + `ORDER BY` (или использует подходящий индекс) и передаёт узлу `WindowAgg`, который проходит по партиции и ведёт рамку. Окна с одинаковыми `PARTITION BY`/`ORDER BY` вычисляются за один проход; окна с разными ключами — несколькими узлами с отдельными сортировками.

**Рамка.** `ROWS` оперирует физическими строками, `RANGE` — значениями ключа (смещения допустимы только при одном ключе сортировки числового, даты/времени или интервального типа), `GROUPS` — группами равных значений. Рамку можно ограничить `EXCLUDE CURRENT ROW | GROUP | TIES | NO OTHERS`.

**Ранги.** `rank` и `dense_rank` зависят только от `ORDER BY` окна; `row_number` при равных ключах недетерминирован без дополнительных ключей сортировки.

## Справочник

| Функция | Что считает | Замечание |
|---|---|---|
| `row_number()` | номер строки | при равных ключах произвольный |
| `rank()` / `dense_rank()` | ранг с пропусками / без | зависят от `ORDER BY` |
| `ntile(n)` | номер корзины | |
| `lag(x,n,def)` / `lead(...)` | значение n строк назад / вперёд | `NULL` или `def` на границе |
| `first_value` / `last_value` / `nth_value` | значения рамки | `last_value` — осторожно с рамкой |
| `percent_rank`, `cume_dist` | относительное положение | |
| `sum`/`avg`/`count`/... `OVER` | агрегат по рамке | `FILTER` разрешён |
| рамка | `ROWS`/`RANGE`/`GROUPS` `BETWEEN ... AND ...` | по умолчанию `RANGE` до текущей строки |

## Подвохи

### Подвох 1. `last_value` возвращает текущую строку

С рамкой по умолчанию `last_default` повторил `amount` (проверено); нужна `ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING`.

### Подвох 2. Нарастающий итог при равных ключах

По умолчанию `RANGE`: обе строки со значением 200 получили 550 (проверено); для построчного итога — `ROWS` и уникальный ключ.

### Подвох 3. Окно в `WHERE`

Ошибка «window functions are not allowed in WHERE» (проверено): оберните в подзапрос.

### Подвох 4. `row_number` и ничьи

У двух продаж по 200 порядок номеров 1 и 2 не гарантирован; добавьте `, id` в `ORDER BY` (в T1 это сделано).

### Подвох 5. `rank` и пропуски

После ничьей на первом месте следующий ранг — 3, не 2 (проверено); для «топ-N разных значений» нужен `dense_rank`.

### Подвох 6. Нет `QUALIFY`

В PostgreSQL 17 — синтаксическая ошибка (проверено); пишите подзапрос.

## Чек-лист code review

- [ ] Для `row_number` в `ORDER BY` есть уникальный ключ-«тайбрейкер».
- [ ] Рамка окна задана явно, если используются `last_value`, скользящие окна или нарастающий итог при возможных равных ключах.
- [ ] Фильтр по оконной функции сделан через подзапрос или CTE.
- [ ] Одинаковые окна объявлены через `WINDOW` и переиспользуются.
- [ ] Сортировка под окно покрыта индексом, если таблица большая.
- [ ] Там, где достаточно `GROUP BY`, окно не используется.

## Вопросы с собеседований

**1. Чем оконная функция отличается от агрегатной с `GROUP BY`?**

<details><summary>Ответ</summary>

Не схлопывает строки: значение считается по окну и добавляется к каждой строке.

</details>

**2. (Подвох) (Подвох) Почему нельзя написать `WHERE rank() OVER (...) = 1`?**

<details><summary>Ответ</summary>

Окна вычисляются после `WHERE`; нужен подзапрос/CTE (ошибка проверена).

</details>

**3. Разница между `rank`, `dense_rank` и `row_number`?**

<details><summary>Ответ</summary>

`rank` — пропуски после ничьей, `dense_rank` — без пропусков, `row_number` — всегда уникальный номер.

</details>

**4. (Подвох) (Подвох) Что вернёт `last_value(x) OVER (ORDER BY d)`?**

<details><summary>Ответ</summary>

Значение текущей строки (или её peers): рамка по умолчанию заканчивается на текущей строке.

</details>

**5. Какая рамка по умолчанию?**

<details><summary>Ответ</summary>

Без `ORDER BY` — вся партиция; с `ORDER BY` — `RANGE BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW`.

</details>

**6. Чем `ROWS` отличается от `RANGE`?**

<details><summary>Ответ</summary>

`ROWS` считает физические строки, `RANGE` — значения ключа и включает равные (peers).

</details>

**7. Как получить top-N на группу?**

<details><summary>Ответ</summary>

`row_number() OVER (PARTITION BY g ORDER BY ...)` в подзапросе + фильтр; в PostgreSQL ещё `LATERAL` или `DISTINCT ON` (N=1).

</details>

**8. (Подвох) (Подвох) Что вернёт `lag(x)` для первой строки?**

<details><summary>Ответ</summary>

`NULL`, если не задано значение по умолчанию (проверено).

</details>

**9. Когда окно требует сортировки?**

<details><summary>Ответ</summary>

Когда нужен `PARTITION BY`/`ORDER BY`, а входные строки не отсортированы; индекс по ключам может её убрать.

</details>

**10. Что делает `FILTER (WHERE ...)`?**

<details><summary>Ответ</summary>

Ограничивает строки, которые учитывает агрегат; заменяет `CASE` внутри агрегата.

</details>

**11. (Подвох) (Подвох) Есть ли в PostgreSQL `QUALIFY`?**

<details><summary>Ответ</summary>

Нет (проверено: syntax error); используйте подзапрос.

</details>

## Шпаргалка

```text
OVER (PARTITION BY … ORDER BY … ROWS …)   нельзя в WHERE
row_number | rank (дыры) | dense_rank   lag/lead
last_value: расширь рамку   RANGE: peers считаются вместе
DISTINCT ON (PG)   FILTER (WHERE …)
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Window Functions (tutorial)](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: Window Function Calls](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-WINDOW-FUNCTIONS)
- [PostgreSQL: Window Functions (reference)](https://www.postgresql.org/docs/17/functions-window.html)
