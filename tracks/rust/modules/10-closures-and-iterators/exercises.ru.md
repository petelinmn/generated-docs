---
title: "Упражнения: 10 · Замыкания и итераторы"
lang: ru
track: rust
kind: module
doc: exercises
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 10 · Замыкания и итераторы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Топ слов

**Задача:** верните слова длиннее трёх букв, заглавными, без повторов, по алфавиту.

**Ожидаемый результат:** `["BORROW", "RUST"]`.

<details><summary>Подсказка</summary>

Соберите в `BTreeSet`.

</details>

<details><summary>Решение</summary>

```rust
use std::collections::BTreeSet;

fn main() {
    let text = "rust has a borrow and rust has no gc";
    let words: BTreeSet<String> = text
        .split(' ')
        .filter(|w| w.len() > 3)
        .map(str::to_uppercase)
        .collect();
    println!("{:?}", words.into_iter().collect::<Vec<_>>());
}
```

```text
["BORROW", "RUST"]
```

</details>

## 2. Композиция функций

**Задача:** напишите `compose`, применяющую две функции по очереди.

**Ожидаемый результат:** `12`.

<details><summary>Подсказка</summary>

Три параметра типа и `impl Fn`.

</details>

<details><summary>Решение</summary>

```rust
fn compose<A, B, C>(f: impl Fn(A) -> B, g: impl Fn(B) -> C) -> impl Fn(A) -> C {
    move |x| g(f(x))
}

fn main() {
    let add_then_double = compose(|x: i32| x + 1, |x| x * 2);
    println!("{}", add_then_double(5));
}
```

```text
12
```

</details>

## 3. Соседние пары

**Задача:** напишите свой итератор по парам соседних элементов среза.

**Ожидаемый результат:** `[(1, 2), (2, 3)]`.

<details><summary>Подсказка</summary>

Структура со срезом; `get(0)?` и `get(1)?`.

</details>

<details><summary>Решение</summary>

```rust
struct Pairs<'a>(&'a [i32]);

impl Iterator for Pairs<'_> {
    type Item = (i32, i32);

    fn next(&mut self) -> Option<(i32, i32)> {
        let pair = (*self.0.first()?, *self.0.get(1)?);
        self.0 = &self.0[1..];
        Some(pair)
    }
}

fn main() {
    println!("{:?}", Pairs(&[1, 2, 3]).collect::<Vec<_>>());
}
```

```text
[(1, 2), (2, 3)]
```

</details>
