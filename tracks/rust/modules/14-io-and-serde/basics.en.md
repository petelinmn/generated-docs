---
title: "14 · I/O and serde: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 14-io-and-serde
part: 2
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-08
---

# 14 · I/O and serde: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Files, line-by-line reading and JSON.

## Files

```rust
use std::fs;
use std::io;

fn main() -> io::Result<()> {
    fs::write("notes.txt", "alpha\nbeta\n")?;
    let text = fs::read_to_string("notes.txt")?;
    println!("{text:?}");
    println!("{} bytes", fs::metadata("notes.txt")?.len());
    fs::remove_file("notes.txt")?;

    let missing = fs::read_to_string("notes.txt").unwrap_err();
    println!("{:?}", missing.kind());
    Ok(())
}
```

```text
"alpha\nbeta\n"
11 bytes
NotFound
```

Errors come back as `io::Result`. Compare `kind()`, not the text: the text comes from the operating system.

## Reading lines

```rust
use std::io::{self, BufRead};

// Works with a file, stdin, a socket or a byte slice in a test.
fn total(reader: impl BufRead) -> io::Result<i64> {
    let mut sum = 0;
    for line in reader.lines() {
        let line = line?;
        sum += line.trim().parse::<i64>().unwrap_or(0);
    }
    Ok(sum)
}

fn main() -> io::Result<()> {
    println!("{}", total(&b"10\n20\nskip\n12\n"[..])?);
    Ok(())
}
```

```text
42
```

From a file: `total(BufReader::new(File::open(path)?))`; from standard input: `total(std::io::stdin().lock())`.

## JSON and serde

```toml
[dependencies]
serde = { version = "1", features = ["derive"] }
serde_json = "1"
```

`src/main.rs`:

```rust
use serde::{Deserialize, Serialize};

#[derive(Debug, Serialize, Deserialize)]
struct User {
    id: u32,
    name: String,
    email: Option<String>,
}

fn main() -> serde_json::Result<()> {
    let user: User = serde_json::from_str(r#"{"id": 1, "name": "Ann", "extra": true}"#)?;
    println!("{user:?}");
    println!("{}", serde_json::to_string(&user)?);
    println!("{}", serde_json::to_string_pretty(&user)?);
    Ok(())
}
```

```console
$ cargo run -q
User { id: 1, name: "Ann", email: None }
{"id":1,"name":"Ann","email":null}
{
  "id": 1,
  "name": "Ann",
  "email": null
}
```

An unknown field is ignored by default, and a missing `Option` becomes `None`.

## Parse errors

`src/main.rs`:

```rust
use serde::Deserialize;

#[derive(Debug, Deserialize)]
#[allow(dead_code)]
struct User {
    id: u32,
    name: String,
}

fn main() {
    for input in [
        r#"{"id": 1}"#,
        r#"{"id": "one", "name": "Ann"}"#,
        r#"{"id": -1, "name": "Ann"}"#,
        r#"{"id": 1, "name": "Ann",}"#,
    ] {
        let error = serde_json::from_str::<User>(input).unwrap_err();
        println!("{error}");
    }
}
```

```console
$ cargo run -q
missing field `name` at line 1 column 9
invalid type: string "one", expected u32 at line 1 column 12
invalid value: integer `-1`, expected u32 at line 1 column 9
trailing comma at line 1 column 25
```

## Value

`src/main.rs`:

```rust
use serde_json::{Value, json};

fn main() -> serde_json::Result<()> {
    let data: Value = serde_json::from_str(r#"{"tags": ["a", "b"], "n": 2}"#)?;
    println!("{} {}", data["tags"][0], data["missing"]["deeper"]);
    println!("{:?} {:?}", data["n"].as_u64(), data.get("zzz"));
    println!("{:?}", data.pointer("/tags/1").and_then(Value::as_str));

    let built = json!({ "ok": true, "count": data["tags"].as_array().map(Vec::len) });
    println!("{built}");
    Ok(())
}
```

```console
$ cargo run -q
"a" null
Some(2) None
Some("b")
{"count":2,"ok":true}
```

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Error handling](../../modules/05-error-handling/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [C# files and streams](../../../csharp/modules/12b-files-and-streams/overview.en.md)
- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.en.md)
- [Go I/O and encoding](../../../golang/modules/11-io-and-encoding/overview.en.md)
- [Python files and I/O](../../../python/modules/11-files-and-io/overview.en.md)

## Sources

- [std::io](https://doc.rust-lang.org/std/io/)
- [std::fs](https://doc.rust-lang.org/std/fs/)
- [std::process::Command](https://doc.rust-lang.org/std/process/struct.Command.html)
- [Serde: attributes](https://serde.rs/attributes.html)
- [Serde: enum representations](https://serde.rs/enum-representations.html)
- [serde_json](https://docs.rs/serde_json/latest/serde_json/)
