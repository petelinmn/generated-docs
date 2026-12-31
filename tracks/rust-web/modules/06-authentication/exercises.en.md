---
title: "Exercises: 06 · Authentication and security"
lang: en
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

# Exercises: 06 · Authentication and security

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Signing out

**Task:** add `POST /logout`.

<details>
<summary>Solution</summary>


```rust
async fn logout(State(state): State<AppState>, headers: HeaderMap) -> impl IntoResponse {
    if let Some(id) = cookie(&headers, "sid") {
        state.sessions.lock().unwrap().remove(id);
    }
    (StatusCode::NO_CONTENT, [(header::SET_COOKIE, "sid=; Max-Age=0; Path=/")])
}
```

The main thing is to delete the record on the server. Clearing the cookie alone is not enough: a stolen tag would go on working.


</details>

## 2. JWT as an extractor

**Task:** get `Claims` from the header `Authorization: Bearer …`.

<details>
<summary>Hint</summary>


`axum-extra` with the `typed-header` feature parses the header itself.


</details>

<details>
<summary>Solution</summary>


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

## 3. A limit on simultaneous sign-ins

**Task:** do not let a hundred sign-ins take two gigabytes of memory.

<details>
<summary>Solution</summary>


Put an `Arc<Semaphore>` with a few permits into the state and take one before `spawn_blocking`: `let _permit = state.hashing.acquire().await`. The rest wait; with `try_acquire` they get a 503 at once.


</details>
