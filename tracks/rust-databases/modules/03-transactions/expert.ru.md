---
title: "03 · Транзакции: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 03-transactions
part: 1
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 03 · Транзакции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Прерванная транзакция и точки сохранения

```rust
use sqlx::Acquire;
use sqlx::postgres::PgPoolOptions;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;

    let mut tx = pool.begin().await?;
    let failed = sqlx::query("SELECT 1 / 0").execute(&mut *tx).await;
    println!("first: {}", failed.unwrap_err().as_database_error().unwrap().message());
    let next = sqlx::query("SELECT 1").execute(&mut *tx).await;
    println!("next: {}", next.unwrap_err().as_database_error().unwrap().message());
    tx.rollback().await?;

    let mut tx = pool.begin().await?;
    {
        let mut savepoint = tx.begin().await?;
        let failed = sqlx::query("SELECT 1 / 0").execute(&mut *savepoint).await;
        println!("in savepoint failed: {}", failed.is_err());
        savepoint.rollback().await?;
    }
    let next = sqlx::query("SELECT 1").execute(&mut *tx).await;
    println!("outer goes on: {}", next.is_ok());
    tx.commit().await?;
    Ok(())
}
```

```text
first: division by zero
next: current transaction is aborted, commands ignored until end of transaction block
in savepoint failed: true
outer goes on: true
```

После любой ошибки PostgreSQL отвергает остальные запросы транзакции до отката. **Точка сохранения** (savepoint) ограничивает откат частью работы: вложенный `begin` создаёт именно её, а не вторую транзакцию. Для вызова на транзакции нужен трейт `Acquire`.

## Уровни изоляции PostgreSQL

| Уровень | Снимок данных | Конфликт записи |
|---|---|---|
| `READ COMMITTED` | новый для каждого запроса | второй ждёт и продолжает |
| `REPEATABLE READ` | один на транзакцию | `40001` |
| `SERIALIZABLE` | один на транзакцию | `40001`, в том числе при косвенных зависимостях |

`READ UNCOMMITTED` в PostgreSQL ведёт себя как `READ COMMITTED`.

## Подвохи

- `Drop` не может ждать, поэтому sqlx откатывает транзакцию при возврате соединения в пул; явный `rollback().await` показывает ошибку отката.
- Отмена будущего посреди транзакции тоже уничтожает `tx` и откатывает её.
- При разрыве связи во время `commit` неизвестно, применились ли изменения: нужна идемпотентность.
- Если каждая задача держит транзакцию и просит у пула второе соединение, пул может взаимно заблокироваться.
- Значения последовательностей не откатываются: в идентификаторах остаются пропуски.

## Вопросы с собеседований

<details>
<summary>Что происходит при уничтожении `tx` без `commit`?</summary>


Откат.


</details>

<details>
<summary>Почему запрос через пул не видит изменений транзакции?</summary>


Другое соединение, изменения не зафиксированы.


</details>

<details>
<summary>Что такое потерянное обновление?</summary>


Запись затирает чужое изменение, основываясь на старом чтении.


</details>

<details>
<summary>Как его избежать?</summary>


Атомарный `UPDATE`, блокировка строки или повтор при `40001`.


</details>

<details>
<summary>Уровень изоляции PostgreSQL по умолчанию?</summary>


`READ COMMITTED`.


</details>

<details>
<summary>Что повторяют при `40001`?</summary>


Всю транзакцию.


</details>

<details>
<summary>Что делает вложенный `begin`?</summary>


Точку сохранения.


</details>

<details>
<summary>Почему после ошибки запросы не выполняются?</summary>


Транзакция прервана до отката.


</details>

<details>
<summary>Почему в идентификаторах пропуски?</summary>


Последовательности не откатываются.


</details>

<details>
<summary>Можно ли вызывать внешний сервис в транзакции?</summary>


Не стоит: держит блокировки и не откатывается.


</details>

## Чек-лист code review

- Все запросы идут через `tx`.
- `commit` есть на успешном пути.
- Нет «прочитать, посчитать, записать» без защиты.
- Повтор ограничен и охватывает всю транзакцию.
- Внутри нет внешних вызовов.

## Связанные материалы

- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [Транзакции и изоляция (SQL)](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [Транзакции (Go)](../../../go-databases/modules/04-transactions/overview.ru.md)

## Источники

- [Acquire](https://docs.rs/sqlx/0.9/sqlx/trait.Acquire.html)
- [SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
- [Sequence functions](https://www.postgresql.org/docs/17/functions-sequence.html)
