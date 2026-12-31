---
title: "Exercises: 01 · axum, hyper and Tower"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 01-axum-hyper-tower
part: 1
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# Exercises: 01 · axum, hyper and Tower

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Service version

**Task:** add `GET /version` returning the version from `Cargo.toml`.

<details>
<summary>Solution</summary>


```rust
.route("/version", get(|| async { env!("CARGO_PKG_VERSION") }))
```


</details>

## 2. An API prefix

**Task:** move the products under `/api/v1`.

<details>
<summary>Hint</summary>


`nest`.


</details>

<details>
<summary>Solution</summary>


```rust
let v1 = Router::new()
    .route("/products", get(list))
    .route("/products/{id}", get(show));
let app = Router::new().nest("/api/v1", v1);
```


</details>

## 3. Two parameters

**Task:** `GET /shops/{shop}/products/{id}`.

<details>
<summary>Solution</summary>


```rust
async fn show(Path((shop, id)): Path<(String, u32)>) -> String {
    format!("{shop}/{id}")
}
```


</details>
