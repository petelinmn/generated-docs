---
title: "Операции над множествами и условные выражения: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Операции над множествами и условные выражения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Реализация.** `UNION` — это `Append` двух планов и `HashAggregate` (или `Sort` + `Unique`) поверх; `UNION ALL` — только `Append`. `INTERSECT` и `EXCEPT` реализуются узлом `SetOp` (хеш или сортировка). Сравнение строк в операциях над множествами использует «не-различимость» (`IS NOT DISTINCT FROM`): два `NULL` одинаковы.

**Типы.** Результирующий тип столбца определяется правилами разрешения типов для `UNION`, `CASE` и подобных конструкций: `int` + `numeric` → `numeric`; несовместимые типы — ошибка на стороне разбора строки (проверено на `'a'` и `int`). Литералы `unknown` приводятся к типу остальных ветвей.

**CASE и COALESCE.** Ветви вычисляются лениво слева направо; выражения-константы, однако, могут вычисляться на этапе планирования, поэтому с константным делением на ноль в непройденной ветке нужно проверять план. `COALESCE` и `CASE` — единственные конструкции, на ленивость которых можно полагаться; порядок вычисления аргументов остальных функций и операторов не определён.

**ORDER BY.** После `UNION` можно сортировать только по именам/номерам столбцов результата, а не по произвольным выражениям.

## Справочник

| Операция | Дубли | `NULL` | Замечание |
|---|---|---|---|
| `UNION` | убирает | равны | Hash/Sort |
| `UNION ALL` | оставляет | — | `Append` |
| `INTERSECT` | убирает | равны | приоритет выше `UNION` |
| `INTERSECT ALL` | `min(n,m)` | равны | |
| `EXCEPT` | убирает | равны | несимметрично |
| `EXCEPT ALL` | `n−m` | равны | |
| `CASE` | — | условие `NULL` → дальше | без `ELSE` → `NULL` |
| `COALESCE(a,b,…)` | — | первый не-`NULL` | ленивый |
| `NULLIF(a,b)` | — | `NULL`, если `a=b` | защита от `/0` |
| `greatest`/`least` | — | игнорируют `NULL` | PostgreSQL |

## Подвохи

### Подвох 1. `NULL` в `ELSE`

Заказ со `status = NULL` попал в «paid» через `<> 'paid'` (проверено). Используйте `IS DISTINCT FROM` или явную ветку.

### Подвох 2. `UNION` и `NULL`

Две `NULL` схлопнулись в одну, хотя `NULL = NULL` — не истина (проверено: 5 строк).

### Подвох 3. Приоритет `INTERSECT`

`a UNION b INTERSECT 3` дало 4 строки, со скобками — одну (проверено).

### Подвох 4. `ORDER BY ... DESC` и `NULL`

При убывании `NULL` идёт первым и занимает место в `LIMIT` (проверено).

### Подвох 5. `NOT IN` против `EXCEPT`

`NOT IN` при `NULL` дал 0 строк, `EXCEPT` — одну (проверено).

### Подвох 6. `CASE` без `ELSE`

Непопавшие значения дают `NULL` (проверено: `cancelled` и `NULL` в `code`); в `sum` они игнорируются.

## Чек-лист code review

- [ ] Для склейки без дублей используется `UNION ALL`, а не `UNION`.
- [ ] В `CASE` продуман случай `NULL` и всегда есть осмысленный `ELSE`.
- [ ] Сравнения со столбцами, допускающими `NULL`, делаются через `IS [NOT] DISTINCT FROM`.
- [ ] Приоритет `INTERSECT`/`UNION` проверен или скобки расставлены явно.
- [ ] Столбцы частей `UNION` совпадают по типам явно (приведения).
- [ ] Деление защищено `NULLIF(x, 0)`.

## Вопросы с собеседований

**1. В чём разница между `UNION` и `UNION ALL`?**

<details><summary>Ответ</summary>

`UNION` убирает дубликаты (дополнительная работа), `UNION ALL` оставляет все строки.

</details>

**2. (Подвох) (Подвох) Сколько строк в `UNION` наборов `a` и `b`, если в обоих по одному `NULL`?**

<details><summary>Ответ</summary>

Одна `NULL`-строка: при сравнении наборов `NULL` равны (проверено: 5 строк в итоге).

</details>

**3. Что делают `INTERSECT` и `EXCEPT`?**

<details><summary>Ответ</summary>

Пересечение и разность множеств строк; оба убирают дубликаты.

</details>

**4. (Подвох) (Подвох) Каков приоритет `UNION` и `INTERSECT`?**

<details><summary>Ответ</summary>

`INTERSECT` приоритетнее `UNION`; `UNION` и `EXCEPT` равны и выполняются слева направо.

</details>

**5. Что вернёт `CASE`, если ни одно условие не подошло и нет `ELSE`?**

<details><summary>Ответ</summary>

`NULL`.

</details>

**6. (Подвох) (Подвох) Куда попадёт строка, если условие `WHEN` даёт `NULL`?**

<details><summary>Ответ</summary>

К следующей ветке и в итоге в `ELSE` (проверено).

</details>

**7. Для чего `NULLIF(a, b)`?**

<details><summary>Ответ</summary>

Возвращает `NULL`, если `a = b`: защита от деления на ноль, превращение пустых строк в `NULL`.

</details>

**8. Чем `COALESCE` отличается от `NVL`/`ISNULL` других СУБД?**

<details><summary>Ответ</summary>

`COALESCE` — стандарт SQL, принимает любое число аргументов и переносим; `NVL`/`ISNULL` — диалектные двуаргументные.

</details>

**9. (Подвох) (Подвох) Игнорирует ли `greatest(1, NULL, 3)` значение `NULL` в PostgreSQL?**

<details><summary>Ответ</summary>

Да, результат 3 (проверено). В других СУБД результат может быть `NULL`.

</details>

**10. Почему `UNION ALL` быстрее `UNION`?**

<details><summary>Ответ</summary>

Не требует хеш-агрегации или сортировки для удаления дублей: только `Append`.

</details>

**11. Как применить `ORDER BY ... LIMIT` к одной части `UNION`?**

<details><summary>Ответ</summary>

Заключить часть в скобки.

</details>

## Шпаргалка

```text
UNION ALL, если дублей нет   INTERSECT приоритетнее UNION
все set-операции: NULL равны   NOT IN+NULL=пусто, EXCEPT ок
CASE: NULL → ELSE   IS DISTINCT FROM
COALESCE / NULLIF(x,0)   greatest игнорирует NULL (PG)
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Combining Queries (UNION, INTERSECT, EXCEPT)](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL: Conditional Expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL: UNION, CASE, and Related Constructs (type resolution)](https://www.postgresql.org/docs/17/typeconv-union-case.html)
