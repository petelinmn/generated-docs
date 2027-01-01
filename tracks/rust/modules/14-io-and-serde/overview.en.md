---
title: "14 · I/O and serde"
lang: en
track: rust
kind: module
doc: overview
slug: 14-io-and-serde
part: 2
levels: [1, 2, 3, 4]
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-07
---

# 14 · I/O and serde

🌐 [Русский](overview.ru.md) · **English**

> I/O in `std` is built on the `Read`, `Write` and `BufRead` traits, and serialization in the ecosystem is done by `serde`: your types describe the data shape and a format crate plugs in separately.

## In short

Files, streams, paths, child processes and JSON were checked by running Rust 1.100.1, serde 1.0.229 and serde_json 1.0.157.

## Key ideas

- Write functions over `impl Read` and `impl Write`, not over paths.
- Many small operations need `BufReader` or `BufWriter`.
- Paths are `Path`, not strings.
- `#[derive(Serialize, Deserialize)]` describes data once for every format.
- Parsing into types validates the shape of the input.

## Minimal example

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

## When to use and when not

| Task | Means |
|---|---|
| Read a small file whole | `fs::read_to_string` |
| Process a large file | `BufReader` and lines |
| Known JSON shape | your own types |
| Unknown shape | `serde_json::Value` |
| Run a program | `std::process::Command` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | files, lines, JSON |
| [2. Advanced theory](advanced.en.md) | buffering, paths, processes, serde attributes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 14-io-and-serde level 5` |
| 6. Tests | not created yet — `/learn rust 14-io-and-serde level 6` |

## Related materials

- [05 · Error handling](../../modules/05-error-handling/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [C# files and streams](../../../csharp/modules/12b-files-and-streams/overview.en.md)
- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.en.md)
- [Go I/O and encoding](../../../golang/modules/11-io-and-encoding/overview.en.md)
- [Python files and I/O](../../../python/modules/11-files-and-io/overview.en.md)
- [Rust web services](../15-web-services/overview.en.md)
- [02 · Extractors and responses (Rust web)](../../../rust-web/modules/02-extractors-and-responses/overview.en.md)
- [07 · Networking and I/O (Rust async)](../../../rust-async/modules/07-networking-and-io/overview.en.md)
- [03 · Files and streams (Rust CLI)](../../../rust-cli/modules/03-files-and-streams/overview.en.md)
