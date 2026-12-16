---
title: "06 · Serving files"
lang: en
track: rust
kind: code-review
doc: task
slug: 06-public-files
part: 2
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 06 · Serving files 🟡

🌐 [Русский](06-public-files.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A service serves files from a public folder; `name` comes from the URL. Requirements:

- Only files **inside** `root` are read.
- A file is at most 1 KiB; a larger one is an error and must not be read into memory whole.
- Any problem is an `Err`, without panicking.

## Code

`public_files.rs`:

```rust
use std::fs;
use std::io;
use std::path::Path;

const LIMIT: usize = 1024;

pub fn read_public(root: &Path, name: &str) -> io::Result<String> {
    if name.starts_with("..") {
        return Err(io::Error::other("forbidden"));
    }
    let path = root.join(name);
    let content = fs::read(&path)?;
    if content.len() > LIMIT {
        return Err(io::Error::other("too large"));
    }
    Ok(String::from_utf8(content).unwrap())
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 3 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 8 · blocker · the check does not stop directory traversal**

`docs/../../secret.txt` does not start with `..`. Split the path into components and accept only `Component::Normal`, then after `canonicalize` check that the result is inside `root` (symbolic links).

**PR comment:** "Blocker: path traversal"

</details>

<details><summary>Problem 2</summary>

**Line 11 · blocker · an absolute path replaces `root`**

`Path::join` with an absolute argument discards the left part: any file can be read. The same component check closes this.

**PR comment:** "Blocker: `join` with an absolute path"

</details>

<details><summary>Problem 3</summary>

**Line 12 · important · the size is checked after reading**

`fs::read` loads even a gigabyte file whole. Read through `take(LIMIT + 1)`.

**PR comment:** "Limit the reading instead of checking afterwards"

</details>

<details><summary>Problem 4</summary>

**Line 16 · blocker · `unwrap` on the file content**

Any non-UTF-8 file panics on an outside request. Return an error with `map_err`.

**PR comment:** "Blocker: panics on a binary file"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 5.** A constant without a comment is not a problem here: the name says what it is and the requirements set the value.

</details>

<details><summary>Comments that do not count</summary>

`io::Error::other` mixes "forbidden", "too large" and disk errors, while the HTTP layer needs different codes. The file can be swapped between `canonicalize` and `open`; an untrusted folder needs OS facilities.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/public_files.rs](code/src/fixed/public_files.rs), [code/tests/public_files.rs](code/tests/public_files.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test public_files
```

</details>

<details><summary>Related materials</summary>

- [14 · I/O and serde](../modules/14-io-and-serde/overview.en.md)
- [15 · Web services](../modules/15-web-services/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Path::join](https://doc.rust-lang.org/std/path/struct.Path.html#method.join)
- [Path::components](https://doc.rust-lang.org/std/path/struct.Path.html#method.components)
- [Read::take](https://doc.rust-lang.org/std/io/trait.Read.html#method.take)

</details>
