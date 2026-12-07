---
title: "Упражнения: 04 · Коллекции и строки"
lang: ru
track: rust
kind: module
doc: exercises
slug: 04-collections-and-strings
part: 1
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 04 · Коллекции и строки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Частые буквы

**Задача:** найдите две самые частые буквы; при равенстве — по алфавиту.

**Ожидаемый результат:** `[('s', 4), ('i', 3)]`.

<details><summary>Подсказка</summary>

`BTreeMap`, затем `sort_by`.

</details>

<details><summary>Решение</summary>

```rust
use std::collections::BTreeMap;

fn main() {
    let mut counts = BTreeMap::new();
    for c in "mississipp".chars() {
        *counts.entry(c).or_insert(0) += 1;
    }
    let mut pairs: Vec<(char, i32)> = counts.into_iter().collect();
    pairs.sort_by(|a, b| b.1.cmp(&a.1).then(a.0.cmp(&b.0)));
    println!("{:?}", &pairs[..2]);
}
```

```text
[('s', 4), ('i', 3)]
```

</details>

## 2. Первая буква заглавной

**Задача:** сделайте первую букву каждого слова заглавной, корректно для не-ASCII.

**Ожидаемый результат:** `Éclair And Crème`.

<details><summary>Подсказка</summary>

`chars().next()` и `to_uppercase`.

</details>

<details><summary>Решение</summary>

```rust
fn capitalize(word: &str) -> String {
    let mut chars = word.chars();
    match chars.next() {
        Some(first) => first.to_uppercase().chain(chars).collect(),
        None => String::new(),
    }
}

fn main() {
    let out: Vec<String> = "éclair and crème".split(' ').map(capitalize).collect();
    println!("{}", out.join(" "));
}
```

```text
Éclair And Crème
```

</details>

## 3. Скользящее среднее

**Задача:** класс окна на `VecDeque` хранит три последних значения и возвращает среднее.

**Ожидаемый результат:** `1 1.5 2 3`.

<details><summary>Подсказка</summary>

`push_back`, затем `pop_front`.

</details>

<details><summary>Решение</summary>

```rust
use std::collections::VecDeque;

fn main() {
    let mut window = VecDeque::new();
    for value in [1.0, 2.0, 3.0, 4.0] {
        window.push_back(value);
        if window.len() > 3 {
            window.pop_front();
        }
        print!("{} ", window.iter().sum::<f64>() / window.len() as f64);
    }
    println!();
}
```

```text
1 1.5 2 3 
```

</details>
