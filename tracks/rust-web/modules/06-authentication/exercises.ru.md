---
title: "Упражнения: 06 · Аутентификация и безопасность"
lang: ru
track: rust-web
kind: module
doc: exercises
slug: 06-authentication
part: 2
tags: [rust, axum, authentication, jwt, password-hashing, cors]
versions: "Rust 1.101, axum 0.8, argon2 0.6, jsonwebtoken 12"
status: draft
updated: 2026-12-31
---

# Упражнения: 06 · Аутентификация и безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Выход

**Задача:** добавьте `POST /logout`.

<details>
<summary>Решение</summary>


```rust
async fn logout(State(state): State<AppState>, headers: HeaderMap) -> impl IntoResponse {
    if let Some(id) = cookie(&headers, "sid") {
        state.sessions.lock().unwrap().remove(id);
    }
    (StatusCode::NO_CONTENT, [(header::SET_COOKIE, "sid=; Max-Age=0; Path=/")])
}
```

Главное — удалить запись на сервере. Одной очистки cookie мало: украденный номерок продолжил бы работать.


</details>

## 2. JWT как извлекатель

**Задача:** получите `Claims` из заголовка `Authorization: Bearer …`.

<details>
<summary>Подсказка</summary>


`axum-extra` с функцией `typed-header` разбирает заголовок сам.


</details>

<details>
<summary>Решение</summary>


```rust
impl FromRequestParts<AppState> for Claims {
    type Rejection = StatusCode;

    async fn from_request_parts(parts: &mut Parts, state: &AppState) -> Result<Self, StatusCode> {
        let token = parts
            .headers
            .get(header::AUTHORIZATION)
            .and_then(|value| value.to_str().ok())
            .and_then(|value| value.strip_prefix("Bearer "))
            .ok_or(StatusCode::UNAUTHORIZED)?;
        decode::<Claims>(token, &state.key, &state.rules)
            .map(|data| data.claims)
            .map_err(|_| StatusCode::UNAUTHORIZED)
    }
}
```


</details>

## 3. Предел одновременных входов

**Задача:** не дайте сотне входов занять два гигабайта памяти.

<details>
<summary>Решение</summary>


Положите в состояние `Arc<Semaphore>` на несколько разрешений и получайте одно перед `spawn_blocking`: `let _permit = state.hashing.acquire().await`. Остальные подождут; при `try_acquire` они сразу получат 503.


</details>
