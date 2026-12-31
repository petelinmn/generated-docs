---
title: "Exercises: 03 · Middleware"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 03-middleware
part: 1
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# Exercises: 03 · Middleware

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A response header

**Task:** add `x-shop: tea` to all responses.

<details>
<summary>Solution</summary>


```rust
async fn shop_header(request: Request, next: Next) -> Response {
    let mut response = next.run(request).await;
    response.headers_mut().insert("x-shop", HeaderValue::from_static("tea"));
    response
}
```


</details>

## 2. Processing time

**Task:** record how long a request took.

<details>
<summary>Hint</summary>


An `Instant` before `next.run`.


</details>

<details>
<summary>Solution</summary>


```rust
let start = Instant::now();
let response = next.run(request).await;
println!("{} ms", start.elapsed().as_millis());
response
```


</details>

## 3. Configurable middleware

**Task:** pass the expected token from outside.

<details>
<summary>Solution</summary>


```rust
let layer = middleware::from_fn_with_state(token.clone(), require_token);
// async fn require_token(State(token): State<Arc<str>>, request: Request, next: Next) -> ...
```


</details>
