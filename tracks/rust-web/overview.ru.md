---
title: "Rust: веб-сервисы"
lang: ru
track: rust-web
kind: track
doc: overview
slug: rust-web
tags: [rust, web, axum, tower, hyper]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
default_level: 4
status: draft
updated: 2026-12-31
---

# Rust: веб-сервисы

🌐 **Русский** · [English](overview.en.md)

## Коротко

HTTP-сервисы на [Rust](../rust/overview.ru.md) обычно собирают из hyper (протокол), Tower (middleware) и axum (маршруты и извлекатели). Трек разбирает сервис целиком: от обработчика до наблюдаемости и поставки. Первое знакомство — в [модуле 15 трека Rust](../rust/modules/15-web-services/overview.ru.md).

**Пререквизиты:** Rust: модули 01–03, 05, 08, 13; HTTP.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — API интернет-магазина «Лавка чая».

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Библиотеки | axum 0.8, Tower 0.5, tower-http 0.7, serde |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `cargo new learn`, добавить крейты через `cargo add`, вставить код в `src/main.rs`, `cargo run` |

> Примеры запускались под Windows с Rust 1.101.0 (`x86_64-pc-windows-gnullvm`).

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · axum, hyper и Tower](modules/01-axum-hyper-tower/overview.ru.md) — `Router`, обработчик, сервис, запуск и проверка без сети
- [02 · Извлекатели и ответы](modules/02-extractors-and-responses/overview.ru.md) — `Path`, `Query`, `Json`, порядок, свои извлекатели, `IntoResponse`
- [03 · Middleware](modules/03-middleware/overview.ru.md) — `from_fn`, слои Tower, порядок, таймауты и лимиты
- [04 · Состояние и конфигурация](modules/04-state-and-configuration/overview.ru.md) — `State`, `FromRef`, настройки из окружения

### Часть 2. Продвинутые темы

- [05 · Ошибки и проверка входа](modules/05-errors-and-validation/overview.ru.md) — единый формат ошибок, отказы извлекателей
- [06 · Аутентификация и безопасность](modules/06-authentication/overview.ru.md) — сессии, JWT, CORS, TLS
- [07 · OpenAPI](modules/07-openapi/overview.ru.md) — спецификация из кода и код из спецификации
- [08 · HTTP-клиент](modules/08-http-client/overview.ru.md) — reqwest, таймауты, повторы
- [09 · Тестирование](modules/09-testing/overview.ru.md) — `oneshot`, интеграционные тесты

### Часть 3. Темы для опытных

- [10 · Надёжность](modules/10-reliability/overview.ru.md) — остановка, перегрузка, лимиты частоты
- [11 · Наблюдаемость](modules/11-observability/overview.ru.md) — `tracing`, метрики, трассировка
- [12 · Производительность и поставка](modules/12-delivery/overview.ru.md) — профили сборки, образ, нагрузка

## Связанные треки

- [Rust](../rust/overview.ru.md)
- [Rust: async и Tokio](../rust-async/overview.ru.md)
- [Rust: базы данных](../rust-databases/overview.ru.md)

## Источники

- [The Rust Programming Language: async](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [axum documentation](https://docs.rs/axum/0.8/axum/)
