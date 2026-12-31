---
title: "06 · SeaORM"
lang: ru
track: rust-databases
kind: module
doc: overview
slug: 06-sea-orm
part: 2
levels: [1, 2, 3, 4]
tags: [rust, sea-orm, orm, active-record, postgresql]
versions: "Rust 1.101, SeaORM 2.0, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · SeaORM

🌐 **Русский** · [English](overview.en.md)

> SeaORM — асинхронная ORM поверх sqlx. Таблице соответствует сущность, строке — модель, а изменению — `ActiveModel`, который помнит, какие поля заданы.

## Коротко

Модуль разбирает сущности, основные операции, связи и транзакции в SeaORM 2.0.

## Ключевые идеи

- `Entity` — таблица, `Model` — прочитанная строка, `ActiveModel` — задуманное изменение.
- `Set` попадает в запрос, `NotSet` — нет.
- Обязательные поля проверяются во время работы, а не при компиляции.
- `load_many` загружает связи одним дополнительным запросом.
- Сущности обычно генерирует `sea-orm-cli`.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| CRUD-сервис, привычка к ORM | SeaORM |
| строгая проверка запросов компилятором | [Diesel](../05-diesel/overview.ru.md) |
| сложный SQL, отчёты | [sqlx](../01-sqlx-basics/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сущность, модель, `ActiveModel`, основные операции |
| [2. Продвинутая теория](advanced.ru.md) | связи и загрузка, частичная выборка, транзакции |
| [3. Экспертная теория](expert.ru.md) | миграции, генерация, хуки, тесты без базы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 06-sea-orm level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 06-sea-orm level 6` |

## Связанные материалы

- [Diesel](../05-diesel/overview.ru.md)
- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [GORM (Go)](../../../go-databases/modules/06-gorm/overview.ru.md)
- [Сессия (SQLAlchemy)](../../../sqlalchemy/modules/04-session/overview.ru.md)
