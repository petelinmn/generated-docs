---
title: "05 · Errors and input validation"
lang: en
track: rust-web
kind: module
doc: overview
slug: 05-errors-and-validation
part: 2
levels: [1, 2, 3, 4]
tags: [rust, axum, error-handling, validation, problem-details]
versions: "Rust 1.101, axum 0.8, garde 0.23"
status: draft
updated: 2026-12-31
---

# 05 · Errors and input validation

🌐 [Русский](overview.ru.md) · **English**

> A handler returns a `Result`, and one error type turns the error into an answer: a code, a clear text for the client, details for the log.

## In short

The module covers an application error type, field validation and one format of refusals.

## Key ideas

- A handler's error must implement `IntoResponse`.
- `#[from]` makes `?` possible.
- The client sees the reason if they can fix it; internal details stay in the log.
- Parsing JSON and checking rules are different steps.
- A custom extractor gives the same answers across the service.

## Minimal example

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

## When to use it and when not

| Situation | Solution |
|---|---|
| two or three routes | `Result<T, StatusCode>` |
| a service with a database and clients | an `AppError` enum |
| a prototype | a wrapper over `anyhow::Error` with code 500 |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | an application error type, `IntoResponse`, `?` in a handler |
| [2. Advanced](advanced.en.md) | field validation with garde, a custom extractor, one format |
| [3. Expert](expert.en.md) | Problem Details, panics, information leaks, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 05-errors-and-validation level 5` |
| 6. Tests | not created yet — `/learn rust-web 05-errors-and-validation level 6` |

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [State and configuration](../04-state-and-configuration/overview.en.md)
- [Error handling (Rust)](../../../rust/modules/05-error-handling/overview.en.md)
- [Validation and errors (Go)](../../../go-web/modules/05-validation-and-errors/overview.en.md)
- [Errors and middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)
