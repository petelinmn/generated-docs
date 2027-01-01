---
title: "06 · WASI: expert"
lang: en
track: rust-wasm
kind: module
doc: expert
slug: 06-wasi
part: 2
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 06 · WASI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Two generations

| | preview 1 | preview 2 |
|---|---|---|
| target | `wasm32-wasip1` | `wasm32-wasip2` |
| kind of file | a module | a component |
| interface | functions with numbers, as in POSIX | WIT types: `wasi:filesystem`, `wasi:sockets` |
| network | almost none | TCP, UDP, HTTP |
| where it works | almost everywhere | Wasmtime, jco and newer runtimes |

The same code for the first generation:

```bash
cargo build -q --release --target wasm32-wasip1
wasm-tools print target/wasm32-wasip1/release/report.wasm | grep -oE 'import "[^"]+" "[^"]+"'
wasmtime run target/wasm32-wasip1/release/report.wasm < data/orders.csv
```

```text
import "wasi_snapshot_preview1" "args_sizes_get"
import "wasi_snapshot_preview1" "args_get"
import "wasi_snapshot_preview1" "environ_get"
import "wasi_snapshot_preview1" "environ_sizes_get"
import "wasi_snapshot_preview1" "clock_time_get"
import "wasi_snapshot_preview1" "fd_close"
import "wasi_snapshot_preview1" "fd_fdstat_get"
import "wasi_snapshot_preview1" "fd_filestat_get"
import "wasi_snapshot_preview1" "fd_prestat_get"
import "wasi_snapshot_preview1" "fd_prestat_dir_name"
import "wasi_snapshot_preview1" "fd_read"
import "wasi_snapshot_preview1" "fd_write"
import "wasi_snapshot_preview1" "path_open"
import "wasi_snapshot_preview1" "proc_exit"
3 orders, 1650 RUB
```

Everything goes through one module `wasi_snapshot_preview1`. A component lists interfaces:

```bash
wasm-tools component wit report.wasm | grep -E "import|export" | head -40
```

```text
  import wasi:cli/environment@0.2.12;
  import wasi:cli/exit@0.2.12;
  import wasi:io/error@0.2.12;
  import wasi:io/poll@0.2.12;
  import wasi:io/streams@0.2.12;
  import wasi:cli/stdin@0.2.12;
  import wasi:cli/stdout@0.2.12;
  import wasi:cli/stderr@0.2.12;
  import wasi:cli/terminal-input@0.2.12;
  import wasi:cli/terminal-output@0.2.12;
  import wasi:cli/terminal-stdin@0.2.12;
  import wasi:cli/terminal-stdout@0.2.12;
  import wasi:cli/terminal-stderr@0.2.12;
  import wasi:clocks/monotonic-clock@0.2.12;
  import wasi:clocks/wall-clock@0.2.12;
  import wasi:filesystem/types@0.2.12;
  import wasi:filesystem/preopens@0.2.12;
  export wasi:cli/run@0.2.12;
```

From this list one sees what the program **may** ask for before running it. The list is wider than needed: `std` brings in the whole input and output.

The third generation (preview 3) adds asynchrony into the interfaces themselves: `async func`, `stream<T>`, `future<T>`. The target `wasm32-wasip3` already exists in Rust but is not among the stable ready ones yet.

## How the rights work

These are **capabilities**. There is no function "open a file by name from the root": there is "open a file relative to the descriptor of a folder". A program gets descriptors of folders at the start, `std` itself picks the fitting one by the beginning of a path. That is why `data/../Cargo.toml` runs into a check of the runtime and does not depend on hoping for a right path.

A symbolic link leading outside does not help either: Wasmtime takes a path apart step by step and does not leave the folder.

## Wasmtime reference

| Flag | What it gives |
|---|---|
| `--dir A::B` | the folder A under the name B |
| `--env K=V` | a variable |
| `-S inherit-network` | the network |
| `-S inherit-env` | all variables |
| `-W timeout=5s` | a time limit |
| `-W max-memory-size=N` | a memory limit |
| `-W fuel=N` | a limit of instructions |
| `--invoke 'f(1)'` | call an export |
| `wasmtime compile` | to machine code in advance |

The command line `--dir` has no "read only" rights; they are set when [embedding](../../overview.en.md#roadmap) through `FsPerms`.

## Gotchas

- **Exit code**: WASI tells success from failure. `ExitCode::from(2)` came out of Wasmtime as 1.
- **`current_dir()`** is `/` even if a folder was given under another name.
- **Clocks and randomness** are always available: for repeatable runs the runtime replaces them.
- **A panic** is a trap: a text, a backtrace and a failure code (134 on Linux, 3 on Windows); destructors do not run.
- **A crate with C code** requires wasi-sdk.
- **Side channels** are not closed by the sandbox: the running time is visible.

## Interview questions

<details>
<summary>What is WASI?</summary>


Standard system interfaces for WebAssembly.


</details>

<details>
<summary>What rights are there by default?</summary>


Input and output, clocks, randomness; no files, network or variables.


</details>

<details>
<summary>How do WASI rights differ from the rights of a user?</summary>


They are given for every run and every folder.


</details>

<details>
<summary>How does p2 differ from p1?</summary>


A component with WIT types instead of a module with numbers.


</details>

<details>
<summary>Will WASI replace containers?</summary>


No: there are no threads, processes or a whole system. It fits small handlers.


</details>

<details>
<summary>Why does a program with threads not work?</summary>


WASI has no creation of threads.


</details>

<details>
<summary>How does `wasi:http` work?</summary>


The runtime accepts a request and calls a handler in a new instance.


</details>

<details>
<summary>Can one learn what a program wants without running it?</summary>


Yes, from the list of imports.


</details>

<details>
<summary>Can one leave a folder through `..`?</summary>


No, the runtime takes the path apart itself.


</details>

<details>
<summary>How to limit an endless loop?</summary>


With time or fuel.


</details>

## Code review checklist

- Only the needed folders and variables are given.
- The network is not open to someone else's code.
- There are limits of time and memory.
- The code does not expect threads and processes.
- The list of imports was looked through.
- The state of an HTTP handler is outside the program.

## Related materials

- [The WebAssembly model](../01-wasm-model/overview.en.md)
- [The component model](../07-component-model/overview.en.md)
- [Embedding](../08-embedding/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [WASI interfaces](https://github.com/WebAssembly/WASI)
- [Wasmtime: security](https://docs.wasmtime.dev/security.html)
- [wasm32-wasip1](https://doc.rust-lang.org/rustc/platform-support/wasm32-wasip1.html)
