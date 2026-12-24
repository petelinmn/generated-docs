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
updated: 2026-12-24
---

# 14 · I/O and serde: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A program almost always reads data from outside: files, standard input, JSON from another system. Errors were described as `Result` in [module 05](../05-error-handling/basics.en.md); here they come from the operating system and from text parsing. By the end of the module the reader can:

- read and write files through `std::fs`;
- read line by line from any source through `BufRead`;
- convert JSON to structs and back with `serde` and `serde_json`;
- read parse errors and handle arbitrary JSON through `Value`.

## The model: a translator between formats

**Serialization** turns a value into text or bytes and **deserialization** does the opposite. `serde` is a translator with two sides: data structures implement `Serialize` and `Deserialize` (usually through `#[derive]`) and the format (`serde_json` for JSON) knows how to write and read text. Because of this one struct works with different formats. I/O is described by the traits `Read`, `Write` and `BufRead`: a function that takes `impl BufRead` works the same with a file, a network and bytes in a test.

```mermaid
flowchart LR
  F["file / stdin / socket"] -->|"Read"| T["text"]
  T -->|"serde_json::from_str"| S["struct (Deserialize)"]
  S -->|"serde_json::to_string"| T2["text"]
  T2 -->|"Write"| F2["file / stdout"]
```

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

## A scenario: loading a settings file

The settings live in JSON. Defaults must be filled in, fields renamed to the JSON convention, typos in keys rejected and one error returned for file problems and format problems. The dependencies are as in the section above.

```rust
use serde::{Deserialize, Serialize};
use std::{fs, io};

#[derive(Debug, Serialize, Deserialize, PartialEq)]
#[serde(rename_all = "camelCase", deny_unknown_fields)]
struct Settings {
    server_name: String,
    #[serde(default = "default_port")]
    port: u16,
    #[serde(skip_serializing_if = "Option::is_none")]
    log_file: Option<String>,
    mode: Mode,
}

#[derive(Debug, Serialize, Deserialize, PartialEq)]
#[serde(rename_all = "lowercase")]
enum Mode {
    Dev,
    Prod,
}

fn default_port() -> u16 {
    8080
}

#[derive(Debug)]
#[allow(dead_code)]
enum LoadError {
    Io(io::Error),
    Json(serde_json::Error),
}

impl From<io::Error> for LoadError {
    fn from(e: io::Error) -> Self { LoadError::Io(e) }
}
impl From<serde_json::Error> for LoadError {
    fn from(e: serde_json::Error) -> Self { LoadError::Json(e) }
}

fn load(path: &str) -> Result<Settings, LoadError> {
    let text = fs::read_to_string(path)?;
    Ok(serde_json::from_str(&text)?)
}

fn main() -> Result<(), LoadError> {
    let path = "settings.json";
    fs::write(path, r#"{"serverName": "api", "mode": "dev"}"#)?;
    let settings = load(path)?;
    println!("{settings:?}");
    println!("{}", serde_json::to_string(&settings)?);

    fs::write(path, r#"{"serverName": "api", "mode": "test"}"#)?;
    println!("{:?}", load(path).unwrap_err());

    fs::write(path, r#"{"serverName": "api", "mode": "dev", "prot": 1}"#)?;
    println!("{:?}", load(path).unwrap_err());

    fs::remove_file(path)?;
    println!("{:?}", load(path).unwrap_err());
    Ok(())
}
```

```console
$ cargo run -q
Settings { server_name: "api", port: 8080, log_file: None, mode: Dev }
{"serverName":"api","port":8080,"mode":"dev"}
Json(Error("unknown variant `test`, expected `dev` or `prod`", line: 1, column: 36))
Json(Error("unknown field `prot`, expected one of `serverName`, `port`, `logFile`, `mode`", line: 1, column: 43))
Io(Os { code: 2, kind: NotFound, message: "No such file or directory" })
```

### Walkthrough

- `rename_all = "camelCase"` binds the field `server_name` to the key `serverName`; `rename_all = "lowercase"` for the enum gives the values `dev` and `prod`.
- The port is absent from the file so `default = "default_port"` fills in `8080`. `skip_serializing_if` does not write `logFile` while the value is `None`: that field is absent from the printed line.
- The unknown variant `"test"` and the typo `"prot"` are rejected with a clear message: the second works thanks to `deny_unknown_fields` (without it the typo would be silently ignored).
- `LoadError` with two `From` implementations lets the `?` operator work with both `io::Error` and `serde_json::Error` ([module 05](../05-error-handling/basics.en.md)). A missing file gives `Io(... NotFound ...)`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a small file as a whole | `fs::read_to_string` | reading by lines |
| a large file or stream | `BufReader` + `lines()` | loading into memory whole |
| a known JSON schema | a struct with `#[derive(Deserialize)]` | `Value` (no type checks) |
| arbitrary or unknown JSON | `serde_json::Value` | a struct with dozens of `Option` |
| configuration with defaults | `#[serde(default)]` + `deny_unknown_fields` | manual key parsing |

Comparison with analogues: Analogues: [System.Text.Json in C#](../../../csharp/modules/12c-system-text-json/overview.en.md), [`encoding/json` in Go](../../../golang/modules/11-io-and-encoding/overview.en.md) and `json` in [Python](../../../python/modules/11-files-and-io/overview.en.md). The main difference of `serde`: parsing into a type is checked at compile time and at run time and the serialization code is generated at compile time without reflection. Files in C# are in the [material on streams](../../../csharp/modules/12b-files-and-streams/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens in the scenario if `deny_unknown_fields` is removed and the file has the key `prot`?
2. How to leave `port` out of the JSON if it equals the default?
3. Why is a function `total(reader: impl BufRead)` more convenient than `total(path: &str)`?

<details>
<summary>Answers</summary>

1. The key will be silently ignored and `port` gets the default `8080`: the typo will not be noticed.
2. Add `#[serde(skip_serializing_if = "is_default_port")]` to the field and a function `fn is_default_port(p: &u16) -> bool { *p == 8080 }`. Now the port has no such attribute so `"port":8080` is present in the output.
3. It can be tested on bytes in a test and used for a file, a network and `stdin` without changes.

</details>

## Summary

- `fs::read_to_string`/`fs::write` cover simple cases; errors are compared by `kind()`.
- `BufRead::lines()` reads line by line; a function with `impl BufRead` works with any source.
- `#[derive(Serialize, Deserialize)]` and `serde_json` turn JSON into structs and back; a missing `Option` becomes `None`.
- The attributes `rename_all`, `default`, `skip_serializing_if`, `deny_unknown_fields` configure the format without manual code.
- For an unknown JSON structure there is `Value`; parse errors contain the line and column.

**Next:** how to assemble these parts into a network service — routes, state and handlers — in [module 15](../15-web-services/basics.en.md).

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
