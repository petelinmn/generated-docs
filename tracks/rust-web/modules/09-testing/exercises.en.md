---
title: "Exercises: 09 · Testing a service"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 09-testing
part: 2
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# Exercises: 09 · Testing a service

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A second order

**Task:** check that two orders have different numbers.

<details>
<summary>Solution</summary>


```rust
#[tokio::test]
async fn orders_get_different_ids() {
    let app = app();
    let (_, first) = send(&app, "POST", "/orders", json!({"tea": "sencha"})).await;
    let (_, second) = send(&app, "POST", "/orders", json!({"tea": "puer"})).await;
    assert_ne!(first["id"], second["id"]);
}
```


</details>

## 2. All routes are closed

**Task:** write a check that only `/health` and `/login` answer without a login.

<details>
<summary>Hint</summary>


Keep the list of paths next to the routes or take it from OpenAPI.


</details>

<details>
<summary>Solution</summary>


```rust
#[tokio::test]
async fn everything_else_needs_a_login() {
    for (method, path) in [("GET", "/orders/1"), ("POST", "/orders"), ("DELETE", "/orders/1")] {
        let (status, _) = send(&app(), method, path, json!({})).await;
        assert_eq!(status, StatusCode::UNAUTHORIZED, "{method} {path}");
    }
}
```

A list from OpenAPI is better than a manual one: a new route gets into the check by itself.


</details>

## 3. Find the weak test

**Task:** what is wrong with the check `assert!(response.status().is_success())` after `DELETE /orders/1`?

<details>
<summary>Solution</summary>


A handler that deletes nothing passes it. The consequences must be checked: a following `GET /orders/1` answers 404, while other orders are in place.


</details>
