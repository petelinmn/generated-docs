---
title: "07 · OpenAPI: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 07-openapi
part: 2
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# 07 · OpenAPI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-extractors-and-responses/basics.en.md), [module 05](../05-errors-and-validation/basics.en.md) · **Time:** ~1 h

## What this module is about

Another team writes the mobile app of the "Tea Stall". They ask which addresses exist, which fields are mandatory, what comes on an error. A wiki document becomes outdated in a week. By the end of the module the reader can:

- obtain an API description from code;
- serve it and show it as a page;
- understand what in the description the compiler checks and what it does not.

## Model: the menu and the kitchen

A restaurant menu promises dishes. If one person writes the menu and another cooks, one day the menu will hold a dish that does not exist. It is more reliable to print the menu from the cards the kitchen cooks by.

**OpenAPI** is the format of such a menu: a JSON or YAML file listing addresses, parameters, bodies and responses. The file is called a **specification**, and the description of one data type in it a **schema**.

```mermaid
flowchart LR
  T[Rust types] --> S[openapi.json]
  H[handlers] --> S
  S --> D[documentation page]
  S --> C[generated clients]
  S --> K[compatibility check]
```

## Setup

The project of [module 01](../01-axum-hyper-tower/basics.en.md):

```bash
cargo add utoipa --features axum_extras
cargo add utoipa-axum serde_json anyhow
cargo add serde --features derive
```

## A description from code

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

Walkthrough:

- `ToSchema` turned the struct into a schema. `///` comments became descriptions, `Option` an optional field: it is absent from `required`, and the type allows `null`.
- `#[utoipa::path]` describes a handler: the method, the path, parameters and responses. The function name became the `operationId`: methods of a generated client are named after it.
- `routes!(get_tea)` adds both the route and the description. Forgetting one of the two is impossible.
- `split_for_parts` gives an ordinary `Router` and the finished specification. It is served at `/openapi.json`.

## What the compiler checks

| Statement | Checked? |
|---|---|
| the fields and types of a schema | yes, from the struct itself |
| the path and the method | yes, with `routes!` the route is built from the description |
| response codes | **no**: `404` is written by hand |
| the type of a parameter | no, if given in `params` separately |

So the description of errors is backed by [tests](../05-errors-and-validation/basics.en.md): a request for a missing tea must return 404.

## A documentation page

Swagger UI, Scalar or Redoc display a specification. For axum there are ready crates `utoipa-swagger-ui` and `utoipa-scalar`: they add a route with the page.

> ⚠️ Verify: the crates with documentation pages are described from their documentation and were not run in the module.

## When to use

| Criterion | From code | A handwritten specification |
|---|---|---|
| a divergence from the code | unlikely | needs a check |
| agreeing before development | inconvenient | convenient |
| entry threshold | attributes | knowledge of the format |
| one contract for several languages | no | yes |

Analogues: [FastAPI](../../../fastapi/overview.en.md) builds the description by itself from annotations; in [ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.en.md) it is a built-in feature. In Rust the attributes are written explicitly.

## Try it yourself

<details>
<summary>Remove `Option` from `origin`. What changes in the schema?</summary>


`origin` gets into `required`, and the type becomes just `string`.


</details>

<details>
<summary>Delete the line `status = 404` from the attribute. Does the build break?</summary>


No. The handler still returns 404, but the clients do not learn of it.


</details>

## Beginner mistakes

- ❌ Believing that the description of responses is checked → ✅ tests.
- ❌ Giving a database entity as a response schema → ✅ a separate response type.
- ❌ Renaming a function without thinking of the `operationId` → ✅ set it explicitly.

## Summary

- A specification is a contract with clients.
- Types and routes get into it from code.
- A person describes responses and errors, and tests check them.

**Next:** the service itself becomes a client of a foreign API: [module 08](../08-http-client/overview.en.md).

## Related materials

- [Errors and validation](../05-errors-and-validation/overview.en.md)
- [Authentication and security](../06-authentication/overview.en.md)
- [OpenAPI in ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [utoipa](https://docs.rs/utoipa/6.0.0/utoipa/)
- [utoipa-axum](https://docs.rs/utoipa-axum/0.3.0/utoipa_axum/)
- [OpenAPI 3.1](https://spec.openapis.org/oas/v3.1.0.html)
