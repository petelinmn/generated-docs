---
title: "04 · Состояние и конфигурация: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 04 · Состояние и конфигурация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-middleware/basics.ru.md), [`Arc`](../../../rust/modules/11-smart-pointers/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Обработчикам «Лавки чая» нужны пул базы данных, почтовый клиент и адрес сервера. Создавать их на каждый запрос дорого, а глобальные переменные мешают тестам. К концу модуля читатель умеет:

- передавать общие зависимости в обработчики;
- выбирать, что класть в `Arc`;
- читать и проверять настройки при запуске.

## Модель: общая кладовая

**Состояние** (state) — значение, которое приложение получает один раз, а каждый обработчик — в виде копии. Копируется не сама кладовая, а ключ от неё: `Arc` увеличивает счётчик ссылок и указывает на те же данные.

```mermaid
flowchart LR
  E[environment] --> C[Config]
  C --> S[AppState]
  S -->|clone| H1[handler]
  S -->|clone| H2[handler]
  H1 --> P[(shared pool, counters)]
  H2 --> P
```

## Подготовка

Проект из [модуля 01](../01-axum-hyper-tower/basics.ru.md). Дополнительно: `cargo add serde_json anyhow`, а для клиента внутри примера — `cargo add reqwest --features json`.

## Состояние в обработчике

```rust
use axum::{Json, Router, extract::State, routing::get};
use std::sync::Arc;
use std::sync::atomic::{AtomicU64, Ordering};

#[derive(Clone)]
struct AppState {
    shop: Arc<str>,
    visits: Arc<AtomicU64>,
}

async fn home(State(state): State<AppState>) -> Json<serde_json::Value> {
    let visit = state.visits.fetch_add(1, Ordering::Relaxed) + 1;
    Json(serde_json::json!({ "shop": *state.shop, "visit": visit }))
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let state = AppState { shop: "Tea Stall".into(), visits: Arc::default() };
    let app = Router::new().route("/", get(home)).with_state(state);

    let listener = tokio::net::TcpListener::bind("127.0.0.1:0").await?;
    let url = format!("http://{}", listener.local_addr()?);
    tokio::spawn(async move { axum::serve(listener, app).await });

    for _ in 0..2 {
        println!("{}", reqwest::get(&url).await?.text().await?);
    }
    Ok(())
}
```

```text
{"shop":"Tea Stall","visit":1}
{"shop":"Tea Stall","visit":2}
```

Разбор:

- `AppState` обязан реализовать `Clone`: axum копирует его на каждый запрос.
- `visits` лежит в `Arc`, поэтому все копии увеличивают один счётчик, и второй ответ показал `2`.
- `State(state)` — [извлекатель](../02-extractors-and-responses/basics.ru.md). Он не читает тело, поэтому может стоять в любом месте, кроме последнего, занятого `Json`.
- `PgPool` и `reqwest::Client` уже содержат `Arc` внутри, второй не нужен.

Если забыть `with_state`, программа не соберётся (показано начало сообщения):

```rust
use axum::{Router, extract::State, routing::get};

#[derive(Clone)]
struct AppState;

async fn home(State(_): State<AppState>) -> &'static str {
    "ok"
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/", get(home));
    let listener = tokio::net::TcpListener::bind("127.0.0.1:0").await.unwrap();
    axum::serve(listener, app).await.unwrap();
}
```

```text
error[E0277]: the trait bound `for<'a> Router<AppState>: tower_service::Service<IncomingStream<'a, tokio::net::TcpListener>>` is not satisfied
   --> src/main.rs:14:27
    |
 14 |     axum::serve(listener, app).await.unwrap();
    |     -----------           ^^^ the trait `for<'a> tower_service::Service<IncomingStream<'a, tokio::net::TcpListener>>` is not implemented for `Router<AppState>`
    |     |
```

Тип `Router<AppState>` означает «не хватает состояния `AppState`». Запустить можно только `Router<()>`, которому ничего не нужно.

## Настройки

Адрес, строка подключения и таймауты меняются от окружения к окружению, поэтому их читают из переменных среды. Правило: разобрать всё **при запуске** и сразу в нужные типы.

