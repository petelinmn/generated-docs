---
title: "15 · Веб-сервисы: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 15-web-services
part: 2
tags: [rust, web, http, rest-api, axum]
versions: "Rust 1.100; edition 2024; axum 0.8; tokio 1.54"
status: draft
updated: 2026-12-08
---

# 15 · Веб-сервисы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Порядок аргументов

Извлекатели из частей запроса реализуют `FromRequestParts`, читающие тело — `FromRequest`. Тело читается один раз, поэтому такой аргумент должен быть последним.

`src/main.rs`:

```rust
use axum::extract::State;
use axum::{Router, routing::post};

// The body extractor is not the last argument.
async fn handler(body: String, State(n): State<u32>) -> String {
    format!("{body} {n}")
}

fn main() {
    let _app: Router = Router::new().route("/", post(handler)).with_state(1);
}
```

```console
$ cargo build -q
error[E0277]: the trait bound `fn(String, State<u32>) -> impl Future<Output = String> {handler}: Handler<_, _>` is not satisfied
    |
 10 |     let _app: Router = Router::new().route("/", post(handler)).with_state(1);
    |                                                 ---- ^^^^^^^ the trait `Handler<_, _>` is not implemented for fn item `fn(String, State<u32>) -> impl Future<Output = String> {handler}`
    |                                                 |
    |                                                 required by a bound introduced by this call
    |
    = note: Consider using `#[axum::debug_handler]` to improve the error message
note: required by a bound in `post`
    |
167 |             H: Handler<T, S>,
    |                ^^^^^^^^^^^^^ required by this bound in `post`
...
445 | top_level_handler_fn!(post, POST);
    | --------------------------------- in this macro invocation
    = note: this error originates in the macro `top_level_handler_fn` (in Nightly builds, run with -Z macro-backtrace for more info)

For more information about this error, try `rustc --explain E0277`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

Сообщение не называет причину прямо. Атрибут `#[axum::debug_handler]` (feature `macros`) даёт понятную диагностику.

## Синтаксис путей

В axum 0.8 параметры пишутся `{id}` и `{*rest}`. Старая запись приводит к панике при построении router:

`src/main.rs`:

```rust
use axum::{Router, routing::get};

fn main() {
    let _app: Router = Router::new().route("/users/:id", get(|| async { "x" }));
}
```

```console
$ cargo run -q

thread 'main' panicked at src\main.rs:4:38:
Path segments must not start with `:`. For capture groups, use `{capture}`. If you meant to literally match a segment starting with a colon, call `without_v07_checks` on the router.
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

## Размер тела

`src/main.rs`:

```rust
use axum::extract::DefaultBodyLimit;
use axum::{Router, body::Body, http::Request, routing::post};
use tower::ServiceExt;

async fn size(body: String) -> String {
    body.len().to_string()
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/default", post(size))
        .route("/small", post(size).layer(DefaultBodyLimit::max(8)));

    call(&app, "POST", "/default", "0123456789").await;
    call(&app, "POST", "/small", "01234567").await;
    call(&app, "POST", "/small", "0123456789").await;
}

