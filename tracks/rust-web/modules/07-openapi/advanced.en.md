---
title: "07 · OpenAPI: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 07-openapi
part: 2
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# 07 · OpenAPI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Constraints, errors, security

```rust
use serde::{Deserialize, Serialize};
use utoipa::{
    IntoParams, Modify, OpenApi, ToSchema,
    openapi::security::{Http, HttpAuthScheme, SecurityScheme},
};

#[derive(Deserialize, ToSchema)]
#[serde(rename_all = "camelCase", deny_unknown_fields)]
struct NewOrder {
    #[schema(minimum = 1, maximum = 100)]
    quantity: u32,
    #[schema(min_length = 1, max_length = 200)]
    delivery_address: String,
    payment: Payment,
}

#[derive(Deserialize, ToSchema)]
#[serde(tag = "kind", rename_all = "lowercase")]
enum Payment {
    Cash,
    Card { token: String },
}

#[derive(Serialize, ToSchema)]
struct Problem {
    title: String,
    status: u16,
}

#[derive(Deserialize, IntoParams)]
#[into_params(parameter_in = Query)]
struct Paging {
    /// Page size
    #[param(minimum = 1, maximum = 100, default = 20)]
    limit: Option<u32>,
}

/// Place an order
#[utoipa::path(
    post,
    path = "/orders",
    params(Paging),
    request_body = NewOrder,
    responses(
        (status = 201, description = "Created", headers(("location" = String))),
        (status = 422, description = "Invalid order", body = Problem, content_type = "application/problem+json"),
    ),
    security(("token" = []))
)]
async fn create() {}

struct Security;

impl Modify for Security {
    fn modify(&self, openapi: &mut utoipa::openapi::OpenApi) {
        let bearer = SecurityScheme::Http(Http::new(HttpAuthScheme::Bearer));
        openapi.components.get_or_insert_default().add_security_scheme("token", bearer);
    }
}

#[derive(OpenApi)]
#[openapi(paths(create), modifiers(&Security))]
struct ApiDoc;

fn main() -> anyhow::Result<()> {
    let spec = serde_json::to_value(ApiDoc::openapi())?;
    let schemas = &spec["components"]["schemas"];
    println!("{}", schemas["NewOrder"]["properties"]);
    println!("required {}", schemas["NewOrder"]["required"]);
    println!("{}", schemas["Payment"]["oneOf"][1]);
    println!("{}", spec["paths"]["/orders"]["post"]["parameters"][0]);
    println!("{}", spec["components"]["securitySchemes"]);
    Ok(())
}
```

```text
{"deliveryAddress":{"maxLength":200,"minLength":1,"type":"string"},"payment":{"$ref":"#/components/schemas/Payment"},"quantity":{"format":"int32","maximum":100,"minimum":1,"type":"integer"}}
required ["quantity","deliveryAddress","payment"]
{"properties":{"kind":{"enum":["card"],"type":"string"},"token":{"type":"string"}},"required":["token","kind"],"type":"object"}
{"description":"Page size","in":"query","name":"limit","required":false,"schema":{"default":20,"format":"int32","maximum":100,"minimum":1,"type":"integer"}}
{"token":{"scheme":"bearer","type":"http"}}
```

Walkthrough:

- `utoipa` understands `serde` attributes: `deliveryAddress` is written as the client sees it, and the tagged enum became a `oneOf` with a `kind` field.
- `minimum` and `max_length` only **describe**. The [validation layer](../05-errors-and-validation/advanced.en.md) checks them: without it a request with `quantity: 1000` passes. Keep the numbers in shared constants.
- `IntoParams` describes a query string with the same struct that `Query` accepts.
- A security scheme is added through `Modify`; `security(…)` merely tells of it. Access is still checked by an [extractor](../06-authentication/basics.en.md).

## A specification in the repository

A test compares the current description with the saved file:

```rust
#[test]
fn specification_is_up_to_date() {
    let current = ApiDoc::openapi().to_pretty_json().unwrap();
    let saved = std::fs::read_to_string("openapi.json").unwrap_or_default();
    if std::env::var_os("UPDATE_SPEC").is_some() {
        std::fs::write("openapi.json", current).unwrap();
    } else {
        assert!(current.trim() == saved.trim(), "run UPDATE_SPEC=1 cargo test");
    }
}
```

A contract change becomes visible in review: `openapi.json` changes in the pull request. Then incompatible changes are found automatically. The principle:

```rust
use serde_json::{Value, json};
use std::collections::BTreeSet;

fn names(list: &Value) -> BTreeSet<&str> {
    list.as_array().into_iter().flatten().filter_map(Value::as_str).collect()
}

/// Changes that break existing clients. A demo: real tools check much more.
fn breaking(old: &Value, new: &Value) -> Vec<String> {
    let mut problems = Vec::new();
    for (path, methods) in old["paths"].as_object().unwrap() {
        for method in methods.as_object().unwrap().keys() {
            if new["paths"][path][method].is_null() {
                problems.push(format!("removed {method} {path}"));
            }
        }
    }
    let new_schemas = &new["components"]["schemas"];
    for (name, schema) in old["components"]["schemas"].as_object().unwrap() {
        let required = names(&schema["required"]);
        for field in names(&new_schemas[name]["required"]).difference(&required) {
            problems.push(format!("{name}.{field} became required"));
        }
    }
    problems
}

fn main() {
    let old = json!({
        "paths": { "/teas": { "get": {} }, "/teas/{id}": { "get": {}, "delete": {} } },
        "components": { "schemas": { "NewOrder": { "required": ["quantity"] } } }
    });
    let new = json!({
        "paths": { "/teas": { "get": {}, "post": {} }, "/teas/{id}": { "get": {} } },
        "components": { "schemas": { "NewOrder": { "required": ["quantity", "address"] } } }
    });
    for problem in breaking(&old, &new) {
        println!("{problem}");
    }
}
```

```text
removed delete /teas/{id}
NewOrder.address became required
```

The added `POST` hinders nobody. The removed `DELETE` and the new mandatory field break existing clients. Ready tools such as `oasdiff` know hundreds of such rules, including those for responses, where everything is the other way round: there **removing** fields is dangerous.

| Change | In a request | In a response |
|---|---|---|
| a new optional field | safe | safe if the client tolerates extra fields |
| a new mandatory field | breaks | safe |
| removing a field | breaks with `deny_unknown_fields` | breaks |
| a new enum value | safe | may break |

## Related materials

- [Errors and validation](../05-errors-and-validation/overview.en.md)
- [Authentication and security](../06-authentication/overview.en.md)
- [OpenAPI in ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [ToSchema](https://docs.rs/utoipa/6.0.0/utoipa/derive.ToSchema.html)
- [Modify](https://docs.rs/utoipa/6.0.0/utoipa/trait.Modify.html)
- [oasdiff](https://github.com/oasdiff/oasdiff)
