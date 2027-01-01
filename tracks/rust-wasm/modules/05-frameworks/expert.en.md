---
title: "05 · UI frameworks: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 05-frameworks
part: 2
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# 05 · UI frameworks: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## How signals work

`src/bin/effect.rs`:

```rust
use leptos::{logging::log, prelude::*};

#[component]
fn Demo() -> impl IntoView {
    log!("the component function"); // runs once
    let price = RwSignal::new(450);
    let count = RwSignal::new(1);
    let unused = RwSignal::new(0);

    Effect::new(move |_| log!("effect: {}", price.get() * count.get()));
    let once = count.get_untracked() * 10; // a number, not a dependence: never changes

    view! {
        <p>{count} " " {once}</p>
        <button on:click=move |_| {
            unused.set(1); // nobody reads it: nothing happens
            price.set(500);
            count.set(2); // two changes, one effect
        }>"Change"</button>
    }
}

fn main() {
    mount_to_body(Demo);
}
```

```text
the component function
effect: 450
effect: 1000
2 10
```

- "the component function" was printed once: the function itself is not called any more.
- Two changes in one handler gave one run of the effect: effects wait for the end of the current work.
- Nobody read `unused`, so nothing happened.
- `once` was got through `get_untracked`: it is simply the number 10.

Reading with `get()` inside an effect records a tie "reader — source". The ties are built anew at every run, so an `if` branch that was not entered makes no dependence. Writing marks readers as outdated, a `Memo` first compares the new answer with the old one and wakes others only if it is different.

The values lie in a common storage (an arena), and a signal is a number in it. Hence `Copy`. The owner is a component: when it disappears, so do its signals. `ArcRwSignal` counts references and lives longer.

## Size

```bash
wasm-opt -Oz pkg/cart_bg.wasm -o cart.opt.wasm && gzip -9 -k -f cart.opt.wasm
wc -c pkg/cart_bg.wasm cart.opt.wasm cart.opt.wasm.gz | head -3
```

```text
368565 pkg/cart_bg.wasm
160359 cart.opt.wasm
 58732 cart.opt.wasm.gz
```

The last number is what travels over the network. For comparison: counting a price without a framework takes a few kilobytes. Where the space goes and how to get it back is in [module 09](../09-size-and-performance/overview.en.md).

## Reference

| What | Why |
|---|---|
| `get` / `with` / `read` | a copy / a closure / a guard reference |
| `set` / `update` / `write` | writing whole / a closure / a guard |
| `Effect::new` | a tie with the outer world: storage, title |
| `provide_context`, `use_context` | a value for everyone nested |
| `NodeRef` | a real element |
| `on_cleanup` | an action at disappearing |
| `StoredValue` | keeping without reactivity |
| `<ErrorBoundary>` | showing an error instead of a branch |

## Comparison with JavaScript

Both worlds pay for the DOM equally: accesses go through JavaScript. The gain of Rust is types, shared code and computing. The loss is size, build time, the number of ready components. Signals of the same kind exist in Solid, Vue (`ref`) and Angular.

## Gotchas

- **`{x.get()}` in `view!`** without `move ||` is a one-time reading.
- **The guard `write()`** warns readers when dropped even if the value is the same.
- **`read()` and `write()` of one signal at once** are a panic, as with `RefCell`.
- **Hydration**: the HTML of the server and of the browser must match; time and random numbers make them differ.
- **A signal after its owner disappeared**: reading panics, `try_get` returns `None`.

## Interview questions

<details>
<summary>How do signals differ from a virtual DOM?</summary>


They change an exact place without comparing trees.


</details>

<details>
<summary>How many times is a component function called?</summary>


Once, at creation.


</details>

<details>
<summary>Why a `Memo` if there is a closure?</summary>


It computes once for all readers and does not wake them with the same answer.


</details>

<details>
<summary>What is an `Effect` for?</summary>


For a tie with the outer world, not for computing.


</details>

<details>
<summary>Why is a signal `Copy`?</summary>


It is a number in a storage and not the value itself.


</details>

<details>
<summary>Why `key` in `For`?</summary>


To match old and new rows.


</details>

<details>
<summary>Is Leptos faster than React?</summary>


Updates are more exact but the load is bigger: measure on your own page.


</details>

<details>
<summary>What is hydration?</summary>


Attaching handlers to HTML from a server.


</details>

<details>
<summary>What is the danger of `#[server]`?</summary>


It is an open address, rights are checked inside.


</details>

<details>
<summary>What is shared by the browser and the server?</summary>


Types, checks, computing in a separate crate.


</details>

## Code review checklist

- Computing is in a `Memo` or a closure, not in an `Effect`.
- `key` is constant.
- The logic is in a crate without a browser and checked by ordinary tests.
- Errors and waiting are shown.
- Rights and data are checked in `#[server]`.
- The size of the build is measured.

## Related materials

- [Web APIs from Rust](../04-web-apis/overview.en.md)
- [Size and performance](../09-size-and-performance/overview.en.md)
- [React](../../../react/overview.en.md)
- [Vue](../../../vue/overview.en.md)
- [The web in Rust](../../../rust-web/overview.en.md)
- [Blazor WebAssembly](../../../blazor/modules/16-webassembly-in-depth/overview.en.md)

## Sources

- [Leptos: how the reactive system works](https://book.leptos.dev/appendix_reactive_graph.html)
- [Leptos: life cycle](https://book.leptos.dev/appendix_life_cycle.html)
- [Crate leptos](https://docs.rs/leptos/latest/leptos/)
