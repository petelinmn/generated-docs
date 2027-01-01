---
title: "08 · Embedding into an application: advanced"
lang: en
track: rust-wasm
kind: module
doc: advanced
slug: 08-embedding
part: 2
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 08 · Embedding into an application: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## Limits

The plugin has an endless loop and a greedy function. Three protections at once:

`src/bin/limits.rs`:

```rust
use std::{thread, time::{Duration, Instant}};
use wasmtime::{Config, Engine, Linker, Module, Result, Store, StoreLimits, StoreLimitsBuilder, Trap, UpdateDeadline};

fn main() -> Result<()> {
    let mut config = Config::new();
    config.epoch_interruption(true).consume_fuel(true);
    let engine = Engine::new(&config)?;
    let module = Module::from_file(&engine, "rule.wasm")?;
    let mut linker = Linker::<StoreLimits>::new(&engine);
    linker.func_wrap("shop", "stock", |_: u32| 500_u32)?;

    // A clock for all launches: one tick every 10 ms.
    let ticker = engine.clone();
    thread::spawn(move || loop { thread::sleep(Duration::from_millis(10)); ticker.increment_epoch() });

    let launch = |fuel: u64, ticks: u64| -> Result<Store<StoreLimits>> {
        let limits = StoreLimitsBuilder::new().memory_size(16 << 20).instances(1).build(); // 16 MB
        let mut store = Store::new(&engine, limits);
        store.limiter(|limits| limits);
        store.set_fuel(fuel)?;
        store.set_epoch_deadline(ticks);
        store.epoch_deadline_callback(|_| Ok(UpdateDeadline::Interrupt));
        Ok(store)
    };

    // 1. Time: an endless loop is stopped from outside.
    let mut store = launch(u64::MAX, 10)?;
    let rule = linker.instantiate(&mut store, &module)?;
    let start = Instant::now();
    let error = rule.get_typed_func::<(), ()>(&mut store, "forever")?.call(&mut store, ()).unwrap_err();
    println!("{:?}, in time: {}", error.downcast_ref::<Trap>(), start.elapsed() < Duration::from_secs(1));

    // 2. Work: every instruction costs fuel, the answer is the same on any machine.
    let mut store = launch(100_000, 1000)?;
    let rule = linker.instantiate(&mut store, &module)?;
    let before = store.get_fuel()?;
    rule.get_typed_func::<(u32, u32), u32>(&mut store, "discount")?.call(&mut store, (1, 5))?;
    println!("a discount costs {} units", before - store.get_fuel()?);
    let error = rule.get_typed_func::<(), ()>(&mut store, "forever")?.call(&mut store, ()).unwrap_err();
    println!("{:?}", error.downcast_ref::<Trap>());

    // 3. Memory: growth over the limit is refused, and the plugin itself gives up.
    let mut store = launch(u64::MAX, 1000)?;
    let rule = linker.instantiate(&mut store, &module)?;
    let error = rule.get_typed_func::<(), u32>(&mut store, "greedy")?.call(&mut store, ()).unwrap_err();
    println!("{:?}", error.downcast_ref::<Trap>());
    Ok(())
}
```

```bash
cargo run -q --bin limits
```

```text
Some(Interrupt), in time: true
a discount costs 13 units
Some(OutOfFuel)
Some(UnreachableCodeReached)
```

| | epoch | fuel |
|---|---|---|
| what it counts | slices of time | instructions |
| price | small | noticeable |
| the answer repeats | no | yes |
| when to take | protection from hanging | billing, an equal result |

**Memory.** `vec!` asked for more than 16 MB, the runtime refused, and Rust inside the plugin stopped with a trap. The host is fine.

Limits work on the code of the guest. If a function of the **host** waits for the network for ten seconds, an epoch does not interrupt it: put a limit there too.

## Component plugins

One does not get far with numbers. The plugin from the [previous module](../07-component-model/overview.en.md) takes a list of records:

`wit/shop.wit`:

```wit
package shop:pricing@1.0.0;

interface rules {
  enum kind { green, black }
  record line { name: string, kind: kind, price: u32, count: u32 }
  variant refusal { empty, too-many(u32) }
  total: func(lines: list<line>) -> result<u32, refusal>;
}

world plugin {
  export rules;
}
```

`src/bin/component.rs`:

```rust
use wasmtime::{Config, Engine, Result, Store, component::{Component, Linker, ResourceTable, bindgen}};
use wasmtime_wasi::{WasiCtx, WasiCtxView, WasiView};

bindgen!({ world: "plugin", path: "wit" }); // types of Rust from the same contract

use exports::shop::pricing::rules::{Kind, Line};

struct State { wasi: WasiCtx, table: ResourceTable }

impl WasiView for State {
    fn ctx(&mut self) -> WasiCtxView<'_> {
        WasiCtxView { ctx: &mut self.wasi, table: &mut self.table }
    }
}

fn main() -> Result<()> {
    let engine = Engine::new(&Config::new())?;
    let component = Component::from_file(&engine, "discount.wasm")?;
    let mut linker = Linker::<State>::new(&engine);
    wasmtime_wasi::p2::add_to_linker_sync(&mut linker)?; // std of the plugin needs it

    // An empty context: no files, no variables, no network.
    let state = State { wasi: WasiCtx::builder().build(), table: ResourceTable::new() };
    let mut store = Store::new(&engine, state);
    let plugin = Plugin::instantiate(&mut store, &component, &linker)?;

    let line = Line { name: "sencha".into(), kind: Kind::Green, price: 450, count: 10 };
    let rules = plugin.shop_pricing_rules();
    println!("{:?}", rules.call_total(&mut store, &[line])?); // the outer Result is a trap, the inner is an answer
    println!("{:?}", rules.call_total(&mut store, &[])?);
    Ok(())
}
```

```bash
cargo run -q --bin component
```

```text
Ok(3825)
Err(Refusal::Empty)
```

`bindgen!` on the side of the host is a pair to `generate!` of the guest: it creates types and methods for calls. The two levels of `Result` speak of different things: the outer one means that the plugin broke, the inner one that the plugin answered with a refusal.

The `WasiCtx` is empty: the plugin was built with `std` and asks for WASI, but there is nothing behind these functions. A read-only folder is given like this: `WasiCtx::builder().preopened_dir("data", "/in", FsPerms::ReadOnly)?`.

## An asynchronous host

On a server with Tokio a long plugin would take a thread. Turn on `call_async` and `epoch_deadline_async_yield_and_update`: the guest gives the thread up at every slice. Functions of the host are declared with `func_wrap_async`.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| no time limit | a hung thread | an epoch |
| a limit only for `memory` | tables grow too | `table_elements`, `instances` |
| a function of the host takes a path | an exit from the sandbox | a number or a name from a list |
| the whole `inherit_stdio` | someone else's text in the log | a receiver of your own with a limit |

## Related materials

- [The component model](../07-component-model/overview.en.md)
- [WASI](../06-wasi/overview.en.md)
- [The web in Rust](../../../rust-web/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Interrupting wasm execution](https://docs.wasmtime.dev/examples-interrupting-wasm.html)
- [StoreLimitsBuilder](https://docs.rs/wasmtime/latest/wasmtime/struct.StoreLimitsBuilder.html)
- [component::bindgen](https://docs.rs/wasmtime/latest/wasmtime/component/macro.bindgen.html)
