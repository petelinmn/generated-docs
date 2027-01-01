---
title: "10 · Надёжность: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 10-reliability
part: 3
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 10 · Надёжность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [middleware](../03-middleware/basics.ru.md), [пределы и отказ](../../../rust-async/modules/12-design-patterns/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Перед праздниками в «Лавку чая» пришло в двадцать раз больше покупателей. Сервис не упал, но отвечал по минуте, и покупатели уходили, нажав «обновить» по пять раз. К концу модуля читатель умеет:

- ограничивать нагрузку и отказывать быстро;
- сообщать балансировщику, готов ли сервис;
- перезапускать сервис без потерянных заказов.

## Модель: кафе в час пик

В кафе двадцать мест. Если впустить двести человек, не поест никто: официанты не пройдут между столами. Поэтому на входе говорят «мест нет, приходите через десять минут». Перед закрытием табличку «открыто» снимают заранее, а тех, кто уже ест, не выгоняют.

```mermaid
flowchart LR
  B[balancer] -->|/ready?| S
  B --> L{free place?}
  subgraph S[service]
    L -->|no| R[503 + Retry-After]
    L -->|yes| H[handler]
  end
```

## Подготовка

```bash
cargo add tower --features util,limit,load-shed
```

## Предел одновременных запросов

```rust
use axum::{
    BoxError, Router, body::Body, error_handling::HandleErrorLayer, http::{Request, StatusCode}, routing::get,
};
use std::time::Duration;
use tokio::task::JoinSet;
use tower::{ServiceBuilder, ServiceExt, limit::GlobalConcurrencyLimitLayer};

async fn report() -> &'static str {
    tokio::time::sleep(Duration::from_millis(100)).await;
    "report"
}

fn app() -> Router {
    let protection = ServiceBuilder::new()
        .layer(HandleErrorLayer::new(|_: BoxError| async {
            (StatusCode::SERVICE_UNAVAILABLE, [("retry-after", "1")], "busy, try again")
        }))
        .load_shed() // no free place: an error at once, no queue
        .layer(GlobalConcurrencyLimitLayer::new(2));
    Router::new()
        .route("/report", get(report))
        .layer(protection)
        .route("/health", get(|| async { "ok" })) // added later: not limited
}

#[tokio::main]
async fn main() {
    let app = app();
    let mut clients = JoinSet::new();
    for _ in 0..5 {
        let request = Request::get("/report").body(Body::empty()).unwrap();
        let service = app.clone();
        clients.spawn(async move { service.oneshot(request).await.unwrap().status().as_u16() });
    }
    let mut answers = clients.join_all().await;
    answers.sort();
    println!("{answers:?}");
}
```

```text
[200, 200, 503, 503, 503]
```

Разбор:

- `GlobalConcurrencyLimitLayer` пускает двоих. Сам по себе он заставил бы остальных **ждать**.
- `load_shed` превращает «нет места» в ошибку, а `HandleErrorLayer` — ошибку в ответ `503`. Слои читаются сверху вниз, как путь запроса.
- `Retry-After` подсказывает хорошему клиенту, когда вернуться.
- `/health` добавлен после `layer` и под предел не попадает. Иначе балансировщик счёл бы перегруженный сервис мёртвым и перезапустил его в худший момент.

## Жив и готов

```rust
use axum::{Router, body::Body, extract::State, http::{Request, StatusCode}, routing::get};
use std::sync::Arc;
use std::sync::atomic::{AtomicBool, Ordering};
use tower::ServiceExt;

#[derive(Clone, Default)]
struct Health {
    ready: Arc<AtomicBool>,
}

async fn ready(State(health): State<Health>) -> StatusCode {
    if health.ready.load(Ordering::Relaxed) { StatusCode::OK } else { StatusCode::SERVICE_UNAVAILABLE }
}

fn app(health: Health) -> Router {
    Router::new()
        .route("/live", get(|| async { StatusCode::OK }))
        .route("/ready", get(ready))
        .with_state(health)
}

#[tokio::main]
async fn main() {
    let health = Health::default();
    let app = app(health.clone());
    for (moment, value) in [("starting", false), ("working", true), ("stopping", false)] {
        health.ready.store(value, Ordering::Relaxed);
        let mut line = format!("{moment}:");
        for path in ["/live", "/ready"] {
            let request = Request::get(path).body(Body::empty()).unwrap();
            let status = app.clone().oneshot(request).await.unwrap().status();
            line += &format!(" {path} {}", status.as_u16());
        }
        println!("{line}");
    }
}
```

```text
starting: /live 200 /ready 503
working: /live 200 /ready 200
stopping: /live 200 /ready 503
```

- **Живость** (liveness): процесс не завис. Отрицательный ответ означает «перезапустите меня».
- **Готовность** (readiness): можно слать запросы. Отрицательный — «пока не шлите».

База недоступна — это «не готов», а не «не жив»: перезапуск её не починит. Так спрашивает [Kubernetes](../../../kubernetes/overview.ru.md).

## Остановка

```rust
async fn stop_signal(health: Health) {
    let ctrl_c = tokio::signal::ctrl_c();
    #[cfg(unix)]
    {
        use tokio::signal::unix::{SignalKind, signal};
        let mut term = signal(SignalKind::terminate()).expect("a signal handler");
        tokio::select! { _ = ctrl_c => {}, _ = term.recv() => {} }
    }
    #[cfg(not(unix))]
    ctrl_c.await.expect("a signal handler");

    health.ready.store(false, Ordering::Relaxed); // the balancer stops sending requests
    tokio::time::sleep(Duration::from_secs(5)).await; // it needs time to notice
}

axum::serve(listener, app).with_graceful_shutdown(stop_signal(health)).await?;
```

Порядок: снять готовность, подождать, пока балансировщик заметит, и только потом закрыть вход и [дождаться начатых запросов](../../../rust-async/modules/05-timeouts-and-shutdown/basics.ru.md). Без паузы часть новых запросов придёт к закрытой двери.

> ⚠️ Проверить: реакция на SIGTERM в этом модуле запуском не проверена: примеры выполнялись на Windows.

## Когда использовать

| Приём | Где | Чем заменить |
|---|---|---|
| предел запросов | каждый сервис | предел в прокси, если он один на всех |
| отказ вместо очереди | ответ ждёт человек | очередь сообщений, если ждать можно |
| `/live`, `/ready` | есть балансировщик или оркестратор | не нужны одиночной программе |

Общие приёмы без привязки к языку — [паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md).

## Попробуйте сами

<details>
<summary>Удалите `.load_shed()`. Каким станет вывод?</summary>


Пять ответов `200`: лишние запросы подождут своей очереди.


</details>

<details>
<summary>Перенесите `/health` выше `.layer(…)`. Что случится под нагрузкой?</summary>


Проверка тоже получит `503`, и сервис перезапустят.


</details>

## Ошибки новичка

- ❌ Бесконечная очередь → ✅ предел и `503`.
- ❌ Проверка базы в `/live` → ✅ в `/ready`.
- ❌ Немедленное завершение по сигналу → ✅ плавная остановка.

## Итоги

- Предел защищает тех, кого ещё можно обслужить.
- Готовность управляет потоком запросов.
- Остановка — это процедура, а не мгновение.

**Дальше:** как увидеть, что происходит внутри, — [модуль 11](../11-observability/overview.ru.md).

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Проектирование асинхронных программ](../../../rust-async/modules/12-design-patterns/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Безопасность API](../../../application-security/modules/11-api-security/overview.ru.md)

## Источники

- [tower::load_shed](https://docs.rs/tower/0.5/tower/load_shed/index.html)
- [GlobalConcurrencyLimitLayer](https://docs.rs/tower/0.5/tower/limit/struct.GlobalConcurrencyLimitLayer.html)
- [axum: error handling](https://docs.rs/axum/0.8/axum/error_handling/index.html)