// Sends a request straight into the router: no sockets involved.
async fn call(app: &Router, method: &str, uri: &str, body: &str) {
    let mut request = Request::builder().method(method).uri(uri);
    if !body.is_empty() {
        request = request.header("content-type", "application/json");
    }
    let request = request.body(Body::from(body.to_string())).unwrap();
    let response = app.clone().oneshot(request).await.unwrap();
    let status = response.status().as_u16();
    let bytes = axum::body::to_bytes(response.into_body(), 64 * 1024)
        .await
        .unwrap();
    println!(
        "{method} {uri} -> {status} {}",
        String::from_utf8_lossy(&bytes)
    );
}
```

```console
$ cargo run -q
POST /default -> 200 10
POST /small -> 200 8
POST /small -> 413 Failed to buffer the request body: length limit exceeded
```

По умолчанию извлекатели, буферизующие тело (`String`, `Bytes`, `Json`, `Form`), принимают не более 2 МБ.

> ⚠️ Проверить: 

## Справочник

| Извлекатель | Берёт |
|---|---|
| `Path<T>` | параметры пути |
| `Query<T>` | строку запроса |
| `HeaderMap`, `Method`, `Uri` | части запроса |
| `State<S>` | состояние router |
| `Extension<T>` | значение, положенное слоем |
| `String`, `Bytes`, `Json<T>`, `Form<T>` | тело |
| `Request` | запрос целиком |
| `Option<T>`, `Result<T, T::Rejection>` | необязательность или своя обработка отказа |

| Ответ | Что даёт |
|---|---|
| `&str`, `String` | `text/plain` |
| `Json<T>` | `application/json` |
| `StatusCode` | только статус |
| `(StatusCode, HeaderMap, body)` | всё вместе |
| `Redirect`, `Html`, `Sse` | специальные ответы |
| `Result<T, E>` | оба варианта должны быть `IntoResponse` |

`Option<T>` в роли извлекателя поддерживается не всеми типами: `T` должен реализовать это явно.

## Подвохи

- Забытый `with_state` проявляется как ошибка типов у `serve`.
- Одинаковый метод и путь, объявленные дважды, вызывают панику при построении.
- `Extension` без соответствующего слоя даёт 500 только во время выполнения; `State` проверяется компилятором.
- Блокирующий вызов в обработчике останавливает другие запросы.
- Паника в обработчике обрывает соединение без ответа; `CatchPanicLayer` из `tower-http` превращает её в 500.
- Таймауты, лимиты соединений и TLS не включены сами: их добавляют слоями или перед сервисом.
- Отключившийся клиент отменяет future обработчика на очередном `.await`.
- Текст внутренней ошибки не должен попадать в ответ.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что такое извлекатель?</summary>

Тип аргумента, получаемый из запроса.

→ [основы](basics.ru.md#маршруты-и-извлекатели)

</details>

<details><summary>2. Что получит клиент при неверном параметре пути?</summary>

400\.

→ [основы](basics.ru.md#маршруты-и-извлекатели)

</details>

<details><summary>3. Когда `Json` отвечает 422?</summary>

Тело — JSON, но не того вида.

→ [основы](basics.ru.md#json)

</details>

<details><summary>4. Почему состояние в `Arc`?</summary>

Клонируется на каждый запрос.

→ [основы](basics.ru.md#общее-состояние)

</details>

<details><summary>5. Что нужно, чтобы возвращать свою ошибку?</summary>

`IntoResponse`.

→ [продвинутая](advanced.ru.md#ошибки-приложения)

</details>

<details><summary>6. Какой слой выполняется первым?</summary>

Добавленный последним.

→ [продвинутая](advanced.ru.md#middleware)

</details>

<details><summary>7. Что делает мягкая остановка?</summary>

Не принимает новое и доводит начатое.

→ [продвинутая](advanced.ru.md#мягкая-остановка)

</details>

<details><summary>8. Почему тело извлекают последним?</summary>

Оно потребляется.

→ [эксперт](expert.ru.md#порядок-аргументов)

</details>

<details><summary>9. Как записать параметр пути в 0.8?</summary>

`{id}`.

→ [эксперт](expert.ru.md#синтаксис-путей)

</details>

<details><summary>10. Чем `State` надёжнее `Extension`?</summary>

Проверяется при компиляции.

→ [эксперт](expert.ru.md#справочник)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [13 · Async и Tokio](../../modules/13-async-and-tokio/overview.ru.md)
- [14 · Ввод-вывод и serde](../../modules/14-io-and-serde/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [HTTP-сервисы в Go](../../../golang/modules/12-http-services/overview.ru.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md)

## Источники

- [axum](https://docs.rs/axum/0.8.9/axum/)
- [axum: extractors](https://docs.rs/axum/0.8.9/axum/extract/index.html)
- [axum: middleware](https://docs.rs/axum/0.8.9/axum/middleware/index.html)
- [axum: error handling](https://docs.rs/axum/0.8.9/axum/error_handling/index.html)
- [tower::ServiceExt](https://docs.rs/tower/latest/tower/trait.ServiceExt.html)
- [axum 0.8 announcement](https://tokio.rs/blog/2025-01-01-announcing-axum-0-8-0)
