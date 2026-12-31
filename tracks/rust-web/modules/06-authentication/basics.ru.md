---
title: "06 · Аутентификация и безопасность: базовая теория"
lang: ru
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

# 06 · Аутентификация и безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-errors-and-validation/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Покупатель «Лавки чая» должен видеть свои заказы и не видеть чужие. HTTP не помнит, кто прислал прошлый запрос, поэтому доказательство нужно прикладывать каждый раз. К концу модуля читатель умеет:

- хранить пароли так, чтобы утечка базы их не раскрыла;
- выдавать сессию после входа;
- получать пользователя в обработчике.

## Модель: гардероб

Гость один раз показывает паспорт и получает номерок. Дальше достаточно номерка: гардеробщик находит по нему запись. **Аутентификация** (authentication) — проверка паспорта, **сессия** (session) — запись в журнале гардероба, а её идентификатор — номерок. **Авторизация** (authorization) — отдельный вопрос: пускают ли этого гостя за кулисы.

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

## Подготовка

Проект из [модуля 05](../05-errors-and-validation/basics.ru.md) и крейты: `cargo add argon2 getrandom`.

## Пароль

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

Разбор:

- Хранится не пароль, а **хеш** — результат необратимой функции. Утёкшую таблицу придётся подбирать.
- Два хеша одного пароля разные: в каждый добавлена случайная **соль** (salt). Поэтому заранее посчитанные таблицы бесполезны.
- Строка содержит алгоритм и параметры: 19 МиБ памяти и два прохода. Их можно увеличить позже, старые хеши останутся проверяемыми.
- SHA-256 для паролей не годится: он быстрый, и видеокарта перебирает миллиарды вариантов в секунду.

## Вход и сессия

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

Разбор:

- Неверный пароль и неизвестное имя дают один ответ, `401`. Иначе посторонний узнал бы, какие имена существуют.
- Проверка хеша занимает десятки миллисекунд процессора, поэтому она в [`spawn_blocking`](../../../rust-async/modules/02-runtime-and-tasks/overview.ru.md).
- Идентификатор сессии — 32 случайных байта от операционной системы: угадать его нельзя.
- `HttpOnly` прячет cookie от JavaScript, `Secure` разрешает её только по HTTPS, `SameSite=Lax` не отправляет её с чужих форм.
- `User` — [извлекатель](../02-extractors-and-responses/basics.ru.md). Обработчик с параметром `User` нельзя вызвать без входа: проверку невозможно забыть.

Сессии здесь лежат в памяти, чтобы пример был целым. В сервисе их хранят в базе или Redis, иначе перезапуск выгонит всех. Готовое решение — крейт `tower-sessions`.

## Когда использовать

| Критерий | Сессия в cookie | JWT | Внешний провайдер (OIDC) |
|---|---|---|---|
| отозвать доступ | удалить запись | трудно до истечения | у провайдера |
| обращение к хранилищу | на каждый запрос | нет | нет |
| для кого | браузер | сервисы, мобильные приложения | компания, вход через Google |
| пароли у вас | да | да | нет |

## Попробуйте сами

<details>
<summary>Уберите `Secure` из cookie. Чем это опасно?</summary>


Браузер отправит её и по обычному HTTP, где номерок прочитает любой в той же сети.


</details>

<details>
<summary>Удалите параметр `User` у `orders`. Что изменится?</summary>


Маршрут станет открытым. Поэтому защищённые маршруты удобно собирать в отдельный маршрутизатор с middleware.


</details>

## Ошибки новичка

- ❌ Пароль в базе или журнале → ✅ хеш Argon2.
- ❌ Идентификатор сессии — номер пользователя → ✅ случайные 32 байта.
- ❌ Сообщение «такого пользователя нет» → ✅ общее «неверное имя или пароль».

## Итоги

- Пароли хранят медленным хешем с солью.
- Сессию подтверждает случайный идентификатор в защищённой cookie.
- Извлекатель делает проверку обязательной.
- «Кто» и «можно ли» — разные проверки.

**Дальше:** как описать API, чтобы клиент знал о входе и ошибках: [модуль 07 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Аутентификация и безопасность (Go)](../../../go-web/modules/06-authentication/overview.ru.md)
- [Среда выполнения и задачи (Rust async)](../../../rust-async/modules/02-runtime-and-tasks/overview.ru.md)

## Источники

- [argon2](https://docs.rs/argon2/0.6/argon2/)
- [OWASP: password storage](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [MDN: Set-Cookie](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie)
