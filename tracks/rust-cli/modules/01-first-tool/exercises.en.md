---
title: "Exercises: 01 · The first tool"
lang: en
track: rust-cli
kind: module
doc: exercises
slug: 01-first-tool
part: 1
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Exercises: 01 · The first tool

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Your own `echo`

**Task:** print all the arguments separated by one space. Why do extra spaces between words disappear while those inside quotes remain?

<details>
<summary>Hint</summary>


`skip(1)`, `collect`, `join`.


</details>

<details>
<summary>Solution</summary>


```rust
fn main() {
    let args: Vec<String> = std::env::args().skip(1).collect();
    println!("{}", args.join(" "));
}
```

```text
$ shop one   two "three  four"
one two three  four
```

The spaces between the words were removed by the shell when dividing the line.


</details>

## 2. A sum

**Task:** add up the numbers from the arguments. A wrong number means a message to stderr and code 2.

<details>
<summary>Hint</summary>


Show both the argument itself and the reason in the message.


</details>

<details>
<summary>Solution</summary>


```rust
use std::process::ExitCode;

fn main() -> ExitCode {
    let mut total = 0_u64;
    for text in std::env::args().skip(1) {
        match text.parse::<u64>() {
            Ok(number) => total += number,
            Err(error) => {
                eprintln!("sum: {text:?}: {error}");
                return ExitCode::from(2);
            }
        }
    }
    println!("{total}");
    ExitCode::SUCCESS
}
```

```text
$ shop 1 2 3
6
$ shop 1 x
sum: "x": invalid digit found in string
$ echo "code: $?"
code: 2
```


</details>

## 3. A stock check

**Task:** the program silently answers with a code: 0 the product is in stock, 1 it is sold out, 2 an unknown product. Use it in an `if`.

<details>
<summary>Hint</summary>


`grep -q` works this way.


</details>

<details>
<summary>Solution</summary>


```rust
use std::process::ExitCode;

fn main() -> ExitCode {
    let args: Vec<String> = std::env::args().skip(1).collect();
    let stock = |name: &str| match name {
        "tea" => Some(7),
        "cup" => Some(0),
        _ => None,
    };
    match args.first().and_then(|name| stock(name)) {
        Some(0) => ExitCode::from(1),
        Some(_) => ExitCode::SUCCESS,
        None => {
            eprintln!("shop: unknown product");
            ExitCode::from(2)
        }
    }
}
```

```text
$ if shop tea; then echo "in stock"; else echo "sold out"; fi
in stock
$ if shop cup; then echo "in stock"; else echo "sold out"; fi
sold out
$ shop lamp; echo "code: $?"
shop: unknown product
code: 2
```


</details>

## 4. Parsing a price

**Task:** a function turns "9.5" into 950 kopecks and rejects "1.234", "-5" and too large numbers. Write a test.

<details>
<summary>Hint</summary>


`split_once('.')`, `checked_mul`. Fractional types do not suit money.


</details>

<details>
<summary>Solution</summary>


```rust
fn parse_price(text: &str) -> Result<u32, String> {
    let (rubles, kopecks) = text.split_once('.').unwrap_or((text, "0"));
    let wrong = || format!("{text:?} is not a price");
    if kopecks.is_empty() || kopecks.len() > 2 || !kopecks.bytes().all(|b| b.is_ascii_digit()) {
        return Err(wrong());
    }
    let rubles: u32 = rubles.parse().map_err(|_| wrong())?;
    let scale = if kopecks.len() == 1 { 10 } else { 1 };
    let kopecks: u32 = kopecks.parse::<u32>().map_err(|_| wrong())? * scale;
    rubles
        .checked_mul(100)
        .and_then(|r| r.checked_add(kopecks))
        .ok_or_else(wrong)
}

fn main() {
    let text = std::env::args().nth(1).unwrap_or_default();
    println!("{:?}", parse_price(&text));
}

#[test]
fn prices() {
    assert_eq!(parse_price("250"), Ok(25_000));
    assert_eq!(parse_price("9.5"), Ok(950));
    assert_eq!(parse_price("9.05"), Ok(905));
    for wrong in ["", "x", "1.", "1.234", "-5", "99999999999"] {
        assert!(parse_price(wrong).is_err(), "{wrong}");
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```


</details>
