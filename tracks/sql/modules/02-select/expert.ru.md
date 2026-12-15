---
title: "SELECT: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# SELECT: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Логическая модель.** Запрос — конвейер над множествами: `FROM` строит исходные строки, `WHERE` отбрасывает, `SELECT` вычисляет выражения, `ORDER BY` упорядочивает, `LIMIT` обрезает. Планировщик вправе выполнять физически иначе, если результат тот же. Именно поэтому псевдоним `p` недоступен в `WHERE` (ошибка в примере), но доступен в `ORDER BY`.

**Типы и деление.** Тип результата арифметики определяется типами операндов: `int / int` — целочисленное (усечение к нулю), `numeric` — десятичное. `round(numeric)` округляет «от нуля», `round(float8)` — по правилам платформы (в примере 2.5 → 2).

**Сортировка и NULL.** По умолчанию `NULL` больше любых значений: при `ASC` он последний, при `DESC` первый; `NULLS FIRST/LAST` переопределяет.

**Постраничность.** `OFFSET n` не пропускает строки «бесплатно»: исполнитель получает и отбрасывает первые `n`; keyset-условие `WHERE key > $last` использует индекс и стоит одинаково для любой страницы.

**`FETCH FIRST`.** Стандартный синтаксис, эквивалент `LIMIT`; `WITH TIES` добавляет строки, равные последней по ключу сортировки.

## Справочник

| Конструкция | Назначение | Замечание |
|---|---|---|
| `SELECT expr AS a` | вычисляемый столбец | псевдоним виден в `ORDER BY` |
| `WHERE` | фильтр строк | истина оставляет, `NULL` отбрасывает |
| `BETWEEN a AND b` | диапазон включительно | границы входят |
| `IN (...)` | членство в списке | осторожно с `NOT IN` и `NULL` |
| `LIKE`/`ILIKE` | шаблон | `%`, `_`; `ILIKE` — PostgreSQL |
| `DISTINCT` | уникальные строки | по всем столбцам списка |
| `ORDER BY ... NULLS LAST` | сортировка | `NULL` больше всех |
| `LIMIT/OFFSET`, `FETCH FIRST` | ограничение | задавайте порядок |
| `CASE` | условное выражение | первая истинная ветка |
| `::`, `CAST` | приведение типа | ошибка при неверном формате |

## Подвохи

### Подвох 1. Псевдоним в WHERE

`WHERE p > 100` падает: столбец `p` не существует (проверено).

### Подвох 2. Целочисленное деление

`7 / 2` = 3 (проверено); приведите к `numeric` или используйте `7 / 2.0`.

### Подвох 3. `round` по-разному

`round(2.5)` для `numeric` — 3, для `float8` — 2 (проверено).

### Подвох 4. `NULL` и сортировка

`DESC` ставит `NULL` первым (по умолчанию); нужен `NULLS LAST`.

### Подвох 5. `LIMIT` без `ORDER BY`

Результат произволен и может отличаться между запусками.

### Подвох 6. Глубокий `OFFSET`

Время растёт с номером страницы; используйте keyset.

## Чек-лист code review

- [ ] Нет `SELECT *` в коде приложения.
- [ ] `LIMIT` всегда с `ORDER BY` по уникальному ключу (или полному порядку).
- [ ] `NULL` в условиях и сортировке обработаны явно.
- [ ] Типы в арифметике и делении проверены.
- [ ] Для больших выдач — keyset вместо `OFFSET`.
- [ ] Столбцы в `WHERE` не обёрнуты функциями без индекса по выражению.

## Вопросы с собеседований

**1. В каком порядке логически выполняются `WHERE` и `SELECT`?**

<details><summary>Ответ</summary>

`WHERE` раньше `SELECT`, поэтому псевдонимы из списка выбора в нём недоступны.

</details>

**2. (Подвох) (Подвох) Почему `ORDER BY p` работает, а `WHERE p > 100` — нет?**

<details><summary>Ответ</summary>

`ORDER BY` выполняется после `SELECT` (проверено).

</details>

**3. Что вернёт `7 / 2` для целых?**

<details><summary>Ответ</summary>

`3` (проверено).

</details>

**4. Чем `ILIKE` отличается от `LIKE`?**

<details><summary>Ответ</summary>

Не учитывает регистр; это расширение PostgreSQL.

</details>

**5. (Подвох) (Подвох) Где окажется `NULL` при `ORDER BY stock DESC`?**

<details><summary>Ответ</summary>

Первым: в PostgreSQL `NULL` больше всех; `NULLS LAST` исправит.

</details>

**6. Почему нужен `ORDER BY` с `LIMIT`?**

<details><summary>Ответ</summary>

Иначе набор строк произволен.

</details>

**7. Что хуже масштабируется: `OFFSET` или keyset?**

<details><summary>Ответ</summary>

`OFFSET`: читает и отбрасывает все предыдущие строки.

</details>

**8. (Подвох) (Подвох) `round(2.5)` для `numeric` и `float8` — одно и то же?**

<details><summary>Ответ</summary>

Нет: 3 и 2 (проверено).

</details>

**9. Что делает `FETCH FIRST n ROWS WITH TIES`?**

<details><summary>Ответ</summary>

Добавляет строки, равные последней по ключу сортировки.

</details>

**10. Как получить следующую страницу по keyset?**

<details><summary>Ответ</summary>

`WHERE id > $last ORDER BY id LIMIT n`.

</details>

## Шпаргалка

```text
FROM→WHERE→SELECT→ORDER BY→LIMIT
алиас не виден в WHERE, виден в ORDER BY
NULL больше всех: NULLS LAST   LIMIT с ORDER BY
keyset: WHERE id > $last   7/2=3
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL: Pattern Matching](https://www.postgresql.org/docs/17/functions-matching.html)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
