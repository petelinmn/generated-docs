---
title: "01 · The first tool: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 01-first-tool
part: 1
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · The first tool: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Command line conventions

| Form | Meaning |
|---|---|
| `-v` | a short flag |
| `-abc` | the same as `-a -b -c` |
| `-o file`, `-ofile` | a short option with a value |
| `--output file`, `--output=file` | a long option |
| `--` | only positional arguments follow |
| `-` instead of a file | stdin or stdout |
| `-h`, `--help`, `-V`, `--version` | help and version, to stdout, code 0 |

The names `-v` (more details), `-q` (quieter), `-o` (output), `-f` (a file or force), `-n` (a dry run or a number) are met almost everywhere: do not give them another meaning.

## A parser of your own

```rust
use std::process::ExitCode;

#[derive(Debug, Default, PartialEq)]
struct Options {
    verbose: bool,
    output: Option<String>,
    files: Vec<String>,
}

fn parse(args: impl IntoIterator<Item = String>) -> Result<Options, String> {
    let mut options = Options::default();
    let mut args = args.into_iter();
    while let Some(argument) = args.next() {
        match argument.as_str() {
            "--" => options.files.extend(args.by_ref()),
            "-v" | "--verbose" => options.verbose = true,
            "-o" | "--output" => {
                let value = args.next().ok_or("--output needs a value")?;
                options.output = Some(value);
            }
            other if other.starts_with("--output=") => {
                options.output = Some(other["--output=".len()..].to_string());
            }
            other if other.starts_with('-') && other != "-" => {
                return Err(format!("unknown option {other}"));
            }
            _ => options.files.push(argument),
        }
    }
    Ok(options)
}

fn main() -> ExitCode {
    match parse(std::env::args().skip(1)) {
        Ok(options) => {
            println!("{options:?}");
            ExitCode::SUCCESS
        }
        Err(message) => {
            eprintln!("shop: {message}");
            ExitCode::from(2)
        }
    }
}
```

```text
$ shop -v --output=report.txt a.csv -
Options { verbose: true, output: Some("report.txt"), files: ["a.csv", "-"] }
$ shop -o r.txt -- -strange-name.csv
Options { verbose: false, output: Some("r.txt"), files: ["-strange-name.csv"] }
$ shop --colour
shop: unknown option --colour
$ shop -vo r.txt
shop: unknown option -vo
```

Forty lines, and there is still no joined `-vo`, help, hints on a typo, type checks. Manual parsing is justified for one or two options or if the file size matters; an intermediate option is the crates `lexopt` and `pico-args`. The mark `--` saves from files that start with a hyphen: remember `rm -- -rf`.

## Exit codes

| Code | Who uses it |
|---|---|
| 0 / 1 / 2 | success / "no" or a failure / a wrong call or a breakdown |
| `grep`, `diff` | 1: not found, there are differences; 2: an error |
| 64–78 | `sysexits.h`: 64 is the call, 65 the data, 66 no input file |
| 126, 127 | the shell: cannot be run, not found |
| 128 + N | killed by signal N; 130 is `Ctrl+C` |

Codes are a part of the interface: they are described in the help and do not change without a new major version. It is rarely necessary to distinguish more than three or four cases by codes.

## `process::exit` and destructors

```rust
struct Report;

impl Drop for Report {
    fn drop(&mut self) {
        println!("the report is closed");
    }
}

fn main() {
    let _report = Report;
    if std::env::args().len() > 1 {
        std::process::exit(3); // destructors do not run
    }
}
```

```text
$ shop
the report is closed
$ shop now
$ echo "code: $?"
code: 3
```

`Drop` did not run. So `exit` is called only in `main`, when everything is closed, or an `ExitCode` is returned.

## Gotchas

- `cargo run` adds its own text: when the program fails, it prints a message and returns the code of the program.
- Windows passes one string to a program; the Rust standard library divides it itself by the MSVC rules. The `*` patterns are not expanded there.
- A password in an argument is visible to everyone in `ps` and stays in the history: take an environment variable, a file or an input without echo.
- `args().nth(0)` is set by whoever starts the program: it cannot be trusted for finding your own files, there is `std::env::current_exe`.
- stdout in Rust is always line-buffered, stderr is not buffered.

## Interview questions

<details>
<summary>Why are error messages written to stderr?</summary>


So that they do not get into a file or the next command of a pipe together with the data.


</details>

<details>
<summary>Which code does a program return on a panic?</summary>


101. With `panic = "abort"` the process is aborted, in Linux this is the signal SIGABRT, and the shell shows 134.


</details>

<details>
<summary>How does `args` differ from `args_os`?</summary>


`args` requires Unicode and panics on other data; `args_os` returns an `OsString`.


</details>

<details>
<summary>Why does `println!` panic with `| head`?</summary>


The reader closed the pipe, and the write returned `BrokenPipe`. The Rust runtime ignores SIGPIPE, so the program does not end silently like C programs do.


</details>

<details>
<summary>What does `--` do?</summary>


It ends the list of options: everything after it is positional arguments.


</details>

<details>
<summary>Who expands `*.csv`?</summary>


In Unix the shell before the program starts; in `cmd.exe` and PowerShell nobody, and the program needs its own code or a crate.


</details>

<details>
<summary>`process::exit` or `ExitCode`?</summary>


An `ExitCode` from `main`: the destructors run. `exit` only at the very top.


</details>

<details>
<summary>How to make a tool convenient both for a person and a script?</summary>


Data goes to stdout in a stable form, decoration is only for a terminal, there is a `--json` mode and meaningful codes.


</details>

<details>
<summary>Why does `-` often mean stdin?</summary>


This convention lets a program be put into a pipe where a file name is expected.


</details>

<details>
<summary>Where to parse arguments: in `main` or deeper?</summary>


In `main` or next to it: the rest of the code receives a ready structure and does not depend on the command line, so it is easy to test.


</details>

## Code review checklist

- Data and messages go to different streams.
- Exit codes are documented.
- There is no `unwrap` on user input.
- Paths are read through `args_os` or `PathBuf`.
- A pipe with `head` does not cause a panic.
- Secrets are not passed as arguments.
- `process::exit` is met only in `main`.

## Related materials

- [Rust: basics and Cargo](../../../rust/modules/01-basics-and-cargo/overview.en.md)
- [Rust: error handling](../../../rust/modules/05-error-handling/overview.en.md)
- [Linux](../../../linux/overview.en.md)

## Sources

- [Command Line Interface Guidelines](https://clig.dev/)
- [POSIX: Utility Conventions](https://pubs.opengroup.org/onlinepubs/9799919799/basedefs/V1_chap12.html)
- [std::process::exit](https://doc.rust-lang.org/std/process/fn.exit.html)
