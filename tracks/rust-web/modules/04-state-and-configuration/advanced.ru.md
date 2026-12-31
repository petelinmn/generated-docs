---
title: "04 · Состояние и конфигурация: продвинутая теория"
lang: ru
track: rust-web
kind: module
doc: advanced
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 04 · Состояние и конфигурация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Часть состояния для обработчика

Когда зависимостей много, обработчику незачем видеть все. `#[derive(FromRef)]` (функция `macros` крейта axum) позволяет запросить одно поле:

```rust
use axum::{
    Router,
    body::Body,
    extract::{FromRef, State},
    http::Request,
    routing::get,
};
use http_body_util::BodyExt;
use tower::ServiceExt;

#[derive(Clone)]
struct Prices(&'static str);
#[derive(Clone)]
struct Mailer(&'static str);

#[derive(Clone, FromRef)]
struct AppState {
    prices: Prices,
    mailer: Mailer,
}

async fn price(State(prices): State<Prices>) -> String {
    prices.0.to_string() // knows nothing about the mailer
}

async fn notify(State(mailer): State<Mailer>) -> String {
    format!("sent from {}", mailer.0)
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let state = AppState { prices: Prices("450"), mailer: Mailer("shop@example.com") };
    let app = Router::new()
        .route("/price", get(price))
        .route("/notify", get(notify))
        .with_state(state);

    for path in ["/price", "/notify"] {
        let request = Request::get(path).body(Body::empty())?;
        let body = app.clone().oneshot(request).await?.into_body().collect().await?.to_bytes();
        println!("{path}: {}", String::from_utf8_lossy(&body));
    }
    Ok(())
}
```

```text
/price: 450
/notify: sent from shop@example.com
```

`price` не знает о почте: это видно из сигнатуры, а в тесте достаточно собрать состояние из `Prices`.

## Трейт вместо базы

Состоянием может быть трейт-объект. Тогда маршруты проверяются без базы данных:

```rust
use async_trait::async_trait;
use axum::{
    Router,
    body::Body,
    extract::{Path, State},
    http::{Request, StatusCode},
    routing::get,
};
use std::sync::Arc;
use tower::ServiceExt;

#[async_trait]
trait Catalog: Send + Sync {
    async fn price(&self, tea: &str) -> Option<u32>;
}

struct FakeCatalog;

#[async_trait]
impl Catalog for FakeCatalog {
    async fn price(&self, tea: &str) -> Option<u32> {
        (tea == "sencha").then_some(450)
    }
}

type SharedCatalog = Arc<dyn Catalog>;

async fn show(
    State(catalog): State<SharedCatalog>,
    Path(tea): Path<String>,
) -> Result<String, StatusCode> {
    let price = catalog.price(&tea).await.ok_or(StatusCode::NOT_FOUND)?;
    Ok(price.to_string())
}

fn app(catalog: SharedCatalog) -> Router {
    Router::new().route("/teas/{tea}", get(show)).with_state(catalog)
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let app = app(Arc::new(FakeCatalog));
    for path in ["/teas/sencha", "/teas/coffee"] {
        let response = app.clone().oneshot(Request::get(path).body(Body::empty())?).await?;
        println!("{path}: {}", response.status());
    }
    Ok(())
}
```

```text
/teas/sencha: 200 OK
/teas/coffee: 404 Not Found
```

`async fn` в трейте пока несовместима с `dyn`, поэтому здесь нужен крейт `async-trait`. Альтернатива — параметр типа: `Router` получает `AppState<C>`, динамического вызова нет, но параметр расползается по сигнатурам.

## Несколько маршрутизаторов

Вложенный маршрутизатор может иметь своё состояние. Его задают **до** `nest`: `Router::new().nest("/admin", admin.with_state(admin_state))`. После `with_state` тип снова становится `Router<S>` для любого `S`, и такие части соединяются свободно.

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Каналы и синхронизация (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.ru.md)
- [Умные указатели (Rust)](../../../rust/modules/11-smart-pointers/overview.ru.md)
- [Внедрение зависимостей (FastAPI)](../../../fastapi/modules/04-dependencies/overview.ru.md)

## Источники

- [FromRef](https://docs.rs/axum/0.8/axum/extract/trait.FromRef.html)
- [Router::with_state](https://docs.rs/axum/0.8/axum/struct.Router.html#method.with_state)
- [async-trait](https://docs.rs/async-trait/latest/async_trait/)
