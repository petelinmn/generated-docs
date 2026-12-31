---
title: "07 · Репозитории и слои: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 07-repositories
part: 2
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Репозитории и слои: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Обобщённый исполнитель

`impl PgExecutor<'_>` принимает и пул, и соединение. Но исполнитель поглощается первым запросом: функция из двух запросов не соберётся. Поэтому `&mut PgConnection` удобнее: его можно одалживать сколько угодно раз через `&mut *db`. К тому же он не даёт случайно передать пул.

## Замыкание с транзакцией

```rust
async fn in_transaction<T, E: From<sqlx::Error>>(
    pool: &PgPool,
    work: impl AsyncFnOnce(&mut PgConnection) -> Result<T, E>,
) -> Result<T, E> {
    let mut tx = pool.begin().await?;
    let value = work(&mut tx).await?;
    tx.commit().await?;
    Ok(value)
}
```

[Асинхронные замыкания](../../../rust-async/modules/08-async-traits-and-closures/basics.ru.md) позволяют написать это без `Box::pin`. Такая обёртка — удобное место для повторов при `40001`.

## Пример code review

```rust
async fn cancel(pool: &PgPool, id: i64) -> Result<(), StoreError> {
    let order = orders::find(pool, id).await?;
    products::give_back(pool, order.product_id, order.quantity).await?;
    mailer::send("cancelled", order.email).await?;
    orders::set_status(pool, id, "cancelled").await?;
    Ok(())
}
```

Замечания:

1. **Важно.** Нет транзакции: при сбое после `give_back` товар вернётся, а заказ останется действующим.
2. **Важно.** Два одновременных вызова вернут товар дважды: статус не проверен и строка не заблокирована.
3. **Важно.** Письмо отправляется до фиксации и держит запрос на время почтового сервера.

Исправление:

```rust
async fn cancel(pool: &PgPool, id: i64) -> Result<bool, StoreError> {
    let mut tx = pool.begin().await?;
    // changes the status only once, and returns the row
    let Some(order) = orders::cancel_active(&mut tx, id).await? else {
        return Ok(false);
    };
    products::give_back(&mut tx, order.product_id, order.quantity).await?;
    outbox::add(&mut tx, "order_cancelled", id).await?; // a worker sends the mail later
    tx.commit().await?;
    Ok(true)
}
```

`cancel_active` — это `UPDATE … WHERE id = $1 AND status = 'active' RETURNING …`.

## Подвохи

- Подделка в памяти не знает внешних ключей, блокировок и порядка строк без `ORDER BY`. Сценарии с одновременностью проверяют только на базе.
- `Transaction`, потерянная без `rollback().await`, откатывается при следующем использовании соединения: блокировки живут чуть дольше.
- Долгий внешний вызов внутри транзакции держит соединение и блокировки.
- Трейт на каждый репозиторий «для чистоты» удваивает код и прячет SQL, который чаще всего и надо читать.

## Вопросы с собеседований

<details>
<summary>Кто управляет транзакцией: репозиторий или сценарий?</summary>


Сценарий: только он знает, какие изменения неделимы.


</details>

<details>
<summary>Почему функция запроса не принимает пул?</summary>


Она возьмёт другое соединение и выйдет из транзакции.


</details>

<details>
<summary>Когда репозиторию нужен трейт?</summary>


Когда есть вторая реализация: подделка для большого числа правил или другое хранилище.


</details>

<details>
<summary>Как не дать подделке разойтись с базой?</summary>


Общий набор проверок для обеих реализаций.


</details>

<details>
<summary>Зачем переводить `sqlx::Error`?</summary>


Чтобы правила зависели от смысла, а не от кодов базы.


</details>

<details>
<summary>Что такое единица работы?</summary>


Объект, собирающий изменения и фиксирующий их вместе.


</details>

<details>
<summary>Почему `Repository<T>` с CRUD неудачен?</summary>


Настоящие запросы не сводятся к CRUD, и вокруг него растут обходы.


</details>

<details>
<summary>Как отправить письмо вместе с изменением в базе?</summary>


Записать намерение в таблицу outbox той же транзакцией.


</details>

<details>
<summary>`PgExecutor` или `&mut PgConnection`?</summary>


Второе: допускает несколько запросов и исключает пул.


</details>

<details>
<summary>Нужны ли три типа на одну таблицу?</summary>


Только когда они начинают расходиться.


</details>

## Чек-лист code review

- Функции запросов не открывают и не фиксируют транзакций.
- Пул не проходит глубже сценария.
- Внутри транзакции нет сети, кроме базы.
- Ошибки базы переведены в понятия предметной области.
- Одновременные вызовы проверены.

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Состояние и настройки (axum)](../../../rust-web/modules/04-state-and-configuration/overview.ru.md)
- [Сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/overview.ru.md)
- [Транзакции в Go](../../../go-databases/modules/04-transactions/overview.ru.md)

## Источники

- [PgExecutor](https://docs.rs/sqlx/0.9.1/sqlx/trait.PgExecutor.html)
- [Fowler: Unit of Work](https://martinfowler.com/eaaCatalog/unitOfWork.html)
- [Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
