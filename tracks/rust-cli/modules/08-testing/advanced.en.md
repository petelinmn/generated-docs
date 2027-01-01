---
title: "08 · Testing tools: advanced"
lang: en
track: rust-cli
kind: module
doc: advanced
slug: 08-testing
part: 2
tags: [rust, cli, testing, assert-cmd, snapshot-testing]
versions: "Rust 1.101, assert_cmd 2, insta 1"
status: draft
updated: 2027-01-01
---

# 08 · Testing tools: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## Snapshots of output

The tool prints a table and a line about synchronization:

```rust
fn main() {
    match std::env::args().nth(1).as_deref() {
        Some("sync") => {
            let start = std::time::Instant::now();
            eprintln!("synchronized in {} ms, id={:x}", start.elapsed().as_millis(), std::process::id());
        }
        _ => {
            println!("{:>4}  {:<8}{:>7}", "ID", "NAME", "PRICE");
            println!("{:>4}  {:<8}{:>7}", 1, "tea", "2.50");
            println!("{:>4}  {:<8}{:>7}", 2, "lamp", "19.99");
        }
    }
}
```

A snapshot keeps the expected text right in the test:

```rust
use assert_cmd::cargo::cargo_bin_cmd;

fn run(args: &[&str]) -> String {
    let output = cargo_bin_cmd!("snap").args(args).output().unwrap();
    format!(
        "{}\n--- stdout\n{}--- stderr\n{}",
        output.status,
        String::from_utf8_lossy(&output.stdout),
        String::from_utf8_lossy(&output.stderr),
    )
}

#[test]
fn table() {
    insta::assert_snapshot!(run(&["list"]), @r"
    exit code: 0
    --- stdout
      ID  NAME      PRICE
       1  tea        2.50
       2  lamp      19.99
    --- stderr
    ");
}

#[test]
fn volatile_values_are_hidden() {
    insta::with_settings!({filters => vec![(r"\d+ ms", "[time]"), (r"id=[0-9a-f]+", "id=[id]")]}, {
        insta::assert_snapshot!(run(&["sync"]), @r"
        exit code: 0
        --- stdout
        --- stderr
        synchronized in [time], id=[id]
        ");
    });
}
```

```bash
cargo test --test snap
```

```text
running 2 tests
test table ... ok
test volatile_values_are_hidden ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

```text
running 2 tests
test table ... ok
test volatile_values_are_hidden ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

(The test was run on Windows; on Linux the first line of the snapshot is `exit status: 0`, so for several OSes save `output.status.code()`.)

The order of work: write `insta::assert_snapshot!(text)`, run the test, view and accept the result with `cargo insta review`. It writes the text after `@` or into a file `snapshots/*.snap`. When the output was changed on purpose, the snapshot is accepted again; the difference is visible in a code review.

A snapshot is easy to accept without looking. Keep them small and check important things with ordinary `assert`.

## Unstable values

Time, process numbers and temporary paths change from run to run. `filters` replaces them before the comparison, see the second test above. It is even better when the tool itself allows setting the time or the order ([exercise 3](exercises.en.md)).

## A clean environment

A test must not read `~/.config/shop` of the developer. A helper creates an empty world for the tool:

```rust
use assert_cmd::{Command, cargo::cargo_bin_cmd};
use tempfile::TempDir;

/// The tool in an empty world: its own home folder and a known environment.
struct Shop {
    home: TempDir,
}

impl Shop {
    fn new() -> Self {
        Self { home: tempfile::tempdir().unwrap() }
    }

    fn command(&self) -> Command {
        let mut command = cargo_bin_cmd!("envt");
        command.env_clear().env("SHOP_HOME", self.home.path()).current_dir(&self.home);
        command.timeout(std::time::Duration::from_secs(10));
        command
    }
}

#[test]
fn add_then_list() {
    let shop = Shop::new();
    shop.command().args(["add", "tea"]).assert().success();
    shop.command().args(["add", "cup"]).assert().success();
    shop.command().arg("list").assert().success().stdout("tea\ncup\n");
}

#[test]
fn a_new_catalog_is_empty() {
    Shop::new().command().arg("list").assert().success().stdout("");
}
```

```text
running 2 tests
test a_new_catalog_is_empty ... ok
test add_then_list ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

`env_clear` removes `NO_COLOR`, `RUST_LOG` and the user's settings. `timeout` saves from a tool that waits for input forever. On Windows some programs need `SystemRoot`: return it if the tool works with the network.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `env::set_current_dir` in a test | the folder is shared by all threads | `current_dir` of the command |
| a snapshot with the path `/tmp/.tmpAb12` | fails every time | a filter or a relative path |
| the order from a `HashMap` | fails sometimes | sort the output |
| `\r\n` on Windows | does not match | the tool always prints `\n` |

## Related materials

- [06 · Output](../06-output/overview.en.md)
- [Rust: testing](../../../rust/modules/07-testing/overview.en.md)

## Sources

- [insta](https://insta.rs/docs/)
- [insta: Filters](https://insta.rs/docs/filters/)
- [assert_cmd: Command](https://docs.rs/assert_cmd/latest/assert_cmd/cmd/struct.Command.html)
