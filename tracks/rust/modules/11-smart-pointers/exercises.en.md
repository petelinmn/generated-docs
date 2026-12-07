---
title: "Exercises: 11 · Smart pointers"
lang: en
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

# Exercises: 11 · Smart pointers

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Reference counting

**Task:** create an `Rc<String>`, push two clones into a vector and print the count before and after `clear`.

**Expected result:** `3 1`.

<details><summary>Hint</summary>

`Rc::strong_count`.

</details>

<details><summary>Solution</summary>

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

## 2. Memoization

**Task:** write a square cache with a `get(&self, n)` method and count how many times a value was computed.

**Expected result:** `9 9 1`.

<details><summary>Hint</summary>

`RefCell<HashMap>` and `Cell<u32>`.

</details>

<details><summary>Solution</summary>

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

## 3. Subscribers

**Task:** a publisher keeps `Weak` handles and delivers an event only to subscribers that are still alive.

**Expected result:** `1`, and the live one holds `["hi"]`.

<details><summary>Hint</summary>

`retain` with `upgrade`.

</details>

<details><summary>Solution</summary>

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
