---
title: "Упражнения: 17 · Макросы"
lang: ru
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

# Упражнения: 17 · Макросы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Минимум из многих

**Задача:** напишите `min_of!`, принимающий один или больше аргументов.

**Ожидаемый результат:** `1`.

<details><summary>Подсказка</summary>

Две ветви: один элемент и голова с хвостом.

</details>

<details><summary>Решение</summary>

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

## 2. Реализации трейта

**Задача:** одним макросом реализуйте трейт `Zero` для трёх числовых типов.

**Ожидаемый результат:** `0 0 0`.

<details><summary>Подсказка</summary>

`$($t:ty),*`.

</details>

<details><summary>Решение</summary>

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

## 3. Перечисление с именами

**Задача:** макрос объявляет `enum` и метод `name` для каждого варианта.

**Ожидаемый результат:** `Red Green`.

<details><summary>Подсказка</summary>

`stringify!` в ветвях `match`.

</details>

<details><summary>Решение</summary>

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
