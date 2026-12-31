---
title: "05 · sqlc: экспертная теория"
lang: ru
track: go-databases
kind: module
doc: expert
slug: 05-sqlc
part: 2
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · sqlc: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Настройки, меняющие код

| Параметр | Что делает |
|---|---|
| `sql_package` | `pgx/v5` или `database/sql` |
| `emit_interface` | интерфейс `Querier` |
| `emit_json_tags` | теги `json` в структурах |
| `emit_pointers_for_null_types` | указатели вместо `pgtype` для обнуляемых |
| `emit_empty_slices` | `[]` вместо `nil` у пустого `:many` |
| `overrides` | свой тип Go для типа или столбца |

## Подвохи

- Пустой результат `:many` — `nil`, в JSON это `null`, пока не включён `emit_empty_slices`.
- Проверка идёт по схеме из файлов, а не по настоящей базе: разошедшиеся миграции дадут ошибки во время выполнения.
- `IN (...)` с переменным числом значений пишут как `= ANY($1::bigint[])`.
- Сортировку по параметру SQL не выражает напрямую; приходится перечислять варианты в `CASE` или писать запросы отдельно.
- Пакетные операции — аннотации `:batchexec`, `:copyfrom` (только pgx).

## Вопросы с собеседований

<details>
<summary>Что делает sqlc?</summary>


Порождает типизированный код по SQL.


</details>

<details>
<summary>Чем отличается от ORM?</summary>


SQL пишет разработчик, во время работы ничего не строится.


</details>

<details>
<summary>Что значат `:one`, `:many`, `:exec`?</summary>


Вид результата метода.


</details>

<details>
<summary>Как обрабатывается `NULL`?</summary>


Отдельные типы с признаком `Valid` или указатели.


</details>

<details>
<summary>Как использовать в транзакции?</summary>


`WithTx`.


</details>

<details>
<summary>Что ловится при генерации?</summary>


Неизвестные таблицы и столбцы, несовпадения типов в запросе.


</details>

<details>
<summary>Как сделать необязательный фильтр?</summary>


`sqlc.narg` и проверка на `NULL`.


</details>

<details>
<summary>Коммитить ли сгенерированный код?</summary>


Обычно да, с проверкой `sqlc diff`.


</details>

<details>
<summary>Как передать список?</summary>


`= ANY($1::type[])`.


</details>

<details>
<summary>Где sqlc неудобен?</summary>


Запросы, структура которых меняется во время работы.


</details>

## Чек-лист code review

- Сгенерированные файлы не правились вручную.
- `sqlc diff` в CI.
- Запросы выбирают нужные столбцы.
- В транзакции используется `WithTx`.
- Типы агрегатов проверены.

## Связанные материалы

- [pgx](../02-pgx/overview.ru.md)
- [Транзакции](../04-transactions/overview.ru.md)
- [GORM](../06-gorm/overview.ru.md)
- [Генерация кода в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)

## Источники

- [Configuration reference](https://docs.sqlc.dev/en/stable/reference/config.html)
- [Overriding types](https://docs.sqlc.dev/en/stable/howto/overrides.html)
- [Batch queries](https://docs.sqlc.dev/en/stable/reference/query-annotations.html#batchexec)
