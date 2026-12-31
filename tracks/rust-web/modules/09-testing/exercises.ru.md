---
title: "Упражнения: 09 · Тестирование сервиса"
lang: ru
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

# Упражнения: 09 · Тестирование сервиса

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Второй заказ

**Задача:** проверьте, что у двух заказов разные номера.

<details>
<summary>Решение</summary>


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

## 2. Все маршруты закрыты

**Задача:** напишите проверку, что без входа отвечают только `/health` и `/login`.

<details>
<summary>Подсказка</summary>


Список путей держите рядом с маршрутами или берите из OpenAPI.


</details>

<details>
<summary>Решение</summary>


```rust
#[tokio::test]
async fn everything_else_needs_a_login() {
    for (method, path) in [("GET", "/orders/1"), ("POST", "/orders"), ("DELETE", "/orders/1")] {
        let (status, _) = send(&app(), method, path, json!({})).await;
        assert_eq!(status, StatusCode::UNAUTHORIZED, "{method} {path}");
    }
}
```

Список из OpenAPI лучше ручного: новый маршрут попадёт в проверку сам.


</details>

## 3. Найдите слабый тест

**Задача:** что не так с проверкой `assert!(response.status().is_success())` после `DELETE /orders/1`?

<details>
<summary>Решение</summary>


Обработчик, который ничего не удаляет, её пройдёт. Нужно проверить последствия: последующий `GET /orders/1` отвечает 404, а другие заказы на месте.


</details>
