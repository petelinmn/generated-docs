---
title: "Exercises: 08 · Embedding into an application"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 08-embedding
part: 2
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · Embedding into an application

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. An answer in the language of the shop

**Task:** wrap a plugin into a type `Rule` whose method returns `Percent`, `TooSlow` or `Broken`. The rest of the shop's code must not know about Wasmtime.

<details>
<summary>Hint</summary>


`downcast_ref::<Trap>()` tells traps apart.


</details>

<details>
<summary>Solution</summary>


`src/bin/ex1.rs`:

```rust
use wasmtime::{Config, Engine, Instance, Module, Result, Store, Trap};

/// What can happen to a plugin, in words of the shop.
#[derive(Debug, PartialEq)]
enum Outcome { Percent(u32), TooSlow, Broken(String) }

struct Rule { engine: Engine, module: Module }

impl Rule {
    fn new(text: &str) -> Result<Self> {
        let engine = Engine::new(Config::new().consume_fuel(true))?;
        let module = Module::new(&engine, text)?;
        Ok(Self { engine, module })
    }

    fn ask(&self, count: u32) -> Outcome {
        let call = || -> Result<u32> {
            let mut store = Store::new(&self.engine, ()); // a fresh launch: nothing is left from the last one
            store.set_fuel(10_000)?;
            let rule = Instance::new(&mut store, &self.module, &[])?;
            rule.get_typed_func::<u32, u32>(&mut store, "discount")?.call(&mut store, count)
        };
        match call() {
            Ok(percent @ 0..=100) => Outcome::Percent(percent),
            Ok(percent) => Outcome::Broken(format!("{percent}%")),
            Err(e) => match e.downcast_ref::<Trap>() {
                Some(Trap::OutOfFuel) => Outcome::TooSlow,
                Some(trap) => Outcome::Broken(trap.to_string()),
                None => Outcome::Broken(e.to_string()),
            },
        }
    }
}

fn main() -> Result<()> {
    for body in ["local.get 0", "(loop br 0) unreachable", "unreachable", "i32.const 500"] {
        let rule = Rule::new(&format!(r#"(module (func (export "discount") (param i32) (result i32) {body}))"#))?;
        println!("{:?}", rule.ask(15));
    }
    let wrong = Rule::new("(module)")?;
    println!("{:?}", wrong.ask(1));
    Ok(())
}
```

```bash
cargo run -q --bin ex1
```

```text
Percent(15)
TooSlow
Broken("wasm trap: wasm `unreachable` instruction executed")
Broken("500%")
Broken("failed to find function export `discount`")
```

Five plugins, five outcomes. A discount of 500 % is sifted out at once, as is a plugin without the needed function.


</details>

## 2. What to keep

**Task:** the shop has 300 clients with plugins and 200 requests per second. What to keep in memory, what to create, what to put on disk?

<details>
<summary>Hint</summary>


Three lifetimes: a program, a plugin, a request.


</details>

<details>
<summary>Solution</summary>

One `Engine` and one `Linker`. An `InstancePre` per plugin is in a cache with eviction, the key is a hash of the file. Compiled code is on the disk of your own server through `Config::cache`. A `Store` is per request, with limits. A new plugin is first checked on trial data and then replaced in the cache.

</details>

## 3. Find the hole

**Task:** a plugin was given a function to read its settings. What is wrong?

```rust
linker.func_wrap("shop", "read_setting", |mut c: Caller<'_, State>, ptr: u32, len: u32| -> Result<u32> {
    let name = read_string(&mut c, ptr, len)?;
    let text = std::fs::read_to_string(format!("settings/{}/{name}", c.data().client))?;
    Ok(text.trim().parse()?)
})?;
```

<details>
<summary>Hint</summary>


What if the name is `../other/secret`?


</details>

<details>
<summary>Solution</summary>

The host itself opens the file with full rights, and the sandbox does not help: the name leads into a foreign folder. It is better to load the settings of the client into a `HashMap` before the launch and search by key. Then there are no paths at all.

</details>
