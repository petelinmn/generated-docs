---
title: "11 · Smart pointers: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 11-smart-pointers
part: 2
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 11 · Smart pointers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

So far every value had one owner on the stack (module [02](../02-ownership-and-borrowing/basics.en.md)). Some tasks cannot be solved this way: recursive types, values with several owners, mutation through a shared reference. Smart pointers serve them — types that own data and add behavior. By the end of the module the reader can:

- keep a value on the heap through `Box` and describe recursive types;
- share ownership through `Rc` and `Weak`;
- mutate shared data through `RefCell` and `Cell` and know the price (a run-time panic);
- choose a pointer for the task.

## The model: keys to a room

The **heap** is a memory area for values whose size or lifetime is unknown in advance. `Box<T>` is the only key to a room on the heap. `Rc<T>` is a room with several keys and a counter: it is freed when the last key is returned. `Weak<T>` is a note with the room's address: it does not keep the room open. `RefCell<T>` is a room with a duty officer: the borrowing rules (one writer or many readers) are checked not by the compiler but at the moment of entry and a violation causes a panic. All of them implement `Deref` (access as to an ordinary reference) and `Drop` (cleanup when leaving the scope).

```mermaid
flowchart TD
  B["Box&lt;T&gt;: one owner, heap"]
  R["Rc&lt;T&gt;: many owners, counter"]
  W["Weak&lt;T&gt;: no ownership"]
  C["RefCell&lt;T&gt;: runtime borrow checks"]
  R --> W
  R -->|"with mutation"| C
```

## Box

`Box<T>` puts a value on the heap and owns it. Without it a recursive type has no finite size:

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

Write `Rc::clone(&x)` rather than `x.clone()`: it shows that only the pointer is copied and a counter grows.

## RefCell

An `Rc` gives no mutable access, because there are several owners:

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

`RefCell<T>` allows mutation through a shared reference and checks the borrowing rules at run time:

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

## The price: a panic

A violation that the compiler would catch for ordinary references becomes a panic here:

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

## A scenario: a tree with a parent and no leak

A parent owns children through `Rc` while a child refers to the parent through `Weak`. If the child also held an `Rc` to the parent the counters would never reach zero and the nodes would leak.

```rust
use std::cell::RefCell;
use std::rc::{Rc, Weak};

struct Node {
    name: &'static str,
    parent: RefCell<Weak<Node>>,
    children: RefCell<Vec<Rc<Node>>>,
}

impl Drop for Node {
    fn drop(&mut self) {
        println!("drop {}", self.name);
    }
}

fn node(name: &'static str) -> Rc<Node> {
    Rc::new(Node {
        name,
        parent: RefCell::new(Weak::new()),
        children: RefCell::new(vec![]),
    })
}

fn main() {
    let root = node("root");
    let leaf = node("leaf");

    // The parent owns the child (strong); the child only observes the parent (weak).
    root.children.borrow_mut().push(Rc::clone(&leaf));
    *leaf.parent.borrow_mut() = Rc::downgrade(&root);

    println!("root strong={} weak={}", Rc::strong_count(&root), Rc::weak_count(&root));
    println!("leaf strong={} weak={}", Rc::strong_count(&leaf), Rc::weak_count(&leaf));
    println!("leaf parent = {:?}", leaf.parent.borrow().upgrade().map(|p| p.name));

    drop(root);
    println!("after drop(root): parent = {:?}", leaf.parent.borrow().upgrade().map(|p| p.name));
    println!("end of main");
}
```

```text
root strong=1 weak=1
leaf strong=2 weak=0
leaf parent = Some("root")
drop root
after drop(root): parent = None
end of main
drop leaf
```

### Walkthrough

- `root` has one strong count (`strong=1`) and one weak count (`weak=1`, the child's reference). `leaf` has two strong owners: the variable and the `children` vector of the parent.
- `upgrade()` on a `Weak` returns `Option<Rc<Node>>`: while the parent is alive it is `Some`.
- `drop(root)` removes the last strong owner and `Drop` prints `drop root`. Weak references do not prevent freeing so afterwards `upgrade()` returns `None`.
- `drop leaf` appears at the end of `main`: `leaf` has one owner left, the variable.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a recursive type (list, tree) | `Box<T>` | a value without a pointer (infinite size) |
| several owners in one thread | `Rc<T>` | `Arc<T>` for threads ([module 12](../12-concurrency/basics.en.md)) |
| mutating data behind a shared reference | `Rc<RefCell<T>>` | an ordinary `&mut` if there is one owner |
| a back reference (child → parent) | `Weak<T>` | `Rc` (a leak on a cycle) |
| a simple number or flag inside a shared structure | `Cell<T>` | `RefCell` (extra checks) |

Comparison with analogues: In [C#](../../../csharp/modules/12-memory-and-gc/overview.en.md) and [Go](../../../golang/modules/15-memory-and-gc/overview.en.md) shared references and cycles are handled by the garbage collector and in Rust by reference counting and an explicit `Weak`. `Rc` is close to `std::shared_ptr` in C++ and `Weak` to `weak_ptr`. The price of having no collector is an explicit choice of pointer and cycles that one has to think about. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `Rc::strong_count` print if `let b = Rc::clone(&a);` is created and then `drop(b);` starting with one owner?
2. What happens with two `borrow_mut()` calls of one `RefCell` alive at the same time and how to avoid it?
3. Why does the scenario use `Weak` for `parent` and not `Rc`?

<details>
<summary>Answers</summary>

1. `1`: the clone raises the counter to 2 and `drop(b)` returns it to 1.
2. The panic `RefCell already borrowed` at run time. It can be avoided by narrowing the scope of the first borrow or by using `try_borrow_mut` which returns a `Result`.
3. If the child held an `Rc` to the parent a cycle would form: the counters would never reach zero and the nodes would leak without calling `Drop`.

</details>

## Summary

- `Box<T>` keeps a value on the heap with a single owner and makes recursive types possible.
- `Rc<T>` shares ownership by reference counting (one thread only); `Rc::clone` copies the pointer and not the data.
- `RefCell<T>` and `Cell<T>` give interior mutability; breaking the borrowing rules in `RefCell` is a panic.
- `Weak<T>` does not own the value and breaks cycles; `upgrade()` returns an `Option`.
- All smart pointers use `Deref` and `Drop`: access like a reference and automatic cleanup.

**Next:** how to share data between threads — `Arc`, `Mutex` and channels — in [module 12](../12-concurrency/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [09 · Lifetimes](../../modules/09-lifetimes/overview.en.md)
- [C# memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Go memory and GC](../../../golang/modules/15-memory-and-gc/overview.en.md)

## Sources

- [The Book: smart pointers](https://doc.rust-lang.org/book/ch15-00-smart-pointers.html)
- [std::rc](https://doc.rust-lang.org/std/rc/)
- [std::cell](https://doc.rust-lang.org/std/cell/)
- [std::sync::Arc](https://doc.rust-lang.org/std/sync/struct.Arc.html)
- [std::borrow::Cow](https://doc.rust-lang.org/std/borrow/enum.Cow.html)
- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
