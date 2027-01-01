---
title: "01 · The first tool: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 01-first-tool
part: 1
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · The first tool: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [error handling in Rust](../../../rust/modules/05-error-handling/overview.en.md), being able to run commands in a terminal · **Time:** ~1 h

## What this module is about

A shop manager wants to look prices up from the terminal, and a night script wants to collect prices into a file. The same program must suit both: a person needs clear messages, a script needs clean data and a sign "it worked or not". After the module the reader can:

- read command-line arguments;
- separate the result from messages;
- return a code by which a script makes a decision.

## The model: a pickup window

A tool is like a pickup window. A note is passed through it: the **arguments**. The goods are handed out through one window: **stdout**, standard output. Announcements "we do not have it" are made over the loudspeaker: **stderr**, the error stream, and they do not get into the bag with the goods. At the end a lamp lights up: the **exit code**, 0 is green, any other number is red.

```mermaid
flowchart LR
  A["arguments<br/>tea lamp pot"] --> P["shop"]
  P -->|stdout| O["tea 250<br/>pot 400"]
  P -->|stderr| E["no product lamp"]
  P --> C["code 1"]
```

## Preparation

```bash
cargo new shop
cd shop
cargo run -- tea          # everything after -- goes to the program
cargo build --release     # the finished file: target/release/shop
```

In the examples the program is already built and is called as `shop`.

## Arguments

```rust
fn main() {
    for (index, argument) in std::env::args().enumerate() {
        println!("{index}: {argument:?}");
    }
}
```

```text
$ shop add tea --price 250
0: "shop"
1: "add"
2: "tea"
3: "--price"
4: "250"
$ shop add "green tea"
0: "shop"
1: "add"
2: "green tea"
$ shop add green tea
0: "shop"
1: "add"
2: "green"
3: "tea"
$ shop *.csv
0: "shop"
1: "*.csv"
```

- The zeroth argument is the path by which the program was called. It is usually skipped: `.skip(1)`.
- The shell divides the line into words, not the program. Quotes join words and do not reach the program.
- The pattern `*.csv` is expanded by the shell too: there are no suitable files, so the pattern itself arrived. There is no expansion in `cmd.exe` and PowerShell.
- All arguments are strings: a number has to be parsed by you.

## The result, messages, the code

```rust
use std::process::ExitCode;

const CATALOG: [(&str, u32); 3] = [("tea", 250), ("cup", 90), ("pot", 400)];

fn find(name: &str) -> Option<u32> {
    CATALOG
        .iter()
        .find(|(product, _)| *product == name)
        .map(|(_, price)| *price)
}

fn main() -> ExitCode {
    let names: Vec<String> = std::env::args().skip(1).collect();
    if names.is_empty() {
        eprintln!("usage: shop <product>...");
        return ExitCode::from(2);
    }
    let mut code = ExitCode::SUCCESS;
    for name in &names {
        match find(name) {
            Some(price) => println!("{name} {price}"),
            None => {
                eprintln!("shop: no product {name:?}");
                code = ExitCode::from(1);
            }
        }
    }
    code
}
```

```text
$ shop tea cup
tea 250
cup 90
$ echo "code: $?"
code: 0
$ shop tea lamp pot
tea 250
shop: no product "lamp"
pot 400
$ echo "code: $?"
code: 1
```

One product was not found, but the others were handed out: the program did what it could and honestly returned 1. In a terminal both streams are visible mixed, and the difference shows in a script:

```text
$ shop tea lamp pot > prices.txt
shop: no product "lamp"
$ cat prices.txt
tea 250
pot 400
$ shop tea lamp pot 2> /dev/null | sort
pot 400
tea 250
$ shop lamp || echo "the product was not found"
shop: no product "lamp"
the product was not found
```

- `>` redirected only stdout: the file has only prices, the warning stayed on the screen.
- Only stdout gets into the pipe `|` too.
- `||` runs the next command if the code is not 0.

