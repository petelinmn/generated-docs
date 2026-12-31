---
title: "Rust: базы данных"
lang: ru
track: rust-databases
kind: track
doc: overview
slug: rust-databases
tags: [rust, sqlx, diesel, sea-orm, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
default_level: 4
status: draft
updated: 2026-12-31
---

# Rust: базы данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Для работы с базами из [Rust](../rust/overview.ru.md) есть три распространённых подхода: писать SQL и проверять его при компиляции (sqlx), строить запросы типами (Diesel) или пользоваться ORM (SeaORM). Трек разбирает все три и то, что вокруг них: пул, транзакции, миграции, тесты.

**Пререквизиты:** Rust: модули 01–05, 08, 13; основы [SQL](../sql/overview.ru.md).

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — склад и заказы интернет-магазина «Лавка чая».

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Библиотеки | sqlx 0.9, Diesel, SeaORM; PostgreSQL 17 |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `cargo new learn`, добавить крейты через `cargo add`, вставить код в `src/main.rs`, `cargo run` |

> Примеры запускались под Windows с Rust 1.101.0 (`x86_64-pc-windows-gnullvm`).

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · sqlx: запросы и пул](modules/01-sqlx-basics/overview.ru.md) — `PgPool`, параметры, чтение строк, ошибки
- [02 · Проверка запросов при компиляции](modules/02-checked-queries/overview.ru.md) — `query!`, `query_as!`, `NULL`, офлайн-данные
- [03 · Транзакции](modules/03-transactions/overview.ru.md) — `begin`, откат при `Drop`, изоляция, повторы
- [04 · Миграции](modules/04-migrations/overview.ru.md) — `sqlx::migrate!`, порядок, откат, изменения без простоя

### Часть 2. Продвинутые темы

- [05 · Diesel](modules/05-diesel/overview.ru.md) — схема, построитель запросов, связи
- [06 · SeaORM](modules/06-sea-orm/overview.ru.md) — сущности, связи, загрузка
- [07 · Репозитории и слои](modules/07-repositories/overview.ru.md) — трейты, границы транзакций
- [08 · Тестирование](modules/08-testing/overview.ru.md) — `#[sqlx::test]`, изоляция данных

### Часть 3. Темы для опытных

- [09 · Производительность](modules/09-performance/overview.ru.md) — пакеты, N+1, пул, планы
- [10 · Redis и кэш](modules/10-redis-and-caching/overview.ru.md) — кэш рядом с базой, инвалидация
- [11 · Надёжность](modules/11-reliability/overview.ru.md) — таймауты, повторы, идемпотентность

## Связанные треки

- [Rust](../rust/overview.ru.md)
- [Rust: async и Tokio](../rust-async/overview.ru.md)
- [Rust: веб-сервисы](../rust-web/overview.ru.md)

## Источники

- [The Rust Programming Language: async](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [sqlx documentation](https://docs.rs/sqlx/0.9/sqlx/)