```rust
use std::net::SocketAddr;
use std::str::FromStr;
use std::time::Duration;

#[derive(Debug)]
struct Config {
    addr: SocketAddr,
    database_url: String,
    timeout: Duration,
}

fn parse<T: FromStr>(
    get: &impl Fn(&str) -> Option<String>,
    name: &str,
    default: Option<&str>,
) -> Result<T, String>
where
    T::Err: std::fmt::Display,
{
    let value = get(name)
        .or(default.map(String::from))
        .ok_or_else(|| format!("{name} is not set"))?;
    value.parse().map_err(|e| format!("{name}={value}: {e}"))
}

impl Config {
    fn load(get: impl Fn(&str) -> Option<String>) -> Result<Self, String> {
        Ok(Config {
            addr: parse(&get, "TEA_ADDR", Some("127.0.0.1:3000"))?,
            database_url: parse(&get, "DATABASE_URL", None)?,
            timeout: Duration::from_secs(parse(&get, "TEA_TIMEOUT_SECS", Some("5"))?),
        })
    }
}

fn main() {
    // in the service: Config::load(|name| std::env::var(name).ok())
    let good = |name: &str| (name == "DATABASE_URL").then(|| "postgres://db/tea".to_string());
    let config = Config::load(good).unwrap();
    println!("{} {} {:?}", config.addr, config.database_url, config.timeout);

    println!("{}", Config::load(|_| None).unwrap_err());
    let bad = |name: &str| {
        Some(if name == "TEA_ADDR" { "localhost".into() } else { "1".to_string() })
    };
    println!("{}", Config::load(bad).unwrap_err());
}
```

```text
127.0.0.1:3000 postgres://db/tea 5s
DATABASE_URL is not set
TEA_ADDR=localhost: invalid socket address syntax
```

Разбор:

- Без `DATABASE_URL` сервис не стартует и называет имя переменной. Иначе ошибка появилась бы на первом запросе к базе.
- `localhost` не разбирается как `SocketAddr`, и сообщение содержит имя, значение и причину.
- `load` принимает функцию чтения, а не обращается к среде сама. Поэтому проверка не меняет переменные процесса: в редакции 2024 `std::env::set_var` помечена `unsafe`, поскольку среда общая для всех потоков.

## Когда использовать

| Способ | Плюсы | Минусы |
|---|---|---|
| `State` | проверяется компилятором, легко подменить | тип состояния виден в сигнатурах |
| `Extension` | не меняет тип маршрутизатора | забытое значение — ошибка 500 во время работы |
| `static` с `OnceLock` | доступно отовсюду | общее для всех тестов, скрытая зависимость |

В Go ту же роль играют [поля структуры сервера](../../../go-web/modules/01-net-http/overview.ru.md), в FastAPI — [`Depends`](../../../fastapi/modules/04-dependencies/overview.ru.md).

## Попробуйте сами

<details>
<summary>Замените `Arc<AtomicU64>` на `u64` и увеличивайте его в обработчике. Что вернёт второй запрос?</summary>


Снова `1`: каждый запрос меняет свою копию.


</details>

<details>
<summary>Уберите `#[derive(Clone)]` у `AppState`. Что произойдёт?</summary>


Ошибка компиляции: состояние маршрутизатора обязано реализовать `Clone`.


</details>

## Ошибки новичка

- ❌ Новый пул соединений в обработчике → ✅ один пул в состоянии.
- ❌ `std::env::var` внутри обработчика → ✅ настройки прочитаны при старте.
- ❌ `Arc<PgPool>` → ✅ `PgPool` уже дёшево клонируется.

## Итоги

- Общие зависимости живут в `State`.
- Копируется ссылка, а не данные.
- Отсутствие состояния ловит компилятор.
- Неверные настройки останавливают запуск с понятным сообщением.

**Дальше:** как единообразно отвечать на ошибки: [модуль 05](../05-errors-and-validation/overview.ru.md).

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Каналы и синхронизация (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.ru.md)
- [Умные указатели (Rust)](../../../rust/modules/11-smart-pointers/overview.ru.md)
- [Внедрение зависимостей (FastAPI)](../../../fastapi/modules/04-dependencies/overview.ru.md)

## Источники

- [axum: State](https://docs.rs/axum/0.8/axum/extract/struct.State.html)
- [axum: sharing state with handlers](https://docs.rs/axum/0.8/axum/index.html#sharing-state-with-handlers)
- [std::env::set_var](https://doc.rust-lang.org/std/env/fn.set_var.html)
