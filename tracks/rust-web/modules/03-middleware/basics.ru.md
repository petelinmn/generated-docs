---
title: "03 · Middleware: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 03-middleware
part: 1
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# 03 · Middleware: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-extractors-and-responses/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

В API «Лавки чая» все запросы нужно записывать в журнал, а отчёты отдавать только сотрудникам. Повторять это в каждом обработчике — значит однажды забыть. К концу модуля читатель умеет:

- написать middleware функцией;
- предсказать порядок выполнения слоёв;
- закрыть группу маршрутов проверкой доступа.

## Модель: луковица

**Middleware** окружает обработчик: запрос идёт внутрь, ответ наружу.

```mermaid
flowchart LR
  Q[request] --> O[outer] --> I[inner] --> H[handler]
  H --> I2[inner] --> O2[outer] --> A[response]
```

## Подготовка

```bash
cargo add axum tower --features tower/util
cargo add tokio --features full
```

## Порядок

Функция для `from_fn` получает запрос и `Next` — всё, что находится внутри.

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::Request;
use axum::middleware::{self, Next};
use axum::response::Response;
use axum::routing::get;
use tower::{ServiceBuilder, ServiceExt};

async fn trace(name: &str, request: Request, next: Next) -> Response {
    println!("{name}: in");
    let response = next.run(request).await;
    println!("{name}: out {}", response.status().as_u16());
    response
}

async fn outer(request: Request, next: Next) -> Response {
    trace("outer", request, next).await
}

async fn inner(request: Request, next: Next) -> Response {
    trace("inner", request, next).await
}

async fn handler() {
    println!("handler");
}

#[tokio::main]
async fn main() {
    println!("-- Router::layer twice");
    let app = Router::new()
        .route("/", get(handler))
        .layer(middleware::from_fn(inner))
        .layer(middleware::from_fn(outer));
    app.oneshot(Request::new(Body::empty())).await.unwrap();

    println!("-- ServiceBuilder");
    let app = Router::new().route("/", get(handler)).layer(
        ServiceBuilder::new()
            .layer(middleware::from_fn(outer))
            .layer(middleware::from_fn(inner)),
    );
    app.oneshot(Request::new(Body::empty())).await.unwrap();
}
```

```text
-- Router::layer twice
outer: in
inner: in
handler
inner: out 200
outer: out 200
-- ServiceBuilder
outer: in
inner: in
handler
inner: out 200
outer: out 200
```

Разбор:

- Слой, добавленный вызовом `layer` **последним**, оказался внешним.
- В `ServiceBuilder` первым стоит внешний: порядок чтения совпадает с порядком прохождения запроса.
- Код до `next.run` видит запрос, после — ответ.

Для нескольких слоёв `ServiceBuilder` читается проще.

## Проверка доступа

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::{Extension, Request};
use axum::http::StatusCode;
use axum::middleware::{self, Next};
use axum::response::Response;
use axum::routing::get;
use tower::ServiceExt;

#[derive(Clone)]
struct Staff(&'static str);

async fn require_staff(mut request: Request, next: Next) -> Result<Response, StatusCode> {
    let token = request.headers().get("authorization").and_then(|v| v.to_str().ok());
    if token != Some("Bearer demo-token") {
        return Err(StatusCode::UNAUTHORIZED); // the handler is never called
    }
    request.extensions_mut().insert(Staff("Ann"));
    Ok(next.run(request).await)
}

async fn report(Extension(staff): Extension<Staff>) -> String {
    format!("report for {}", staff.0)
}

async fn status(app: &Router, uri: &str, token: Option<&str>) {
    let mut request = Request::builder().uri(uri);
    if let Some(token) = token {
        request = request.header("authorization", token);
    }
    let response = app.clone().oneshot(request.body(Body::empty()).unwrap()).await.unwrap();
    println!("{uri} token={} -> {}", token.is_some(), response.status().as_u16());
}

#[tokio::main]
async fn main() {
    let admin = Router::new()
        .route("/admin/report", get(report))
        .route_layer(middleware::from_fn(require_staff));
    let app = Router::new().route("/menu", get(|| async { "menu" })).merge(admin);

    status(&app, "/menu", None).await;
    status(&app, "/admin/report", None).await;
    status(&app, "/admin/report", Some("Bearer demo-token")).await;
    status(&app, "/admin/nothing", None).await;
}
```

```text
/menu token=false -> 200
/admin/report token=false -> 401
/admin/report token=true -> 200
/admin/nothing token=false -> 404
```

Разбор:

- Без токена функция вернула 401, и обработчик не вызывался.
- Проверенные данные кладутся в **расширения** запроса; обработчик получает их извлекателем `Extension`.
- `route_layer` применил проверку только к маршрутам `admin`. Несуществующий путь ответил 404, а не 401.

Токен в коде — упрощение для примера. Настоящая проверка — в [модуле 06](../06-authentication/overview.ru.md).

## Когда использовать

| Критерий | Middleware | Извлекатель |
|---|---|---|
| действует на | группу маршрутов | один обработчик |
| видит ответ | да | нет |
| забыть подключить | труднее | легко |

## Попробуйте сами

<details>
<summary>Перенесите `route_layer` на весь `app`, после `merge`. Что ответят `/menu` и `/admin/nothing` без токена?</summary>

`/menu` — 401: проверка теперь стоит на всех маршрутах. `/admin/nothing` — по-прежнему 404: `route_layer` не действует на несовпавшие пути.

</details>

<details>
<summary>Уберите `next.run` из `inner`, вернув ответ сразу. Что напечатается?</summary>


`handler` не появится: внутренние слои и обработчик не вызываются.


</details>

## Ошибки новичка

- ❌ Ждать, что первый `layer` внешний → ✅ внешний последний.
- ❌ Проверка доступа на весь сервис вместе с открытыми маршрутами → ✅ отдельный маршрутизатор.
- ❌ Читать тело в middleware без нужды → ✅ его придётся собрать и вернуть.

## Итоги

- Middleware окружает обработчик.
- Порядок слоёв значим.
- Отказ — это возврат без `next.run`.
- Данные передаются расширениями.

**Дальше:** как отдать обработчикам подключение к базе и настройки: [модуль 04](../04-state-and-configuration/overview.ru.md).

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [axum, hyper и Tower](../01-axum-hyper-tower/overview.ru.md)
- [Middleware (Go)](../../../go-web/modules/03-middleware/overview.ru.md)
- [Ошибки и middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)

## Источники

- [axum middleware](https://docs.rs/axum/0.8/axum/middleware/)
- [from_fn](https://docs.rs/axum/0.8/axum/middleware/fn.from_fn.html)
