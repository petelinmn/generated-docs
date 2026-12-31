---
title: "06 · Authentication and security: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 06-authentication
part: 2
tags: [rust, axum, authentication, jwt, password-hashing, cors]
versions: "Rust 1.101, axum 0.8, argon2 0.6, jsonwebtoken 12"
status: draft
updated: 2026-12-31
---

# 06 · Authentication and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-errors-and-validation/basics.en.md) · **Time:** ~1.5 h

## What this module is about

A "Tea Stall" customer must see their own orders and not those of others. HTTP does not remember who sent the previous request, so a proof has to be attached every time. By the end of the module the reader can:

- store passwords so that a database leak does not reveal them;
- give out a session after sign-in;
- get the user in a handler.

## Model: a cloakroom

A guest shows a passport once and gets a tag. After that the tag is enough: the attendant finds the record by it. **Authentication** is checking the passport, a **session** is the record in the cloakroom log, and its identifier is the tag. **Authorization** is a separate question: is this guest let backstage.

```mermaid
sequenceDiagram
  participant B as browser
  participant S as service
  B->>S: POST /login name, password
  S->>S: verify the hash, create a session
  S-->>B: Set-Cookie: sid=random
  B->>S: GET /orders + Cookie: sid=random
  S->>S: find the session, know the user
  S-->>B: orders of ann
```

## Setup

The project of [module 05](../05-errors-and-validation/basics.en.md) and crates: `cargo add argon2 getrandom`.

## A password

```rust
use argon2::{
    Argon2,
    password_hash::{PasswordHasher, PasswordVerifier, phc::PasswordHash},
};

fn main() -> anyhow::Result<()> {
    let argon2 = Argon2::default();
    let first = argon2.hash_password(b"green tea")?.to_string();
    let second = argon2.hash_password(b"green tea")?.to_string();
    println!("{}", &first[..31]);
    println!("same password, equal hashes: {}", first == second);

    let stored = PasswordHash::new(&first)?;
    println!("right: {}", argon2.verify_password(b"green tea", &stored).is_ok());
    println!("wrong: {}", argon2.verify_password(b"black tea", &stored).is_ok());
    Ok(())
}
```

```text
$argon2id$v=19$m=19456,t=2,p=1$
same password, equal hashes: false
right: true
wrong: false
```

Walkthrough:

- What is stored is not the password but a **hash**, the result of an irreversible function. A leaked table has to be guessed.
- Two hashes of one password differ: a random **salt** is added to each. So tables computed in advance are useless.
- The string contains the algorithm and its parameters: 19 MiB of memory and two passes. They can be raised later, and old hashes stay verifiable.
- SHA-256 does not suit passwords: it is fast, and a graphics card tries billions of variants a second.

## Sign-in and a session

