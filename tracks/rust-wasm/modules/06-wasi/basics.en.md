---
title: "06 · WASI: basics"
lang: en
track: rust-wasm
kind: module
doc: basics
slug: 06-wasi
part: 2
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 06 · WASI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the WebAssembly model](../01-wasm-model/overview.en.md) · **Time:** ~35 min

## What this module is about

The shop accepts programs for reports from partners. Running someone else's program on a server is scary: it can read any file. There is no such trouble in a browser, which has a sandbox. WASI brings the sandbox to the server. By the end of the module the reader can:

- build a program for WASI and run it;
- give it a folder and a variable;
- read a message about a refusal.

## Model: a guest with keys to two rooms

An ordinary program is a member of the family: it goes everywhere its owner can. A WASI program is a guest. At the entrance it is given keys to named rooms, and it does not see other doors at all.

```mermaid
flowchart LR
  P["report.wasm"] -->|"fs::read"| W["WASI"]
  W -->|"the folder was given"| F["data/"]
  W -.->|"was not given"| X["refusal"]
  H["wasmtime --dir data"] --> W
```

The **runtime** hands out the keys, here it is Wasmtime.

## Preparation

Install [Wasmtime](https://docs.wasmtime.dev/cli-install.html) and the target:

```bash
rustup target add wasm32-wasip2
```

`Cargo.toml`:

```toml
[package]
name = "report"
version = "0.1.0"
edition = "2024"
```

There are no dependencies: `std` knows WASI itself.

## The first run

The code and the run are in the [overview](overview.en.md). Input, output and arguments work at once. The variable `CURRENCY` arrived because it was passed with `--env`: the program does not see the variables of the system itself.

## A refusal and a permission

`data/orders.csv`:

```text
sencha;450
oolong;900
puer;300
```

The file lies nearby, but:

```bash
wasmtime run report.wasm data/orders.csv
```

```text
Error: "data/orders.csv: No such file or directory (os error 44)"
```

Not a single folder was given, so there is not even a place to search from.

```bash
wasmtime run --dir data report.wasm data/orders.csv
wasmtime run --dir data::/in report.wasm /in/orders.csv
```

```text
3 orders, 1650 RUB
3 orders, 1650 RUB
```

The first form gives a folder under its own name, the second under another one: `from::to`. The program does not care where the folder is on the disk.

It is impossible to leave the folder:

```bash
wasmtime run --dir data report.wasm data/../Cargo.toml
```

```text
Error: "data/../Cargo.toml: Operation not permitted (os error 63)"
```

## When to use

| | WASI | a container | an ordinary program |
|---|---|---|---|
| rights by default | none | a root of its own, network | the rights of the user |
| start | milliseconds and less | fractions of a second | milliseconds |
| size | tens of KB to MB | tens of MB | MB |
| any processor | yes | separate builds | separate builds |
| threads, drivers | no | yes | yes |

**Does not fit:** a database server. It needs threads, files mapped into memory and fine work with a disk.

## Try it yourself

<details>
<summary>Run `cargo run --target wasm32-wasip2`.</summary>


Cargo does not know what to open a `.wasm` with. Tell it in `.cargo/config.toml`: `[target.wasm32-wasip2] runner = "wasmtime run --dir ."`.


</details>

<details>
<summary>Run the same file on another system.</summary>


The answer is the same: no rebuild is needed.


</details>

## Beginner mistakes

- ❌ `--dir /` "to make it work" → ✅ the one folder needed.
- ❌ Arguments of the program before the file name → ✅ after it: `wasmtime run [rights] file [arguments]`.
- ❌ Expecting the variables of the system → ✅ `--env NAME=value`.
- ❌ `unwrap()` when opening a file → ✅ an error with the name of the file.

## Summary

- WASI is system functions with rights at the entrance.
- The code is ordinary, only the target changes.
- Not given means it does not exist.

**Next:** components that exchange strings and records without private agreements are in [module 07](../07-component-model/overview.en.md).

## Related materials

- [The WebAssembly model](../01-wasm-model/overview.en.md)
- [The component model](../07-component-model/overview.en.md)
- [Embedding](../08-embedding/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [WASI](https://wasi.dev/)
- [wasm32-wasip2](https://doc.rust-lang.org/rustc/platform-support/wasm32-wasip2.html)
- [Wasmtime CLI](https://docs.wasmtime.dev/cli.html)
