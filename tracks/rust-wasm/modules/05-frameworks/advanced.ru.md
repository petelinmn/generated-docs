---
title: "05 · Фреймворки интерфейса: продвинутая теория"
lang: ru
track: rust-wasm
kind: module
doc: advanced
slug: 05-frameworks
part: 2
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# 05 · Фреймворки интерфейса: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Загрузка данных

`src/bin/teas.rs`:

```rust
use leptos::prelude::*;
use serde::Deserialize;

#[derive(Clone, Deserialize)]
struct Tea { name: String, price: u32 }

async fn load(kind: String) -> Result<Vec<Tea>, String> {
    let response = gloo_net::http::Request::get(&format!("{kind}.json")).send().await.map_err(|e| e.to_string())?;
    if !response.ok() {
        return Err(format!("{kind}: {}", response.status()));
    }
    response.json().await.map_err(|e| e.to_string())
}

#[component]
fn Teas() -> impl IntoView {
    let kind = RwSignal::new("green".to_owned());
    // Starts again when `kind` changes.
    let teas = LocalResource::new(move || load(kind.get()));

    view! {
        <button id="green" on:click=move |_| kind.set("green".into())>"Green"</button>
        <button id="black" on:click=move |_| kind.set("black".into())>"Black"</button>
        <Suspense fallback=|| view! { <p>"Loading…"</p> }>
            {move || teas.get().map(|answer| match answer {
                Ok(teas) => view! {
                    <p>{teas.iter().map(|t| format!("{} {}", t.name, t.price)).collect::<Vec<_>>().join(", ")}</p>
                }.into_any(),
                Err(text) => view! { <p class="error">"Failed: " {text}</p> }.into_any(),
            })}
        </Suspense>
    }
}

fn main() {
    mount_to_body(Teas);
}
```

`green.json`:

```json
[{ "name": "sencha", "price": 450 }, { "name": "gyokuro", "price": 1200 }]
```

```text
sencha 450, gyokuro 1200
error: Failed to load resource: the server responded with a status of 404 (Not Found)
Failed: black: 404
sencha 450, gyokuro 1200
```

- `LocalResource` запускает `load` и запускает снова, когда меняется прочитанный внутри сигнал `kind`.
- `Suspense` показывает запасную разметку, пока ответа нет.
- Ветви `match` — разные типы, поэтому `into_any()`.
- Файла `black.json` нет: 404 превратился в понятное сообщение.

Для отправки данных есть `Action`: запускается вручную, знает, идёт ли работа.

## Форма и общая проверка

`src/bin/form.rs`:

```rust
use leptos::prelude::*;

/// The same function checks the order on the server.
fn check(name: &str, count: &str) -> Result<u32, &'static str> {
    if name.trim().is_empty() {
        return Err("write your name");
    }
    match count.parse() {
        Ok(n @ 1..=100) => Ok(n),
        Ok(_) => Err("from 1 to 100 packs"),
        Err(_) => Err("the count is not a number"),
    }
}

#[component]
fn OrderForm() -> impl IntoView {
    let name = RwSignal::new(String::new());
    let count = RwSignal::new("1".to_owned());
    let sent = RwSignal::new(None::<u32>);
    let result = move || check(&name.read(), &count.read());

    view! {
        <form on:submit=move |event| {
            event.prevent_default(); // otherwise the page is loaded again
            sent.set(result().ok());
        }>
            <input id="name" bind:value=name />
            <input id="count" bind:value=count />
            <button prop:disabled=move || result().is_err()>"Order"</button>
        </form>
        <p>{move || match (sent.get(), result()) {
            (Some(n), _) => format!("sent: {n}"),
            (None, Err(text)) => text.to_owned(),
            (None, Ok(_)) => "ready".to_owned(),
        }}</p>
    }
}

fn main() {
    mount_to_body(OrderForm);
}
```

```text
write your name
ready
from 1 to 100 packs
sent: 5
```

`bind:value` связывает поле и сигнал в обе стороны. `check` — обычная функция без единого слова о браузере. Положите её в отдельный crate, и тот же код проверит заказ на сервере.

Проверка в браузере — удобство, а не защита: запрос можно послать и без страницы.

```text
shop/
├── rules/    типы и проверки, ни одной зависимости от браузера
├── server/   axum, зависит от rules
└── web/      leptos, зависит от rules
```

## Полный стек

С функцией `ssr` Leptos рисует страницу на сервере, браузер получает готовый HTML и «оживляет» его (hydration). Функция с `#[server]` пишется рядом с компонентом, выполняется на сервере, а в браузере становится запросом. Это отдельная сборка: `cargo-leptos` готовит и программу, и `.wasm`.

Помните: `#[server]` — открытый адрес. Права проверяют внутри него, как в любом [обработчике](../../../rust-web/modules/06-authentication/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| сигнал пишут в `Effect`, который его читает | круг | `Memo` |
| весь список в одном сигнале с большими строками | копии при `get()` | `read()`, сигналы внутри |
| `.get()` до `await` не там | зависимость не замечена | читать до первого `await` |
| секрет в коде `web` | виден всем | только на сервере |

## Связанные материалы

- [Web API из Rust](../04-web-apis/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [React](../../../react/overview.ru.md)
- [Vue](../../../vue/overview.ru.md)
- [Веб на Rust](../../../rust-web/overview.ru.md)
- [Blazor WebAssembly](../../../blazor/modules/16-webassembly-in-depth/overview.ru.md)

## Источники

- [Leptos: loading data](https://book.leptos.dev/async/10_resources.html)
- [Leptos: forms](https://book.leptos.dev/view/05_forms.html)
- [Leptos: server functions](https://book.leptos.dev/server/25_server_functions.html)
