---
title: "05 · Ошибки и проверка входа: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 05-errors-and-validation
part: 2
tags: [rust, axum, error-handling, validation, problem-details]
versions: "Rust 1.101, axum 0.8, garde 0.23"
status: draft
updated: 2026-12-31
---

# 05 · Ошибки и проверка входа: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-state-and-configuration/basics.ru.md), [ошибки в Rust](../../../rust/modules/05-error-handling/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Покупатель «Лавки чая» просит несуществующий чай, а база данных временно недоступна. Это разные беды: первую исправит клиент, вторую — только команда сервиса. К концу модуля читатель умеет:

- описывать ошибки приложения одним типом;
- пользоваться `?` в обработчиках;
- отвечать так, чтобы клиент понимал причину, а внутренние сведения не утекали.

## Модель: официант между залом и кухней

Кухня говорит официанту: «плита сгорела». Гостю он передаёт: «извините, сегодня не получится», а причину пишет в журнал. Если же гость заказал то, чего нет в меню, официант прямо это и говорит. Роль официанта играет **`IntoResponse`** — трейт, превращающий значение в HTTP-ответ.

```mermaid
flowchart LR
  H[handler] -->|Ok| R[200 + JSON]
  H -->|Err AppError| I[into_response]
  I -->|client can fix| C[4xx + reason]
  I -->|our fault| S[500 + general text]
  I --> L[(log: details)]
```

## Подготовка

Проект из [модуля 01](../01-axum-hyper-tower/basics.ru.md) и крейты: `cargo add thiserror anyhow serde_json http-body-util` и `cargo add tower --features util`. `oneshot` отправляет запрос в приложение без сети.

## Один тип ошибки

```rust
use axum::{
    Json, Router,
    body::Body,
    extract::Path,
    http::{Request, StatusCode},
    response::{IntoResponse, Response},
    routing::get,
};
use http_body_util::BodyExt;
use serde_json::json;
use tower::ServiceExt;

#[derive(Debug, thiserror::Error)]
enum AppError {
    #[error("no tea with id {0}")]
    NotFound(u64),
    #[error(transparent)]
    Internal(#[from] anyhow::Error),
}

impl IntoResponse for AppError {
    fn into_response(self) -> Response {
        let (status, message) = match &self {
            AppError::NotFound(_) => (StatusCode::NOT_FOUND, self.to_string()),
            AppError::Internal(error) => {
                eprintln!("log: {error:#}"); // the details stay on the server
                (StatusCode::INTERNAL_SERVER_ERROR, "internal error".to_string())
            }
        };
        (status, Json(json!({ "error": message }))).into_response()
    }
}

fn load(id: u64) -> anyhow::Result<Option<&'static str>> {
    match id {
        1 => Ok(Some("Sencha")),
        2 => anyhow::bail!("connection to db-prod-3 refused"),
        _ => Ok(None),
    }
}

async fn show(Path(id): Path<u64>) -> Result<Json<serde_json::Value>, AppError> {
    let name = load(id)?.ok_or(AppError::NotFound(id))?;
    Ok(Json(json!({ "id": id, "name": name })))
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let app = Router::new().route("/teas/{id}", get(show));
    for id in [1, 2, 3] {
        let request = Request::get(format!("/teas/{id}")).body(Body::empty())?;
        let response = app.clone().oneshot(request).await?;
        let status = response.status();
        let body = response.into_body().collect().await?.to_bytes();
        println!("{status}: {}", String::from_utf8_lossy(&body));
    }
    Ok(())
}
```

```text
200 OK: {"id":1,"name":"Sencha"}
500 Internal Server Error: {"error":"internal error"}
404 Not Found: {"error":"no tea with id 3"}
```

Строка `log:` выводится в поток ошибок, поэтому здесь её нет.

Разбор:

- `load(id)?` возвращает `anyhow::Error`, а `#[from]` превращает её в `AppError::Internal`.
- `ok_or(AppError::NotFound(id))?` делает из отсутствующей строки ошибку 404.
- Адрес `db-prod-3` клиент не увидел: ветвь `Internal` отвечает общим текстом. Такие подробности помогают злоумышленнику и ничего не дают покупателю.
- `thiserror` создаёт текст ошибки по атрибуту `#[error]`.

## Почему нельзя вернуть любую ошибку

```rust
use axum::{Router, routing::get};

async fn show() -> Result<String, std::io::Error> {
    std::fs::read_to_string("menu.txt")
}

#[tokio::main]
async fn main() {
    let app: Router = Router::new().route("/", get(show));
    let listener = tokio::net::TcpListener::bind("127.0.0.1:0").await.unwrap();
    axum::serve(listener, app).await.unwrap();
}
```

