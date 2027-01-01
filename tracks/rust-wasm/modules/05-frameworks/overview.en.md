---
title: "05 · UI frameworks"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 05-frameworks
part: 2
levels: [1, 2, 3, 4]
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# 05 · UI frameworks

🌐 [Русский](overview.ru.md) · **English**

> A number changed, and one text node changed on the page. No comparison of trees, no second call of the component.

## In brief

Leptos is a UI framework in Rust. The module builds a cart with it: signals, components, lists, loading data, a form.

## Key ideas

- A signal is a value that remembers who read it.
- A component is a function that runs once.
- `view!` describes markup, closures in it update by themselves.
- `Memo` keeps something computed, `For` a list with keys.
- Checks and types are shared with a server in Rust.

## Minimal example

`src/bin/counter.rs`:

```rust
use leptos::prelude::*;

#[component]
fn Counter() -> impl IntoView {
    let (count, set_count) = signal(1_u32);
    let total = move || count.get() * 450; // computed again when `count` changes

    view! {
        <button on:click=move |_| set_count.update(|n| *n += 1)>"More"</button>
        <p id="total">{count} " × 450 = " {total}</p>
    }
}

fn main() {
    mount_to_body(Counter);
}
```

```text
1 × 450 = 450
3 × 450 = 1350
```

## When to use it and when not

| Case | Means |
|---|---|
| a Rust team, code shared with a server | Leptos, Dioxus, Yew |
| a big frontend team, ready components | [React](../../../react/overview.en.md), [Vue](../../../vue/overview.en.md) |
| the speed of the first load matters | HTML from a server and a little JavaScript |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | signals, components, a cart in Leptos |
| [2. Advanced](advanced.en.md) | lists, loading data, code shared with a server |
| [3. Expert](expert.en.md) | how signals work, a comparison with JavaScript, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 05-frameworks level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 05-frameworks level 6` |

## Related materials

- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [Size and performance](../09-size-and-performance/overview.en.md)
- [React](../../../react/overview.en.md)
- [Vue](../../../vue/overview.en.md)
- [The web in Rust](../../../rust-web/overview.en.md)
- [Blazor WebAssembly](../../../blazor/modules/16-webassembly-in-depth/overview.en.md)
