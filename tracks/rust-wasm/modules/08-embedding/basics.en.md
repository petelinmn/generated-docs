---
title: "08 · Embedding into an application: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 08-embedding
part: 2
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 08 · Embedding into an application: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the WebAssembly model](../01-wasm-model/overview.en.md), [components](../07-component-model/overview.en.md) · **Time:** ~40 min

## What this module is about

Every big client of the shop wants a discount of its own. There is no time to write them all, and running someone else's code in your own process is dangerous. So far the program `wasmtime` ran plugins; now the shop itself takes its place. By the end of the module the reader can:

- load a module and call a function;
- give a plugin a function and state of its own;
- understand what to create once and what for every launch.

## Model: a rented kitchen

An `Engine` is a building with stoves. A `Module` is a recipe translated for these stoves. A `Store` is a kitchen rented for one evening: its own food, its own rubbish. The evening is over, the kitchen is cleared whole, nothing is left for the next guest.

```mermaid
flowchart LR
  F["rule.wasm"] -->|"compiling, once"| M["Module"]
  M --> S1["Store: request 1"]
  M --> S2["Store: request 2"]
  L["Linker: functions of the host"] --> S1
  L --> S2
```

The program that runs others is called the **host**, a plugin is the **guest**.

## Preparation

`Cargo.toml`:

```toml
[package]
name = "host"
version = "0.1.0"
edition = "2024"

[dependencies]
wasmtime = "52"
wasmtime-wasi = "52"
```

Wasmtime brings a compiler, the first build takes minutes.

## The first call

The code is in the [overview](overview.en.md). `get_typed_func` checks the type of the function: if the module has another signature, the error comes here and not at the call.

## A plugin and functions of the host

A client's rule asks how much is left in stock:

`Cargo.toml`:

```toml
[package]
name = "rule"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]
```

`src/lib.rs`:

```rust
#[link(wasm_import_module = "shop")]
unsafe extern "C" {
    safe fn stock(tea: u32) -> u32; // given by the host
}

/// The rule of a client: the more there is in stock, the bigger the discount.
#[unsafe(no_mangle)]
pub extern "C" fn discount(tea: u32, count: u32) -> u32 {
    if stock(tea) > 100 { count.min(20) } else { 0 }
}

#[unsafe(no_mangle)]
pub extern "C" fn forever() {
    loop { std::hint::black_box(0); }
}

#[unsafe(no_mangle)]
pub extern "C" fn greedy() -> usize {
    let mut blocks = Vec::new();
    for _ in 0..1000 { blocks.push(vec![1_u8; 1_000_000]); }
    blocks.len()
}
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
```

The shop:

`src/bin/plugin.rs`:

```rust
use std::collections::HashMap;
use wasmtime::{Caller, Engine, Linker, Module, Result, Store};

/// What the functions of the host can see.
struct State { stock: HashMap<u32, u32>, questions: u32 }

fn main() -> Result<()> {
    let engine = Engine::default();
    let module = Module::from_file(&engine, "rule.wasm")?;

    let mut linker = Linker::new(&engine);
    linker.func_wrap("shop", "stock", |mut caller: Caller<'_, State>, tea: u32| -> u32 {
        let state = caller.data_mut();
        state.questions += 1;
        state.stock.get(&tea).copied().unwrap_or(0)
    })?;

    let state = State { stock: HashMap::from([(1, 500), (2, 30)]), questions: 0 };
    let mut store = Store::new(&engine, state);
    let rule = linker.instantiate(&mut store, &module)?;
    let discount = rule.get_typed_func::<(u32, u32), u32>(&mut store, "discount")?;
    println!("{}% {}%", discount.call(&mut store, (1, 12))?, discount.call(&mut store, (2, 12))?);
    println!("the plugin asked {} times", store.data().questions);
    Ok(())
}
```

```bash
cargo run -q --bin plugin
```

```text
12% 0%
the plugin asked 2 times
```

1. `func_wrap("shop", "stock", …)` has the same names as `wasm_import_module` and the declaration of the function in the plugin.
2. `Caller` gives access to the state. The plugin does not see the stock, it gets one number in answer to a question.
3. The state belongs to the `Store`: it can be read after the call.
4. There is much of tea 1, a discount of 12 %; little of tea 2, no discount.

If a function was not given, `instantiate` refuses and names it.

## When to use

| | WebAssembly | Lua, Rhai | `.dll`/`.so` | a separate process |
|---|---|---|---|---|
| language of a plugin | many | one | many | any |
| isolation | yes | depends on the runtime | no | yes |
| speed | close to native | less | native | a call is dear |
| failure of a plugin | `Err` | an error | everything falls | `Err` |

**Does not fit:** a plugin needs threads, drivers or a ready library of the operating system.

## Try it yourself

<details>
<summary>Rename `stock` to `store` in the host.</summary>


An error at `instantiate`: an unknown import `shop::stock`.


</details>

<details>
<summary>Create the `Engine` and the `Module` inside every request.</summary>


The answer is the same, but every request compiles the plugin anew.


</details>

## Beginner mistakes

- ❌ One `Store` for all requests → ✅ a new one for each: memory in it does not shrink.
- ❌ `unwrap()` on a plugin call → ✅ handle it: the plugin is not yours.
- ❌ Trusting a number from a plugin → ✅ check it: a discount is from 0 to 100.
- ❌ An `Engine` with different settings for the module and the `Store` → ✅ one common.

## Summary

- There is one compilation and many launches.
- The host decides which functions the guest has.
- An error of the guest does not bring the host down.

**Next:** how much the built code weighs and how fast it works is in [module 09](../09-size-and-performance/overview.en.md).

## Related materials

- [The component model](../07-component-model/overview.en.md)
- [WASI](../06-wasi/overview.en.md)
- [The web in Rust](../../../rust-web/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Wasmtime: embedding in Rust](https://docs.wasmtime.dev/lang-rust.html)
- [Crate wasmtime](https://docs.rs/wasmtime/latest/wasmtime/)
- [Linker](https://docs.rs/wasmtime/latest/wasmtime/struct.Linker.html)
