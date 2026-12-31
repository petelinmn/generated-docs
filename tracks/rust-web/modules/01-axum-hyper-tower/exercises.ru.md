---
title: "Упражнения: 01 · axum, hyper и Tower"
lang: ru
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

# Упражнения: 01 · axum, hyper и Tower

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Версия сервиса

**Задача:** добавьте `GET /version`, возвращающий версию из `Cargo.toml`.

<details>
<summary>Решение</summary>


```rust
.route("/version", get(|| async { env!("CARGO_PKG_VERSION") }))
```


</details>

## 2. Префикс API

**Задача:** перенесите товары под `/api/v1`.

<details>
<summary>Подсказка</summary>


`nest`.


</details>

<details>
<summary>Решение</summary>


```rust
let v1 = Router::new()
    .route("/products", get(list))
    .route("/products/{id}", get(show));
let app = Router::new().nest("/api/v1", v1);
```


</details>

## 3. Два параметра

**Задача:** `GET /shops/{shop}/products/{id}`.

<details>
<summary>Решение</summary>


```rust
async fn show(Path((shop, id)): Path<(String, u32)>) -> String {
    format!("{shop}/{id}")
}
```


</details>
