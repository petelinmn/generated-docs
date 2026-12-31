---
title: "Упражнения: 03 · Middleware"
lang: ru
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

# Упражнения: 03 · Middleware

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Заголовок ответа

**Задача:** добавляйте ко всем ответам `x-shop: tea`.

<details>
<summary>Решение</summary>


```rust
async fn shop_header(request: Request, next: Next) -> Response {
    let mut response = next.run(request).await;
    response.headers_mut().insert("x-shop", HeaderValue::from_static("tea"));
    response
}
```


</details>

## 2. Время обработки

**Задача:** записывайте, сколько длился запрос.

<details>
<summary>Подсказка</summary>


`Instant` до `next.run`.


</details>

<details>
<summary>Решение</summary>


```rust
let start = Instant::now();
let response = next.run(request).await;
println!("{} ms", start.elapsed().as_millis());
response
```


</details>

## 3. Middleware с настройкой

**Задача:** передайте ожидаемый токен извне.

<details>
<summary>Решение</summary>


```rust
let layer = middleware::from_fn_with_state(token.clone(), require_token);
// async fn require_token(State(token): State<Arc<str>>, request: Request, next: Next) -> ...
```


</details>
