---
title: "Exercises: 08 · Testing tools"
lang: en
track: rust-cli
kind: module
doc: exercises
slug: 08-testing
part: 2
tags: [rust, cli, testing, assert-cmd, snapshot-testing]
versions: "Rust 1.101, assert_cmd 2, insta 1"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · Testing tools

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A table of cases

**Task:** check the parsing of a line `name,count` on five cases with one test, so that on an error it is visible which line is to blame.

<details>
<summary>Hint</summary>


An array of pairs and a message in `assert_eq!`.


</details>

<details>
<summary>Solution</summary>


```rust
fn parse(line: &str) -> Result<(String, u32), String> {
    let (name, count) = line.split_once(',').ok_or("no comma")?;
    let count = count.trim().parse().map_err(|_| format!("wrong count {count:?}"))?;
    Ok((name.trim().to_string(), count))
}

#[test]
fn cases() {
    let cases = [
        ("tea,2", Ok(("tea", 2))),
        (" tea , 2 ", Ok(("tea", 2))),
        ("tea", Err("no comma")),
        ("tea,x", Err("wrong count \"x\"")),
        ("tea,-1", Err("wrong count \"-1\"")),
    ];
    for (line, expected) in cases {
        let expected = expected.map(|(n, c)| (n.to_string(), c)).map_err(str::to_string);
        assert_eq!(parse(line), expected, "line {line:?}");
    }
}

fn main() {
    println!("{:?}", parse("tea,2"));
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```


</details>

## 2. A check of conventions

**Task:** fix with tests: the help goes to stdout with code 0, an unknown flag to stderr with code 2, there is no color in a pipe.

<details>
<summary>Hint</summary>


`predicate::str::contains(…).not()`.


</details>

<details>
<summary>Solution</summary>


```rust
use clap::Parser;

#[derive(Parser)]
struct Cli {
    name: Option<String>,
}

fn main() {
    println!("{:?}", Cli::parse().name);
}
```

```rust
use assert_cmd::cargo::cargo_bin_cmd;
use predicates::prelude::*;

#[test]
fn help_goes_to_stdout() {
    cargo_bin_cmd!("ex2").arg("--help").assert().code(0).stdout(predicate::str::contains("Usage")).stderr("");
}

#[test]
fn unknown_flag_goes_to_stderr() {
    cargo_bin_cmd!("ex2").arg("--wrong").assert().code(2).stdout("").stderr(predicate::str::contains("--wrong"));
}

#[test]
fn no_color_in_a_pipe() {
    cargo_bin_cmd!("ex2").arg("--help").assert().stdout(predicate::str::contains("\x1b").not());
}
```

```text
running 3 tests
test help_goes_to_stdout ... ok
test no_color_in_a_pipe ... ok
test unknown_flag_goes_to_stderr ... ok

test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```


</details>

## 3. A fake clock

**Task:** a function prints "5 min ago". Make it testable.

<details>
<summary>Hint</summary>


A trait with a `now` method and a constant time in the test.


</details>

<details>
<summary>Solution</summary>


```rust
use std::time::{Duration, SystemTime};

trait Clock {
    fn now(&self) -> SystemTime;
}

#[allow(dead_code)]
struct RealClock;

impl Clock for RealClock {
    fn now(&self) -> SystemTime {
        SystemTime::now()
    }
}

fn age(created: SystemTime, clock: &impl Clock) -> String {
    match clock.now().duration_since(created) {
        Ok(passed) if passed.as_secs() < 60 => "just now".into(),
        Ok(passed) if passed.as_secs() < 3600 => format!("{} min ago", passed.as_secs() / 60),
        Ok(passed) => format!("{} h ago", passed.as_secs() / 3600),
        Err(_) => "in the future".into(),
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    struct Fixed(SystemTime);

    impl Clock for Fixed {
        fn now(&self) -> SystemTime {
            self.0
        }
    }

    #[test]
    fn shows_age() {
        let start = SystemTime::UNIX_EPOCH;
        let after = |s| age(start, &Fixed(start + Duration::from_secs(s)));
        assert_eq!(after(59), "just now");
        assert_eq!(after(60), "1 min ago");
        assert_eq!(after(7200), "2 h ago");
        assert_eq!(age(start + Duration::from_secs(1), &Fixed(start)), "in the future");
    }
}

fn main() {
    println!("{}", age(SystemTime::now(), &RealClock));
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```


</details>

## 4. A broken output

**Task:** check that a function passes a write error up and does not swallow it.

<details>
<summary>Hint</summary>


Your own implementation of `Write` that returns `BrokenPipe` after several bytes.


</details>

<details>
<summary>Solution</summary>


```rust
use std::io::{self, Write};

fn report(names: &[&str], out: &mut impl Write) -> io::Result<()> {
    for name in names {
        writeln!(out, "{name}")?;
    }
    out.flush()
}

#[cfg(test)]
mod tests {
    use super::*;

    /// Accepts `left` bytes, then behaves like a closed pipe.
    struct Broken {
        left: usize,
    }

    impl Write for Broken {
        fn write(&mut self, data: &[u8]) -> io::Result<usize> {
            if self.left == 0 {
                return Err(io::ErrorKind::BrokenPipe.into());
            }
            let size = data.len().min(self.left);
            self.left -= size;
            Ok(size)
        }

        fn flush(&mut self) -> io::Result<()> {
            Ok(())
        }
    }

    #[test]
    fn passes_the_write_error_up() {
        let error = report(&["tea", "cup"], &mut Broken { left: 5 }).unwrap_err();
        assert_eq!(error.kind(), io::ErrorKind::BrokenPipe);
    }
}

fn main() -> io::Result<()> {
    report(&["tea"], &mut io::stdout())
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```


</details>
