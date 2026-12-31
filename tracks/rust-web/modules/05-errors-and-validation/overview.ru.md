---
title: "05 · Ошибки и проверка входа"
lang: ru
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

# 05 · Ошибки и проверка входа

🌐 **Русский** · [English](overview.en.md)

> Обработчик возвращает `Result`, а один тип ошибки превращает её в ответ: код, понятный текст клиенту, подробности в журнал.

## Коротко

Модуль разбирает тип ошибки приложения, проверку полей и единый формат отказов.

## Ключевые идеи

- Ошибка обработчика должна реализовать `IntoResponse`.
- `#[from]` позволяет писать `?`.
- Клиент видит причину, если может её исправить; внутренние сведения остаются в журнале.
- Разбор JSON и проверка правил — разные шаги.
- Свой извлекатель даёт одинаковые ответы во всём сервисе.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| два-три маршрута | `Result<T, StatusCode>` |
| сервис с базой и клиентами | перечисление `AppError` |
| прототип | обёртка над `anyhow::Error` с кодом 500 |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | тип ошибки приложения, `IntoResponse`, `?` в обработчике |
| [2. Продвинутая теория](advanced.ru.md) | проверка полей с garde, свой извлекатель, единый формат |
| [3. Экспертная теория](expert.ru.md) | Problem Details, паники, утечки сведений, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 05-errors-and-validation level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 05-errors-and-validation level 6` |

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Состояние и конфигурация](../04-state-and-configuration/overview.ru.md)
- [Обработка ошибок (Rust)](../../../rust/modules/05-error-handling/overview.ru.md)
- [Валидация и ошибки (Go)](../../../go-web/modules/05-validation-and-errors/overview.ru.md)
- [Ошибки и middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)
