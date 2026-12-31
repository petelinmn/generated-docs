---
title: "10 · Надёжность"
lang: ru
track: rust-web
kind: module
doc: overview
slug: 10-reliability
part: 3
levels: [1, 2, 3, 4]
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 10 · Надёжность

🌐 **Русский** · [English](overview.en.md)

> Надёжный сервис знает свой предел: лишние запросы он отклоняет сразу, частых клиентов притормаживает, а при перезапуске доводит начатое.

## Коротко

Модуль разбирает пределы одновременных запросов, проверки `live` и `ready`, лимиты частоты, идемпотентные операции и порядок слоёв.

## Ключевые идеи

- Очередь без предела превращает перегрузку в отказ для всех.
- `503` сразу полезнее, чем ответ через минуту.
- «Жив» и «готов» — разные вопросы.
- Лимит частоты делит ресурсы между клиентами.
- Повтор запроса не должен повторять действие.

## Минимальный пример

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

## Когда использовать и когда нет

| Угроза | Защита |
|---|---|
| всплеск нагрузки | предел одновременных запросов |
| один клиент занимает всё | лимит частоты по ключу |
| повторы и двойные нажатия | ключ идемпотентности |
| выпуск новой версии | готовность и плавная остановка |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | предел одновременных запросов, проверки готовности, остановка |
| [2. Продвинутая теория](advanced.ru.md) | лимиты частоты, идемпотентный `POST`, слои по порядку |
| [3. Экспертная теория](expert.ru.md) | сколько запросов разрешить, медленные клиенты, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 10-reliability level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 10-reliability level 6` |

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Проектирование асинхронных программ](../../../rust-async/modules/12-design-patterns/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Безопасность API](../../../application-security/modules/11-api-security/overview.ru.md)
- [11 · Надёжность (Go web)](../../../go-web/modules/11-reliability/overview.ru.md)
