---
title: "Соединения и подзапросы: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Соединения и подзапросы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом: физические соединения

Написанный `JOIN` не определяет алгоритм — его выбирает оптимизатор.

| Алгоритм | Как работает | Когда выгоден |
|---|---|---|
| Nested Loops | для каждой строки внешнего входа ищет во внутреннем | мало строк снаружи и есть индекс внутри |
| Merge | идёт по двум отсортированным входам | оба входа уже упорядочены по ключу |
| Hash | строит хэш-таблицу по меньшему входу | большие неиндексированные входы; нужна память |

Подсказки `INNER HASH JOIN`, `OPTION (LOOP JOIN)` фиксируют выбор; подсказка в самом `JOIN` фиксирует и порядок соединения (сервер выдаёт предупреждение). Применяйте только после анализа [плана](../09-performance-plans/overview.ru.md).

`EXISTS` превращается в полусоединение (semi join): поиск останавливается на первой паре.

## Справочник предикатов с подзапросом

| Форма | Смысл | Пустой подзапрос |
|---|---|---|
| `x IN (...)` | равен хотя бы одному | ложь |
| `x = ANY (...)` / `SOME` | то же | ложь |
| `x > ALL (...)` | больше каждого | **истина** |
| `EXISTS (...)` | есть хоть строка | ложь |

Скалярный подзапрос должен вернуть не больше одной строки, иначе ошибка 512; ноль строк даёт `NULL`.

`IS [NOT] DISTINCT FROM` (SQL Server 2022) сравнивает с учётом `NULL`. `GENERATE_SERIES` (2022, требует уровня совместимости 160) создаёт ряд чисел.

## Подвохи

### Два соединения «многие» размножают суммы

```sql
SELECT c.id, COUNT(*), SUM(o.total)
FROM customers c
JOIN orders o  ON o.customer_id = c.id
JOIN orders o2 ON o2.customer_id = c.id
WHERE c.id = 1
GROUP BY c.id;
-- 4 rows and 140.00 instead of 70.00
```

Сначала агрегируйте каждую ветвь отдельно (CTE или `APPLY`), затем соединяйте.

### NULL не равен NULL

```sql
SELECT COUNT(*) FROM orders a JOIN orders b ON a.customer_id = b.customer_id WHERE a.id = 13;                -- 0
SELECT COUNT(*) FROM orders a JOIN orders b ON a.customer_id IS NOT DISTINCT FROM b.customer_id WHERE a.id = 13; -- 1
```

### ALL по пустому множеству истинно

`x > ALL (SELECT y FROM b WHERE 1 = 0)` пропускает все строки.

## Компромиссы

`JOIN` нужен, когда нужны столбцы обеих сторон; `EXISTS` — когда только факт; `APPLY` — когда правая часть зависит от строки (топ-N на группу). Для топ-N по большому числу строк сравните `APPLY` с `ROW_NUMBER()` по планам.

## Вопросы с собеседований

**1. Чем `INNER` отличается от `LEFT`?**

<details><summary>Ответ</summary>

`LEFT` сохраняет строки левой таблицы без пары.

</details>

**2. Где фильтровать правую таблицу при `LEFT JOIN`?**

<details><summary>Ответ</summary>

В `ON`, если левые строки должны остаться.

</details>

**3. Почему `NOT IN` вернул пусто?**

<details><summary>Ответ</summary>

В подзапросе есть `NULL`.

</details>

**4. `EXISTS` или `IN`?**

<details><summary>Ответ</summary>

Оптимизатор часто строит одинаковый план; различие в семантике `NULL` у отрицаний.

</details>

**5. Что делает `CROSS APPLY`?**

<details><summary>Ответ</summary>

Выполняет правую часть для каждой левой строки и убирает строки без результата.

</details>

**6. Материализуется ли CTE?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Как ограничена рекурсия?**

<details><summary>Ответ</summary>

100 по умолчанию, `MAXRECURSION` до 32767, 0 — без ограничения.

</details>

**8. `UNION` против `UNION ALL`?**

<details><summary>Ответ</summary>

Первый устраняет дубликаты и тратит на это ресурсы.

</details>

**9. Подвох: что вернёт `x > ALL` по пустому набору?**

<details><summary>Ответ</summary>

Истину.

</details>

**10. Какие есть физические соединения?**

<details><summary>Ответ</summary>

Nested Loops, Merge, Hash.

</details>

**11. Почему сумма после двух соединений завышена?**

<details><summary>Ответ</summary>

Строки перемножаются.

</details>

## Шпаргалка

- Нет пары, но нужна строка — `LEFT`.
- Отрицание — `NOT EXISTS`.
- Топ-N на группу — `APPLY` или `ROW_NUMBER`.
- Внешние ключи индексировать.

## Источники

- [Joins (physical)](https://learn.microsoft.com/sql/relational-databases/performance/joins?view=sql-server-ver16)
- [IS DISTINCT FROM](https://learn.microsoft.com/sql/t-sql/queries/is-distinct-from-transact-sql?view=sql-server-ver16)
- [GENERATE_SERIES](https://learn.microsoft.com/sql/t-sql/functions/generate-series-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Производительность и планы](../09-performance-plans/overview.ru.md)
