---
title: "08 · Testing tools: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 08-testing
part: 2
tags: [rust, cli, testing, assert-cmd, snapshot-testing]
versions: "Rust 1.101, assert_cmd 2, insta 1"
status: draft
updated: 2027-01-01
---

# 08 · Testing tools: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Properties instead of examples

Examples check what the author thought of. A **property-based test** invents inputs itself:

```rust
use proptest::prelude::*;

fn quote(text: &str) -> String {
    format!("\"{}\"", text.replace('"', "\"\""))
}

fn unquote(text: &str) -> Option<String> {
    let inner = text.strip_prefix('"')?.strip_suffix('"')?;
    Some(inner.replace("\"\"", "\""))
}

proptest! {
    #[test]
    fn quoting_is_reversible(text in ".*") {
        prop_assert_eq!(unquote(&quote(&text)), Some(text));
    }

    #[test]
    fn never_panics(text in any::<String>()) {
        let _ = unquote(&text);
    }
}

fn main() {
    println!("{}", quote("a \"b\""));
}
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

The `proptest` crate tries 256 cases by default and, having found an error, shrinks the example to the simplest one. This is how it finds the classic error with cents: "1.5" is 1.50, not 1.05.

```rust
use proptest::prelude::*;

fn price(text: &str) -> u32 {
    let (whole, cents) = text.split_once('.').unwrap_or((text, "0"));
    whole.parse::<u32>().unwrap() * 100 + cents.parse::<u32>().unwrap()
}

proptest! {
    #![proptest_config(ProptestConfig { failure_persistence: None, ..ProptestConfig::default() })]
    #[test]
    fn prints_and_reads_back(cents in 0u32..1_000_000) {
        let text = format!("{}.{}", cents / 100, cents % 100);
        prop_assert_eq!(price(&text), cents);
    }

    #[test]
    fn one_digit_means_tens(tens in 0u32..10) {
        prop_assert_eq!(price(&format!("1.{tens}")), 100 + tens * 10);
    }
}

fn main() {
    println!("{}", price("1.5"));
}
```

```text
running 2 tests
one_digit_means_tens --- FAILED
.
failures:

---- one_digit_means_tens stdout ----

thread 'one_digit_means_tens' (10636) panicked at src/main.rs:8:1:
Test failed: assertion failed: `(left == right)` 
  left: `101`,
 right: `110` at src/main.rs:18.
minimal failing input: tens = 1
	successes: 0
	local rejects: 0
	global rejects: 0

note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace


failures:
    one_digit_means_tens

test result: FAILED. 1 passed; 1 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

The first test passed at that: printing and reading err in the same way. The "there and back" property does not replace a check of a specific value.

For parsers of other people's data the next step is fuzzing (`cargo fuzz`): inputs are chosen by code coverage, it works for hours.

## Replacing an external program

The tool calls `git`. The test puts its own "program" at the start of `PATH`, which writes down the arguments:

```rust
#![cfg(unix)]
use std::{env, fs, os::unix::fs::PermissionsExt};

use assert_cmd::cargo::cargo_bin_cmd;

#[test]
fn calls_git_with_a_message() {
    let folder = tempfile::tempdir().unwrap();
    let git = folder.path().join("git");
    fs::write(&git, "#!/bin/sh\necho \"$@\" > \"$0.log\"\n").unwrap();
    fs::set_permissions(&git, fs::Permissions::from_mode(0o755)).unwrap();

    let path = format!("{}:{}", folder.path().display(), env::var("PATH").unwrap());
    cargo_bin_cmd!("fake").env("PATH", path).arg("save").assert().success();
    assert_eq!(fs::read_to_string(folder.path().join("git.log")).unwrap(), "commit -m catalog\n");
}
```

> ⚠️ Check: this test is meant for Unix and is only shown here: on the machine where the examples were checked, tests were run on Windows.

Another way is a variable like `SHOP_GIT` or a trait instead of a direct call.

## A terminal in tests

When run from a test, stdout is a pipe, and `is_terminal()` is false: the colored and interactive mode cannot be checked this way.

| What to check | With what |
|---|---|
| the decision "is color needed" | a pure function ([exercise 2 of module 06](../06-output/exercises.en.md)) |
| the color itself | `CLICOLOR_FORCE=1` or `--color=always` |
| a "y/n" question, a password | a pseudo-terminal: the crates `expectrl`, `portable-pty` |
| a ratatui screen | `TestBackend` ([module 09](../09-tui/overview.en.md)) |

## A reference of tools

| Tool | For what |
|---|---|
| `assert_cmd`, `predicates` | running and checks |
| `assert_fs`, `tempfile` | files of a test |
| `insta` | snapshots |
| `trycmd`, `snapbox` | dozens of example commands in `.toml` and `.md`, including the README |
| `proptest`, `cargo fuzz` | random inputs |
| `cargo nextest` | every test is a separate process, in parallel |
| `cargo llvm-cov` | coverage, including child processes |

## CI

Run tests on Linux, macOS and Windows: paths, codes of signals, separators and locking of open files differ. Check the minimum version of Rust (`rust-version`) with a separate job. For `insta` the `CI` variable forbids writing new snapshots.

## Interview questions

<details>
<summary>How to make a tool testable?</summary>


Logic in a library, input and output through traits, time and the environment as parameters.


</details>

<details>
<summary>Why run the binary if the functions are covered?</summary>


Argument parsing, exit codes and the separation of streams live in `main`.


</details>

<details>
<summary>Why do tests disturb each other?</summary>


A shared folder, environment variables, a port: tests of one file go in threads of one process.


</details>

<details>
<summary>What is the risk of snapshots?</summary>


They are accepted without looking; every change of the look breaks dozens of tests.


</details>

<details>
<summary>How to check output with a date?</summary>


Substitute the clock or replace the date with a filter.


</details>

<details>
<summary>What is shrinking?</summary>


The search for the simplest input on which the test still fails.


</details>

<details>
<summary>Why could "print and read back" miss an error?</summary>


Both functions err consistently. At least one example with a known answer is needed.


</details>

<details>
<summary>How to check a call of an external program?</summary>


Your own program in `PATH`, a path from a variable, or a trait.


</details>

<details>
<summary>Why is color not visible in tests?</summary>


The output is a pipe. Enable it by force.


</details>

<details>
<summary>How does `nextest` differ from `cargo test`?</summary>


Every test is in its own process: better isolation and parallelism; it does not run doctests.


</details>

## Code review checklist

- A new option has a run of the tool, logic has a test of a function.
- The code, stdout and stderr are checked.
- The test does not depend on the home folder, time, order or network.
- The snapshot is small, the difference has been viewed.
- Wrong input is checked on a par with right input.
- Runs have a timeout.
- A fixed bug has a test.

## Related materials

- [06 · Output](../06-output/overview.en.md)
- [Rust: testing](../../../rust/modules/07-testing/overview.en.md)

## Sources

- [proptest](https://proptest-rs.github.io/proptest/intro.html)
- [trycmd](https://docs.rs/trycmd/latest/trycmd/)
- [cargo-nextest](https://nexte.st/)
