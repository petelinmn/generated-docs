---
title: "Упражнения: 16 · Продвинутая система типов"
lang: ru
track: rust
kind: module
doc: exercises
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 16 · Продвинутая система типов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Единицы измерения

**Задача:** сделайте `Meters` и `Feet` с преобразованием и сложением метров.

**Ожидаемый результат:** `13.048`.

<details><summary>Подсказка</summary>

`From<Feet> for Meters` и `Add`.

</details>

<details><summary>Решение</summary>

```rust
use std::ops::Add;

#[derive(Clone, Copy)]
struct Meters(f64);

#[derive(Clone, Copy)]
struct Feet(f64);

impl From<Feet> for Meters {
    fn from(feet: Feet) -> Self {
        Meters(feet.0 * 0.3048)
    }
}

impl Add for Meters {
    type Output = Meters;

    fn add(self, other: Meters) -> Meters {
        Meters(self.0 + other.0)
    }
}

fn main() {
    let total = Meters(10.0) + Meters::from(Feet(10.0));
    println!("{:.3}", total.0);
}
```

```text
13.048
```

</details>

## 2. Строитель с обязательным полем

**Задача:** `build` должен быть доступен только после `url`.

**Ожидаемый результат:** `GET http://example.com`.

<details><summary>Подсказка</summary>

Два типа: без URL и с URL.

</details>

<details><summary>Решение</summary>

```rust
struct Builder;

struct WithUrl(String);

impl Builder {
    fn url(self, url: &str) -> WithUrl {
        WithUrl(url.to_string())
    }
}

impl WithUrl {
    fn build(self) -> String {
        format!("GET {}", self.0)
    }
}

fn main() {
    println!("{}", Builder.url("http://example.com").build());
}
```

```text
GET http://example.com
```

</details>

## 3. Разнородный реестр

**Задача:** храните значения разных типов как `Box<dyn Any>` и сложите только числа `i32`.

**Ожидаемый результат:** `42`.

<details><summary>Подсказка</summary>

`filter_map` с `downcast_ref`.

</details>

<details><summary>Решение</summary>

```rust
use std::any::Any;

fn main() {
    let items: Vec<Box<dyn Any>> = vec![Box::new(40i32), Box::new("text"), Box::new(2i32)];
    let total: i32 = items
        .iter()
        .filter_map(|item| item.downcast_ref::<i32>())
        .sum();
    println!("{total}");
}
```

```text
42
```

</details>
