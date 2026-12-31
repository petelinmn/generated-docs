---
title: "Exercises: 07 · OpenAPI"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 07-openapi
part: 2
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · OpenAPI

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Describe a list

**Task:** add the operation `GET /teas` returning an array of teas.

<details>
<summary>Solution</summary>


```rust
/// All teas
#[utoipa::path(get, path = "/teas", responses((status = 200, body = Vec<Tea>)))]
async fn list_teas() -> Json<Vec<Tea>> {
    Json(vec![])
}
```

And `.routes(routes!(list_teas))` in the router.


</details>

## 2. Every path answers

**Task:** write a test checking that no described `GET` without parameters returns 5xx.

<details>
<summary>Hint</summary>


Walk through `paths` of the specification and skip paths with `{`.


</details>

<details>
<summary>Solution</summary>


```rust
let spec = serde_json::to_value(&api)?;
for (path, methods) in spec["paths"].as_object().unwrap() {
    if methods["get"].is_null() || path.contains('{') {
        continue;
    }
    let request = Request::get(path).body(Body::empty())?;
    let status = app.clone().oneshot(request).await?.status();
    assert!(!status.is_server_error(), "{path}: {status}");
}
```


</details>

## 3. Remove a field without breaking

**Task:** the response field `price` (kopecks) must be replaced by `amount` with a currency. Make a plan.

<details>
<summary>Solution</summary>


1. Add `amount` keeping `price`; mark `price` outdated with `#[schema(deprecated)]`.
2. Announce a date and count the clients still using the old field (for example by the app version).
3. Remove `price` in a new API version or after the date when no such clients are left.


</details>
