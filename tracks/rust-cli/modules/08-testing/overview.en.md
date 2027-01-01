---
title: "08 · Testing tools"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 08-testing
part: 2
levels: [1, 2, 3, 4]
tags: [rust, cli, testing, assert-cmd, snapshot-testing]
versions: "Rust 1.101, assert_cmd 2, insta 1"
status: draft
updated: 2027-01-01
---

# 08 · Testing tools

🌐 [Русский](overview.ru.md) · **English**

> A tool is checked like a user does: it is run, and the output and the code are examined. The logic is checked without running, with ordinary tests.

## In brief

The module is about two layers of checks: fast tests of functions and tests that run the built binary.

## Key ideas

- Logic is moved to `lib.rs`; functions accept `BufRead` and `Write`, not files.
- `assert_cmd` runs the tool and checks the code, stdout and stderr.
- Every test works in its own temporary folder.
- Large output is compared with a snapshot (`insta`).
- Time, numbers and paths in snapshots are replaced with placeholders.

## Minimal example

```rust
use std::fs;

use assert_cmd::cargo::cargo_bin_cmd;
use predicates::prelude::*;

#[test]
fn reads_a_file() {
    let folder = tempfile::tempdir().unwrap();
    fs::write(folder.path().join("orders.csv"), "tea,2\ncup,3\n").unwrap();

    cargo_bin_cmd!("shop")
        .current_dir(&folder)
        .arg("orders.csv")
        .assert()
        .success()
        .stdout("total 5\n")
        .stderr("");
}

#[test]
fn reads_stdin() {
    cargo_bin_cmd!("shop").write_stdin("tea,2\n").assert().success().stdout("total 2\n");
}

#[test]
fn reports_a_missing_file() {
    cargo_bin_cmd!("shop")
        .arg("none.csv")
        .assert()
        .code(1)
        .stdout("")
        .stderr(predicate::str::starts_with("shop: cannot open none.csv: "));
}
```

## When to use it and when not

| What is checked | Kind of test |
|---|---|
| parsing, calculations | a test of a function |
| flags, exit codes, streams | running the binary |
| a large text, the help | a snapshot |
| the look on the screen, keys | a pseudo-terminal; a ratatui screen in memory |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a library and a binary, running the tool from a test |
| [2. Advanced](advanced.en.md) | snapshots of output, temporary folders, the environment, unstable values |
| [3. Expert](expert.en.md) | a terminal in tests, properties, replacing programs, CI, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 08-testing level 5` |
| 6. Tests | not created yet — `/learn rust-cli 08-testing level 6` |

## Related materials

- [06 · Output](../06-output/overview.en.md)
- [Rust: testing](../../../rust/modules/07-testing/overview.en.md)
