---
title: "Exercises: 05 · Error handling"
lang: en
track: rust
kind: module
doc: exercises
slug: 05-error-handling
part: 1
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-07
---

# Exercises: 05 · Error handling

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Safe division

**Task:** a function divides two numbers given as strings and returns your own error `enum`.

**Expected result:** `Ok(4)`, `Err(Zero)`, `Err(Parse)`.

<details><summary>Hint</summary>

`map_err` and `checked_div`.

</details>

<details><summary>Solution</summary>

```rust
#[derive(Debug)]
enum DivError {
    Parse,
    Zero,
}

fn divide(a: &str, b: &str) -> Result<i32, DivError> {
    let a: i32 = a.parse().map_err(|_| DivError::Parse)?;
    let b: i32 = b.parse().map_err(|_| DivError::Parse)?;
    a.checked_div(b).ok_or(DivError::Zero)
}

fn main() {
    println!(
        "{:?} {:?} {:?}",
        divide("8", "2"),
        divide("1", "0"),
        divide("a", "1")
    );
}
```

```text
Ok(4) Err(Zero) Err(Parse)
```

</details>

## 2. All form errors

**Task:** validate a name and an age and return every violation at once.

**Expected result:** Two error messages.

<details><summary>Hint</summary>

Accumulate in a `Vec`.

</details>

<details><summary>Solution</summary>

```rust
fn validate(name: &str, age: u32) -> Result<(), Vec<&'static str>> {
    let mut errors = Vec::new();
    if name.is_empty() {
        errors.push("name is required");
    }
    if age < 18 {
        errors.push("must be an adult");
    }
    if errors.is_empty() {
        Ok(())
    } else {
        Err(errors)
    }
}

fn main() {
    println!("{:?}", validate("Ann", 30));
    println!("{:?}", validate("", 5));
}
```

```text
Ok(())
Err(["name is required", "must be an adult"])
```

</details>

## 3. Bounded retry

**Task:** retry an operation up to three times and return the last error.

**Expected result:** `Ok(3)` and `Err("attempt 3")`.

<details><summary>Hint</summary>

A generic function with `FnMut`.

</details>

<details><summary>Solution</summary>

```rust
fn retry<T, E>(times: u32, mut op: impl FnMut(u32) -> Result<T, E>) -> Result<T, E> {
    let mut attempt = 1;
    loop {
        match op(attempt) {
            Err(_) if attempt < times => attempt += 1,
            result => return result,
        }
    }
}

fn main() {
    let ok: Result<u32, String> = retry(3, |n| {
        if n == 3 {
            Ok(n)
        } else {
            Err(format!("attempt {n}"))
        }
    });
    let failed: Result<u32, String> = retry(3, |n| Err(format!("attempt {n}")));
    println!("{ok:?} {failed:?}");
}
```

```text
Ok(3) Err("attempt 3")
```

</details>
