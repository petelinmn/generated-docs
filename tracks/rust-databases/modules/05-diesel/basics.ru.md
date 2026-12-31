---
title: "05 · Diesel: базовая теория"
lang: ru
track: rust-databases
kind: module
doc: basics
slug: 05-diesel
part: 2
tags: [rust, diesel, orm, query-builder, postgresql]
versions: "Rust 1.101, Diesel 2.4, diesel-async 0.10, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · Diesel: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-migrations/basics.ru.md), [обобщённые типы](../../../rust/modules/08-traits-and-generics/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

В [модуле 02](../02-checked-queries/basics.ru.md) SQL проверяла база во время сборки. Diesel идёт другим путём: схема «Лавки чая» записывается в коде, и запросы проверяет сам компилятор. К концу модуля читатель умеет:

- описывать таблицу;
- читать, добавлять и менять строки;
- понимать, какой SQL получится.

## Модель: конструктор с пазами

Детали конструктора соединяются, только если подходят пазы. **Построитель запросов** (query builder) устроен так же: `products::price` знает, что это `Int4`, и к `.lt()` подойдёт лишь число. Готовая конструкция превращается в SQL при выполнении.

```mermaid
flowchart LR
  T[table! schema] --> Q[query as a Rust type]
  Q -->|types match| S[SQL + binds]
  Q -->|types differ| E[compile error]
  S --> D[(PostgreSQL)]
  D --> R[structs]
```

## Подготовка

Сервер — из [модуля 01](../01-sqlx-basics/basics.ru.md). Зависимости:

```bash
cargo add diesel --no-default-features --features postgres_backend
cargo add diesel-async --features postgres
cargo add tokio --features full
cargo add anyhow
```

Обычный Diesel обращается к PostgreSQL через библиотеку `libpq` на C и блокирует поток. `diesel-async` использует драйвер на Rust, и устанавливать `libpq` не нужно.

## Чтение и запись

```rust
use diesel::prelude::*;
use diesel_async::{AsyncConnection, AsyncPgConnection, RunQueryDsl, SimpleAsyncConnection};

diesel::table! {
    products (id) {
        id -> Int8,
        name -> Text,
        price -> Int4,
        note -> Nullable<Text>,
    }
}

#[derive(Debug, Queryable, Selectable)]
#[diesel(table_name = products, check_for_backend(diesel::pg::Pg))]
#[allow(dead_code)]
struct Product {
    id: i64,
    name: String,
    price: i32,
}

#[derive(Insertable)]
#[diesel(table_name = products)]
struct NewProduct<'a> {
    name: &'a str,
    price: i32,
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let mut conn = AsyncPgConnection::establish(url).await?;
    conn.batch_execute(
        "DROP TABLE IF EXISTS _sqlx_migrations, orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL,
                                price int NOT NULL, note text);",
    )
    .await?;

    let teas = [
        NewProduct { name: "Sencha", price: 450 },
        NewProduct { name: "Assam", price: 390 },
    ];
    let ids: Vec<i64> = diesel::insert_into(products::table)
        .values(&teas)
        .returning(products::id)
        .get_results(&mut conn)
        .await?;
    println!("added {ids:?}");

    let changed = diesel::update(products::table.filter(products::price.lt(400)))
        .set(products::price.eq(products::price + 20))
        .execute(&mut conn)
        .await?;
    println!("changed {changed}");

    let cheap = products::table
        .filter(products::price.lt(430))
        .order(products::name)
        .select(Product::as_select())
        .load(&mut conn)
        .await?;
    println!("{cheap:?}");

    let missing = products::table
        .find(99)
        .select(products::name)
        .first::<String>(&mut conn)
        .await
        .optional()?;
    println!("{missing:?}");
    Ok(())
}
```

```text
added [1, 2]
changed 1
[Product { id: 2, name: "Assam", price: 410 }]
None
```

Разбор:

- **`table!`** описывает таблицу для компилятора. Саму таблицу он не создаёт: это по-прежнему дело [миграций](../04-migrations/basics.ru.md). `Nullable<Text>` соответствует `Option<String>`.
- `Insertable` — что вставляем, `Queryable` — что читаем. Это разные структуры: у нового товара ещё нет `id`.
- `returning(products::id)` вернул идентификаторы обеих строк.
- `products::price + 20` вычисляет база: [потерянного обновления](../03-transactions/advanced.ru.md) не будет.
- `Product::as_select()` выбирает три колонки структуры, а `note` не запрашивает.
- `first` на пустой выборке даёт ошибку `NotFound`, `optional()` превращает её в `None`.

