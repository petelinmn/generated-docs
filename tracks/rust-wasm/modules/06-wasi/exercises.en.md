---
title: "Exercises: 06 · WASI"
lang: en
track: rust-wasm
kind: module
doc: exercises
slug: 06-wasi
part: 2
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Exercises: 06 · WASI

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Two folders

**Task:** a program reads files from `/in`, sorts lines and writes to `/out`. Without a folder for writing there is a clear error and a failure code.

<details>
<summary>Hint</summary>


The program does not care which folders these are on the disk: it knows only `/in` and `/out`.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "sort"
version = "0.1.0"
edition = "2024"
```

`src/main.rs`:

```rust
use std::{fs, io, path::Path, process::ExitCode};

/// Reads from /in, writes to /out: two folders with different rights.
fn work() -> io::Result<usize> {
    let mut names: Vec<_> = fs::read_dir("/in")?.map(|e| Ok(e?.path())).collect::<io::Result<_>>()?;
    names.sort(); // the order of read_dir is not promised
    for path in &names {
        let text = fs::read_to_string(path)?;
        let mut lines: Vec<_> = text.lines().collect();
        lines.sort();
        fs::write(Path::new("/out").join(path.file_name().unwrap()), lines.join("\n") + "\n")?;
    }
    Ok(names.len())
}

fn main() -> ExitCode {
    match work() {
        Ok(n) => { println!("{n} files"); ExitCode::SUCCESS }
        Err(e) => { eprintln!("error: {e}"); ExitCode::from(2) }
    }
}
```

`input/teas.txt`:

```text
sencha
oolong
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/sort.wasm .
wasmtime run --dir input::/in --dir output::/out sort.wasm
cat output/teas.txt
wasmtime run --dir input::/in sort.wasm || echo "code $?"
```

```text
1 files
oolong
sencha
error: No such file or directory (os error 44)
code 1
```

The code 2 turned into 1: WASI passes only "success" or "not". The order of `read_dir` is not promised, so the list is sorted.


</details>

## 2. Make up the rights

**Task:** a partner's report reads `orders/2026`, writes one file and takes exchange rates from one site. Which rights to give?

<details>
<summary>Hint</summary>


The network in the command line is all or nothing.


</details>

<details>
<summary>Solution</summary>

`--dir orders/2026::/in --dir out/partner::/out`, limits of time and memory, no variables. Do not open the network: with it the program would see internal addresses too. Your side downloads the rate and puts it as a file into `/in` or passes it with `--env RATE=…`. Writing to `/in` is possible as well, so the partner is given a copy.

</details>

## 3. A container or WASI

**Task:** choose for each: a) resizing pictures on request; b) PostgreSQL; c) a discount rule written by a client; d) a service in Java.

<details>
<summary>Hint</summary>


Threads, files, trust, language.


</details>

<details>
<summary>Solution</summary>

a) WASI fits if one thread per request is enough; b) a container; c) WASI without rights, and better a [plugin](../../overview.en.md#roadmap) right inside your program; d) a container.

</details>
