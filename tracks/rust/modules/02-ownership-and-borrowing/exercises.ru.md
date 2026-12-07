---
title: "Упражнения: 02 · Владение и заимствование"
lang: ru
track: rust
kind: module
doc: exercises
slug: 02-ownership-and-borrowing
part: 1
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 02 · Владение и заимствование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Самое длинное слово

**Задача:** функция возвращает самое длинное слово строки, не копируя его.

**Ожидаемый результат:** `borrowing`.

<details><summary>Подсказка</summary>

`&str` на входе и выходе, `max_by_key`.

</details>

<details><summary>Решение</summary>

```rust
fn longest(s: &str) -> &str {
    s.split_whitespace().max_by_key(|w| w.len()).unwrap_or("")
}

fn main() {
    let text = String::from("the borrowing rules");
    println!("{}", longest(&text));
}
```

```text
borrowing
```

</details>

## 2. Удвоить на месте

**Задача:** функция удваивает все элементы переданного среза.

**Ожидаемый результат:** `[2, 4, 6]`.

<details><summary>Подсказка</summary>

`&mut [i32]` и `iter_mut`.

</details>

<details><summary>Решение</summary>

```rust
fn double(values: &mut [i32]) {
    for v in values.iter_mut() {
        *v *= 2;
    }
}

fn main() {
    let mut data = vec![1, 2, 3];
    double(&mut data);
    println!("{data:?}");
}
```

```text
[2, 4, 6]
```

</details>

## 3. Перенос готовых

**Задача:** перенесите задачи с `true` из `todo` в `done`, не клонируя строки.

**Ожидаемый результат:** `["b"] ["a", "c"]`.

<details><summary>Подсказка</summary>

`mem::take` и обход по значению.

</details>

<details><summary>Решение</summary>

```rust
fn main() {
    let mut todo = vec![
        ("a".to_string(), true),
        ("b".to_string(), false),
        ("c".to_string(), true),
    ];
    let mut done = Vec::new();
    for (name, finished) in std::mem::take(&mut todo) {
        if finished {
            done.push(name);
        } else {
            todo.push((name, finished));
        }
    }
    let left: Vec<&str> = todo.iter().map(|(n, _)| n.as_str()).collect();
    println!("{left:?} {done:?}");
}
```

```text
["b"] ["a", "c"]
```

</details>
