---
title: "Exercises: 05 · UI frameworks"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 05-frameworks
part: 2
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# Exercises: 05 · UI frameworks

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A signal with a memory

**Task:** make a dark theme that survives a reload. The storage is in a separate function so that it can be applied to other settings too.

<details>
<summary>Hint</summary>


The initial value comes from `LocalStorage`, writing is in an `Effect`.


</details>

<details>
<summary>Solution</summary>


`src/bin/ex1.rs`:

```rust
use gloo_storage::{LocalStorage, Storage};
use leptos::prelude::*;

/// A signal that remembers its value between visits.
fn stored(key: &'static str, default: bool) -> RwSignal<bool> {
    let value = RwSignal::new(LocalStorage::get(key).unwrap_or(default));
    Effect::new(move |_| LocalStorage::set(key, value.get()).expect("the storage is available"));
    value
}

#[component]
fn Theme() -> impl IntoView {
    let dark = stored("dark", false);
    view! {
        <main class:dark=dark>
            <button on:click=move |_| *dark.write() ^= true>
                {move || if dark.get() { "Dark" } else { "Light" }}
            </button>
        </main>
    }
}

fn main() {
    mount_to_body(Theme);
}
```

```text
Light
Dark
after a reload: Dark
dark
```

Here an `Effect` is in its place: it ties a signal with the outer world. `class:dark=dark` turns a class on by a signal.


</details>

## 2. Find the needless work

**Task:** there are a thousand rows in a list, and while a count is typed in one of them, the whole field blinks and loses the focus. Why, and how to fix it?

```rust
{move || lines.get().into_iter().map(|l| view! { <Row line=l /> }).collect_view()}
```

<details>
<summary>Hint</summary>


What depends on the signal `lines`?


</details>

<details>
<summary>Solution</summary>

The closure reads the whole list, so any change creates a thousand rows anew. A `<For>` with a constant key is needed, and the count is a separate `RwSignal` inside a row so that typing does not change `lines` at all.

</details>

## 3. Choose the means

**Task:** the shop needs a constructor of a tea blend: 30 sliders, the taste computed by a model in Rust, the rest of the site is in React. Should the site be rewritten in Leptos?

<details>
<summary>Hint</summary>


What really has to be in Rust?


</details>

<details>
<summary>Solution</summary>

No. The model is built with `wasm-bindgen` and gives one function `taste(shares) -> Taste`, the interface stays in React with its components. The `.wasm` is worth loading only when the constructor is opened. Leptos would pay off if the whole team writes Rust and shares code with the server.

</details>
