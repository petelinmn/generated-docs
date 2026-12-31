---
title: "06 · SeaORM: базовая теория"
lang: ru
track: rust-databases
kind: module
doc: basics
slug: 06-sea-orm
part: 2
tags: [rust, sea-orm, orm, active-record, postgresql]
versions: "Rust 1.101, SeaORM 2.0, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · SeaORM: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-diesel/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Большая часть кода «Лавки чая» — однообразные операции: создать товар, прочитать, изменить, удалить. **ORM** (object-relational mapping) берёт их на себя: строки таблицы становятся значениями Rust, а SQL пишет библиотека. К концу модуля читатель умеет:

- описывать таблицу сущностью;
- выполнять четыре основные операции;
- объяснять, зачем нужны `Model` и `ActiveModel`.

## Модель: карточка и бланк изменений

Карточка товара показывает то, что есть в базе: все поля заполнены. Это **`Model`**. Чтобы изменить цену, заполняют бланк, где вписано только новое: «цена — 460». Это **`ActiveModel`**. Пустая графа бланка означает «не трогать», а не «стереть».

```mermaid
flowchart LR
  E[Entity: table] -->|find| M[Model: full row]
  M -->|into_active_model| A[ActiveModel: Set / Unchanged / NotSet]
  A -->|insert, update| D[(PostgreSQL)]
  D -->|returned row| M
```

## Подготовка

Сервер — из [модуля 01](../01-sqlx-basics/basics.ru.md). Зависимости:

```bash
cargo add sea-orm --features sqlx-postgres,runtime-tokio,macros
cargo add tokio --features full
cargo add anyhow
```

## Четыре операции

```rust
use sea_orm::{
    ActiveModelTrait, ColumnTrait, ConnectionTrait, Database, EntityTrait, IntoActiveModel,
    ModelTrait, QueryFilter, QueryOrder, Set,
};

mod product {
    use sea_orm::entity::prelude::*;

    #[derive(Clone, Debug, PartialEq, DeriveEntityModel)]
    #[sea_orm(table_name = "products")]
    pub struct Model {
        #[sea_orm(primary_key)]
        pub id: i64,
        pub name: String,
        pub price: i32,
    }

    #[derive(Copy, Clone, Debug, EnumIter, DeriveRelation)]
    pub enum Relation {}

    impl ActiveModelBehavior for ActiveModel {}
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let db = Database::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    db.execute_unprepared(
        "DROP TABLE IF EXISTS orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL, price int NOT NULL);",
    )
    .await?;

    let new = product::ActiveModel { name: Set("Sencha".into()), price: Set(450), ..Default::default() };
    let sencha = new.insert(&db).await?;
    println!("{sencha:?}");

    let mut change = sencha.into_active_model();
    change.price = Set(460);
    let sencha = change.update(&db).await?;
    println!("{sencha:?}");

    let cheap = product::Entity::find()
        .filter(product::Column::Price.lt(500))
        .order_by_asc(product::Column::Name)
        .all(&db)
        .await?;
    println!("found {}", cheap.len());

    sencha.delete(&db).await?;
    println!("{:?}", product::Entity::find_by_id(1).one(&db).await?);
    Ok(())
}
```

```text
Model { id: 1, name: "Sencha", price: 450 }
Model { id: 1, name: "Sencha", price: 460 }
found 1
None
```

Разбор:

- `DeriveEntityModel` создаёт из `Model` остальное: `Entity`, `Column`, `ActiveModel`. Всё лежит в модуле `product`, поэтому имена у всех таблиц одинаковы.
- `..Default::default()` оставляет `id` в состоянии `NotSet`: его назначит база.
- `insert` вернул готовую `Model` с идентификатором.
- `update` изменил только цену. Модель превращена в `ActiveModel`, где остальные поля помечены `Unchanged`.
- `one` возвращает `Option`: удалённого товара нет, и это не ошибка.

`Database::connect` создаёт пул sqlx, поэтому `DatabaseConnection` передают в обработчики по ссылке, а обёртка не нужна.

## Какой SQL выполняется

```rust
use sea_orm::{ActiveModelTrait, DbBackend, EntityTrait, QueryTrait, Set, Unchanged};

mod product {
    use sea_orm::entity::prelude::*;

    #[derive(Clone, Debug, PartialEq, DeriveEntityModel)]
    #[sea_orm(table_name = "products")]
    pub struct Model {
        #[sea_orm(primary_key)]
        pub id: i64,
        pub name: String,
        pub price: i32,
    }

    #[derive(Copy, Clone, Debug, EnumIter, DeriveRelation)]
    pub enum Relation {}

    impl ActiveModelBehavior for ActiveModel {}
}

fn main() {
    let change = product::ActiveModel { id: Unchanged(1), price: Set(460), ..Default::default() };
    println!("changed: {}", change.is_changed());
    println!("{}", product::Entity::update(change).validate().unwrap().build(DbBackend::Postgres));
}
```

```text
changed: true
UPDATE "products" SET "price" = 460 WHERE "products"."id" = 1
```

В `UPDATE` вошла одна колонка, а `Unchanged(1)` стал условием.

## Когда использовать

| Критерий | SeaORM | Diesel | sqlx |
|---|---|---|---|
| типичный CRUD | меньше всего кода | средне | больше всего |
| забытое обязательное поле | ошибка базы | ошибка компиляции | ошибка базы |
| асинхронность | встроена | крейт `diesel-async` | встроена |
| выход к SQL | `Statement`, общий пул sqlx | `sql_query` | всегда |

Похожие по духу библиотеки: [GORM](../../../go-databases/modules/06-gorm/overview.ru.md) в Go и [сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/overview.ru.md) в Python. Отличие от второй: у SeaORM нет сессии, которая отслеживает объекты, — каждое изменение вы отправляете сами.

## Попробуйте сами

<details>
<summary>Измените поле самой `Model` и вызовите `update` без `into_active_model`. Что произойдёт?</summary>


Не соберётся: у `Model` нет метода `update`. Это защищает от мысли, что изменение объекта само попадёт в базу.


</details>

<details>
<summary>Вызовите `sencha.into_active_model().update(&db)`, ничего не меняя. Выполнится ли `UPDATE`?</summary>


Нет: изменённых полей нет, и SeaORM лишь читает строку.


</details>

## Ошибки новичка

- ❌ Забытое обязательное поле в `ActiveModel` → ✅ тест на вставку: компилятор промолчит.
- ❌ `Set(None)` там, где поле хотели оставить → ✅ `NotSet`.
- ❌ Запрос связанных строк в цикле → ✅ `load_many`.

## Итоги

- `Model` — прочитанное, `ActiveModel` — изменение.
- В запрос попадают только поля `Set`.
- Изменения отправляются явно.
- Часть ошибок видна лишь во время работы.

**Дальше:** как не дать ORM расползтись по всему сервису: [модуль 07 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [Diesel](../05-diesel/overview.ru.md)
- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [GORM (Go)](../../../go-databases/modules/06-gorm/overview.ru.md)
- [Сессия (SQLAlchemy)](../../../sqlalchemy/modules/04-session/overview.ru.md)

## Источники

- [SeaORM: documentation](https://www.sea-ql.org/SeaORM/docs/index/)
- [ActiveModel](https://docs.rs/sea-orm/2/sea_orm/entity/trait.ActiveModelTrait.html)
