---
title: "08 · Embedding into an application"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 08-embedding
part: 2
levels: [1, 2, 3, 4]
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 08 · Embedding into an application

🌐 [Русский](overview.ru.md) · **English**

> A client's discount rule runs right inside your server and can neither read a file nor hang forever.

## In brief

The module shows how to run WebAssembly inside a Rust program with Wasmtime: load a plugin, give it functions, limit time and memory.

## Key ideas

- An `Engine` and a `Module` are one per program, a `Store` is for every launch.
- A plugin sees only what it was given through a `Linker`.
- Time is limited by epochs or fuel, memory by `StoreLimits`.
- An error of a plugin is an ordinary `Result` for the host.
- Complex types go through components and `bindgen!`.

## Minimal example

`src/bin/first.rs`:

```rust
use wasmtime::{Engine, Instance, Module, Result, Store};

fn main() -> Result<()> {
    let engine = Engine::default(); // the compiler and its settings: one per program
    let module = Module::new(&engine, r#"
        (module (func (export "total") (param i32 i32) (result i32)
            local.get 0 local.get 1 i32.mul))"#)?;

    let mut store = Store::new(&engine, ()); // the memory and the state of one launch
    let instance = Instance::new(&mut store, &module, &[])?;
    let total = instance.get_typed_func::<(u32, u32), u32>(&mut store, "total")?; // types are checked here
    println!("{}", total.call(&mut store, (450, 3))?);
    Ok(())
}
```

```bash
cargo run -q --bin first
```

```text
1350
```

## When to use it and when not

| Case | Means |
|---|---|
| someone else's rules and extensions | WebAssembly |
| a simple formula | a small expression language of your own |
| your own code, speed is needed | an ordinary crate |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | load a module into a Rust program, functions of the host |
| [2. Advanced](advanced.en.md) | limits of time and memory, component plugins |
| [3. Expert](expert.en.md) | speed of the start, safety, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 08-embedding level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 08-embedding level 6` |

## Related materials

- [The component model](../07-component-model/overview.en.md)
- [WASI](../06-wasi/overview.en.md)
- [The web in Rust](../../../rust-web/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
