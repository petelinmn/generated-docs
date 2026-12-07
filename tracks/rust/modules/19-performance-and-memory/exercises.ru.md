---
title: "Упражнения: 19 · Производительность и память"
lang: ru
track: rust
kind: module
doc: exercises
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 19 · Производительность и память

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Без лишних выделений

**Задача:** напишите функцию, возвращающую самое длинное слово как `&str`.

**Ожидаемый результат:** `allocation`.

<details><summary>Подсказка</summary>

`split_whitespace().max_by_key(...)`.

</details>

<details><summary>Решение</summary>

```rust
fn longest(text: &str) -> &str {
    text.split_whitespace()
        .max_by_key(|w| w.len())
        .unwrap_or("")
}

fn main() {
    println!("{}", longest("an allocation is slow"));
}
```

```text
allocation
```

</details>

## 2. Уменьшить перечисление

**Задача:** добейтесь, чтобы `Message` занимал не больше 16 байт.

**Ожидаемый результат:** `true`.

<details><summary>Подсказка</summary>

`Box<[u8; 256]>` для большого варианта.

</details>

<details><summary>Решение</summary>

```rust
#[allow(dead_code)]
enum Message {
    Ping,
    Number(u64),
    Blob(Box<[u8; 256]>),
}

fn main() {
    println!("{}", size_of::<Message>() <= 16);
}
```

```text
true
```

</details>

## 3. Заранее известный размер

**Задача:** соберите квадраты в вектор так, чтобы было одно выделение, и проверьте ёмкость.

**Ожидаемый результат:** `100 100`.

<details><summary>Подсказка</summary>

`with_capacity` и `extend`.

</details>

<details><summary>Решение</summary>

```rust
fn main() {
    let mut squares = Vec::with_capacity(100);
    squares.extend((1..=100u64).map(|x| x * x));
    println!("{} {}", squares.len(), squares.capacity());
}
```

```text
100 100
```

</details>
