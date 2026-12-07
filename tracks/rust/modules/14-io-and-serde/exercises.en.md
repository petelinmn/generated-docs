---
title: "Exercises: 14 · I/O and serde"
lang: en
track: rust
kind: module
doc: exercises
slug: 14-io-and-serde
part: 2
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-07
---

# Exercises: 14 · I/O and serde

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Word counts from a stream

**Task:** write a function over `impl BufRead` that counts words.

**Expected result:** `{"a": 2, "b": 1}`.

<details><summary>Hint</summary>

`split_whitespace` and `BTreeMap::entry`.

</details>

<details><summary>Solution</summary>

```rust
use std::collections::BTreeMap;
use std::io::{self, BufRead};

fn count(reader: impl BufRead) -> io::Result<BTreeMap<String, u32>> {
    let mut counts = BTreeMap::new();
    for line in reader.lines() {
        for word in line?.split_whitespace() {
            *counts.entry(word.to_string()).or_insert(0) += 1;
        }
    }
    Ok(counts)
}

fn main() -> io::Result<()> {
    println!("{:?}", count(&b"a b\na\n"[..])?);
    Ok(())
}
```

```text
{"a": 2, "b": 1}
```

</details>

## 2. A report to any sink

**Task:** write `report(out: impl Write, items)` and check it with a `Vec<u8>`.

**Expected result:** `"1. a\n2. b\n"`.

<details><summary>Hint</summary>

`writeln!` and `enumerate`.

</details>

<details><summary>Solution</summary>

```rust
use std::io::{self, Write};

fn report(mut out: impl Write, items: &[&str]) -> io::Result<()> {
    for (index, item) in items.iter().enumerate() {
        writeln!(out, "{}. {item}", index + 1)?;
    }
    out.flush()
}

fn main() -> io::Result<()> {
    let mut buffer = Vec::new();
    report(&mut buffer, &["a", "b"])?;
    println!("{:?}", String::from_utf8_lossy(&buffer));
    Ok(())
}
```

```text
"1. a\n2. b\n"
```

</details>

## 3. A versioned message

**Task:** parse a list of commands like `{"op":"add","value":2}` and `{"op":"reset"}` (here: add 2, reset, add 5) and apply them in order.

**Expected result:** `5`.

<details><summary>Hint</summary>

An `enum` with `#[serde(tag = "op")]`.

</details>

<details><summary>Solution</summary>

`src/main.rs`:

```rust
use serde::Deserialize;

#[derive(Deserialize)]
#[serde(tag = "op", rename_all = "lowercase")]
enum Command {
    Add { value: i64 },
    Reset,
}

fn main() -> serde_json::Result<()> {
    let input = r#"[{"op":"add","value":2},{"op":"reset"},{"op":"add","value":5}]"#;
    let commands: Vec<Command> = serde_json::from_str(input)?;
    let total = commands.iter().fold(0, |total, command| match command {
        Command::Add { value } => total + value,
        Command::Reset => 0,
    });
    println!("{total}");
    Ok(())
}
```

```console
$ cargo run -q
5
```

</details>
