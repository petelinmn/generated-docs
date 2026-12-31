---
title: "09 · Тестирование сервиса: продвинутая теория"
lang: ru
track: rust-web
kind: module
doc: advanced
slug: 09-testing
part: 2
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование сервиса: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Настоящий сервер

Адрес клиента, корректная остановка, WebSocket и сжатие проявляются только на соединении:

```rust
use axum::{Router, extract::ConnectInfo, routing::get};
use std::net::SocketAddr;
use std::time::Duration;
use tokio::net::TcpListener;
use tokio_util::sync::CancellationToken;

fn app() -> Router {
    Router::new()
        .route("/ip", get(|ConnectInfo(peer): ConnectInfo<SocketAddr>| async move { peer.ip().to_string() }))
        .route("/slow", get(|| async {
            tokio::time::sleep(Duration::from_millis(200)).await;
            "tea"
        }))
}

#[cfg(test)]
mod tests {
    use super::*;

    struct TestServer {
        base: String,
        stop: CancellationToken,
        task: tokio::task::JoinHandle<std::io::Result<()>>,
    }

    async fn start() -> TestServer {
        let listener = TcpListener::bind("127.0.0.1:0").await.unwrap(); // a free port
        let base = format!("http://{}", listener.local_addr().unwrap());
        let stop = CancellationToken::new();
        let service = app().into_make_service_with_connect_info::<SocketAddr>();
        let server = axum::serve(listener, service).with_graceful_shutdown(stop.clone().cancelled_owned());
        TestServer { base, stop, task: tokio::spawn(async move { server.await }) }
    }

    #[tokio::test]
    async fn the_client_address_is_known() {
        let server = start().await;
        let ip = reqwest::get(format!("{}/ip", server.base)).await.unwrap().text().await.unwrap();
        assert_eq!(ip, "127.0.0.1");
    }

    #[tokio::test]
    async fn shutdown_waits_for_a_request() {
        let server = start().await;
        let request = tokio::spawn(reqwest::get(format!("{}/slow", server.base)));
        tokio::time::sleep(Duration::from_millis(80)).await; // the request is inside
        server.stop.cancel();
        assert_eq!(request.await.unwrap().unwrap().text().await.unwrap(), "tea");
        server.task.await.unwrap().unwrap();
    }
}
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.23s
```

Разбор:

- Порт `0` просит систему выбрать свободный, поэтому тесты не мешают друг другу и работающему сервису.
- Слушатель открыт до `spawn`: запрос не придёт раньше сервера, и `sleep` перед ним не нужен.
- Второй тест доказывает, что начатый запрос доживает до ответа.

С `oneshot` извлекатель `ConnectInfo` вернул бы 500: адреса нет. Его подставляет слой `MockConnectInfo`.

## Договор с клиентом

```rust
use axum::{Json, Router, routing::get};
use serde::Serialize;

#[derive(Serialize)]
#[serde(rename_all = "camelCase")]
struct Order {
    id: u32,
    total_kopecks: u32,
    comment: Option<String>,
}

fn app() -> Router {
    Router::new().route("/orders/1", get(|| async {
        Json(Order { id: 1, total_kopecks: 45000, comment: None })
    }))
}

#[cfg(test)]
mod tests {
    use super::*;
    use axum::{body::Body, http::Request};
    use http_body_util::BodyExt;
    use tower::ServiceExt;

    #[tokio::test]
    async fn field_names_are_a_promise() {
        let request = Request::get("/orders/1").body(Body::empty()).unwrap();
        let response = app().oneshot(request).await.unwrap();
        assert_eq!(response.headers()["content-type"], "application/json");
        let body = response.into_body().collect().await.unwrap().to_bytes();
        // written by hand, not taken from Order
        assert_eq!(body, r#"{"id":1,"totalKopecks":45000,"comment":null}"#);
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Ожидаемый текст написан рукой. Если сравнивать с `serde_json::to_string(&order)`, переименование поля изменит обе стороны, и тест ничего не заметит. Для больших ответов удобны снимки (`insta`): разницу подтверждают осознанно.

## Проверка middleware

Слой проверяют на крошечном приложении с одним маршрутом, а порядок слоёв — на настоящем `app()`. Полезная проверка: каждый маршрут, кроме перечисленных, без входа отвечает 401.

## База

Тестам с базой посвящён модуль о тестировании трека [Rust: базы данных](../../../rust-databases/overview.ru.md): у каждого теста своя база или откатываемая транзакция.

## Связанные материалы

- [HTTP-клиент](../08-http-client/overview.ru.md)
- [Тестирование асинхронного кода](../../../rust-async/modules/09-testing-async/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)
- [Интеграционные тесты ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.ru.md)

## Источники

- [MockConnectInfo](https://docs.rs/axum/0.8/axum/extract/connect_info/struct.MockConnectInfo.html)
- [insta](https://docs.rs/insta/latest/insta/)
- [axum::serve](https://docs.rs/axum/0.8/axum/fn.serve.html)
