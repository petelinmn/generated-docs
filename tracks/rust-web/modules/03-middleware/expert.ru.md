---
title: "03 · Middleware: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 03-middleware
part: 1
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# 03 · Middleware: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Свой Layer

`from_fn` достаточно для большинства случаев. Отдельный тип нужен для настраиваемого слоя, пригодного вне axum:

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::Request;
use axum::routing::get;
use std::sync::Arc;
use std::sync::atomic::{AtomicUsize, Ordering};
use std::task::{Context, Poll};
use tower::{Layer, Service, ServiceExt};

#[derive(Clone)]
struct CountLayer(Arc<AtomicUsize>);

impl<S> Layer<S> for CountLayer {
    type Service = Count<S>;

    fn layer(&self, inner: S) -> Self::Service {
        Count { inner, hits: self.0.clone() }
    }
}

#[derive(Clone)]
struct Count<S> {
    inner: S,
    hits: Arc<AtomicUsize>,
}

impl<S: Service<Request>> Service<Request> for Count<S> {
    type Response = S::Response;
    type Error = S::Error;
    type Future = S::Future;

    fn poll_ready(&mut self, cx: &mut Context<'_>) -> Poll<Result<(), Self::Error>> {
        self.inner.poll_ready(cx)
    }

    fn call(&mut self, request: Request) -> Self::Future {
        self.hits.fetch_add(1, Ordering::Relaxed);
        self.inner.call(request)
    }
}

#[tokio::main]
async fn main() {
    let hits = Arc::new(AtomicUsize::new(0));
    let app = Router::new().route("/", get(|| async {})).layer(CountLayer(hits.clone()));
    for _ in 0..3 {
        app.clone().oneshot(Request::new(Body::empty())).await.unwrap();
    }
    println!("hits: {}", hits.load(Ordering::Relaxed));
}
```

```text
hits: 3
```

`Layer` строит сервис, а сервис реализует `poll_ready` и `call`. Готовность передаётся внутреннему сервису.

## Способы подключения

| Способ | Действует на |
|---|---|
| `Router::layer` | все добавленные ранее маршруты и `fallback` |
| `Router::route_layer` | только совпавшие маршруты |
| `MethodRouter::layer` | методы одного маршрута |
| обёртка всего `Router` снаружи | и выбор маршрута тоже |

## Подвохи

- Переписать URI слоем `Router::layer` уже поздно: маршрут выбран. Для этого оборачивают `Router` целиком.
- Слой, чей сервис возвращает ошибку, требует `HandleErrorLayer`: у axum ошибка сервиса должна быть `Infallible`.
- `route_layer` на пустом маршрутизаторе паникует.
- Состояние в слое разделяют между копиями через `Arc`: сервисы клонируются.
- Таймаут уничтожает будущее обработчика, но не отменяет уже порождённые задачи.

## Вопросы с собеседований

<details>
<summary>Что такое middleware?</summary>


Код вокруг обработчика.


</details>

<details>
<summary>Какой слой внешний при двух `layer`?</summary>


Добавленный последним.


</details>

<details>
<summary>Чем `route_layer` отличается от `layer`?</summary>


Не действует на несовпавшие пути.


</details>

<details>
<summary>Как передать данные обработчику?</summary>


Расширения запроса.


</details>

<details>
<summary>Как прервать обработку?</summary>


Вернуть ответ, не вызывая `next`.


</details>

<details>
<summary>Что такое `ServiceBuilder`?</summary>


Сборка слоёв в порядке прохождения запроса.


</details>

<details>
<summary>Что происходит при таймауте?</summary>


Будущее уничтожается, клиент получает заданный статус.


</details>

<details>
<summary>Зачем `HandleErrorLayer`?</summary>


Превратить ошибку сервиса в ответ.


</details>

<details>
<summary>Почему состояние слоя в `Arc`?</summary>


Сервисы клонируются.


</details>

<details>
<summary>Когда писать свой `Layer`?</summary>


Когда нужен переиспользуемый настраиваемый слой.


</details>

## Чек-лист code review

- Порядок слоёв продуман.
- Открытые и закрытые маршруты разделены.
- Есть таймаут и лимит тела.
- Секреты не попадают в журнал.
- Ошибки слоёв превращаются в ответы.

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [axum, hyper и Tower](../01-axum-hyper-tower/overview.ru.md)
- [Middleware (Go)](../../../go-web/modules/03-middleware/overview.ru.md)
- [Ошибки и middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)

## Источники

- [Writing middleware](https://docs.rs/axum/0.8/axum/middleware/index.html#writing-middleware)
- [HandleErrorLayer](https://docs.rs/axum/0.8/axum/error_handling/struct.HandleErrorLayer.html)
