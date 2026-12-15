---
title: "Соединения (JOIN): экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Соединения (JOIN): экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Семантика.** Логически соединение — декартово произведение с фильтром `ON`; внешние соединения затем добавляют несовпавшие строки с `NULL`. Условие `ON` для внешнего соединения определяет, какие строки «совпали», а `WHERE` применяется к уже готовому результату — отсюда разница в примере (2 строки против 4).

**Алгоритмы.** Планировщик выбирает Nested Loop, Hash Join или Merge Join по оценке стоимости; результат одинаков, меняется скорость. Порядок соединений внутренних таблиц оптимизатор может менять, внешних — ограниченно.

**USING и NATURAL.** `JOIN ... USING (col)` объединяет одноимённые столбцы в один; `NATURAL JOIN` соединяет по всем одноимённым столбцам автоматически и ломается при добавлении столбца — избегайте.

**LATERAL.** Позволяет правой части ссылаться на столбцы левой (подзапрос на каждую строку); см. [условные выражения и LATERAL](../09-set-operations-and-conditionals/overview.ru.md).

**Сравнение с NULL.** `a.col = b.col` не совпадает для `NULL`; для совпадения `NULL` с `NULL` используйте `IS NOT DISTINCT FROM`.

## Справочник

| Соединение | Результат | Несовпавшие строки |
|---|---|---|
| `INNER JOIN` | совпавшие пары | отбрасываются |
| `LEFT JOIN` | все левые + совпавшие правые | левые остаются, правые `NULL` |
| `RIGHT JOIN` | все правые + совпавшие левые | правые остаются |
| `FULL JOIN` | все строки обеих | обе стороны остаются |
| `CROSS JOIN` | n × m | — |
| `USING (c)` | соединение по одноимённому столбцу | как в выбранном типе |
| `LATERAL` | подзапрос на каждую строку | зависит от типа |
| `EXISTS` | наличие связанных строк | не размножает |

## Подвохи

### Подвох 1. Фильтр в WHERE убивает LEFT JOIN

`WHERE o.total > 50` вернул 2 строки вместо 4 (проверено); условие — в `ON`.

### Подвох 2. `count(*)` после LEFT JOIN

Boris получил 1 вместо 0 (проверено); считайте `count(o.id)`.

### Подвох 3. Размножение строк

Два соединения «ко многим» перемножаются: 4 строки для Anna (проверено); суммы раздуваются.

### Подвох 4. `NATURAL JOIN`

Ломается при добавлении одноимённого столбца; указывайте `ON`/`USING`.

### Подвох 5. Соединение по `NULL`

Строки с `NULL` в ключе не совпадают (клиент Dmitri; заказ 13).

### Подвох 6. Нет условия соединения

Запятая или `CROSS JOIN` без `WHERE` даёт n × m строк.

## Чек-лист code review

- [ ] У каждого соединения явное условие `ON`.
- [ ] Для внешних соединений условия правой таблицы в `ON`, а не в `WHERE`.
- [ ] Агрегаты после `LEFT JOIN` считают нужный столбец (`count(o.id)`).
- [ ] Соединения «ко многим» не перемножаются перед агрегатом.
- [ ] Столбцы соединения проиндексированы.
- [ ] Нет `NATURAL JOIN`.

## Вопросы с собеседований

**1. Какие строки вернёт `LEFT JOIN`?**

<details><summary>Ответ</summary>

Все строки левой таблицы; у несовпавших правые столбцы `NULL`.

</details>

**2. (Подвох) (Подвох) Почему `LEFT JOIN ... WHERE o.total > 50` вернул 2 строки, а не 4?**

<details><summary>Ответ</summary>

`WHERE` отбросил строки с `NULL` (проверено); условие нужно в `ON`.

</details>

**3. Как найти клиентов без заказов?**

<details><summary>Ответ</summary>

`LEFT JOIN ... WHERE o.id IS NULL` или `NOT EXISTS`.

</details>

**4. Сколько строк даст `CROSS JOIN` 2 × 2?**

<details><summary>Ответ</summary>

4.

</details>

**5. (Подвох) (Подвох) Почему `count(*)` для Boris равен 1?**

<details><summary>Ответ</summary>

`LEFT JOIN` создал одну строку с `NULL`; нужен `count(o.id)` (проверено).

</details>

**6. Чем `EXISTS` отличается от `JOIN` для проверки связи?**

<details><summary>Ответ</summary>

Не размножает строки родителя.

</details>

**7. Зачем `a.id < b.id` в self join по городу?**

<details><summary>Ответ</summary>

Исключает пару с собой и зеркальные дубликаты.

</details>

**8. (Подвох) (Подвох) Совпадут ли строки с `NULL` в ключе при `a.k = b.k`?**

<details><summary>Ответ</summary>

Нет; для этого `IS NOT DISTINCT FROM`.

</details>

**9. Какие алгоритмы соединения знает PostgreSQL?**

<details><summary>Ответ</summary>

Nested Loop, Hash Join, Merge Join.

</details>

**10. Почему избегают `NATURAL JOIN`?**

<details><summary>Ответ</summary>

Зависит от имён столбцов и ломается при их добавлении.

</details>

## Шпаргалка

```text
INNER совпавшие   LEFT все левые   FULL обе стороны   CROSS n×m
фильтр правой таблицы — в ON, не в WHERE
anti-join: NOT EXISTS   count(o.id), не count(*)
Hash/Nested Loop/Merge
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Joined Tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-JOIN)
- [PostgreSQL: Subquery Expressions (EXISTS)](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: Planner — join strategies](https://www.postgresql.org/docs/17/planner-optimizer.html)