If the message were printed by `println!`, the line "no product" would be among the prices and would break the sorting.

## Subcommands

```rust
use std::process::ExitCode;

fn main() -> ExitCode {
    let args: Vec<String> = std::env::args().skip(1).collect();
    let args: Vec<&str> = args.iter().map(String::as_str).collect();
    match args.as_slice() {
        ["total", count, price] => match (count.parse::<u32>(), price.parse::<u32>()) {
            (Ok(count), Ok(price)) => {
                println!("{}", count * price);
                ExitCode::SUCCESS
            }
            _ => {
                eprintln!("shop: the quantity and the price must be whole numbers");
                ExitCode::from(2)
            }
        },
        ["help"] | ["--help"] | ["-h"] => {
            println!("usage: shop total <count> <price>");
            ExitCode::SUCCESS
        }
        _ => {
            eprintln!("usage: shop total <count> <price>");
            ExitCode::from(2)
        }
    }
}
```

```text
$ shop total 3 250
750
$ shop total three 250
shop: the quantity and the price must be whole numbers
$ shop --help
usage: shop total <count> <price>
$ shop
usage: shop total <count> <price>
```

A slice of strings is convenient to match against a pattern: `["total", count, price]` checks both the name of the command and the number of arguments. Help that was asked for is a result: it goes to stdout with code 0. Help because of a wrong call goes to stderr with code 2.

## When to use it

**Suitable:** a tool for colleagues and servers where installing an interpreter is undesirable; processing of large files; a program run thousands of times.

**Not suitable, take something else:**

- gluing several ready commands → a [shell script](../../../linux/overview.en.md);
- a short one-off data analysis → Python;
- a dozen flags → [clap](../02-clap/overview.en.md) instead of manual parsing.

| | Rust | Go | Python | Shell |
|---|---|---|---|---|
| What to give to the user | one file | one file | an interpreter and packages | text |
| Start | milliseconds | milliseconds | tens of milliseconds | milliseconds |
| Development speed | medium | above medium | high | high up to ~50 lines |
| Type errors | at build time | at build time | at run time | at run time |

## Try it yourself

<details>
<summary>Replace `eprintln!` with `println!` in the price program and run `shop tea lamp > prices.txt`. What gets into the file?</summary>


Both lines. A script reading the file receives a "price" from the text of an error.


</details>

<details>
<summary>Run `cargo run tea --help`. Who gets `--help`?</summary>


Your program: after the first positional argument `cargo run` passes the rest to it. And `cargo run --help` shows the help of Cargo itself. The reliable way is to separate the arguments with `--`.


</details>

<details>
<summary>What does the program return if `main` returns nothing and has finished?</summary>


Code 0. On a panic it is 101.


</details>

## Beginner mistakes

- ❌ Printing errors with `println!` → ✅ `eprintln!`.
- ❌ Always returning 0 → ✅ 1 on a failure, 2 on a wrong call.
- ❌ `args[1]` without a check → ✅ `args().nth(1)` and the `None` branch.
- ❌ Decorating stdout with the words "Done!" → ✅ only data; service text goes to stderr.

## Summary

- Arguments are strings into which the shell has divided the command.
- stdout is for the result, stderr is for people.
- The exit code is an answer for a script.

**Next:** help, flags and value checks without manual parsing, in [module 02](../02-clap/overview.en.md).

## Related materials

- [Rust: basics and Cargo](../../../rust/modules/01-basics-and-cargo/overview.en.md)
- [Rust: error handling](../../../rust/modules/05-error-handling/overview.en.md)
- [Linux](../../../linux/overview.en.md)

## Sources

- [std::env::args](https://doc.rust-lang.org/std/env/fn.args.html)
- [std::process::ExitCode](https://doc.rust-lang.org/std/process/struct.ExitCode.html)
- [Command Line Applications in Rust: Output for humans and machines](https://rust-cli.github.io/book/tutorial/output.html)
