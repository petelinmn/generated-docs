---
title: "07 · OpenAPI"
lang: en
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

🌐 [Русский](overview.ru.md) · **English**

> OpenAPI is a machine-readable description of an HTTP API. In Rust it is convenient to obtain it from the same types that serve requests, so that the documentation does not fall behind the code.

## In short

The module shows describing an API with `utoipa`, constraints and security schemes, checking incompatible changes and generating a client.

## Key ideas

- A specification is a contract on which documentation, clients and checks work.
- `ToSchema` describes a type, `#[utoipa::path]` a handler.
- `OpenApiRouter` registers a route and its description in one line.
- The macro does not compare response codes with the body of the handler.
- A specification stored in the repository makes contract changes visible in review.

## Minimal example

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

## When to use it and when not

| Situation | Choice |
|---|---|
| an API for other teams and clients | OpenAPI from code |
| the contract is agreed before development | a handwritten specification, code from it |
| internal calls with streams | gRPC |
| one Rust client of your own | a shared crate with types |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | an API description from types and handlers, serving the specification |
| [2. Advanced](advanced.en.md) | constraints, errors, security, checking changes in CI |
| [3. Expert](expert.en.md) | code from a specification, versions, how utoipa works, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 07-openapi level 5` |
| 6. Tests | not created yet — `/learn rust-web 07-openapi level 6` |

## Related materials

- [Errors and validation](../05-errors-and-validation/overview.en.md)
- [Authentication and security](../06-authentication/overview.en.md)
- [OpenAPI in ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
- [07 · Contract and OpenAPI (Go web)](../../../go-web/modules/07-openapi/overview.en.md)
