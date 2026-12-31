---
title: "05 · Errors and input validation: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 05-errors-and-validation
part: 2
tags: [rust, axum, error-handling, validation, problem-details]
versions: "Rust 1.101, axum 0.8, garde 0.23"
status: draft
updated: 2026-12-31
---

# 05 · Errors and input validation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## An extractor that validates

The `garde` crate describes rules with attributes (`cargo add garde --features derive`). A custom extractor `Valid<T>` parses JSON, checks the fields and brings both kinds of refusals to one format:

```rust
use axum::{
    Json, Router,
    body::Body,
    extract::{FromRequest, Request, rejection::JsonRejection},
    http::StatusCode,
    response::{IntoResponse, Response},
    routing::post,
};
use garde::Validate;
use http_body_util::BodyExt;
use serde::{Deserialize, de::DeserializeOwned};
use serde_json::json;
use tower::ServiceExt;

#[derive(Deserialize, Validate)]
struct NewOrder {
    #[garde(length(min = 2, max = 40))]
    tea: String,
    #[garde(range(min = 1, max = 100))]
    quantity: u32,
    #[garde(skip)]
    note: Option<String>,
}

enum InputError {
    Json(JsonRejection),
    Fields(garde::Report),
}

impl IntoResponse for InputError {
    fn into_response(self) -> Response {
        let (status, title, fields) = match self {
            InputError::Json(rejection) => (rejection.status(), rejection.body_text(), vec![]),
            InputError::Fields(report) => {
                let fields = report
                    .iter()
                    .map(|(path, error)| json!({ "field": path.to_string(), "message": error.message() }))
                    .collect();
                (StatusCode::UNPROCESSABLE_ENTITY, "validation failed".to_string(), fields)
            }
        };
        let body = json!({ "title": title, "status": status.as_u16(), "errors": fields });
        (status, [("content-type", "application/problem+json")], body.to_string()).into_response()
    }
}

struct Valid<T>(T);

impl<S, T> FromRequest<S> for Valid<T>
where
    S: Send + Sync,
    T: DeserializeOwned + Validate<Context = ()>,
{
    type Rejection = InputError;

    async fn from_request(request: Request, state: &S) -> Result<Self, InputError> {
        let Json(value) = Json::<T>::from_request(request, state).await.map_err(InputError::Json)?;
        value.validate().map_err(InputError::Fields)?;
        Ok(Valid(value))
    }
}

async fn create(Valid(order): Valid<NewOrder>) -> (StatusCode, String) {
    let note = order.note.unwrap_or_default();
    (StatusCode::CREATED, format!("{} x{} {note}", order.tea, order.quantity))
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let app = Router::new().route("/orders", post(create));
    for body in [
        r#"{"tea":"Sencha","quantity":2,"note":"gift"}"#,
        r#"{"tea":"S","quantity":0}"#,
        r#"{"tea":"Sencha"}"#,
    ] {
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
201 Created: Sencha x2 gift
422 Unprocessable Entity: {"errors":[{"field":"quantity","message":"lower than 1"},{"field":"tea","message":"length is lower than 2"}],"status":422,"title":"validation failed"}
422 Unprocessable Entity: {"errors":[],"status":422,"title":"Failed to deserialize the JSON body into the target type: missing field `quantity` at line 1 column 16"}
```

Walkthrough:

- **Both** errors are reported at once: the client fixes the form in one go.
- The handler gets an already checked value and cannot forget the check: its signature demands it.
- `body_text()` gives a ready description of a `Json` refusal.
- A field without rules must have `#[garde(skip)]`. This guards against forgotten fields.
- The content type `application/problem+json` belongs to the Problem Details format.

## A type instead of a check

A rule met in many places is better expressed by a type: `Quantity(u32)` with a `TryFrom<u32>` constructor and `#[serde(try_from = "u32")]`. Then a wrong value cannot be created anywhere, not only in the HTTP layer. The approach is called "parse, don't validate".

| Rule | Where to check |
|---|---|
| the form and range of a field | an extractor, a type |
| a relation of fields ("delivery needs an address") | a custom garde check or a type |
| the state of the database ("the name is taken") | the write operation and a constraint error |

Checking "the name is free" with a separate query is useless: another client gets in between it and the insert.

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [State and configuration](../04-state-and-configuration/overview.en.md)
- [Error handling (Rust)](../../../rust/modules/05-error-handling/overview.en.md)
- [Validation and errors (Go)](../../../go-web/modules/05-validation-and-errors/overview.en.md)
- [Errors and middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)

## Sources

- [garde](https://docs.rs/garde/0.23/garde/)
- [axum: customizing extractor responses](https://docs.rs/axum/0.8/axum/extract/index.html#customizing-extractor-responses)
- [Parse, don't validate](https://lexi-lambda.github.io/blog/2019/11/05/parse-don-t-validate/)
