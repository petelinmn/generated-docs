---
title: "01 · axum, hyper и Tower"
lang: ru
track: rust-web
kind: module
doc: overview
slug: 01-axum-hyper-tower
part: 1
levels: [1, 2, 3, 4]
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# 01 · axum, hyper и Tower

🌐 **Русский** · [English](overview.en.md)

> hyper реализует HTTP, Tower описывает «сервис» и слои вокруг него, axum даёт маршруты и удобные обработчики поверх обоих.

## Коротко

Модуль разбирает, из чего состоит приложение axum, как его запустить и как проверить без сети.

## Ключевые идеи

- Обработчик — обычная `async fn`.
- `Router` сопоставляет путь и метод с обработчиком и сам является сервисом Tower.
- Аргументы обработчика извлекаются из запроса.
- Возвращаемое значение превращается в ответ.
- `oneshot` проверяет приложение без открытия порта.

## Минимальный пример

```rust
use axum::Router;
use axum::routing::get;
use tokio::net::TcpListener;

async fn health() -> &'static str {
    "ok"
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/health", get(health));
    let listener = TcpListener::bind("127.0.0.1:0").await.unwrap(); // any free port
    let address = listener.local_addr().unwrap();
    let server = tokio::spawn(async move { axum::serve(listener, app).await });

    let response = reqwest::get(format!("http://{address}/health")).await.unwrap();
    println!("{:?} {}", response.version(), response.status());
    println!("{}", response.text().await.unwrap());
    server.abort();
}
```

```text
HTTP/1.1 200 OK
ok
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| HTTP API | axum |
| прокси, своя работа с протоколом | hyper |
| общая логика вокруг сервисов | слои Tower |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Router`, обработчики, запуск, проверка без сети |
| [2. Продвинутая теория](advanced.ru.md) | `Service`, слои, вложенные маршруты, 404 и 405 |
| [3. Экспертная теория](expert.ru.md) | синтаксис путей, ограничения обработчика, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 01-axum-hyper-tower level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 01-axum-hyper-tower level 6` |

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Веб-сервисы (Rust)](../../../rust/modules/15-web-services/overview.ru.md)
- [net/http изнутри (Go)](../../../go-web/modules/01-net-http/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
