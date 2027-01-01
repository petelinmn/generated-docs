---
title: "Упражнения: 04 · Ошибки для пользователя"
lang: ru
track: rust-cli
kind: module
doc: exercises
slug: 04-errors
part: 1
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · Ошибки для пользователя

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Переменная окружения

**Задача:** прочитайте число из `SHOP_LIMIT`; сообщение должно называть переменную и её значение.

<details>
<summary>Подсказка</summary>


Два `with_context`: на чтение и на разбор.


</details>

<details>
<summary>Решение</summary>


```rust
use anyhow::{Context, Result};

fn main() -> Result<()> {
    let name = "SHOP_LIMIT";
    let text = std::env::var(name).with_context(|| format!("set the variable {name}"))?;
    let limit: u32 = text.parse().with_context(|| format!("{name}={text:?} is not a number"))?;
    println!("limit {limit}");
    Ok(())
}
```

```text
$ SHOP_LIMIT=5 shop
limit 5
$ SHOP_LIMIT=five shop
Error: SHOP_LIMIT="five" is not a number

Caused by:
    invalid digit found in string
```


</details>

## 2. «Возможно, вы имели в виду»

**Задача:** при опечатке в названии предложите ближайший товар, если отличие не больше двух правок.

<details>
<summary>Подсказка</summary>


Расстояние Левенштейна; `min()` по паре «расстояние, имя».


</details>

<details>
<summary>Решение</summary>


```rust
fn nearest<'a>(wanted: &str, names: &[&'a str]) -> Option<&'a str> {
    names.iter().copied().map(|name| (distance(wanted, name), name)).filter(|(d, _)| *d <= 2).min().map(|(_, n)| n)
}

fn distance(a: &str, b: &str) -> usize {
    let b: Vec<char> = b.chars().collect();
    let mut row: Vec<usize> = (0..=b.len()).collect();
    for (i, x) in a.chars().enumerate() {
        let mut diagonal = row[0];
        row[0] = i + 1;
        for (j, y) in b.iter().enumerate() {
            let cost = diagonal + usize::from(x != *y);
            diagonal = row[j + 1];
            row[j + 1] = cost.min(row[j] + 1).min(diagonal + 1);
        }
    }
    row[b.len()]
}

fn main() {
    let names = ["tea", "teapot", "lamp"];
    for wanted in ["lmap", "teepot", "sofa"] {
        match nearest(wanted, &names) {
            Some(name) => println!("no product {wanted:?}, did you mean {name:?}?"),
            None => println!("no product {wanted:?}"),
        }
    }
}
```

```text
$ shop
no product "lmap", did you mean "lamp"?
no product "teepot", did you mean "teapot"?
no product "sofa"
```

Готовый вариант — крейт `strsim`; им пользуется clap.


</details>

## 3. Цепочка без крейтов

**Задача:** реализуйте `Error` с `source` вручную и напечатайте цепочку.

<details>
<summary>Подсказка</summary>


`while let Some(next) = error.source()`.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{fmt, num::ParseIntError};

#[derive(Debug)]
struct OrderError {
    order: u32,
    source: ParseIntError,
}

impl fmt::Display for OrderError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "order {} has a wrong quantity", self.order)
    }
}

impl std::error::Error for OrderError {
    fn source(&self) -> Option<&(dyn std::error::Error + 'static)> {
        Some(&self.source)
    }
}

fn show(mut error: &dyn std::error::Error) {
    eprint!("shop: {error}");
    while let Some(next) = error.source() {
        eprint!(": {next}");
        error = next;
    }
    eprintln!();
}

fn main() {
    let result = "x".parse::<u32>().map_err(|source| OrderError { order: 7, source });
    show(&result.unwrap_err());
}
```

```text
$ shop
shop: order 7 has a wrong quantity: invalid digit found in string
```


</details>

## 4. --keep-going

**Задача:** по умолчанию остановка на первой ошибке, с `--keep-going` — обработать всё и перечислить неудачи.

<details>
<summary>Подсказка</summary>


Ветка `Err(error) if keep_going` складывает сообщения в список.


</details>

<details>
<summary>Решение</summary>


```rust
use std::process::ExitCode;

use anyhow::{Result, anyhow, bail};

fn save(name: &str) -> Result<()> {
    if name.contains('/') {
        bail!("{name}: a slash is not allowed");
    }
    println!("saved {name}");
    Ok(())
}

fn save_all(names: &[&str], keep_going: bool) -> Result<()> {
    let mut failed = Vec::new();
    for name in names {
        match save(name) {
            Ok(()) => {}
            Err(error) if keep_going => failed.push(format!("{error:#}")),
            Err(error) => return Err(error),
        }
    }
    if failed.is_empty() { Ok(()) } else { Err(anyhow!("{} failed:\n  {}", failed.len(), failed.join("\n  "))) }
}

fn main() -> ExitCode {
    let keep_going = std::env::args().any(|a| a == "--keep-going");
    match save_all(&["tea", "a/b", "cup"], keep_going) {
        Ok(()) => ExitCode::SUCCESS,
        Err(error) => {
            eprintln!("shop: {error:#}");
            ExitCode::FAILURE
        }
    }
}
```

```text
$ shop
saved tea
shop: a/b: a slash is not allowed
$ shop --keep-going
saved tea
saved cup
shop: 1 failed:
  a/b: a slash is not allowed
```


</details>
