---
title: "08 · Testing tools: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 08-testing
part: 2
tags: [rust, cli, testing, assert-cmd, snapshot-testing]
versions: "Rust 1.101, assert_cmd 2, insta 1"
status: draft
updated: 2027-01-01
---

# 08 · Testing tools: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tests in Rust](../../../rust/modules/07-testing/overview.en.md), [files and streams](../03-files-and-streams/overview.en.md) · **Time:** ~50 min

## What this module is about

The tool has grown: flags, settings, exit codes. Checking by hand is long, and breaking somebody's script is easy: the line "Done!" in stdout is enough. After the module the reader can:

- separate logic from running;
- check a reading function without files;
- run the real tool from a test.

## The model: an engine on a stand and a car on the road

An engine is checked on a stand: fuel comes from a canister and the revolutions are measured, fast and exact. But a car is also pedals, instruments and a wheel, so it is taken to a track. Tests of functions are the stand, running the binary is the track. There are many stand checks and a few drives.

```mermaid
flowchart TD
  T1["tests of functions: many, milliseconds"] --> L["src/lib.rs: logic"]
  T2["tests/cli.rs: a few, a process is run"] --> M["src/main.rs: arguments, codes"]
  M --> L
```

## The engine: lib.rs

```toml
[package]
name = "shop"
version = "0.1.0"
edition = "2024"

[dependencies]
anyhow = "1"

[dev-dependencies]
assert_cmd = "2"
predicates = "3"
tempfile = "3"
insta = "1"
```

```rust
use std::io::{BufRead, Write};

use anyhow::{Context, Result};

/// Reads `name,count` lines and writes the total.
pub fn total(input: impl BufRead, mut output: impl Write) -> Result<()> {
    let mut total = 0u64;
    for (index, line) in input.lines().enumerate() {
        let line = line?;
        let (_, count) = line.split_once(',').with_context(|| format!("line {}: no comma", index + 1))?;
        total += count.trim().parse::<u64>().with_context(|| format!("line {}: {count:?}", index + 1))?;
    }
    writeln!(output, "total {total}")?;
    Ok(())
}

#[cfg(test)]
mod tests {
    use super::*;

    fn run(text: &str) -> Result<String> {
        let mut output = Vec::new();
        total(text.as_bytes(), &mut output)?;
        Ok(String::from_utf8(output)?)
    }

    #[test]
    fn adds_counts() {
        assert_eq!(run("tea,2\ncup,3\n").unwrap(), "total 5\n");
    }

    #[test]
    fn names_the_wrong_line() {
        let error = run("tea,2\ncup;3\n").unwrap_err();
        assert_eq!(error.to_string(), "line 2: no comma");
    }
}
```

The function knows nothing of files: it accepts everything that is read by lines and writes to everything that can be written to. In a test the input is a slice of bytes, the output a `Vec<u8>`. `main.rs` stays thin:

```rust
use std::{
    fs::File,
    io::{self, BufReader},
    process::ExitCode,
};

use anyhow::{Context, Result};

fn run() -> Result<()> {
    match std::env::args().nth(1).as_deref() {
        None | Some("-") => shop::total(io::stdin().lock(), io::stdout()),
        Some(path) => {
            let file = File::open(path).with_context(|| format!("cannot open {path}"))?;
            shop::total(BufReader::new(file), io::stdout()).with_context(|| path.to_string())
        }
    }
}

fn main() -> ExitCode {
    match run() {
        Ok(()) => ExitCode::SUCCESS,
        Err(error) => {
            eprintln!("shop: {error:#}");
            ExitCode::FAILURE
        }
    }
}
```

## The car: tests/cli.rs

A file in the `tests/` folder is a separate program to which the built binary is available. The tests are shown in the overview:

- `cargo_bin_cmd!("shop")` finds a fresh build of the tool;
- `current_dir` is a temporary folder: tests do not disturb each other and the repository;
- all three outputs are checked: the code, stdout and stderr. An empty stderr is a requirement too;
- only the start of the error is checked: the rest depends on the OS.

```bash
cargo test --lib --test cli
```

```text
running 2 tests
test tests::adds_counts ... ok
test tests::names_the_wrong_line ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

running 3 tests
test reads_stdin ... ok
test reports_a_missing_file ... ok
test reads_a_file ... ok

test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

```text
running 2 tests
test tests::adds_counts ... ok
test tests::names_the_wrong_line ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

running 3 tests
test reads_stdin ... ok
test reports_a_missing_file ... ok
test reads_a_file ... ok

test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

When an expectation did not match, everything needed for the analysis is visible:

```text
---- wrong_expectation stdout ----

thread 'wrong_expectation' (3836) panicked at tests\wrong.rs:5:70:
Unexpected stdout, failed diff original var
├── original: total 3
├── diff: 
│   --- 	orig
│   +++ 	var
│   @@ -1 +1 @@
│   -total 3
│   +total 2
└── var as str: total 2

command=`"target/debug/shop.exe"`
stdin=`"tea,2\n"`
code=0
stdout="total 2\n"
stderr=""

note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

## When to use it

**Running the binary is suitable** for what the user sees: flags, codes, streams, the order of settings.

**Not suitable, take something else:**

- twenty variants of parsing a line → a table in a test of a function: hundreds of times faster;
- the exact look of a table of 50 lines → a snapshot ([advanced](advanced.en.md));
- a screen with keys → [module 09](../09-tui/overview.en.md).

| | A test of a function | Running the tool | A manual check |
|---|---|---|---|
| Time | microseconds | milliseconds | minutes |
| Sees argument parsing | no | yes | yes |
| Precision of the place of an error | high | low | low |
| Repeatability | yes | yes, if the environment is its own | no |

## Try it yourself

<details>
<summary>Add `println!("Done!")` to the end of `main`. Which tests notice it?</summary>


The tests from `cli.rs` that compare stdout; tests of the function stay green.


</details>

<details>
<summary>Remove `.stderr("")` and add a warning with `eprintln!`. What changes?</summary>


The test passes: nobody notices an extra message. That is why emptiness is checked explicitly.


</details>

<details>
<summary>What happens if `total` starts to accept `&Path`?</summary>


Every test will need a file on disk: slower, more code, and there is nothing to check reading stdin with.


</details>

## Beginner mistakes

- ❌ All the logic in `main.rs` → ✅ `lib.rs`: `main` cannot be called from tests.
- ❌ Tests write to the project folder → ✅ `tempfile::tempdir()`.
- ❌ Only success is checked → ✅ the error code and the text in stderr too.
- ❌ `target/debug/shop` in a test → ✅ `cargo_bin_cmd!`: the path depends on the build settings.

## Summary

- Logic is in the library, through `BufRead` and `Write`.
- A few runs of the tool fix the promises to the user.
- Every test has its own folder.

**Next:** a screen that lives and answers keys, see [module 09](../09-tui/overview.en.md).

## Related materials

- [06 · Output](../06-output/overview.en.md)
- [Rust: testing](../../../rust/modules/07-testing/overview.en.md)

## Sources

- [assert_cmd](https://docs.rs/assert_cmd/latest/assert_cmd/)
- [Command Line Applications in Rust: Testing](https://rust-cli.github.io/book/tutorial/testing.html)
- [predicates](https://docs.rs/predicates/latest/predicates/)
