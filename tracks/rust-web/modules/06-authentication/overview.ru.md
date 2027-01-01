---
title: "06 · Аутентификация и безопасность"
lang: ru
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

# 06 · Аутентификация и безопасность

🌐 **Русский** · [English](overview.en.md)

> Пароль хранится как хеш Argon2, вход выдаёт сессию или токен, а извлекатель превращает запрос в пользователя.

## Коротко

Модуль разбирает вход по паролю, сессии в cookie, JWT, роли и настройку CORS в axum.

## Ключевые идеи

- Аутентификация отвечает «кто это», авторизация — «можно ли».
- Хеш пароля намеренно медленный, его считают вне потоков Tokio.
- Идентификатор сессии случаен и лежит в cookie с `HttpOnly`, `Secure`, `SameSite`.
- JWT проверяется без базы, но его трудно отозвать.
- CORS — правило для браузера, а не защита сервера.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| сайт с браузером | сессия в cookie |
| сервисы вызывают друг друга | короткий JWT |
| вход через внешнюю систему, SSO | готовый провайдер OIDC |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | хеш пароля, сессия в cookie, извлекатель пользователя |
| [2. Продвинутая теория](advanced.ru.md) | JWT, роли, CORS |
| [3. Экспертная теория](expert.ru.md) | CSRF, перебор, TLS, заголовки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 06-authentication level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 06-authentication level 6` |

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Аутентификация и безопасность (Go)](../../../go-web/modules/06-authentication/overview.ru.md)
- [Среда выполнения и задачи (Rust async)](../../../rust-async/modules/02-runtime-and-tasks/overview.ru.md)
- [05 · Фреймворки интерфейса (Rust Wasm)](../../../rust-wasm/modules/05-frameworks/overview.ru.md)
