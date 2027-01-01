---
title: "08 · Embedding into an application: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 08-embedding
part: 2
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 08 · Embedding into an application: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## A fast start

`src/bin/speed.rs`:

```rust
use std::time::Instant;
use wasmtime::{Engine, InstancePre, Linker, Module, Result, Store};

fn main() -> Result<()> {
    let engine = Engine::default();
    let bytes = std::fs::read("rule.wasm")?;

    let start = Instant::now();
    let module = Module::new(&engine, &bytes)?;
    let compile = start.elapsed();

    let ready = module.serialize()?; // machine code: keep it in a file
    let start = Instant::now();
    // SAFETY: the bytes were made by this very version of Wasmtime and nobody changed them.
    let module = unsafe { Module::deserialize(&engine, &ready)? };
    let load = start.elapsed();

    let mut linker = Linker::new(&engine);
    linker.func_wrap("shop", "stock", |_: u32| 500_u32)?;
    let pre: InstancePre<()> = linker.instantiate_pre(&module)?; // imports are found once
    let start = Instant::now();
    for _ in 0..1000 {
        let mut store = Store::new(&engine, ());
        pre.instantiate(&mut store)?;
    }
    let launch = start.elapsed() / 1000;

    println!("loading ready code is at least 5 times faster than compiling: {}", load * 5 < compile);
    println!("a new instance takes under 200 microseconds: {}", launch.as_micros() < 200);
    Ok(())
}
```

```bash
cargo run -q --release --bin speed
```

```text
loading ready code is at least 5 times faster than compiling: true
a new instance takes under 200 microseconds: true
```

- **Compiling** is the dearest part. `serialize` keeps machine code, `Config::cache` does it automatically.
- **`deserialize` is `unsafe`**: a forged file executes anything. Read only what you wrote yourself.
- **`InstancePre`** links imports once.
- For thousands of launches per second there is `PoolingAllocationConfig`: places for memory are prepared in advance.

That is why "a new instance for every request" is realistic: it costs microseconds and not milliseconds.

## A trap and the memory of the guest

`src/bin/trap.rs`:

```rust
use wasmtime::{Engine, Instance, Module, Result, Store};

fn main() -> Result<()> {
    let engine = Engine::default();
    let module = Module::new(&engine, r#"(module
        (memory (export "memory") 1)
        (func $inner (param i32) (result i32) local.get 0 i32.load)
        (func (export "read") (param i32) (result i32) local.get 0 call $inner))"#)?;
    let mut store = Store::new(&engine, ());
    let instance = Instance::new(&mut store, &module, &[])?;
    let read = instance.get_typed_func::<u32, i32>(&mut store, "read")?;
    println!("{}", read.call(&mut store, 0)?);
    println!("{:?}", read.call(&mut store, 70_000).unwrap_err());

    // The pointer from the module is only a number: the host checks it.
    let memory = instance.get_memory(&mut store, "memory").unwrap();
    println!("{:?}", memory.data(&store).get(65_530..65_540));
    Ok(())
}
```

```bash
cargo run -q --bin trap
```

```text
0
error while executing at wasm backtrace:
    0:     0x34 - <unknown>!inner
    1:     0x3c - <unknown>!<wasm function 1>

Caused by:
    0: memory fault at wasm address 0x11170 in linear memory of size 0x10000
    1: wasm trap: out of bounds memory access

None
```

- The backtrace has names of functions and offsets in the file. Lines of Rust need debug data.
- A pointer that came from the guest is only a number. `memory.data(&store)` gives a slice while the guest is not working, and `get` does not panic with wrong bounds.
- When adding `ptr + len`, remember overflow: `ptr.checked_add(len)`.

## Reference

| Type | How many | Threads |
|---|---|---|
| `Engine` | one | `Send + Sync`, a cheap `clone` |
| `Module`, `Component` | per plugin | `Send + Sync` |
| `Linker`, `InstancePre` | per set of functions | shared |
| `Store<T>` | per launch | one thread at a time |

Other runtimes: **Wasmer** (several compilers), **wasmi** (an interpreter, works without `std` too), **WAMR** (microcontrollers), **Extism** (ready plugins for many languages on top of Wasmtime).

## Safety

The sandbox rests on the correctness of the runtime: follow the updates of Wasmtime. A harmful plugin can also:

- compute for long: limits;
- measure time and guess the data of others: for clients that do not trust each other take different processes;
- return a wrong answer: a check;
- write gigabytes into the log: a limit of output;
- attack through your functions: each is a door.

## Gotchas

- **`set_epoch_deadline`** without `increment_epoch` never works.
- **A forgotten `set_fuel`** with `consume_fuel(true)`: there is zero fuel, a trap at the first instruction.
- **After a trap** an instance can be called again, but its memory is in the middle of work. Take a new `Store`.
- **Components** refuse re-entry after a trap by themselves.
- **A panic in a function of the host** goes through the guest and brings the request down: return a `Result`.

## Interview questions

<details>
<summary>How does a `Module` differ from an `Instance`?</summary>


Compiled code against code with memory.


</details>

<details>
<summary>Why a `Store`?</summary>


It owns everything created during a launch and the state of the host.


</details>

<details>
<summary>How does a guest call the host?</summary>


Through imports given by a `Linker`.


</details>

<details>
<summary>An epoch or fuel?</summary>


Cheap time against an exact repeatable count.


</details>

<details>
<summary>How to limit memory?</summary>


`StoreLimits` through `limiter`.


</details>

<details>
<summary>Why is `deserialize` `unsafe`?</summary>


Machine code from a file is executed without a check.


</details>

<details>
<summary>What to do after a trap?</summary>


Throw the `Store` away, return an error.


</details>

<details>
<summary>Can a `Store` be shared by threads?</summary>


It can be passed but not used at the same time.


</details>

<details>
<summary>Is the sandbox enough?</summary>


No: limits, checks of answers and updates are needed.


</details>

<details>
<summary>How is WebAssembly better than a `.so`?</summary>


A failure and foreign code do not touch the process.


</details>

## Code review checklist

- The `Engine` and the `Module` are created once.
- There are limits of time, memory and output.
- The answer of the guest is checked.
- Functions of the host do not take paths and addresses.
- `deserialize` reads only your own files.
- A failure of a plugin is logged and not seen as an error of the shop.

## Related materials

- [The component model](../07-component-model/overview.en.md)
- [WASI](../06-wasi/overview.en.md)
- [The web in Rust](../../../rust-web/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Wasmtime: security](https://docs.wasmtime.dev/security.html)
- [Fast instantiation](https://docs.wasmtime.dev/examples-fast-instantiation.html)
- [Pre-compiling](https://docs.wasmtime.dev/examples-pre-compiling-wasm.html)
