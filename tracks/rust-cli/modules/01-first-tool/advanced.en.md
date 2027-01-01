---
title: "01 · The first tool: advanced"
lang: en
track: rust-cli
kind: module
doc: advanced
slug: 01-first-tool
part: 1
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · The first tool: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## What `main` can return

```rust
use std::num::ParseIntError;

fn main() -> Result<(), ParseIntError> {
    let count: u32 = std::env::args().nth(1).unwrap_or_default().parse()?;
    println!("{}", count * 250);
    Ok(())
}
```

```text
$ shop 2
500
$ shop two
Error: ParseIntError { kind: InvalidDigit }
$ echo "code: $?"
code: 1
```

On `Err` the debug form of the error (`{:?}`) is printed, and the code is always 1. It is convenient for a draft, but `ParseIntError { kind: InvalidDigit }` tells the user nothing: there is neither the name of the argument nor its value. Clear messages are the subject of [module 04](../04-errors/overview.en.md).

```rust
fn main() {
    let count: u32 = std::env::args().nth(1).unwrap().parse().unwrap();
    println!("{}", count * 250);
}
```

```text
$ shop two

thread 'main' (507) panicked at src/main.rs:2:63:
called `Result::unwrap()` on an `Err` value: ParseIntError { kind: InvalidDigit }
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
$ echo "code: $?"
code: 101
```

A panic is even worse: the user sees a line number of the source and code 101. It does not suit expected input errors.

| Ending | Code |
|---|---|
| `main` finished, `ExitCode::SUCCESS`, `Ok(())` | 0 |
| `ExitCode::FAILURE`, `Err(…)` | 1 |
| `ExitCode::from(n)` | n, from 0 to 255 |
| a panic | 101 |
| `std::process::exit(n)` | n, destructors do not run |
| killed by signal N (Linux) | the shell shows 128 + N |

## File names are not always text

In Linux a file name is any bytes. `args()` panics if an argument is not UTF-8; `args_os()` gives an `OsString` without losses.

```rust
use std::ffi::OsString;
use std::path::PathBuf;

fn main() {
    let args: Vec<OsString> = std::env::args_os().skip(1).collect();
    for path in args.iter().map(PathBuf::from) {
        println!("{} exists: {}", path.display(), path.exists());
    }
}
```

```text
$ touch $'caf\xe9.csv'
$ shop caf*
caf�.csv exists: true
```

The same command with a program that calls `std::env::args()`:

```text
$ touch $'caf\xe9.csv'
$ shop caf* 2>&1 | tail -n 2
called `Result::unwrap()` on an `Err` value: "caf\xE9.csv"
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

For paths take `args_os` and `PathBuf`; the method `display()` replaces wrong bytes only when printing.

## A person or a pipe

```rust
use std::io::{IsTerminal, stdout};

fn main() {
    if stdout().is_terminal() {
        println!("\x1b[32mtea\x1b[0m   250");
    } else {
        println!("tea\t250");
    }
}
```

```text
$ shop | cat -A
tea^I250$
$ script -qc shop /dev/null | cat -A
^[[32mtea^[[0m   250^M$
```

`cat -A` showed the invisible: in the first case the output went to a pipe and there is no color, in the second the program worked in a real terminal (`script` creates it). `ls` and `grep` do the same. The appearance may change by this sign, but not the meaning of the data.

## A closed pipe

```rust
fn main() {
    for number in 0..100_000 {
        println!("order {number}");
    }
}
```

```text
$ shop | head -n 2
order 0
order 1

thread 'main' (550) panicked at /rustc/…/library/std/src/io/stdio.rs:1162:9:
failed printing to stdout: Broken pipe (os error 32)
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

`head` took two lines and closed the pipe. The next write returned the error `BrokenPipe`, and `println!` panics in response. The right way is to write with `writeln!` and handle the error:

```rust
use std::io::{self, ErrorKind, Write};
use std::process::ExitCode;

fn print_orders() -> io::Result<()> {
    let mut out = io::BufWriter::new(io::stdout().lock());
    for number in 0..100_000 {
        writeln!(out, "order {number}")?;
    }
    out.flush()
}

fn main() -> ExitCode {
    match print_orders() {
        Ok(()) => ExitCode::SUCCESS,
        Err(error) if error.kind() == ErrorKind::BrokenPipe => ExitCode::SUCCESS,
        Err(error) => {
            eprintln!("shop: {error}");
            ExitCode::FAILURE
        }
    }
}
```

```text
$ shop | head -n 2
order 0
order 1
$ shop > /dev/full
shop: No space left on device (os error 28)
$ echo "code: $?"
code: 1
```

A closed pipe is not a failure. But a full disk (`/dev/full` imitates it) is now noticed, and the code is 1.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `println!` in a large loop | slow, and a panic with `head` | `BufWriter` with locked stdout |
| `process::exit` deep in the code | a buffer is not written, a temporary file is not removed | return the error to `main` |
| a code above 255 | the high bits are lost | your own codes from 1 to 125 |
| color in a file | garbage `\x1b[32m` | check `is_terminal` |

## Related materials

- [Rust: basics and Cargo](../../../rust/modules/01-basics-and-cargo/overview.en.md)
- [Rust: error handling](../../../rust/modules/05-error-handling/overview.en.md)
- [Linux](../../../linux/overview.en.md)

## Sources

- [std::process::Termination](https://doc.rust-lang.org/std/process/trait.Termination.html)
- [std::env::args_os](https://doc.rust-lang.org/std/env/fn.args_os.html)
- [std::io::IsTerminal](https://doc.rust-lang.org/std/io/trait.IsTerminal.html)
