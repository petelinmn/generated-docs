---
title: "15 · Веб-сервисы"
lang: ru
track: rust
kind: module
doc: overview
slug: 15-web-services
part: 2
levels: [1, 2, 3, 4]
tags: [rust, web, http, rest-api, axum]
versions: "Rust 1.100; edition 2024; axum 0.8; tokio 1.54"
status: draft
updated: 2026-12-07
---

# 15 · Веб-сервисы

🌐 **Русский** · [English](overview.en.md)

> `axum` — веб-фреймворк поверх Tokio, hyper и tower. Обработчик — это обычная async-функция: аргументы извлекаются из запроса по типам, а результат превращается в ответ.

## Коротко

Маршруты, извлекатели, ошибки, middleware и мягкая остановка проверены запуском на Rust 1.100.1 и axum 0.8.9.

## Ключевые идеи

- Извлекатели (extractors) разбирают запрос по типам аргументов.
- Тело запроса читает только последний аргумент.
- Всё, что реализует `IntoResponse`, может быть ответом.
- Общее состояние передаётся через `State`.
- Router можно проверять без сети.

## Минимальный пример

```toml
[dependencies]
axum = "0.8"
tokio = { version = "1", features = ["full"] }
```

```rust
use axum::{Router, routing::get};

#[tokio::main]
async fn main() {
    let app = Router::new().route("/health", get(|| async { "ok" }));
    let listener = tokio::net::TcpListener::bind("127.0.0.1:3000").await.unwrap();
    axum::serve(listener, app).await.unwrap();
}
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| HTTP API на Tokio | `axum` |
| Готовые слои: трассировка, CORS, сжатие | `tower-http` |
| Только HTTP-клиент | `reqwest` |
| gRPC | `tonic` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маршруты, извлекатели, JSON, состояние |
| [2. Продвинутая теория](advanced.ru.md) | ошибки, middleware, тесты, остановка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 15-web-services level 5` |
| 6. Тесты | пока не создан — `/learn rust 15-web-services level 6` |

## Связанные материалы

- [13 · Async и Tokio](../../modules/13-async-and-tokio/overview.ru.md)
- [14 · Ввод-вывод и serde](../../modules/14-io-and-serde/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [HTTP-сервисы в Go](../../../golang/modules/12-http-services/overview.ru.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md)
- [01 · axum, hyper и Tower (Rust web)](../../../rust-web/modules/01-axum-hyper-tower/overview.ru.md)
