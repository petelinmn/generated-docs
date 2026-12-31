---
title: "05 · Ошибки и проверка входа: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 05-errors-and-validation
part: 2
tags: [rust, axum, error-handling, validation, problem-details]
versions: "Rust 1.101, axum 0.8, garde 0.23"
status: draft
updated: 2026-12-31
---

# 05 · Ошибки и проверка входа: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Problem Details

RFC 9457 задаёт поля ответа об ошибке. Все они необязательны, свои поля добавлять можно.

| Поле | Смысл |
|---|---|
| `type` | URI вида ошибки, по нему ветвится клиент |
| `title` | краткое название, одинаковое для вида |
| `status` | код состояния |
| `detail` | что случилось в этот раз |
| `instance` | где: например, идентификатор запроса |

Клиенту нужен устойчивый машинный признак. Менять тексты можно, а `type` — часть контракта.

## Коды состояния

| Ситуация | Код |
|---|---|
| JSON не разбирается | 400 |
| нет входа в систему | 401 |
| прав недостаточно | 403 |
| нет такого объекта | 404 |
| конфликт с текущим состоянием | 409 |
| тело слишком велико | 413 |
| поля не прошли проверку | 422 |
| слишком часто | 429 |
| наша ошибка | 500 |
| временно недоступно | 503 |

## Паника в обработчике

По умолчанию паника завершает задачу соединения, и клиент видит обрыв без ответа. Слой `CatchPanicLayer` (функция `catch-panic` крейта tower-http) превращает её в 500:

```rust
use axum::{Router, body::Body, http::Request, routing::get};
use tower::ServiceExt;
use tower_http::catch_panic::CatchPanicLayer;

async fn broken() -> &'static str {
    let prices: Vec<u32> = Vec::new();
    println!("first price {}", prices[0]);
    "ok"
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    std::panic::set_hook(Box::new(|info| println!("log: {}", info.payload_as_str().unwrap_or("?"))));
    let app = Router::new().route("/", get(broken)).layer(CatchPanicLayer::new());
    let response = app.oneshot(Request::get("/").body(Body::empty())?).await?;
    println!("{}", response.status());
    Ok(())
}
```

```text
log: index out of bounds: the len is 0 but the index is 0
500 Internal Server Error
```

При `panic = "abort"` в профиле сборки перехватывать нечего: процесс завершится.

## Подвохи

- Порядок слоёв: `CatchPanicLayer` должен стоять снаружи обработчика, но внутри журналирования, иначе запись о запросе потеряется.
- Запись одной ошибки на каждом уровне засоряет журнал. Пишут один раз — там, где она превращается в ответ.
- Ошибки `4xx` не пишут с уровнем `ERROR`: их вызывают клиенты, и оповещения станут бесполезны.
- Ответ «пользователь не найден» при входе позволяет перебирать адреса. Для входа причина всегда общая.
- `HandleErrorLayer` нужен для middleware Tower, возвращающих ошибку: axum требует, чтобы сервис не падал (`Infallible`).

## Вопросы с собеседований

<details>
<summary>Что нужно, чтобы обработчик возвращал `Result<T, E>`?</summary>


И `T`, и `E` реализуют `IntoResponse`.


</details>

<details>
<summary>Как работает `?` с разными ошибками?</summary>


Через `From` в тип ошибки функции.


</details>

<details>
<summary>Чем 400 отличается от 422?</summary>


В первом случае тело не удалось разобрать, во втором оно понятно, но неприемлемо.


</details>

<details>
<summary>Почему нельзя возвращать текст внутренней ошибки?</summary>


Он раскрывает устройство системы.


</details>

<details>
<summary>Когда выбрать `anyhow`, а когда `thiserror`?</summary>


`thiserror` — когда вызывающий различает варианты, `anyhow` — когда ошибка лишь записывается.


</details>

<details>
<summary>Зачем собирать все ошибки полей?</summary>


Клиент исправит их за один запрос.


</details>

<details>
<summary>Что значит «разбирай, а не проверяй»?</summary>


Превращать вход в тип, который не может хранить неверное значение.


</details>

<details>
<summary>Как проверить уникальность имени?</summary>


Ограничением в базе и обработкой его нарушения.


</details>

<details>
<summary>Что увидит клиент при панике?</summary>


Без перехвата — обрыв соединения.


</details>

<details>
<summary>Где писать ошибку в журнал?</summary>


Один раз, при превращении в ответ.


</details>

## Чек-лист code review

- Нет `unwrap` на данных запроса.
- Формат ошибок единый, включая отказы извлекателей.
- Внутренние тексты не попадают в ответ.
- Коды соответствуют смыслу.
- Уникальность обеспечивает база.

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Состояние и конфигурация](../04-state-and-configuration/overview.ru.md)
- [Обработка ошибок (Rust)](../../../rust/modules/05-error-handling/overview.ru.md)
- [Валидация и ошибки (Go)](../../../go-web/modules/05-validation-and-errors/overview.ru.md)
- [Ошибки и middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)

## Источники

- [RFC 9457: Problem Details](https://www.rfc-editor.org/rfc/rfc9457)
- [RFC 9110: status codes](https://www.rfc-editor.org/rfc/rfc9110#name-status-codes)
- [CatchPanicLayer](https://docs.rs/tower-http/latest/tower_http/catch_panic/)
