---
title: "06 · Аутентификация и безопасность: продвинутая теория"
lang: ru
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

# 06 · Аутентификация и безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## JWT

**JWT** — подписанная запись вида «Анна, роль admin, до 15:30». Сервис проверяет подпись и срок, не обращаясь к базе. Содержимое не зашифровано: его прочитает любой.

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

Разбор:

- `Validation::new(HS256)` разрешает **один** алгоритм. Верить заголовку `alg` из самого токена нельзя.
- Проверяется и `aud`: токен, выданный для другого сервиса, не подойдёт.
- Срок сверяется с допуском 60 секунд (`leeway`) на расхождение часов.
- Токен живёт минуты. Отозвать его нельзя, поэтому вместе с ним выдают долгоживущий refresh-токен, который хранится в базе и отзывается.

## Роли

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

- Нет пользователя — `401`, есть, но прав мало — `403`.
- Слой, добавленный последним, выполняется первым: сначала `authenticate`, затем `admin_only`.
- `route_layer` не срабатывает для несуществующих маршрутов, и на них остаётся честный `404`.

Роль отвечает не на всё. «Может ли Анна видеть заказ 7» зависит от заказа, и условие ставят в запрос: `WHERE id = $1 AND user_id = $2`. Чужой заказ тогда неотличим от несуществующего.

## CORS

Браузер не даёт странице с одного адреса читать ответы другого, пока сервер не разрешит:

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

В обоих ответах заголовок называет один разрешённый адрес. Браузер сравнит его с адресом страницы и для чужой ответ скроет. Сам запрос при этом **выполнен**, код 200: CORS лишь не позволит прочитать результат. Проверка прав нужна всё равно. Разрешать `Any` вместе с `allow_credentials` tower-http не даёт: это паника при запуске.

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Аутентификация и безопасность (Go)](../../../go-web/modules/06-authentication/overview.ru.md)
- [Среда выполнения и задачи (Rust async)](../../../rust-async/modules/02-runtime-and-tasks/overview.ru.md)

## Источники

- [jsonwebtoken](https://docs.rs/jsonwebtoken/12/jsonwebtoken/)
- [RFC 8725: JWT best practices](https://www.rfc-editor.org/rfc/rfc8725)
- [CorsLayer](https://docs.rs/tower-http/latest/tower_http/cors/)
