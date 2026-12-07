---
title: "Упражнения: 08 · Трейты и дженерики"
lang: ru
track: rust
kind: module
doc: exercises
slug: 08-traits-and-generics
part: 2
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 08 · Трейты и дженерики

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Общая статистика

**Задача:** функция возвращает наименьший и наибольший элементы среза.

**Ожидаемый результат:** `Some((1, 9))` и `None`.

<details><summary>Подсказка</summary>

`T: Ord + Copy`.

</details>

<details><summary>Решение</summary>

```rust
fn min_max<T: Ord + Copy>(items: &[T]) -> Option<(T, T)> {
    Some((*items.iter().min()?, *items.iter().max()?))
}

fn main() {
    println!("{:?} {:?}", min_max(&[4, 1, 9]), min_max::<u8>(&[]));
}
```

```text
Some((1, 9)) None
```

</details>

## 2. Свой порядок

**Задача:** задачи с большим приоритетом должны идти первыми.

**Ожидаемый результат:** `["b", "a"]`.

<details><summary>Подсказка</summary>

Реализуйте `Ord` и `PartialOrd`.

</details>

<details><summary>Решение</summary>

```rust
use std::cmp::Ordering;

#[derive(PartialEq, Eq)]
struct Task {
    priority: u8,
    name: &'static str,
}

impl Ord for Task {
    fn cmp(&self, other: &Self) -> Ordering {
        other
            .priority
            .cmp(&self.priority)
            .then_with(|| self.name.cmp(other.name))
    }
}

impl PartialOrd for Task {
    fn partial_cmp(&self, other: &Self) -> Option<Ordering> {
        Some(self.cmp(other))
    }
}

fn main() {
    let mut tasks = vec![
        Task {
            priority: 1,
            name: "a",
        },
        Task {
            priority: 5,
            name: "b",
        },
    ];
    tasks.sort();
    println!("{:?}", tasks.iter().map(|t| t.name).collect::<Vec<_>>());
}
```

```text
["b", "a"]
```

</details>

## 3. Плагины

**Задача:** примените к числу список преобразований разных типов.

**Ожидаемый результат:** `11`.

<details><summary>Подсказка</summary>

`Vec<Box<dyn Transform>>` и `fold`.

</details>

<details><summary>Решение</summary>

```rust
trait Transform {
    fn apply(&self, x: i32) -> i32;
}

struct Add(i32);
struct Double;

impl Transform for Add {
    fn apply(&self, x: i32) -> i32 {
        x + self.0
    }
}

impl Transform for Double {
    fn apply(&self, x: i32) -> i32 {
        x * 2
    }
}

fn main() {
    let steps: Vec<Box<dyn Transform>> = vec![Box::new(Add(3)), Box::new(Double), Box::new(Add(1))];
    println!("{}", steps.iter().fold(2, |acc, s| s.apply(acc)));
}
```

```text
11
```

</details>
