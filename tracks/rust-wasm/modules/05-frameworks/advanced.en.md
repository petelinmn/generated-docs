---
title: "05 · UI frameworks: advanced"
lang: en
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

# 05 · UI frameworks: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## Loading data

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

- `LocalResource` starts `load` and starts it again when the signal `kind` read inside changes.
- `Suspense` shows spare markup while there is no answer.
- The branches of `match` are different types, hence `into_any()`.
- There is no file `black.json`: a 404 turned into a clear message.

For sending data there is an `Action`: it is started by hand and knows whether the work is going on.

## A form and a shared check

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

`bind:value` ties a field and a signal both ways. `check` is an ordinary function without a word about the browser. Put it into a separate crate, and the same code checks an order on the server.

A check in the browser is a convenience and not protection: a request can be sent without the page.

```text
shop/
├── rules/    types and checks, no dependence on the browser
├── server/   axum, depends on rules
└── web/      leptos, depends on rules
```

## Full stack

With the feature `ssr` Leptos draws a page on the server, the browser gets ready HTML and "brings it to life" (hydration). A function with `#[server]` is written next to a component, runs on the server and becomes a request in the browser. It is a separate build: `cargo-leptos` prepares both the program and the `.wasm`.

Remember: `#[server]` is an open address. Rights are checked inside it, as in any [handler](../../../rust-web/modules/06-authentication/overview.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a signal is written in an `Effect` that reads it | a loop | `Memo` |
| the whole list in one signal with big rows | copies at `get()` | `read()`, signals inside |
| `.get()` after an `await` | the dependence is not noticed | read before the first `await` |
| a secret in the code of `web` | seen by everyone | only on the server |

## Related materials

- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [Size and performance](../09-size-and-performance/overview.en.md)
- [React](../../../react/overview.en.md)
- [Vue](../../../vue/overview.en.md)
- [The web in Rust](../../../rust-web/overview.en.md)
- [Blazor WebAssembly](../../../blazor/modules/16-webassembly-in-depth/overview.en.md)

## Sources

- [Leptos: loading data](https://book.leptos.dev/async/10_resources.html)
- [Leptos: forms](https://book.leptos.dev/view/05_forms.html)
- [Leptos: server functions](https://book.leptos.dev/server/25_server_functions.html)
