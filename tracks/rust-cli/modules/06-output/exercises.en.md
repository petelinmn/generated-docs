---
title: "Exercises: 06 · Output"
lang: en
track: rust-cli
kind: module
doc: exercises
slug: 06-output
part: 2
tags: [rust, cli, terminal, colors, json, progress]
versions: "Rust 1.101, anstream 1, indicatif 0.18"
status: draft
updated: 2027-01-01
---

# Exercises: 06 · Output

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Money

**Task:** convert cents to the form `1 234 567.89`, including negative sums.

<details>
<summary>Hint</summary>


A space is needed when the number of remaining digits is divisible by three; the absolute value is `unsigned_abs`.


</details>

<details>
<summary>Solution</summary>


```rust
fn money(cents: i64) -> String {
    let sign = if cents < 0 { "-" } else { "" };
    let digits = (cents.unsigned_abs() / 100).to_string();
    let mut whole = String::new();
    for (i, c) in digits.chars().enumerate() {
        if i > 0 && (digits.len() - i) % 3 == 0 {
            whole.push(' ');
        }
        whole.push(c);
    }
    format!("{sign}{whole}.{:02}", cents.unsigned_abs() % 100)
}

fn main() {
    for cents in [5, 250, 123_456_789, -99_950] {
        println!("{:>14}", money(cents));
    }
}
```

```text
$ shop
          0.05
          2.50
  1 234 567.89
       -999.50
```


</details>

## 2. Is color needed

**Task:** a function decides by `--color`, `NO_COLOR` and the terminal. Make it pure so that it is easy to test.

<details>
<summary>Hint</summary>


Pass the values as parameters; an empty `NO_COLOR` does not count.


</details>

<details>
<summary>Solution</summary>


```rust
use std::io::{self, IsTerminal};

#[derive(Clone, Copy)]
enum When {
    Auto,
    Always,
    Never,
}

fn use_color(when: When, no_color: Option<&str>, terminal: bool) -> bool {
    match when {
        When::Always => true,
        When::Never => false,
        When::Auto => terminal && no_color.is_none_or(str::is_empty),
    }
}

fn main() {
    println!("{}", use_color(When::Always, Some("1"), false));
    println!("{}", use_color(When::Auto, None, true));
    println!("{}", use_color(When::Auto, Some("1"), true));
    println!("{}", use_color(When::Never, None, io::stdout().is_terminal()));
}
```

```text
$ shop
true
true
false
false
```


</details>

## 3. Shortening by width

**Task:** cut text to a given number of columns with an ellipsis.

<details>
<summary>Hint</summary>


`UnicodeWidthChar`; leave a column for `…`.


</details>

<details>
<summary>Solution</summary>


```rust
use unicode_width::{UnicodeWidthChar, UnicodeWidthStr};

fn shorten(text: &str, width: usize) -> String {
    if text.width() <= width {
        return text.to_string();
    }
    let mut result = String::new();
    let mut used = 0;
    for c in text.chars() {
        let size = c.width().unwrap_or(0);
        if used + size + 1 > width {
            break;
        }
        used += size;
        result.push(c);
    }
    result + "…"
}

fn main() {
    for text in ["tea", "black tea from India", "お茶とカップ"] {
        println!("|{}|", shorten(text, 8));
    }
}
```

```text
$ shop
|tea|
|black t…|
|お茶と…|
```

Signs of several characters (an emoji with a skin tone) can be cut in the middle this way: they need the `unicode-segmentation` crate.


</details>

## 4. Your own percentage

**Task:** without crates show a percentage in stderr, at most ten times a second and only on a terminal.

<details>
<summary>Hint</summary>


`\r\x1b[K`, `Instant` and `Drop` for cleaning up.


</details>

<details>
<summary>Solution</summary>


```rust
use std::{
    io::{self, IsTerminal, Write},
    thread,
    time::{Duration, Instant},
};

struct Progress {
    total: u64,
    done: u64,
    shown: Instant,
    terminal: bool,
}

impl Progress {
    fn new(total: u64) -> Self {
        Self { total, done: 0, shown: Instant::now(), terminal: io::stderr().is_terminal() }
    }

    fn step(&mut self) {
        self.done += 1;
        let due = self.shown.elapsed() > Duration::from_millis(100);
        if self.terminal && (due || self.done == self.total) {
            self.shown = Instant::now();
            let _ = write!(io::stderr(), "\r\x1b[K{}%", self.done * 100 / self.total);
        }
    }
}

impl Drop for Progress {
    fn drop(&mut self) {
        if self.terminal {
            let _ = write!(io::stderr(), "\r\x1b[K");
        }
    }
}

fn main() {
    let mut progress = Progress::new(1000);
    for _ in 0..1000 {
        thread::sleep(Duration::from_micros(300));
        progress.step();
    }
    drop(progress);
    println!("done");
}
```

```text
$ shop 2> log.txt; wc -c < log.txt
done
0
```

Nothing got into the file.


</details>
