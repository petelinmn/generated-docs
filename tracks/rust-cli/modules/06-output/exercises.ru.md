---
title: "Упражнения: 06 · Вывод"
lang: ru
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

# Упражнения: 06 · Вывод

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Деньги

**Задача:** переведите центы в вид `1 234 567.89`, включая отрицательные суммы.

<details>
<summary>Подсказка</summary>


Пробел нужен, когда число оставшихся цифр делится на три; модуль — `unsigned_abs`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Нужен ли цвет

**Задача:** функция решает по `--color`, `NO_COLOR` и терминалу. Сделайте её чистой, чтобы легко тестировать.

<details>
<summary>Подсказка</summary>


Передавайте значения параметрами; пустая `NO_COLOR` не считается.


</details>

<details>
<summary>Решение</summary>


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

## 3. Сокращение по ширине

**Задача:** обрежьте текст до заданного числа столбцов с многоточием.

<details>
<summary>Подсказка</summary>


`UnicodeWidthChar`; оставьте столбец для `…`.


</details>

<details>
<summary>Решение</summary>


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

Знаки из нескольких символов (эмодзи с оттенком) так можно разрезать: для них нужен крейт `unicode-segmentation`.


</details>

## 4. Свой процент

**Задача:** без крейтов покажите проценты в stderr, не чаще десяти раз в секунду и только на терминале.

<details>
<summary>Подсказка</summary>


`\r\x1b[K`, `Instant` и `Drop` для уборки.


</details>

<details>
<summary>Решение</summary>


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

В файл не попало ничего.


</details>
