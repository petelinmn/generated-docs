---
title: "07 · OpenAPI"
lang: ru
track: rust-web
kind: module
doc: overview
slug: 07-openapi
part: 2
levels: [1, 2, 3, 4]
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# 07 · OpenAPI

🌐 **Русский** · [English](overview.en.md)

> OpenAPI — машинно-читаемое описание HTTP API. В Rust его удобно получать из тех же типов, которые обслуживают запросы, чтобы документация не отставала от кода.

## Коротко

Модуль показывает описание API через `utoipa`, ограничения и схемы безопасности, проверку несовместимых изменений и генерацию клиента.

## Ключевые идеи

- Спецификация — договор, по которому работают документация, клиенты и проверки.
- `ToSchema` описывает тип, `#[utoipa::path]` — обработчик.
- `OpenApiRouter` регистрирует маршрут и описание одной строкой.
- Макрос не сверяет коды ответов с телом обработчика.
- Сохранённая в репозитории спецификация делает изменения договора видимыми в ревью.

## Минимальный пример

```rust
use axum::{Json, extract::Path, http::StatusCode, routing::get};
use serde::{Deserialize, Serialize};
use utoipa::{OpenApi, ToSchema};
use utoipa_axum::{router::OpenApiRouter, routes};

/// A tea in the catalogue.
#[derive(Serialize, Deserialize, ToSchema)]
struct Tea {
    id: u32,
    /// Name shown to customers
    #[schema(example = "Sencha")]
    name: String,
    /// Price in kopecks
    price: u32,
    origin: Option<String>,
}

/// One tea by its number
#[utoipa::path(
    get,
    path = "/teas/{id}",
    params(("id" = u32, Path, description = "Tea number")),
    responses(
        (status = 200, description = "Found", body = Tea),
        (status = 404, description = "No such tea"),
    )
)]
async fn get_tea(Path(id): Path<u32>) -> Result<Json<Tea>, StatusCode> {
    if id != 1 {
        return Err(StatusCode::NOT_FOUND);
    }
    Ok(Json(Tea { id, name: "Sencha".into(), price: 45000, origin: None }))
}

#[derive(OpenApi)]
#[openapi(info(title = "Tea Stall", version = "1.0.0"))]
struct ApiDoc;

fn main() -> anyhow::Result<()> {
    let (router, api) = OpenApiRouter::with_openapi(ApiDoc::openapi())
        .routes(routes!(get_tea))
        .split_for_parts();

    let text = api.to_pretty_json()?;
    let _app: axum::Router = router.route("/openapi.json", get(|| async { Json(api) }));

    let spec: serde_json::Value = serde_json::from_str(&text)?;
    println!("openapi {}", spec["openapi"]);
    println!("{}", serde_json::to_string_pretty(&spec["components"]["schemas"]["Tea"])?);
    let operation = &spec["paths"]["/teas/{id}"]["get"];
    println!("{}: {}", operation["operationId"], operation["summary"]);
    for (status, answer) in operation["responses"].as_object().unwrap() {
        println!("{status}: {}", answer["description"]);
    }
    Ok(())
}
```

```text
openapi "3.1.0"
{
  "description": "A tea in the catalogue.",
  "properties": {
    "id": {
      "format": "int32",
      "minimum": 0,
      "type": "integer"
    },
    "name": {
      "description": "Name shown to customers",
      "example": "Sencha",
      "type": "string"
    },
    "origin": {
      "type": [
        "string",
        "null"
      ]
    },
    "price": {
      "description": "Price in kopecks",
      "format": "int32",
      "minimum": 0,
      "type": "integer"
    }
  },
  "required": [
    "id",
    "name",
    "price"
  ],
  "type": "object"
}
"get_tea": "One tea by its number"
200: "Found"
404: "No such tea"
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| API для других команд и клиентов | OpenAPI из кода |
| договор согласуют до разработки | спецификация вручную, код из неё |
| внутренние вызовы с потоками | gRPC |
| один свой клиент на Rust | общий крейт с типами |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | описание API из типов и обработчиков, раздача спецификации |
| [2. Продвинутая теория](advanced.ru.md) | ограничения, ошибки, безопасность, проверка изменений в CI |
| [3. Экспертная теория](expert.ru.md) | код из спецификации, версии, устройство utoipa, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 07-openapi level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 07-openapi level 6` |

## Связанные материалы

- [Ошибки и проверка данных](../05-errors-and-validation/overview.ru.md)
- [Аутентификация и безопасность](../06-authentication/overview.ru.md)
- [OpenAPI в ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [07 · Контракт и OpenAPI (Go web)](../../../go-web/modules/07-openapi/overview.ru.md)
