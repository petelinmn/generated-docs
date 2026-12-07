---
title: "Exercises: 20 · Design and idioms"
lang: en
track: rust
kind: module
doc: exercises
slug: 20-design-and-idioms
part: 3
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 20 · Design and idioms

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Temperature

**Task:** make `Celsius` and `Fahrenheit` converted through `From`.

**Expected result:** `212`.

<details><summary>Hint</summary>

`impl From<Celsius> for Fahrenheit`.

</details>

<details><summary>Solution</summary>

```rust
struct Celsius(f64);
struct Fahrenheit(f64);

impl From<Celsius> for Fahrenheit {
    fn from(c: Celsius) -> Self {
        Fahrenheit(c.0 * 9.0 / 5.0 + 32.0)
    }
}

fn main() {
    let boiling: Fahrenheit = Celsius(100.0).into();
    println!("{}", boiling.0);
}
```

```text
212
```

</details>

## 2. A non-empty string

**Task:** a `Name` type that cannot be built from a blank string, with `TryFrom<&str>`.

**Expected result:** `Ok("Ann") true`.

<details><summary>Hint</summary>

`trim().is_empty()`.

</details>

<details><summary>Solution</summary>

```rust
mod names {
    pub struct Name(String);

    impl TryFrom<&str> for Name {
        type Error = &'static str;

        fn try_from(value: &str) -> Result<Self, Self::Error> {
            let value = value.trim();
            if value.is_empty() {
                return Err("blank name");
            }
            Ok(Name(value.to_string()))
        }
    }

    impl Name {
        pub fn as_str(&self) -> &str {
            &self.0
        }
    }
}

use names::Name;

fn main() {
    let good = Name::try_from(" Ann ");
    let bad = Name::try_from("   ");
    println!("{:?} {}", good.as_ref().map(Name::as_str), bad.is_err());
}
```

```text
Ok("Ann") true
```

</details>

## 3. Swappable clock

**Task:** a greeting function must be testable without the real time.

**Expected result:** `morning evening`.

<details><summary>Hint</summary>

A `Clock` trait and a generic.

</details>

<details><summary>Solution</summary>

```rust
trait Clock {
    fn hour(&self) -> u8;
}

struct Fixed(u8);

impl Clock for Fixed {
    fn hour(&self) -> u8 {
        self.0
    }
}

fn greeting(clock: &impl Clock) -> &'static str {
    if clock.hour() < 12 {
        "morning"
    } else {
        "evening"
    }
}

fn main() {
    println!("{} {}", greeting(&Fixed(9)), greeting(&Fixed(20)));
}
```

```text
morning evening
```

</details>
