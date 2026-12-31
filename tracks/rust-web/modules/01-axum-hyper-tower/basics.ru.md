---
title: "01 · axum, hyper и Tower: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 01-axum-hyper-tower
part: 1
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# 01 · axum, hyper и Tower: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [веб-сервисы в треке Rust](../../../rust/modules/15-web-services/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

«Лавке чая» нужен API: список товаров и карточка товара. К концу модуля читатель умеет:

- объяснить роли hyper, Tower и axum;
- описать маршруты и обработчики;
- запустить сервер и проверить приложение без сети.

## Модель: три этажа

```mermaid
flowchart TD
  C[client] --> H[hyper: bytes to HTTP request]
  H --> T[Tower layers: logging, limits]
  T --> R[axum Router: path and method]
  R --> F[your async fn]
```

- **hyper** читает байты соединения и формирует запрос и ответ.
- **Сервис** (service) из Tower — нечто, что принимает запрос и асинхронно отдаёт ответ.
- **axum** выбирает обработчик и преобразует типы.

## Подготовка

```bash
cargo new learn && cd learn
cargo add axum tower --features tower/util
cargo add tokio --features full
cargo add reqwest http-body-util
```

## Сервер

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

Разбор:

- Порт `0` означает «любой свободный»; настоящий адрес берётся из `local_addr`.
- `axum::serve` принимает соединения, пока его не остановят; здесь он работает в отдельной задаче.
- В настоящем сервисе адрес фиксирован, а `serve` стоит последней строкой `main`.

## Маршруты и проверка без сети

`Router` — сервис, поэтому запрос можно передать ему напрямую: `oneshot` из `tower::ServiceExt`.

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::Path;
use axum::http::{Request, StatusCode};
use axum::routing::get;
use http_body_util::BodyExt;
use tower::ServiceExt;

async fn list() -> &'static str {
    "sencha, assam"
}

async fn show(Path(id): Path<u32>) -> Result<String, StatusCode> {
    match id {
        1 => Ok("sencha".to_string()),
        _ => Err(StatusCode::NOT_FOUND),
    }
}

async fn send(app: Router, method: &str, uri: &str) {
    let request = Request::builder().method(method).uri(uri).body(Body::empty()).unwrap();
    let response = app.oneshot(request).await.unwrap();
    let status = response.status();
    let body = response.into_body().collect().await.unwrap().to_bytes();
    println!("{method} {uri} -> {} {}", status.as_u16(), String::from_utf8_lossy(&body));
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/products", get(list))
        .route("/products/{id}", get(show));

    send(app.clone(), "GET", "/products").await;
    send(app.clone(), "GET", "/products/1").await;
    send(app.clone(), "GET", "/products/9").await;
    send(app.clone(), "GET", "/products/abc").await;
    send(app.clone(), "DELETE", "/products").await;
    send(app, "GET", "/missing").await;
}
```

```text
GET /products -> 200 sencha, assam
GET /products/1 -> 200 sencha
GET /products/9 -> 404 
GET /products/abc -> 400 Invalid URL: Cannot parse `abc` to a `u32`
DELETE /products -> 405 
GET /missing -> 404
```

Разбор по строкам вывода:

- `{id}` в пути — параметр; `Path<u32>` разбирает его в число.
- `/products/9`: обработчик вернул `Err(StatusCode)`, и это тоже ответ.
- `/products/abc`: до обработчика дело не дошло — извлекатель сам ответил 400.
- `DELETE` на существующий путь даёт 405, неизвестный путь — 404.

## Когда использовать

| Критерий | axum | hyper напрямую |
|---|---|---|
| маршруты и разбор параметров | готовы | писать самим |
| контроль над протоколом | меньше | полный |
| слои Tower | да | подключать вручную |

Другие веб-фреймворки Rust — Actix Web и Rocket. Та же задача в Go: [net/http](../../../go-web/modules/01-net-http/overview.ru.md).

## Попробуйте сами

<details>
<summary>Добавьте `.route("/products", axum::routing::post(create))` отдельной строкой. Что произойдёт с `get(list)`?</summary>


Оба метода будут работать: маршруты с одним путём и разными методами объединяются. Повторное объявление того же метода вызывает панику при построении.


</details>

<details>
<summary>Замените `Path<u32>` на `Path<String>`. Что ответит `/products/abc`?</summary>


Параметр разберётся, и `match` по строке придётся переписать; «abc» дойдёт до обработчика и получит ответ, который тот выберет.


</details>

## Ошибки новичка

- ❌ Старый синтаксис `/products/:id` → ✅ с axum 0.8 пишут `{id}`.
- ❌ Блокирующий вызов в обработчике → ✅ [`spawn_blocking`](../../../rust-async/modules/02-runtime-and-tasks/basics.ru.md).
- ❌ Проверять всё через настоящий порт → ✅ `oneshot` быстрее и надёжнее.

## Итоги

- hyper — протокол, Tower — сервисы и слои, axum — маршруты.
- Обработчик — `async fn`, типы аргументов описывают вход.
- Приложение проверяется без сети.

**Дальше:** как получить из запроса всё нужное и сформировать ответ: [модуль 02](../02-extractors-and-responses/overview.ru.md).

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Веб-сервисы (Rust)](../../../rust/modules/15-web-services/overview.ru.md)
- [net/http изнутри (Go)](../../../go-web/modules/01-net-http/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)

## Источники

- [axum](https://docs.rs/axum/0.8/axum/)
- [Routing](https://docs.rs/axum/0.8/axum/struct.Router.html)
- [tower::Service](https://docs.rs/tower/0.5/tower/trait.Service.html)
