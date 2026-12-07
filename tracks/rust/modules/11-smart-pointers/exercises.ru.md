---
title: "Упражнения: 11 · Умные указатели"
lang: ru
track: rust
kind: module
doc: exercises
slug: 11-smart-pointers
part: 2
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 11 · Умные указатели

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Счётчик ссылок

**Задача:** заведите `Rc<String>`, положите две копии в вектор и выведите счётчик до и после `clear`.

**Ожидаемый результат:** `3 1`.

<details><summary>Подсказка</summary>

`Rc::strong_count`.

</details>

<details><summary>Решение</summary>

```rust
use std::rc::Rc;

fn main() {
    let name = Rc::new(String::from("Ann"));
    let mut copies = vec![Rc::clone(&name), Rc::clone(&name)];
    let before = Rc::strong_count(&name);
    copies.clear();
    println!("{before} {}", Rc::strong_count(&name));
}
```

```text
3 1
```

</details>

## 2. Мемоизация

**Задача:** напишите кеш квадратов с методом `get(&self, n)`, считающий, сколько раз значение вычислялось.

**Ожидаемый результат:** `9 9 1`.

<details><summary>Подсказка</summary>

`RefCell<HashMap>` и `Cell<u32>`.

</details>

<details><summary>Решение</summary>

```rust
use std::cell::{Cell, RefCell};
use std::collections::HashMap;

#[derive(Default)]
struct Squares {
    cache: RefCell<HashMap<u64, u64>>,
    computed: Cell<u32>,
}

impl Squares {
    fn get(&self, n: u64) -> u64 {
        *self.cache.borrow_mut().entry(n).or_insert_with(|| {
            self.computed.set(self.computed.get() + 1);
            n * n
        })
    }
}

fn main() {
    let squares = Squares::default();
    let first = squares.get(3);
    let second = squares.get(3);
    println!("{first} {second} {}", squares.computed.get());
}
```

```text
9 9 1
```

</details>

## 3. Подписчики

**Задача:** издатель хранит `Weak` на подписчиков и отправляет событие только живым.

**Ожидаемый результат:** `1`, у живого подписчика `["hi"]`.

<details><summary>Подсказка</summary>

`retain` с `upgrade`.

</details>

<details><summary>Решение</summary>

```rust
use std::cell::RefCell;
use std::rc::{Rc, Weak};

type Inbox = RefCell<Vec<String>>;

fn publish(subscribers: &mut Vec<Weak<Inbox>>, event: &str) -> usize {
    subscribers.retain(|weak| match weak.upgrade() {
        Some(inbox) => {
            inbox.borrow_mut().push(event.to_string());
            true
        }
        None => false,
    });
    subscribers.len()
}

fn main() {
    let alive: Rc<Inbox> = Rc::default();
    let mut subscribers = vec![Rc::downgrade(&alive)];
    {
        let gone: Rc<Inbox> = Rc::default();
        subscribers.push(Rc::downgrade(&gone));
    }
    println!("{}", publish(&mut subscribers, "hi"));
    println!("{:?}", alive.borrow());
}
```

```text
1
["hi"]
```

</details>
