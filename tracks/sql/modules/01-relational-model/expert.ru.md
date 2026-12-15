---
title: "Реляционная модель: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Реляционная модель: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Модель.** Отношение — множество кортежей без порядка и дубликатов (в теории); таблица SQL — мультимножество: дубликаты допустимы, если нет ключа. Порядок строк определяется только `ORDER BY`.

**Трёхзначная логика.** Предикаты возвращают `true`, `false` или `NULL` (unknown). `WHERE`, `JOIN ... ON` и `HAVING` пропускают только `true`; `CHECK`-ограничение, наоборот, пропускает `NULL` (отвергает только `false`). Поэтому `CHECK (price > 0)` не запретит `NULL` в `price`: нужен `NOT NULL`.

**Уникальность.** `UNIQUE` считает `NULL` различными (поведение по умолчанию); в PostgreSQL 15+ можно указать `UNIQUE NULLS NOT DISTINCT`.

**Целостность ссылок.** Проверяется при изменении обеих таблиц; по умолчанию действие `NO ACTION` (отложенная проверка допустима), `RESTRICT` отвергает сразу.

## Справочник

| Понятие | Что делает | Замечание |
|---|---|---|
| `PRIMARY KEY` | уникальность и `NOT NULL` | один на таблицу |
| `FOREIGN KEY` | ссылочная целостность | действие при удалении настраивается |
| `UNIQUE` | уникальность | `NULL` не равны друг другу |
| `NOT NULL` | запрет `NULL` | отдельно от `CHECK` |
| `CHECK` | проверка выражения | `NULL` проходит |
| `IS NULL` | проверка неизвестного | вместо `= NULL` |
| `IS DISTINCT FROM` | сравнение с учётом `NULL` | `NULL` равен `NULL` |
| `COALESCE` | значение по умолчанию | первый не-`NULL` |

## Подвохи

### Подвох 1. `= NULL` никогда не истинно

`NULL = NULL` даёт `NULL` (проверено); используйте `IS NULL`.

### Подвох 2. `NOT IN` со списком с `NULL`

Возвращает 0 строк (проверено: 0 против 1).

### Подвох 3. `<>` теряет строки с `NULL`

Clara исчезла из `city <> 'Riga'` (проверено).

### Подвох 4. `UNIQUE` и несколько `NULL`

Две строки с `email IS NULL` вставились без ошибки (проверено).

### Подвох 5. `CHECK` пропускает `NULL`

Нужен ещё `NOT NULL`.

### Подвох 6. Порядок без `ORDER BY`

Не гарантирован и может меняться между запросами.

## Чек-лист code review

- [ ] У каждой таблицы есть первичный ключ.
- [ ] Связи выражены внешними ключами, а не соглашениями.
- [ ] Для обязательных полей стоит `NOT NULL`.
- [ ] Нет `= NULL` и `NOT IN` по подзапросу, способному вернуть `NULL`.
- [ ] Нет списков в ячейках: данные атомарны.
- [ ] Порядок результата задан `ORDER BY`, если он важен.

## Вопросы с собеседований

**1. Чем таблица SQL отличается от отношения в теории?**

<details><summary>Ответ</summary>

Это мультимножество: дубликаты допустимы без ключа; порядок строк не определён.

</details>

**2. (Подвох) (Подвох) Что вернёт `SELECT NULL = NULL`?**

<details><summary>Ответ</summary>

`NULL` (неизвестно), не `true` (проверено).

</details>

**3. Почему `city <> 'Riga'` не вернул Clara?**

<details><summary>Ответ</summary>

У неё `city IS NULL`; сравнение даёт неизвестность, а `WHERE` оставляет только истину.

</details>

**4. Чем `IS DISTINCT FROM` отличается от `<>`?**

<details><summary>Ответ</summary>

Считает `NULL` обычным значением: `NULL IS DISTINCT FROM 'x'` — истина.

</details>

**5. (Подвох) (Подвох) Сколько строк даст `NOT IN ('Riga', NULL)`?**

<details><summary>Ответ</summary>

0: сравнение с `NULL` делает условие неистинным для всех (проверено).

</details>

**6. Можно ли вставить две строки с `NULL` в `UNIQUE`-столбец?**

<details><summary>Ответ</summary>

Да: `NULL` не равны друг другу (проверено); `NULLS NOT DISTINCT` меняет это.

</details>

**7. Что делает внешний ключ по умолчанию при удалении родителя?**

<details><summary>Ответ</summary>

Запрещает, если есть ссылающиеся строки (проверено).

</details>

**8. (Подвох) (Подвох) Запретит ли `CHECK (price > 0)` значение `NULL`?**

<details><summary>Ответ</summary>

Нет: `CHECK` отвергает только `false`; нужен `NOT NULL`.

</details>

**9. Что такое 1НФ?**

<details><summary>Ответ</summary>

Атомарные значения: нет списков и повторяющихся групп в ячейке.

</details>

**10. Что считает `count(col)` по сравнению с `count(*)`?**

<details><summary>Ответ</summary>

Только строки, где `col` не `NULL`.

</details>

## Шпаргалка

```text
NULL = неизвестно: IS NULL, IS DISTINCT FROM
NOT IN + NULL → 0 строк (берите NOT EXISTS)
PK/FK/UNIQUE/NOT NULL/CHECK (CHECK пропускает NULL)
порядок только ORDER BY   факт хранится один раз
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Comparison Functions and Operators](https://www.postgresql.org/docs/17/functions-comparison.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [E. F. Codd, A Relational Model of Data for Large Shared Data Banks (1970)](https://dl.acm.org/doi/10.1145/362384.362685)
