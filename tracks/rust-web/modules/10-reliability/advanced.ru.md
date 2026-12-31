---
title: "10 · Надёжность: продвинутая теория"
lang: ru
track: rust-web
kind: module
doc: advanced
slug: 10-reliability
part: 3
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 10 · Надёжность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Лимит частоты

Предел одновременных запросов защищает сервис, но не делит его честно: один скрипт займёт все места. **Лимит частоты** (rate limit) считает запросы каждого клиента. Алгоритм «ведро с жетонами» (token bucket): жетоны капают с постоянной скоростью, запрос тратит один, полное ведро разрешает короткий всплеск.

```rust
use axum::{
    Router,
    body::Body,
    extract::{Request, State},
    http::StatusCode,
    middleware::{self, Next},
    response::{IntoResponse, Response},
    routing::get,
};
use std::collections::HashMap;
use std::sync::{Arc, Mutex};
use std::time::Instant;
use tower::ServiceExt;

struct Bucket {
    tokens: f64,
    filled: Instant,
}

#[derive(Clone)]
struct Limiter {
    size: f64,
    per_second: f64,
    buckets: Arc<Mutex<HashMap<String, Bucket>>>,
}

impl Limiter {
    /// Ok, or how many seconds to wait.
    fn take(&self, client: &str) -> Result<(), u64> {
        let mut buckets = self.buckets.lock().unwrap();
        let now = Instant::now();
        let bucket = buckets
            .entry(client.to_string())
            .or_insert(Bucket { tokens: self.size, filled: now });
        let earned = now.duration_since(bucket.filled).as_secs_f64() * self.per_second;
        bucket.tokens = (bucket.tokens + earned).min(self.size);
        bucket.filled = now;
        if bucket.tokens >= 1.0 {
            bucket.tokens -= 1.0;
            Ok(())
        } else {
            Err(((1.0 - bucket.tokens) / self.per_second).ceil() as u64)
        }
    }
}

async fn limit(State(limiter): State<Limiter>, request: Request, next: Next) -> Response {
    let key = request.headers().get("x-api-key").and_then(|value| value.to_str().ok());
    match limiter.take(key.unwrap_or("anonymous")) {
        Ok(()) => next.run(request).await,
        Err(wait) => (StatusCode::TOO_MANY_REQUESTS, [("retry-after", wait.to_string())]).into_response(),
    }
}

#[tokio::main]
async fn main() {
    let limiter = Limiter { size: 3.0, per_second: 0.5, buckets: Arc::default() };
    let app = Router::new()
        .route("/teas", get(|| async { "teas" }))
        .layer(middleware::from_fn_with_state(limiter, limit));

    for client in ["ann", "ann", "ann", "ann", "bob"] {
        let request = Request::get("/teas").header("x-api-key", client).body(Body::empty()).unwrap();
        let response = app.clone().oneshot(request).await.unwrap();
        println!("{client}: {} {:?}", response.status().as_u16(), response.headers().get("retry-after"));
    }
}
```

```text
ann: 200 None
ann: 200 None
ann: 200 None
ann: 429 Some("2")
bob: 200 None
```

Разбор:

- Энн истратила три жетона, а новый появляется раз в две секунды: об этом говорит `Retry-After`. Боба это не касается.
- Ключ — пользователь или ключ API. Адрес IP хуже: за одним адресом бывает офис, а `X-Forwarded-For` верят, только если его ставит свой прокси.
- Записи о давно ушедших клиентах надо удалять, иначе карта растёт бесконечно. Это умеет крейт `tower_governor`.
- На нескольких экземплярах счётчики свои у каждого. Общий лимит держат в [Redis](../../../redis/overview.ru.md) или в прокси.

## Повторный `POST`

```rust
use axum::{Json, Router, body::Body, extract::State, http::{HeaderMap, Request, StatusCode}, routing::post};
use std::collections::HashMap;
use std::sync::atomic::{AtomicU32, Ordering};
use std::sync::{Arc, Mutex};
use std::time::Duration;
use tokio::sync::OnceCell;
use tower::ServiceExt;

static CHARGES: AtomicU32 = AtomicU32::new(0);

type Answers = Arc<Mutex<HashMap<String, Arc<OnceCell<u32>>>>>;

async fn charge() -> u32 {
    tokio::time::sleep(Duration::from_millis(50)).await;
    CHARGES.fetch_add(1, Ordering::SeqCst) + 1 // the payment number
}

async fn pay(State(answers): State<Answers>, headers: HeaderMap) -> Result<Json<u32>, StatusCode> {
    let key = headers.get("idempotency-key").and_then(|value| value.to_str().ok());
    let key = key.ok_or(StatusCode::BAD_REQUEST)?.to_string();
    let cell = answers.lock().unwrap().entry(key).or_default().clone();
    Ok(Json(*cell.get_or_init(charge).await))
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/payments", post(pay)).with_state(Answers::default());
    let send = |key: &str| {
        let request = Request::post("/payments").header("idempotency-key", key).body(Body::empty());
        let service = app.clone();
        async move {
            let response = service.oneshot(request.unwrap()).await.unwrap();
            axum::body::to_bytes(response.into_body(), 100).await.unwrap()
        }
    };
    // a double click, then a late retry, then a new payment
    let (first, second) = tokio::join!(send("k1"), send("k1"));
    println!("{first:?} {second:?} {:?} {:?}", send("k1").await, send("k2").await);
    println!("charges: {}", CHARGES.load(Ordering::SeqCst));
}
```

```text
b"1" b"1" b"1" b"2"
charges: 2
```

Разбор:

- Два одновременных нажатия получили один платёж: вторая задача ждала `OnceCell` первой.
- Поздний повтор вернул сохранённый ответ, а новый ключ создал новый платёж.
- В настоящем сервисе ключ и ответ хранят в базе в одной транзакции с платежом: память теряется при перезапуске. Уникальный индекс по ключу решает гонку между экземплярами.
- Вместе с ключом хранят отпечаток тела: тот же ключ с другой суммой — ошибка клиента, `422`.

## Порядок слоёв

Снаружи внутрь: идентификатор запроса → журнал → перехват паники → предел размера и времени → отказ при перегрузке → аутентификация → лимит по пользователю → обработчик. Дешёвые отказы стоят раньше дорогих проверок, а журнал видит всё.

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Проектирование асинхронных программ](../../../rust-async/modules/12-design-patterns/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Безопасность API](../../../application-security/modules/11-api-security/overview.ru.md)

## Источники

- [tower_governor](https://docs.rs/tower_governor/latest/tower_governor/)
- [RFC 6585: 429](https://www.rfc-editor.org/rfc/rfc6585#section-4)
- [Stripe: idempotent requests](https://docs.stripe.com/api/idempotent_requests)
