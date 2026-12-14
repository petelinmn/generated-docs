---
title: "11 · Умные указатели: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 11-smart-pointers
part: 2
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 11 · Умные указатели: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

`Box`, `Rc` и `RefCell`.

## Box

`Box<T>` кладёт значение в кучу и владеет им. Без него рекурсивный тип не имеет конечного размера:

```rust
enum List {
    Cons(i32, List),
    Nil,
}

fn main() {}
```

```text
error[E0072]: recursive type `List` has infinite size
 --> main.rs:1:1
  |
1 | enum List {
  | ^^^^^^^^^
2 |     Cons(i32, List),
  |               ---- recursive without indirection
  |
help: insert some indirection (e.g., a `Box`, `Rc`, or `&`) to break the cycle
  |
2 |     Cons(i32, Box<List>),
  |               ++++    +
```

```rust
#[derive(Debug)]
enum List {
    Cons(i32, Box<List>),
    Nil,
}

fn sum(list: &List) -> i32 {
    match list {
        List::Cons(value, rest) => value + sum(rest),
        List::Nil => 0,
    }
}

fn main() {
    let list = List::Cons(1, Box::new(List::Cons(2, Box::new(List::Nil))));
    println!("{list:?}");
    println!("{}", sum(&list));
}
```

```text
Cons(1, Cons(2, Nil))
3
```

## Rc

```rust
use std::rc::Rc;

fn main() {
    let config = Rc::new(String::from("debug"));
    let a = Rc::clone(&config); // copies the pointer, not the string
    println!("{}", Rc::strong_count(&config));
    {
        let _b = Rc::clone(&config);
        println!("{}", Rc::strong_count(&config));
    }
    println!("{}", Rc::strong_count(&config));
    println!("{a} {}", Rc::ptr_eq(&a, &config));
}
```

```text
2
3
2
debug true
```

Пишите `Rc::clone(&x)`, а не `x.clone()`: так видно, что копируется только указатель и растёт счётчик.

## RefCell

Через `Rc` изменять нельзя, потому что владельцев несколько:

```rust
use std::rc::Rc;

fn main() {
    let shared = Rc::new(vec![1]);
    shared.push(2);
}
```

```text
error[E0596]: cannot borrow data in an `Rc` as mutable
 --> main.rs:5:5
  |
5 |     shared.push(2);
  |     ^^^^^^ cannot borrow as mutable
  |
  = help: trait `DerefMut` is required to modify through a dereference, but it is not implemented for `Rc<Vec<i32>>`
```

`RefCell<T>` разрешает изменение через разделяемую ссылку и проверяет правила заимствования во время выполнения:

```rust
use std::cell::RefCell;
use std::rc::Rc;

fn main() {
    let log = Rc::new(RefCell::new(Vec::new()));
    let writer = Rc::clone(&log);

    writer.borrow_mut().push("start");
    log.borrow_mut().push("stop");
    println!("{:?}", log.borrow());
}
```

```text
["start", "stop"]
```

## Цена: паника

Нарушение правил, которое компилятор поймал бы для обычных ссылок, здесь становится паникой:

```rust
use std::cell::RefCell;

fn main() {
    let value = RefCell::new(1);
    let _first = value.borrow_mut();
    let _second = value.borrow_mut();
}
```

```text

thread 'main' panicked at main.rs:6:25:
RefCell already borrowed
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

```rust
use std::cell::{Cell, RefCell};

fn main() {
    let value = RefCell::new(1);
    {
        let _reader = value.borrow();
        println!("{}", value.try_borrow_mut().is_err());
    }
    println!("{}", value.try_borrow_mut().is_ok());

    // Cell: no borrows, values are copied or swapped in and out.
    let hits = Cell::new(0);
    let hit = || hits.set(hits.get() + 1);
    hit();
    hit();
    println!("{} {}", hits.replace(0), hits.get());
}
```

```text
true
true
2 0
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [Память и GC в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Память и GC в Go](../../../golang/modules/15-memory-and-gc/overview.ru.md)

## Источники

- [The Book: smart pointers](https://doc.rust-lang.org/book/ch15-00-smart-pointers.html)
- [std::rc](https://doc.rust-lang.org/std/rc/)
- [std::cell](https://doc.rust-lang.org/std/cell/)
- [std::sync::Arc](https://doc.rust-lang.org/std/sync/struct.Arc.html)
- [std::borrow::Cow](https://doc.rust-lang.org/std/borrow/enum.Cow.html)
- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
