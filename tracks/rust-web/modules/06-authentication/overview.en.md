---
title: "06 · Authentication and security"
lang: en
track: rust-web
kind: module
doc: overview
slug: 06-authentication
part: 2
levels: [1, 2, 3, 4]
tags: [rust, axum, authentication, jwt, password-hashing, cors]
versions: "Rust 1.101, axum 0.8, argon2 0.6, jsonwebtoken 12"
status: draft
updated: 2026-12-31
---

# 06 · Authentication and security

🌐 [Русский](overview.ru.md) · **English**

> A password is stored as an Argon2 hash, signing in gives a session or a token, and an extractor turns a request into a user.

## In short

The module covers password sign-in, sessions in a cookie, JWT, roles and CORS settings in axum.

## Key ideas

- Authentication answers "who is it", authorization "is it allowed".
- A password hash is slow on purpose and is computed outside Tokio threads.
- A session identifier is random and lies in a cookie with `HttpOnly`, `Secure`, `SameSite`.
- A JWT is checked without a database but is hard to revoke.
- CORS is a rule for the browser, not a protection of the server.

## Minimal example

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

## When to use it and when not

| Situation | Solution |
|---|---|
| a website with a browser | a session in a cookie |
| services calling each other | a short-lived JWT |
| sign-in through an external system, SSO | a ready OIDC provider |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a password hash, a session in a cookie, a user extractor |
| [2. Advanced](advanced.en.md) | JWT, roles, CORS |
| [3. Expert](expert.en.md) | CSRF, brute force, TLS, headers, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 06-authentication level 5` |
| 6. Tests | not created yet — `/learn rust-web 06-authentication level 6` |

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Authentication and security (Go)](../../../go-web/modules/06-authentication/overview.en.md)
- [The runtime and tasks (Rust async)](../../../rust-async/modules/02-runtime-and-tasks/overview.en.md)
- [05 · UI frameworks (Rust Wasm)](../../../rust-wasm/modules/05-frameworks/overview.en.md)
