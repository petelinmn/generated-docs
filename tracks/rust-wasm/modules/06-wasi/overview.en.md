---
title: "06 · WASI"
lang: en
track: rust-wasm
kind: module
doc: overview
slug: 06-wasi
part: 2
levels: [1, 2, 3, 4]
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 06 · WASI

🌐 [Русский](overview.ru.md) · **English**

> An ordinary Rust program with `println!` and `fs::read_to_string`, but it opens a file only if it was given a folder.

## In brief

WASI is a set of system functions for WebAssembly outside a browser. The module shows how to run a program in Wasmtime and give it exactly the rights it needs.

## Key ideas

- The target is `wasm32-wasip2`, an ordinary `main`.
- By default there are no files, no variables, no network.
- A folder is given at the start: `--dir data::/in`.
- One `.wasm` file works on any system and processor.
- There are no threads and no starting of processes.

## Minimal example

`src/main.rs`:

```rust
use std::{env, error::Error, fs, io::{self, Read}};

/// Adds up the orders: from a file or from the input.
fn main() -> Result<(), Box<dyn Error>> {
    let text = match env::args().nth(1) {
        Some(path) => fs::read_to_string(&path).map_err(|e| format!("{path}: {e}"))?,
        None => {
            let mut text = String::new();
            io::stdin().read_to_string(&mut text)?;
            text
        }
    };
    let total: u32 = text.lines().filter_map(|l| l.split_once(';')?.1.parse::<u32>().ok()).sum();
    let currency = env::var("CURRENCY").unwrap_or("RUB".into());
    println!("{} orders, {total} {currency}", text.lines().count());
    Ok(())
}
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/report.wasm .
```

```bash
wasmtime run report.wasm < data/orders.csv
wasmtime run --env CURRENCY=EUR report.wasm < data/orders.csv
```

```text
3 orders, 1650 RUB
3 orders, 1650 EUR
```

## When to use it and when not

| Case | Means |
|---|---|
| someone else's code with limited rights | WASI |
| an HTTP handler with a quick start | WASI |
| a database, many threads | an ordinary program |
| the whole of Linux is needed | a [container](../../../docker/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a program outside a browser, permissions, files |
| [2. Advanced](advanced.en.md) | arguments, variables, network, an HTTP handler |
| [3. Expert](expert.en.md) | preview1 and preview2, how permissions work, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-wasm 06-wasi level 5` |
| 6. Tests | not created yet — `/learn rust-wasm 06-wasi level 6` |

## Related materials

- [The WebAssembly model](../01-wasm-model/overview.en.md)
- [The component model](../07-component-model/overview.en.md)
- [Embedding](../08-embedding/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