```text
error[E0277]: the trait bound `fn() -> impl Future<Output = Result<String, std::io::Error>> {show}: Handler<_, _>` is not satisfied
   --> src/main.rs:9:52
    |
  9 |     let app: Router = Router::new().route("/", get(show));
    |                                                --- ^^^^ the trait `Handler<_, _>` is not implemented for fn item `fn() -> impl Future<Output = Result<String, std::io::Error>> {show}`
    |                                                |
    |                                                required by a bound introduced by this call
    |
    = note: Consider using `#[axum::debug_handler]` to improve the error message
note: required by a bound in `axum::routing::get`
   --> ~/.cargo/registry/axum-0.8.9\src\routing\method_routing.rs:167:16
    |
```

`std::io::Error` не знает, каким кодом отвечать, и axum не берётся решать за вас. Показано начало сообщения: суть в том, что функция не подходит под трейт `Handler`.

## Что axum отвечает сам

```rust
use axum::{Json, Router, body::Body, http::Request, routing::post};
use http_body_util::BodyExt;
use serde::Deserialize;
use tower::ServiceExt;

#[derive(Deserialize)]
struct NewOrder {
    tea: String,
    quantity: u32,
}

async fn create(Json(order): Json<NewOrder>) -> String {
    format!("{} x{}", order.tea, order.quantity)
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let app = Router::new().route("/orders", post(create));
    for body in [r#"{"tea":"Sencha","quantity":0}"#, r#"{"tea":"Sencha"}"#, "{"] {
        let request = Request::post("/orders")
            .header("content-type", "application/json")
            .body(Body::from(body))?;
        let response = app.clone().oneshot(request).await?;
        let status = response.status();
        let text = response.into_body().collect().await?.to_bytes();
        println!("{status}: {}", String::from_utf8_lossy(&text));
    }
    Ok(())
}
```

```text
200 OK: Sencha x0
422 Unprocessable Entity: Failed to deserialize the JSON body into the target type: missing field `quantity` at line 1 column 16
400 Bad Request: Failed to parse the request body as JSON: EOF while parsing an object at line 1 column 1
```

- Количество `0` прошло: тип `u32` это допускает, а правил мы не задали.
- Пропущенное поле — `422`, синтаксически неверный JSON — `400`. Эти ответы создаёт [извлекатель](../02-extractors-and-responses/basics.ru.md) до вызова обработчика.
- Отказы приходят обычным текстом, а ошибки приложения — в JSON. Клиенту неудобно; единый формат строит [продвинутая теория](advanced.ru.md).

## Когда использовать

| Возвращаемый тип | Плюсы | Минусы |
|---|---|---|
| `Result<T, StatusCode>` | коротко | клиент не знает причины |
| `Result<T, (StatusCode, String)>` | есть текст | формат и коды разбросаны по обработчикам |
| `Result<T, AppError>` | одно место, исчерпывающий `match` | отдельный тип |

## Попробуйте сами

<details>
<summary>Добавьте вариант `SoldOut` с кодом 409. Где придётся менять код?</summary>


В перечислении и в `match`: компилятор не пропустит необработанный вариант.


</details>

<details>
<summary>Верните в ветви `Internal` текст `self.to_string()`. Что увидит клиент?</summary>


`connection to db-prod-3 refused` — внутреннее имя сервера.


</details>

## Ошибки новичка

- ❌ `unwrap()` в обработчике → ✅ `?` и тип ошибки.
- ❌ Ответ 200 с полем `error` → ✅ код состояния по смыслу.
- ❌ Текст внутренней ошибки в ответе → ✅ общий текст и запись в журнал.

## Итоги

- `AppError` с `IntoResponse` собирает правила ответов в одном месте.
- `?` работает благодаря `From`.
- Разделяйте то, что исправит клиент, и то, что исправите вы.
- Тип проверяет форму данных, но не их смысл.

**Дальше:** кто именно прислал запрос: [модуль 06](../06-authentication/overview.ru.md).

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Состояние и конфигурация](../04-state-and-configuration/overview.ru.md)
- [Обработка ошибок (Rust)](../../../rust/modules/05-error-handling/overview.ru.md)
- [Валидация и ошибки (Go)](../../../go-web/modules/05-validation-and-errors/overview.ru.md)
- [Ошибки и middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)

## Источники

- [axum: error handling](https://docs.rs/axum/0.8/axum/error_handling/index.html)
- [IntoResponse](https://docs.rs/axum/0.8/axum/response/trait.IntoResponse.html)
- [thiserror](https://docs.rs/thiserror/2/thiserror/)
