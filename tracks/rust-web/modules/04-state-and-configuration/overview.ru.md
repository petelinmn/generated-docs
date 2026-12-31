---
title: "04 · Состояние и конфигурация"
lang: ru
track: rust-web
kind: module
doc: overview
slug: 04-state-and-configuration
part: 1
levels: [1, 2, 3, 4]
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 04 · Состояние и конфигурация

🌐 **Русский** · [English](overview.en.md)

> Обработчик получает общие зависимости через `State`, а настройки читаются из окружения один раз при запуске.

## Коротко

Модуль разбирает передачу пула и клиентов в обработчики, разделение состояния на части и проверку настроек.

## Ключевые идеи

- Состояние клонируется на каждый запрос, поэтому тяжёлое лежит в `Arc`.
- Забытый `with_state` — ошибка компиляции.
- `FromRef` даёт обработчику только нужную часть состояния.
- Настройки разбираются в типы при старте; неверное значение останавливает запуск.
- Секреты не должны попадать в `Debug`.

## Минимальный пример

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

## Когда использовать и когда нет

| Данные | Где хранить |
|---|---|
| пул базы, HTTP-клиент, настройки | `State` |
| пользователь текущего запроса | `Extension` или свой извлекатель |
| счётчик, кэш в памяти | `State` с атомарным типом или замком |
| данные, нужные всем экземплярам сервиса | внешняя база или Redis |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `State`, общие зависимости, настройки из окружения |
| [2. Продвинутая теория](advanced.ru.md) | `FromRef`, трейты вместо конкретных типов, проверка настроек |
| [3. Экспертная теория](expert.ru.md) | `State` или `Extension`, замки, секреты, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 04-state-and-configuration level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 04-state-and-configuration level 6` |

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Каналы и синхронизация (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.ru.md)
- [Умные указатели (Rust)](../../../rust/modules/11-smart-pointers/overview.ru.md)
- [Внедрение зависимостей (FastAPI)](../../../fastapi/modules/04-dependencies/overview.ru.md)
- [07 · Репозитории и слои (Rust databases)](../../../rust-databases/modules/07-repositories/overview.ru.md)
