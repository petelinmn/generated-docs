---
title: "05 · Ошибки и проверка входа: продвинутая теория"
lang: ru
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

# 05 · Ошибки и проверка входа: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Извлекатель, который проверяет

Крейт `garde` описывает правила атрибутами (`cargo add garde --features derive`). Свой извлекатель `Valid<T>` разбирает JSON, проверяет поля и приводит оба вида отказов к одному формату:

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

Разбор:

- Сообщены **обе** ошибки сразу: клиент исправит форму за один раз.
- Обработчик получает уже проверенное значение и не может забыть о проверке: сигнатура её требует.
- `body_text()` даёт готовое описание отказа `Json`.
- Поле без правил обязано иметь `#[garde(skip)]`. Это защита от забытых полей.
- Тип содержимого `application/problem+json` принадлежит формату Problem Details.

## Тип вместо проверки

Правило, которое встречается во многих местах, лучше выразить типом: `Quantity(u32)` с конструктором `TryFrom<u32>` и `#[serde(try_from = "u32")]`. Тогда неверное значение нельзя создать нигде, а не только в HTTP-слое. Этот подход называют «разбирай, а не проверяй» (parse, don't validate).

| Правило | Где проверять |
|---|---|
| форма и диапазон поля | извлекатель, тип |
| связь полей («доставка требует адрес») | пользовательская проверка garde или тип |
| состояние базы («имя занято») | операция записи и ошибка ограничения |

Проверку «имя свободно» отдельным запросом делать бесполезно: между ней и вставкой успеет другой клиент.

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Состояние и конфигурация](../04-state-and-configuration/overview.ru.md)
- [Обработка ошибок (Rust)](../../../rust/modules/05-error-handling/overview.ru.md)
- [Валидация и ошибки (Go)](../../../go-web/modules/05-validation-and-errors/overview.ru.md)
- [Ошибки и middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)

## Источники

- [garde](https://docs.rs/garde/0.23/garde/)
- [axum: customizing extractor responses](https://docs.rs/axum/0.8/axum/extract/index.html#customizing-extractor-responses)
- [Parse, don't validate](https://lexi-lambda.github.io/blog/2019/11/05/parse-don-t-validate/)
