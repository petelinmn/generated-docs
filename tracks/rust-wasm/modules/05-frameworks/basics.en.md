---
title: "05 · UI frameworks: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 05-frameworks
part: 2
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# 05 · UI frameworks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Web APIs from Rust](../04-web-apis/overview.en.md) · **Time:** ~45 min

## What this module is about

In the previous module the cart itself searched for elements, attached handlers and redrew the list. Every new field added one more place where an update is easy to forget. By the end of the module the reader can:

- keep state in signals;
- build a page out of components;
- show a list and an empty cart.

## Model: a spreadsheet with formulas

There is a number in a cell and a formula in the next one. When the number changes, only the cells that refer to it are computed again. A signal is a cell with a number, a closure is a formula, text on the page is the cell a person looks at.

```mermaid
flowchart LR
  S["signal count"] --> F["move || count.get() * 450"] --> T["a text node"]
  S --> C["a text node count"]
```

## Preparation

`Cargo.toml`:

```toml
[package]
name = "shop"
version = "0.1.0"
edition = "2024"

[dependencies]
gloo-net = "0.6"
gloo-storage = "0.3"
leptos = { version = "0.8", features = ["csr"] }
serde = { version = "1", features = ["derive"] }
wasm-bindgen = "0.2.132"
web-sys = "0.3.109"
```

`csr` (client-side rendering) means that the page is drawn entirely in the browser. Building with Trunk is the most convenient: it watches files and refreshes the page.

```bash
cargo install trunk
trunk serve
```

It needs an `index.html` with an empty `<body>` and a project with one `src/main.rs`. Without Trunk the commands from [module 03](../03-wasm-bindgen/basics.en.md) fit: `cargo build`, then `wasm-bindgen --target web`.

## Explanation of the counter

The code is in the [overview](overview.en.md).

1. `signal(1_u32)` returns a pair: reading and writing.
2. `total` is a closure and not a number. It is called again when `count` changes.
3. `on:click` is a handler. Leptos frees its `Closure` itself together with the component.
4. `{count}` and `{total}` in `view!` are places that update. The rest of the paragraph is not touched.

Signals are copied (`Copy`), so it is easy to give them to several closures.

## A cart

`src/bin/cart.rs`:

```rust
use leptos::prelude::*;

#[derive(Clone, PartialEq)]
struct Line { name: &'static str, price: u32, count: RwSignal<u32> }

/// One line: a part of the page with its own properties.
#[component]
fn Row(line: Line, #[prop(into)] on_remove: Callback<&'static str>) -> impl IntoView {
    view! {
        <li>
            {line.name} " " 
            <button class="more" on:click=move |_| *line.count.write() += 1>{line.count}</button>
            <button class="remove" on:click=move |_| on_remove.run(line.name)>"×"</button>
        </li>
    }
}

#[component]
fn Cart() -> impl IntoView {
    let lines = RwSignal::new(vec![
        Line { name: "sencha", price: 450, count: RwSignal::new(1) },
        Line { name: "oolong", price: 900, count: RwSignal::new(2) },
    ]);
    // Remembers the answer and wakes up those who read it only if the answer is different.
    let total = Memo::new(move |_| lines.read().iter().map(|l| l.price * l.count.get()).sum::<u32>());

    view! {
        <ul>
            <For each=move || lines.get() key=|line| line.name let:line>
                <Row line on_remove=move |name| lines.write().retain(|l| l.name != name) />
            </For>
        </ul>
        <Show when=move || { total.get() > 0 } fallback=|| view! { <p>"The cart is empty"</p> }>
            <p>"Total: " {total}</p>
        </Show>
    }
}

fn main() {
    mount_to_body(Cart);
}
```

```text
Total: 2250
Total: 2700
Total: 1800
The cart is empty
```

- **`#[component]`** turns a function into a tag. Its arguments are properties.
- **`Callback`** is a way to tell the level above: a row does not know where the list lies.
- **`For`** matches rows by `key` and removes only one.
- **`Memo`** counts the total once although two read it: `Show` and the paragraph.
- **`count: RwSignal<u32>`** inside a row: a click on "+1" does not touch the whole list.

## When to use

| | Leptos | Yew | Dioxus | React |
|---|---|---|---|---|
| updating | signals, exact places | virtual DOM | virtual DOM and signals | virtual DOM |
| notation | `view!` | `html!` | `rsx!` | JSX |
| besides a browser | a server | a server | a server, desktop, phone | everything |
| ready components | few | few | few | very many |

**Does not fit:** a page with text and one button. Hundreds of kilobytes of WASM for a button are a bad exchange.

## Try it yourself

<details>
<summary>Write `let total = count.get() * 450;` in the counter.</summary>


The number is computed once and freezes at 450. A debug build warns about reading outside a reactive place.


</details>

<details>
<summary>Remove `key` and use an ordinary `map` over the list.</summary>


The result is the same, but at every change the list is created anew, and input fields in it lose the focus.


</details>

## Beginner mistakes

- ❌ `{total.get()}` meaning to update → ✅ `{total}` or `{move || total.get()}`.
- ❌ The number of a row as `key` → ✅ a constant sign: a name, a code.
- ❌ An `Effect` to count a total → ✅ a closure or a `Memo`.
- ❌ Measuring the size of a debug build → ✅ `--release`.

## Summary

- A component runs once, only closures live on.
- A signal knows its readers.
- Something computed is a `Memo`, a list is a `For`.

**Next:** the same program outside a browser, with files and a network, is in [module 06](../06-wasi/overview.en.md).

## Related materials

- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [Size and performance](../09-size-and-performance/overview.en.md)
- [React](../../../react/overview.en.md)
- [Vue](../../../vue/overview.en.md)
- [The web in Rust](../../../rust-web/overview.en.md)
- [Blazor WebAssembly](../../../blazor/modules/16-webassembly-in-depth/overview.en.md)

## Sources

- [Leptos Book](https://book.leptos.dev/)
- [Leptos: a basic component](https://book.leptos.dev/view/01_basic_component.html)
- [Trunk](https://github.com/trunk-rs/trunk)
