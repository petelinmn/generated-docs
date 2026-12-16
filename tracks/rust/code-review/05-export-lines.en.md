---
title: "05 · Exporting to a stream"
lang: en
track: rust
kind: code-review
doc: task
slug: 05-export-lines
part: 2
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 05 · Exporting to a stream 🟡

🌐 [Русский](05-export-lines.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

Records are exported into a stream provided by the caller (a file or a socket) wrapped in a buffer. Requirements:

- Each record is a line `id,comment\n`; the comment may contain commas and quotes (CSV rules).
- All bytes are written.
- **Any** write error reaches the caller: on `Ok` it deletes the source records.
- The number of records written is returned.

## Code

`export_lines.rs`:

```rust
use std::io::{BufWriter, Write};

pub fn export<W: Write>(out: W, records: &[(u32, String)]) -> std::io::Result<usize> {
    let mut writer = BufWriter::new(out);
    let mut count = 0;
    for (id, comment) in records {
        let line = format!("{id},{comment}\n");
        let _ = writer.write(line.as_bytes());
        count += 1;
    }
    Ok(count)
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 3 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 7 · important · the comment is not escaped**

A comma or a line break in a comment creates extra columns and rows. Quote such values and double the inner quotes (or use the `csv` crate).

**PR comment:** "Unescaped CSV corrupts the file"

</details>

<details><summary>Problem 2</summary>

**Line 8 · blocker · the write error is discarded**

`let _ =` silences the `unused_must_use` warning and the error itself. The caller gets `Ok` and deletes the data. Use `?`.

**PR comment:** "Blocker: a write error must not be lost"

</details>

<details><summary>Problem 3</summary>

**Line 8 · blocker · `write` may write only a part**

The contract of `Write::write` allows accepting fewer bytes than given. Use `write_all` or `writeln!`.

**PR comment:** "Blocker: `write_all` instead of `write`"

</details>

<details><summary>Problem 4</summary>

**Line 11 · blocker · no `flush` before `Ok`**

The rest of the buffer is written when the `BufWriter` is dropped, and errors are ignored there. Call `flush()?` before returning.

**PR comment:** "Blocker: without `flush` a failure goes unnoticed"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** Taking `W` by value does not take the file away from the caller: `&mut W` implements `Write` too and can be passed.

</details>

<details><summary>Comments that do not count</summary>

For a file, after `flush` the data may still sit in OS buffers only; if durability matters, the caller needs `File::sync_all`.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/export_lines.rs](code/src/fixed/export_lines.rs), [code/tests/export_lines.rs](code/tests/export_lines.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test export_lines
```

</details>

<details><summary>Related materials</summary>

- [14 · I/O and serde](../modules/14-io-and-serde/overview.en.md)
- [05 · Error handling](../modules/05-error-handling/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Write::write](https://doc.rust-lang.org/std/io/trait.Write.html#tymethod.write)
- [BufWriter](https://doc.rust-lang.org/std/io/struct.BufWriter.html)

</details>
