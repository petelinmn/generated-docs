---
title: "03 · Files and streams"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 03-files-and-streams
part: 1
levels: [1, 2, 3, 4]
tags: [rust, cli, files, streams, io]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 03 · Files and streams

🌐 [Русский](overview.ru.md) · **English**

> A tool lives between files and streams: read little by little, write through a buffer, replace a file as a whole.

## In brief

The module is about reading and writing: small files, line by line processing, stdin instead of a file, large volumes, safe replacement and walking folders.

## Key ideas

- A small file is `fs::read_to_string`, a large one is `BufReader` and lines.
- The `BufRead` trait unites a file and stdin: the processing code is one.
- Output of many lines goes through `BufWriter`.
- A file is replaced as a whole: a temporary one next to it, then a rename.
- Data may be not in UTF-8: there are bytes for it.

## Minimal example

```rust
use std::io::{self, BufWriter, Write};

fn main() -> io::Result<()> {
    let mut out = BufWriter::new(io::stdout().lock());
    for id in 1..=3 {
        writeln!(out, "order {id}")?;
    }
    out.flush()
}
```

```text
$ shop
order 1
order 2
order 3
```

## When to use it and when not

| Task | Choice |
|---|---|
| settings, a catalog of a thousand lines | read as a whole |
| a log of gigabytes, a pipeline | line by line |
| random access to a large file | `seek` or memory mapping |
| a lot of related data | a database |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | reading at once and by line, stdin instead of a file, writing |
| [2. Advanced](advanced.en.md) | large volumes, replacing a file, walking folders, locks |
| [3. Expert](expert.en.md) | bytes and encodings, seek, memory mapping, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 03-files-and-streams level 5` |
| 6. Tests | not created yet — `/learn rust-cli 03-files-and-streams level 6` |

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [Rust: I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