## Какой SQL получается

```rust
use diesel::prelude::*;

diesel::table! {
    products (id) { id -> Int8, name -> Text, price -> Int4, note -> Nullable<Text>, }
}

fn main() {
    let query = products::table
        .filter(products::price.lt(400).or(products::note.is_null()))
        .order(products::price.desc())
        .select((products::name, products::price))
        .limit(10);
    println!("{}", diesel::debug_query::<diesel::pg::Pg, _>(&query));
}
```

```text
SELECT "products"."name", "products"."price" FROM "products" WHERE (("products"."price" < $1) OR ("products"."note" IS NULL)) ORDER BY "products"."price" DESC LIMIT $2 -- binds: [400, 10]
```

Запрос можно напечатать, не выполняя. Значения всегда идут параметрами, поэтому SQL-инъекция невозможна.

## Ошибка в типах

```rust
use diesel::prelude::*;

diesel::table! {
    products (id) { id -> Int8, name -> Text, price -> Int4, }
}

fn main() {
    let query = products::table.filter(products::price.eq("cheap"));
    println!("{}", diesel::debug_query::<diesel::pg::Pg, _>(&query));
}
```

```text
error[E0277]: the trait bound `&str: AsExpression<Integer>` is not satisfied
   --> src/main.rs:8:56
    |
  8 |     let query = products::table.filter(products::price.eq("cheap"));
    |                                                        ^^ the trait `AsExpression<Integer>` is not implemented for `&str`
    |
help: `&str` implements trait `AsExpression<T>`
   --> ~/.cargo/registry/diesel-2.4.1\src\type_impls\primitives.rs:119:14
    |
```

Сравнение числовой колонки со строкой не собирается (показано начало сообщения). Сообщения Diesel длинные: читайте первую строку и место в своём коде.

## Когда использовать

| Критерий | Diesel | sqlx | SeaORM |
|---|---|---|---|
| проверка | компилятором по `table!` | базой при сборке | частично во время работы |
| вид запроса | методы | SQL | методы и сущности |
| динамические фильтры | удобно | конструктор строк | удобно |
| редкие возможности СУБД | `sql_query` | как есть | `Statement` |
| время компиляции | заметно растёт | умеренное | заметно растёт |

## Попробуйте сами

<details>
<summary>Добавьте поле `origin: String` в `Product`, не меняя `table!`. Что будет?</summary>


Ошибка компиляции: такой колонки в схеме нет.


</details>

<details>
<summary>Объявите в `table!` `price -> Text`, хотя в базе число. Найдёт ли это компилятор?</summary>


Нет: он верит `table!`. Ошибка появится во время работы, поэтому схему генерируют из базы.


</details>

## Ошибки новичка

- ❌ `table!`, написанный вручную и забытый → ✅ `diesel print-schema` после каждой миграции.
- ❌ Чтение без `select` в структуру с другим порядком полей → ✅ `Selectable` и `as_select()`.
- ❌ `RunQueryDsl` из `diesel` вместо `diesel_async` → ✅ импорт из `diesel_async`, иначе `await` не работает.

## Итоги

- Схема описана типами, запрос проверяет компилятор.
- Для чтения и вставки нужны разные структуры.
- `debug_query` показывает SQL.
- Соответствие схемы и базы обеспечивает генерация.

**Дальше:** ORM с сущностями и асинхронностью из коробки: [модуль 06](../06-sea-orm/overview.ru.md).

## Связанные материалы

- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [Транзакции](../03-transactions/overview.ru.md)
- [Миграции](../04-migrations/overview.ru.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.ru.md)
- [Запросы Core (SQLAlchemy)](../../../sqlalchemy/modules/02-core-queries/overview.ru.md)

## Источники

- [Diesel: getting started](https://diesel.rs/guides/getting-started)
- [diesel::prelude](https://docs.rs/diesel/2/diesel/prelude/index.html)
- [diesel-async](https://docs.rs/diesel-async/0.10/diesel_async/)
