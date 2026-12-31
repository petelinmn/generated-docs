---
title: "Упражнения: 07 · OpenAPI"
lang: ru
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

# Упражнения: 07 · OpenAPI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Опишите список

**Задача:** добавьте операцию `GET /teas`, возвращающую массив чая.

<details>
<summary>Решение</summary>


```rust
/// All teas
#[utoipa::path(get, path = "/teas", responses((status = 200, body = Vec<Tea>)))]
async fn list_teas() -> Json<Vec<Tea>> {
    Json(vec![])
}
```

И `.routes(routes!(list_teas))` в маршрутизаторе.


</details>

## 2. Каждый путь отвечает

**Задача:** напишите тест, который проверяет, что ни один описанный `GET` без параметров не возвращает 5xx.

<details>
<summary>Подсказка</summary>


Пройдите по `paths` спецификации и пропустите пути с `{`.


</details>

<details>
<summary>Решение</summary>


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

## 3. Уберите поле без поломки

**Задача:** поле ответа `price` (копейки) нужно заменить на `amount` с валютой. Составьте план.

<details>
<summary>Решение</summary>


1. Добавить `amount`, оставив `price`; пометить `price` устаревшим через `#[schema(deprecated)]`.
2. Сообщить срок и считать клиентов, которые ещё пользуются старым полем (например, по версии приложения).
3. Удалить `price` в новой версии API или после срока, когда таких клиентов не осталось.


</details>
