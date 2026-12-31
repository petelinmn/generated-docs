---
title: "01 · sqlx: запросы и пул: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 01-sqlx-basics
part: 1
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 01 · sqlx: запросы и пул: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Типы PostgreSQL и Rust

| PostgreSQL | Rust | Feature |
|---|---|---|
| `int2`, `int4`, `int8` | `i16`, `i32`, `i64` | — |
| `text`, `varchar` | `String` | — |
| `bool` | `bool` | — |
| `bytea` | `Vec<u8>` | — |
| `T[]` | `Vec<T>` | — |
| `NULL` | `Option<T>` | — |
| `uuid` | `uuid::Uuid` | `uuid` |
| `timestamptz` | тип из `chrono` или `time` | `chrono`, `time` |
| `numeric` | десятичный тип | `rust_decimal`, `bigdecimal` |
| `jsonb` | `sqlx::types::Json<T>` | `json` |

## Подвохи

- sqlx готовит запросы и кэширует их на соединении; некоторые внешние пулы в режиме транзакций с этим не дружат.
- `IN ($1)` не принимает список: пишите `= ANY($1)` и передавайте `Vec`.
- Беззнаковых целых в PostgreSQL нет: `u32` напрямую не читается и не передаётся.
- Незавершённый `fetch` занимает соединение до конца потока.
- `SELECT *` связывает структуру с порядком изменения схемы: лучше перечислять столбцы.

## Вопросы с собеседований

<details>
<summary>Зачем пул?</summary>


Переиспользовать дорогие соединения и ограничить их число.


</details>

<details>
<summary>Как защищаются от инъекций?</summary>


Параметрами.


</details>

<details>
<summary>`fetch_one` и `fetch_optional`?</summary>


Первый требует строку, второй допускает отсутствие.


</details>

<details>
<summary>Как читать `NULL`?</summary>


`Option`.


</details>

<details>
<summary>Как передать список?</summary>


`= ANY($1)`.


</details>

<details>
<summary>Что будет при исчерпании пула?</summary>


Ожидание, затем `PoolTimedOut`.


</details>

<details>
<summary>Как отличить нарушение уникальности?</summary>


`is_unique_violation` или код `23505`.


</details>

<details>
<summary>Когда `fetch`, а не `fetch_all`?</summary>


Когда строк много.


</details>

<details>
<summary>Как выбрать размер пула?</summary>


По возможностям сервера и числу экземпляров.


</details>

<details>
<summary>Клонирование пула создаёт соединения?</summary>


Нет, это ссылка на тот же пул.


</details>

## Чек-лист code review

- Нет значений, вставленных в текст SQL.
- Пул один, заданы лимит и таймаут.
- Отсутствие строки обработано.
- Столбцы перечислены явно.
- Большие выборки читаются потоком или страницами.

## Связанные материалы

- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [pgx (Go)](../../../go-databases/modules/02-pgx/overview.ru.md)
- [Engine и соединения (SQLAlchemy)](../../../sqlalchemy/modules/01-engine-and-connections/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [sqlx::postgres::types](https://docs.rs/sqlx/0.9/sqlx/postgres/types/)
- [DatabaseError](https://docs.rs/sqlx/0.9/sqlx/error/trait.DatabaseError.html)
