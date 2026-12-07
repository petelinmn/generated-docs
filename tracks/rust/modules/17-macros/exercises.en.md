---
title: "Exercises: 17 · Macros"
lang: en
track: rust
kind: module
doc: exercises
slug: 17-macros
part: 3
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-07
---

# Exercises: 17 · Macros

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Minimum of many

**Task:** write `min_of!` taking one or more arguments.

**Expected result:** `1`.

<details><summary>Hint</summary>

Two arms: a single item, and head with tail.

</details>

<details><summary>Solution</summary>

```rust
macro_rules! min_of {
    ($x:expr) => {
        $x
    };
    ($x:expr, $($rest:expr),+) => {
        std::cmp::min($x, min_of!($($rest),+))
    };
}

fn main() {
    println!("{}", min_of!(4, 1, 3));
}
```

```text
1
```

</details>

## 2. Trait implementations

**Task:** implement a `Zero` trait for three numeric types with one macro.

**Expected result:** `0 0 0`.

<details><summary>Hint</summary>

`$($t:ty),*`.

</details>

<details><summary>Solution</summary>

```rust
trait Zero {
    fn zero() -> Self;
}

macro_rules! impl_zero {
    ($($t:ty),*) => {
        $(
            impl Zero for $t {
                fn zero() -> Self {
                    0
                }
            }
        )*
    };
}

impl_zero!(u8, i32, u64);

fn main() {
    println!("{} {} {}", u8::zero(), i32::zero(), u64::zero());
}
```

```text
0 0 0
```

</details>

## 3. An enum with names

**Task:** a macro declares an `enum` and a `name` method for each variant.

**Expected result:** `Red Green`.

<details><summary>Hint</summary>

`stringify!` in `match` arms.

</details>

<details><summary>Solution</summary>

```rust
macro_rules! named_enum {
    ($name:ident { $($variant:ident),+ }) => {
        enum $name {
            $($variant),+
        }

        impl $name {
            fn name(&self) -> &'static str {
                match self {
                    $(Self::$variant => stringify!($variant)),+
                }
            }
        }
    };
}

named_enum!(Color { Red, Green });

fn main() {
    println!("{} {}", Color::Red.name(), Color::Green.name());
}
```

```text
Red Green
```

</details>
