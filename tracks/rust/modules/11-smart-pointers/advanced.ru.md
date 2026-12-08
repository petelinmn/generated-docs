---
title: "11 · Умные указатели: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 11-smart-pointers
part: 2
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 11 · Умные указатели: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Deref

```rust
use std::ops::Deref;

struct Wrapper(Vec<i32>);

impl Deref for Wrapper {
    type Target = Vec<i32>;

    fn deref(&self) -> &Vec<i32> {
        &self.0
    }
}

fn total(items: &[i32]) -> i32 {
    items.iter().sum()
}

fn main() {
    let w = Wrapper(vec![1, 2, 3]);
    println!("{}", w.len()); // a Vec method, found through Deref
    println!("{}", total(&w)); // &Wrapper -> &Vec<i32> -> &[i32]

    let boxed = Box::new(String::from("hi"));
    let text: &str = &boxed; // &Box<String> -> &String -> &str
    println!("{text}");
}
```

```text
3
6
hi
```

Компилятор сам применяет `deref` к ссылкам, пока типы не совпадут. `Deref` предназначен для указателей и обёрток, а не для имитации наследования.

## Drop

```rust
struct Guard(&'static str);

impl Drop for Guard {
    fn drop(&mut self) {
        println!("drop {}", self.0);
    }
}

fn main() {
    let _first = Guard("first");
    let _second = Guard("second");
    let early = Guard("early");
    drop(early);
    let _ = Guard("discarded"); // `_` does not bind: dropped at once
    println!("end of main");
}
```

```text
drop early
drop discarded
end of main
drop second
drop first
```

Переменные освобождаются в порядке, обратном объявлению. Вызвать метод `drop` вручную нельзя, для этого есть функция `drop`:

```rust
struct Guard;

impl Drop for Guard {
    fn drop(&mut self) {}
}

fn main() {
    let mut g = Guard;
    g.drop();
}
```

```text
error[E0040]: explicit use of destructor method
 --> main.rs:9:7
  |
9 |     g.drop();
  |       ^^^^ explicit destructor calls not allowed
  |
help: consider using `drop` function
  |
9 -     g.drop();
9 +     drop(g);
  |
```

## Weak и циклы

Две структуры, ссылающиеся друг на друга через `Rc`, никогда не освободятся:

```rust
use std::cell::RefCell;
use std::rc::Rc;

struct Node {
    name: &'static str,
    next: RefCell<Option<Rc<Node>>>,
}

impl Drop for Node {
    fn drop(&mut self) {
        println!("drop {}", self.name);
    }
}

fn node(name: &'static str) -> Rc<Node> {
    Rc::new(Node {
        name,
        next: RefCell::new(None),
    })
}

fn main() {
    let a = node("a");
    let b = node("b");
    *a.next.borrow_mut() = Some(Rc::clone(&b));
    *b.next.borrow_mut() = Some(Rc::clone(&a)); // a cycle
    println!("{} {}", Rc::strong_count(&a), Rc::strong_count(&b));
    println!("end of main");
}
```

```text
2 2
end of main
```

Ни одной строки `drop`: это утечка памяти, и Rust её не запрещает. Обратную ссылку делают слабой:

```rust
use std::cell::RefCell;
use std::rc::{Rc, Weak};

struct Node {
    name: &'static str,
    parent: RefCell<Weak<Node>>,
    children: RefCell<Vec<Rc<Node>>>,
}

fn node(name: &'static str) -> Rc<Node> {
    Rc::new(Node {
        name,
        parent: RefCell::new(Weak::new()),
        children: RefCell::new(Vec::new()),
    })
}

fn parent_name(n: &Node) -> Option<&'static str> {
    n.parent.borrow().upgrade().map(|p| p.name)
}

fn main() {
    let leaf = node("leaf");
    {
        let root = node("root");
        *leaf.parent.borrow_mut() = Rc::downgrade(&root);
        root.children.borrow_mut().push(Rc::clone(&leaf));
        println!("{:?}", parent_name(&leaf));
        println!(
            "root: {} strong, {} weak",
            Rc::strong_count(&root),
            Rc::weak_count(&root)
        );
    }
    println!("{:?}", parent_name(&leaf)); // the root is gone
    println!("leaf: {} strong", Rc::strong_count(&leaf));
}
```

```text
Some("root")
root: 1 strong, 1 weak
None
leaf: 1 strong
```

## Arc и потоки

```rust
use std::sync::{Arc, Mutex};
use std::thread;

fn main() {
    let total = Arc::new(Mutex::new(0));
    let handles: Vec<_> = (1..=4)
        .map(|n| {
            let total = Arc::clone(&total);
            thread::spawn(move || *total.lock().unwrap() += n)
        })
        .collect();
    for handle in handles {
        handle.join().unwrap();
    }
    println!("{} {}", total.lock().unwrap(), Arc::strong_count(&total));
}
```

```text
10 1
```

`Rc` использует неатомарный счётчик, поэтому компилятор не даст передать его в другой поток:

```rust
use std::rc::Rc;
use std::thread;

fn main() {
    let data = Rc::new(1);
    thread::spawn(move || println!("{data}"));
}
```

```text
error[E0277]: `Rc<i32>` cannot be sent between threads safely
   --> main.rs:6:19
    |
  6 |     thread::spawn(move || println!("{data}"));
    |     ------------- -------^^^^^^^^^^^^^^^^^^^
    |     |             |
    |     |             `Rc<i32>` cannot be sent between threads safely
    |     |             within this `{closure@main.rs:6:19: 6:26}`
    |     required by a bound introduced by this call
    |
    = help: within `{closure@main.rs:6:19: 6:26}`, the trait `Send` is not implemented for `Rc<i32>`
note: required because `data` is used within this closure
   --> main.rs:6:38
    |
  6 |     thread::spawn(move || println!("{data}"));
    |                                      ^^^^
```

## Cow

`Cow<'a, T>` хранит либо заимствованное, либо собственное значение:

```rust
use std::borrow::Cow;

fn normalize(path: &str) -> Cow<'_, str> {
    if path.contains('\\') {
        Cow::Owned(path.replace('\\', "/"))
    } else {
        Cow::Borrowed(path) // nothing to change: no allocation
    }
}

fn main() {
    for input in ["a/b", r"a\b"] {
        let out = normalize(input);
        println!("{out} borrowed={}", matches!(out, Cow::Borrowed(_)));
    }

    let mut name = normalize("x/y");
    name.to_mut().push_str("/z"); // clones on first modification
    println!("{}", name.into_owned());
}
```

```text
a/b borrowed=true
a/b borrowed=false
x/y/z
```

## Копирование при записи в Rc

```rust
use std::rc::Rc;

fn main() {
    let mut current = Rc::new(vec![1, 2]);
    let snapshot = Rc::clone(&current);

    Rc::make_mut(&mut current).push(3); // shared, so the vector is cloned
    println!("{current:?} {snapshot:?}");
    println!("{}", Rc::ptr_eq(&current, &snapshot));

    println!("{:?}", Rc::get_mut(&mut current).map(|v| v.pop()));
    println!("{:?}", Rc::into_inner(snapshot)); // the last owner gets the value back
}
```

```text
[1, 2, 3] [1, 2]
false
Some(Some(3))
Some([1, 2])
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
