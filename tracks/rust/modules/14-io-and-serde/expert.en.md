---
title: "14 · I/O and serde: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 14-io-and-serde
part: 2
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-08
---

# 14 · I/O and serde: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Validation on input, borrowing, reference and pitfalls.

## Validating while parsing

`src/main.rs`:

```rust
use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, Serialize, Deserialize)]
#[serde(try_from = "String", into = "String")]
struct Email(String);

impl TryFrom<String> for Email {
    type Error = String;

    fn try_from(value: String) -> Result<Self, String> {
        if value.contains('@') {
            Ok(Email(value))
        } else {
            Err(format!("not an e-mail: {value}"))
        }
    }
}

impl From<Email> for String {
    fn from(email: Email) -> String {
        email.0
    }
}

fn main() {
    let good: Email = serde_json::from_str(r#""a@example.com""#).unwrap();
    println!("{}", serde_json::to_string(&good).unwrap());
    println!(
        "{}",
        serde_json::from_str::<Email>(r#""nope""#).unwrap_err()
    );
}
```

```console
$ cargo run -q
"a@example.com"
not an e-mail: nope
```

No `Email` value can come out of JSON without passing the check.

## Zero-copy parsing

`src/main.rs`:

```rust
use serde::Deserialize;
use std::borrow::Cow;

#[derive(Debug, Deserialize)]
struct Fast<'a> {
    name: &'a str, // points into the input, no allocation
}

#[derive(Debug, Deserialize)]
struct Safe<'a> {
    #[serde(borrow)]
    name: Cow<'a, str>,
}

fn main() {
    println!(
        "{:?}",
        serde_json::from_str::<Fast>(r#"{"name": "Ann"}"#).map(|v| v.name)
    );

    let escaped = r#"{"name": "A\nB"}"#; // must be unescaped into new memory
    println!("{}", serde_json::from_str::<Fast>(escaped).unwrap_err());
    let safe: Safe = serde_json::from_str(escaped).unwrap();
    println!(
        "{:?} owned={}",
        safe.name,
        matches!(safe.name, Cow::Owned(_))
    );
}
```

```console
$ cargo run -q
Ok("Ann")
invalid type: string "A\nB", expected a borrowed string at line 1 column 15
"A\nB" owned=true
```

Borrowing works from `&str` and `&[u8]`, not from `from_reader`: there you need owned types (`DeserializeOwned`).

## flatten and edge cases

`src/main.rs`:

```rust
use serde::{Deserialize, Serialize};
use serde_json::Value;
use std::collections::BTreeMap;

#[derive(Debug, Serialize, Deserialize)]
struct Event {
    kind: String,
    #[serde(flatten)]
    rest: BTreeMap<String, Value>, // keeps fields this version does not know
}

fn main() -> serde_json::Result<()> {
    let event: Event = serde_json::from_str(r#"{"kind":"click","x":3,"y":4}"#)?;
    println!("{:?}", event.rest.keys().collect::<Vec<_>>());
    println!("{}", serde_json::to_string(&event)?);

    println!("{}", serde_json::to_string(&f64::NAN)?);
    println!("{}", serde_json::to_string(&u64::MAX)?);
    let stream = serde_json::Deserializer::from_str("1 2 3").into_iter::<u32>();
    println!("{:?}", stream.collect::<Result<Vec<_>, _>>()?);
    Ok(())
}
```

```console
$ cargo run -q
["x", "y"]
{"kind":"click","x":3,"y":4}
null
18446744073709551615
[1, 2, 3]
```

## Attribute reference

| Attribute | On | Effect |
|---|---|---|
| `rename`, `rename_all` | field, type | the name in the data |
| `alias` | field, variant | an extra name when reading |
| `default` | field, type | value when the field is absent |
| `skip`, `skip_serializing`, `skip_deserializing` | field | leave out |
| `skip_serializing_if` | field | leave out conditionally |
| `flatten` | field | lift fields one level up |
| `deny_unknown_fields` | type | error on an extra field; does not combine with `flatten` |
| `tag`, `content`, `untagged` | `enum` | how a variant is represented |
| `with`, `serialize_with`, `deserialize_with` | field | a custom function |
| `try_from`, `from`, `into` | type | go through another type |
| `borrow` | field | borrow from the input |
| `transparent` | single-field type | same as the field itself |

Other formats come from separate crates: `toml`, `csv`, `bincode` and others work with the same derives.

## Pitfalls

- A `BufWriter` dropped without `flush` silently loses a write error.
- `File` is unbuffered: every small `write` is a system call.
- `lines()` strips both `\n` and `\r\n`, and an error may arrive on any line.
- `Path::exists` followed by opening is a race; try to open and handle the error.
- Paths and arguments need not be UTF-8: `to_str` returns an `Option`.
- `untagged` tries variants in order and its errors say little.
- Unbuffered `from_reader` is slow; reading everything and calling `from_slice` is often faster.
- Reading untrusted input whole is not memory bounded: use `take`.
- `fs::rename` does not move a file across file systems.

> ⚠️ Check: These points come from the `std` and serde documentation; they were not run here.

## Interview questions

<details><summary>1. Why compare `kind()` rather than error text?</summary>

The text depends on the system.

→ [basics](basics.en.md#files)

</details>

<details><summary>2. Why accept `impl BufRead`?</summary>

The source can be swapped, including in tests.

→ [basics](basics.en.md#reading-lines)

</details>

<details><summary>3. What happens to an unknown field by default?</summary>

It is ignored.

→ [basics](basics.en.md#json-and-serde)

</details>

<details><summary>4. How does `read` differ from `read_exact`?</summary>

`read` may return less.

→ [advanced](advanced.en.md#read-write-seek)

</details>

<details><summary>5. Why `BufWriter`?</summary>

Fewer system calls.

→ [advanced](advanced.en.md#buffering)

</details>

<details><summary>6. What does `push` with an absolute path do?</summary>

Replaces the path.

→ [advanced](advanced.en.md#paths)

</details>

<details><summary>7. Is exit code 3 an `Err`?</summary>

No.

→ [advanced](advanced.en.md#child-processes)

</details>

<details><summary>8. What is the default `enum` representation?</summary>

Externally tagged.

→ [advanced](advanced.en.md#enums)

</details>

<details><summary>9. How to validate during parsing?</summary>

`try_from`.

→ [expert](expert.en.md#validating-while-parsing)

</details>

<details><summary>10. When does a `&str` field fail?</summary>

When the string has escapes.

→ [expert](expert.en.md#zero-copy-parsing)

</details>

<details><summary>11. What does `NaN` serialize to?</summary>

`null`.

→ [expert](expert.en.md#flatten-and-edge-cases)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