```rust
use argon2::{
    Argon2,
    password_hash::{PasswordHasher, PasswordVerifier, phc::PasswordHash},
};
use axum::{
    Json, Router,
    body::Body,
    extract::{FromRequestParts, State},
    http::{HeaderMap, Request, StatusCode, header, request::Parts},
    response::{IntoResponse, Response},
    routing::{get, post},
};
use serde::{Deserialize, Serialize};
use std::collections::HashMap;
use std::sync::{Arc, Mutex};
use tower::ServiceExt;

#[derive(Clone)]
struct AppState {
    password_hash: Arc<str>, // of the only user, "ann"
    sessions: Arc<Mutex<HashMap<String, String>>>,
}

#[derive(Deserialize, Serialize)]
struct Login {
    name: String,
    password: String,
}

async fn login(State(state): State<AppState>, Json(form): Json<Login>) -> Result<Response, StatusCode> {
    let hash = state.password_hash.clone();
    let password = form.password;
    let valid = tokio::task::spawn_blocking(move || {
        let stored = PasswordHash::new(&hash).expect("a stored hash is well formed");
        Argon2::default().verify_password(password.as_bytes(), &stored).is_ok()
    })
    .await
    .map_err(|_| StatusCode::INTERNAL_SERVER_ERROR)?;
    if !valid || form.name != "ann" {
        return Err(StatusCode::UNAUTHORIZED); // the same answer for both reasons
    }

    let mut bytes = [0u8; 32];
    getrandom::fill(&mut bytes).map_err(|_| StatusCode::INTERNAL_SERVER_ERROR)?;
    let id: String = bytes.iter().map(|b| format!("{b:02x}")).collect();
    let cookie = format!("sid={id}; HttpOnly; Secure; SameSite=Lax; Path=/; Max-Age=3600");
    state.sessions.lock().unwrap().insert(id, form.name);
    Ok((StatusCode::NO_CONTENT, [(header::SET_COOKIE, cookie)]).into_response())
}

struct User(String);

fn cookie<'a>(headers: &'a HeaderMap, name: &str) -> Option<&'a str> {
    let cookies = headers.get(header::COOKIE)?.to_str().ok()?;
    cookies.split("; ").find_map(|pair| pair.strip_prefix(name)?.strip_prefix('='))
}

impl FromRequestParts<AppState> for User {
    type Rejection = StatusCode;

    async fn from_request_parts(parts: &mut Parts, state: &AppState) -> Result<Self, StatusCode> {
        let id = cookie(&parts.headers, "sid").ok_or(StatusCode::UNAUTHORIZED)?;
        let sessions = state.sessions.lock().unwrap();
        sessions.get(id).cloned().map(User).ok_or(StatusCode::UNAUTHORIZED)
    }
}

async fn orders(User(name): User) -> String {
    format!("orders of {name}")
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let hash = Argon2::default().hash_password(b"green tea")?.to_string();
    let state = AppState { password_hash: hash.into(), sessions: Arc::default() };
    let app = Router::new()
        .route("/login", post(login))
        .route("/orders", get(orders))
        .with_state(state);

    let mut session = String::new();
    for password in ["black tea", "green tea"] {
        let body = serde_json::to_string(&Login { name: "ann".into(), password: password.into() })?;
        let request = Request::post("/login")
            .header("content-type", "application/json")
            .body(Body::from(body))?;
        let response = app.clone().oneshot(request).await?;
        println!("login with {password}: {}", response.status());
        if let Some(value) = response.headers().get(header::SET_COOKIE) {
            let (pair, attributes) = value.to_str()?.split_once("; ").unwrap();
            println!("cookie attributes: {attributes}");
            session = pair.to_string();
        }
    }

    for cookie in ["sid=guess", session.as_str()] {
        let request = Request::get("/orders").header(header::COOKIE, cookie).body(Body::empty())?;
        println!("orders: {}", app.clone().oneshot(request).await?.status());
    }
    Ok(())
}
```

```text
login with black tea: 401 Unauthorized
login with green tea: 204 No Content
cookie attributes: HttpOnly; Secure; SameSite=Lax; Path=/; Max-Age=3600
orders: 401 Unauthorized
orders: 200 OK
```

Walkthrough:

- A wrong password and an unknown name give one answer, `401`. Otherwise a stranger would learn which names exist.
- Checking a hash takes tens of milliseconds of processor time, so it is in [`spawn_blocking`](../../../rust-async/modules/02-runtime-and-tasks/overview.en.md).
- The session identifier is 32 random bytes from the operating system: it cannot be guessed.
- `HttpOnly` hides the cookie from JavaScript, `Secure` allows it only over HTTPS, `SameSite=Lax` does not send it with foreign forms.
- `User` is an [extractor](../02-extractors-and-responses/basics.en.md). A handler with a `User` parameter cannot be called without signing in: the check is impossible to forget.

The sessions here lie in memory so that the example is complete. In a service they are kept in a database or Redis, otherwise a restart signs everyone out. A ready solution is the `tower-sessions` crate.

## When to use

| Criterion | A session in a cookie | JWT | An external provider (OIDC) |
|---|---|---|---|
| revoking access | delete the record | hard before expiry | at the provider |
| access to storage | on every request | no | no |
| for whom | a browser | services, mobile apps | a company, sign-in with Google |
| you hold passwords | yes | yes | no |

## Try it yourself

<details>
<summary>Remove `Secure` from the cookie. What is the danger?</summary>


The browser will send it over plain HTTP too, where anyone in the same network can read the tag.


</details>

<details>
<summary>Delete the `User` parameter of `orders`. What changes?</summary>


The route becomes open. That is why protected routes are handily gathered in a separate router with middleware.


</details>

## Beginner mistakes

- ❌ A password in the database or the log → ✅ an Argon2 hash.
- ❌ A session identifier that is the user's number → ✅ 32 random bytes.
- ❌ The message "no such user" → ✅ a general "wrong name or password".

## Summary

- Passwords are stored as a slow salted hash.
- A session is proved by a random identifier in a protected cookie.
- An extractor makes the check mandatory.
- "Who" and "is it allowed" are different checks.

**Next:** how to describe the API so that a client knows about sign-in and errors: [module 07 in the roadmap](../../overview.en.md).

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Authentication and security (Go)](../../../go-web/modules/06-authentication/overview.en.md)
- [The runtime and tasks (Rust async)](../../../rust-async/modules/02-runtime-and-tasks/overview.en.md)

## Sources

- [argon2](https://docs.rs/argon2/0.6/argon2/)
- [OWASP: password storage](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [MDN: Set-Cookie](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie)
