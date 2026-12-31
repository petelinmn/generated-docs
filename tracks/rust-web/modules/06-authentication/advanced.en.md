---
title: "06 · Authentication and security: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 06-authentication
part: 2
tags: [rust, axum, authentication, jwt, password-hashing, cors]
versions: "Rust 1.101, axum 0.8, argon2 0.6, jsonwebtoken 12"
status: draft
updated: 2026-12-31
---

# 06 · Authentication and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## JWT

A **JWT** is a signed record like "Ann, role admin, until 15:30". A service checks the signature and the expiry without going to the database. The content is not encrypted: anyone can read it.

```rust
use jsonwebtoken::{
    Algorithm, DecodingKey, EncodingKey, Header, Validation, decode, encode, get_current_timestamp,
};
use serde::{Deserialize, Serialize};

#[derive(Debug, Serialize, Deserialize)]
struct Claims {
    sub: String,
    role: String,
    aud: String,
    exp: u64,
}

fn token(key: &[u8], role: &str, exp: u64) -> anyhow::Result<String> {
    let claims = Claims { sub: "ann".into(), role: role.into(), aud: "tea-api".into(), exp };
    Ok(encode(&Header::default(), &claims, &EncodingKey::from_secret(key)?)?)
}

fn main() -> anyhow::Result<()> {
    let key = b"0123456789abcdef0123456789abcdef";
    let mut rules = Validation::new(Algorithm::HS256);
    rules.set_audience(&["tea-api"]);

    let now = get_current_timestamp();
    let cases = [
        ("valid", token(key, "admin", now + 900)?),
        ("expired", token(key, "admin", now - 900)?),
        ("foreign key", token(b"another key", "admin", now + 900)?),
    ];
    for (name, token) in cases {
        match decode::<Claims>(&token, &DecodingKey::from_secret(key)?, &rules) {
            Ok(data) => println!("{name}: {} {}", data.claims.sub, data.claims.role),
            Err(error) => println!("{name}: {error}"),
        }
    }
    Ok(())
}
```

```text
valid: ann admin
expired: ExpiredSignature
foreign key: InvalidSignature
```

Walkthrough:

- `Validation::new(HS256)` allows **one** algorithm. The `alg` header of the token itself must not be trusted.
- `aud` is checked too: a token issued for another service does not fit.
- The expiry is compared with a tolerance of 60 seconds (`leeway`) for clock differences.
- A token lives for minutes. It cannot be revoked, so a long-lived refresh token is given with it, kept in the database and revocable.

## Roles

```rust
use axum::{
    Extension, Router,
    body::Body,
    extract::Request,
    http::StatusCode,
    middleware::{self, Next},
    response::Response,
    routing::{delete, get},
};
use tower::ServiceExt;

#[derive(Clone)]
struct User {
    name: String,
    admin: bool,
}

// In a real service the user comes from a session or a token.
async fn authenticate(mut request: Request, next: Next) -> Result<Response, StatusCode> {
    let name = request
        .headers()
        .get("x-demo-user")
        .and_then(|value| value.to_str().ok())
        .ok_or(StatusCode::UNAUTHORIZED)?
        .to_string();
    let user = User { admin: name == "olga", name };
    request.extensions_mut().insert(user);
    Ok(next.run(request).await)
}

async fn admin_only(Extension(user): Extension<User>, request: Request, next: Next) -> Result<Response, StatusCode> {
    if !user.admin {
        return Err(StatusCode::FORBIDDEN);
    }
    Ok(next.run(request).await)
}

async fn me(Extension(user): Extension<User>) -> String {
    user.name
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let admin = Router::new()
        .route("/teas/{id}", delete(|| async { StatusCode::NO_CONTENT }))
        .route_layer(middleware::from_fn(admin_only));
    let app = Router::new()
        .route("/me", get(me))
        .merge(admin)
        .route_layer(middleware::from_fn(authenticate)); // runs first

    for (method, path, user) in [
        ("GET", "/me", None),
        ("GET", "/me", Some("ann")),
        ("DELETE", "/teas/1", Some("ann")),
        ("DELETE", "/teas/1", Some("olga")),
    ] {
        let mut request = Request::builder().method(method).uri(path);
        if let Some(user) = user {
            request = request.header("x-demo-user", user);
        }
        let response = app.clone().oneshot(request.body(Body::empty())?).await?;
        println!("{method} {path} {user:?}: {}", response.status());
    }
    Ok(())
}
```

```text
GET /me None: 401 Unauthorized
GET /me Some("ann"): 200 OK
DELETE /teas/1 Some("ann"): 403 Forbidden
DELETE /teas/1 Some("olga"): 204 No Content
```

- No user gives `401`; a user with too few rights gives `403`.
- The layer added last runs first: `authenticate`, then `admin_only`.
- `route_layer` does not fire for routes that do not exist, and they keep an honest `404`.

A role does not answer everything. "May Ann see order 7" depends on the order, and the condition goes into the query: `WHERE id = $1 AND user_id = $2`. Then a foreign order is indistinguishable from a missing one.

## CORS

A browser does not let a page from one address read answers of another until the server allows it:

```rust
use axum::{Router, body::Body, http::{HeaderValue, Method, Request, header}, routing::get};
use tower::ServiceExt;
use tower_http::cors::CorsLayer;

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let cors = CorsLayer::new()
        .allow_origin("https://shop.example.com".parse::<HeaderValue>()?)
        .allow_methods([Method::GET, Method::POST])
        .allow_headers([header::CONTENT_TYPE])
        .allow_credentials(true);
    let app = Router::new().route("/teas", get(|| async { "teas" })).layer(cors);

    for origin in ["https://shop.example.com", "https://evil.example.net"] {
        let request = Request::get("/teas").header(header::ORIGIN, origin).body(Body::empty())?;
        let response = app.clone().oneshot(request).await?;
        let allowed = response.headers().get(header::ACCESS_CONTROL_ALLOW_ORIGIN);
        println!("{origin}: {} {allowed:?}", response.status());
    }
    Ok(())
}
```

```text
https://shop.example.com: 200 OK Some("https://shop.example.com")
https://evil.example.net: 200 OK Some("https://shop.example.com")
```

In both answers the header names the one allowed address. The browser compares it with the address of the page and hides the answer from a foreign one. The request itself was **executed**, the code is 200: CORS only keeps the result from being read. A rights check is needed anyway. tower-http does not permit `Any` together with `allow_credentials`: it panics at startup.

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Authentication and security (Go)](../../../go-web/modules/06-authentication/overview.en.md)
- [The runtime and tasks (Rust async)](../../../rust-async/modules/02-runtime-and-tasks/overview.en.md)

## Sources

- [jsonwebtoken](https://docs.rs/jsonwebtoken/12/jsonwebtoken/)
- [RFC 8725: JWT best practices](https://www.rfc-editor.org/rfc/rfc8725)
- [CorsLayer](https://docs.rs/tower-http/latest/tower_http/cors/)
