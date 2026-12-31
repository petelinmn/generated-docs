---
title: "01 · axum, hyper и Tower: продвинутая теория"
lang: ru
track: rust-web
kind: module
doc: advanced
slug: 01-axum-hyper-tower
part: 1
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# 01 · axum, hyper и Tower: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Что такое сервис

Трейт `Service` — это два метода: `poll_ready` («готов принять запрос?») и `call` (запрос → будущее с ответом). Слой оборачивает один сервис другим:

```rust
use std::convert::Infallible;
use tower::{Service, ServiceBuilder, ServiceExt, service_fn};

#[tokio::main]
async fn main() {
    let price = service_fn(|tea: String| async move {
        Ok::<_, Infallible>(if tea == "sencha" { 450 } else { 300 })
    });

    let mut wrapped = ServiceBuilder::new()
        .map_request(|tea: String| tea.trim().to_lowercase())
        .map_response(|price: u32| format!("{price} rub"))
        .service(price);

    let ready = wrapped.ready().await.unwrap();
    println!("{}", ready.call("  Sencha ".to_string()).await.unwrap());
}
```

```text
450 rub
```

Запрос проходит слои сверху вниз, ответ — снизу вверх. Так устроены таймауты, логирование и лимиты, и они работают не только с HTTP.

## Вложенные маршруты и неподходящие запросы

```rust
use axum::Router;
use axum::body::Body;
use axum::http::{Request, StatusCode, Uri};
use axum::routing::get;
use tower::ServiceExt;

async fn status(app: &Router, method: &str, uri: &str) {
    let request = Request::builder().method(method).uri(uri).body(Body::empty()).unwrap();
    let response = app.clone().oneshot(request).await.unwrap();
    let allow = response.headers().get("allow").map(|v| v.to_str().unwrap().to_string());
    println!("{method} {uri} -> {} {}", response.status().as_u16(), allow.unwrap_or_default());
}

async fn not_found(uri: Uri) -> (StatusCode, String) {
    (StatusCode::NOT_FOUND, format!("no route for {uri}"))
}

#[tokio::main]
async fn main() {
    let products = Router::new().route("/", get(|| async { "list" }));
    let app = Router::new().nest("/api/products", products).fallback(not_found);

    status(&app, "GET", "/api/products").await;
    status(&app, "GET", "/api/products/").await;
    status(&app, "HEAD", "/api/products").await;
    status(&app, "POST", "/api/products").await;
    status(&app, "GET", "/api").await;
}
```

```text
GET /api/products -> 200 
GET /api/products/ -> 404 
HEAD /api/products -> 200 
POST /api/products -> 405 GET,HEAD
GET /api -> 404
```

- `nest` добавляет префикс; путь с косой чертой на конце — другой путь.
- `HEAD` обслуживается маршрутом `GET`.
- Ответ 405 перечисляет разрешённые методы в `Allow`.
- `fallback` задаёт ответ на неизвестный путь.

## Синтаксис путей

```rust
use axum::Router;
use axum::routing::get;

fn main() {
    std::panic::set_hook(Box::new(|info| {
        println!("{}", info.payload_as_str().unwrap_or("panic"));
    }));
    let result = std::panic::catch_unwind(|| {
        let _: Router = Router::new().route("/products/:id", get(|| async {}));
    });
    println!("panicked: {}", result.is_err());
}
```

```text
Path segments must not start with `:`. For capture groups, use `{capture}`. If you meant to literally match a segment starting with a colon, call `without_v07_checks` on the router.
panicked: true
```

Маршруты проверяются при построении, поэтому ошибка видна при запуске.

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Веб-сервисы (Rust)](../../../rust/modules/15-web-services/overview.ru.md)
- [net/http изнутри (Go)](../../../go-web/modules/01-net-http/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)

## Источники

- [Middleware](https://docs.rs/axum/0.8/axum/middleware/)
- [ServiceBuilder](https://docs.rs/tower/0.5/tower/struct.ServiceBuilder.html)
