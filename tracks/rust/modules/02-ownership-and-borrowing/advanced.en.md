---
title: "02 · Ownership and borrowing: advanced"
lang: en
track: rust
kind: module
doc: advanced
slug: 02-ownership-and-borrowing
part: 1
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.97; edition 2024"
status: draft
updated: 2026-12-07
---

# 02 · Ownership and borrowing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Living with the borrow checker.

## Loops

```rust
fn main() {
    let mut words = vec![String::from("a"), String::from("b")];

    for w in &words {
        print!("{w} "); // w: &String
    }
    for w in &mut words {
        w.push('!'); // w: &mut String
    }
    for w in words {
        print!("{w} "); // w: String, the vector is consumed
    }
    println!();
}
```

```text
a b a! b! 
```

## Two parts of one value

```rust
fn main() {
    let mut v = [1, 2, 3, 4];
    let left = &mut v[0];
    let right = &mut v[1];
    *left += *right;
    println!("{v:?}");
}
```

```text
error[E0499]: cannot borrow `v[_]` as mutable more than once at a time
 --> main.rs:4:17
  |
3 |     let left = &mut v[0];
  |                --------- first mutable borrow occurs here
4 |     let right = &mut v[1];
  |                 ^^^^^^^^^ second mutable borrow occurs here
5 |     *left += *right;
  |     --------------- first borrow later used here
  |
  = help: use `.split_at_mut(position)` to obtain two mutable non-overlapping sub-slices
```

The compiler does not reason about indices: to it these are two `&mut` to the whole array. The solutions:

```rust
struct Stats {
    count: u32,
    names: Vec<String>,
}

fn main() {
    let mut v = [1, 2, 3, 4];
    let (a, b) = v.split_at_mut(1); // two non-overlapping slices
    a[0] += b[0];
    println!("{v:?}");

    let mut s = Stats {
        count: 0,
        names: vec!["x".into()],
    };
    for name in &s.names {
        s.count += 1; // different fields may be borrowed independently
        println!("{name}");
    }
    println!("{}", s.count);
}
```

```text
[3, 2, 3, 4]
x
1
```

## Taking a value out of a reference

You cannot move a value out from behind a reference — it would leave a hole. Swap something in instead:

```rust
use std::mem;

#[derive(Debug)]
struct Queue {
    pending: Vec<String>,
    current: Option<String>,
}

fn main() {
    let mut q = Queue {
        pending: vec!["a".into(), "b".into()],
        current: Some("c".into()),
    };

    let all = mem::take(&mut q.pending); // leaves an empty Vec behind
    let current = q.current.take(); // leaves None
    let old = mem::replace(&mut q.current, Some("d".into()));
    println!("{all:?} {current:?} {old:?}");
    println!("{q:?}");
}
```

```text
["a", "b"] Some("c") None
Queue { pending: [], current: Some("d") }
```

## Partial moves

```rust
struct User {
    name: String,
    age: u32,
}

fn main() {
    let user = User {
        name: "Ann".into(),
        age: 30,
    };
    let name = user.name; // moves one field out
    println!("{name} {}", user.age); // other fields stay usable
    let copy = user; // but the struct as a whole does not
}
```

```text
error[E0382]: use of partially moved value: `user`
  --> main.rs:13:16
   |
11 |     let name = user.name; // moves one field out
   |                --------- value partially moved here
12 |     println!("{name} {}", user.age); // other fields stay usable
13 |     let copy = user; // but the struct as a whole does not
   |                ^^^^ value used here after partial move
   |
   = note: partial move occurs because `user.name` has type `String`, which does not implement the `Copy` trait

  --> main.rs:13:9
   |
13 |     let copy = user; // but the struct as a whole does not
   |         ^^^^ help: if this is intentional, prefix it with an underscore: `_copy`
   |
   = note: `#[warn(unused_variables)]` (part of `#[warn(unused)]`) on by default
```

## Closures

```rust
fn main() {
    let mut count = 0;
    let mut increment = || count += 1;
    println!("{count}");
    increment();
}
```

```text
error[E0502]: cannot borrow `count` as immutable because it is also borrowed as mutable
 --> main.rs:4:16
  |
3 |     let mut increment = || count += 1;
  |                         -- ----- first borrow occurs due to use of `count` in closure
  |                         |
  |                         mutable borrow occurs here
4 |     println!("{count}");
  |                ^^^^^ immutable borrow occurs here
5 |     increment();
  |     --------- mutable borrow later used here
```

A closure that mutates a variable holds a `&mut` to it for as long as the closure is used. Move the print after the last call, or pass the value as a parameter.

## Related materials

- [Expert theory](expert.en.md)
- [01 · Basics and Cargo](../../modules/01-basics-and-cargo/overview.en.md)
- [Go slices and shared memory](../../../golang/modules/02-slices-maps-strings/overview.en.md)
- [Memory and GC in .NET](../../../csharp/modules/12-memory-and-gc/overview.en.md)

## Sources

- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
- [std::marker::Copy](https://doc.rust-lang.org/std/marker/trait.Copy.html)
- [std::mem](https://doc.rust-lang.org/std/mem/index.html)
- [slice::split_at_mut](https://doc.rust-lang.org/std/primitive.slice.html#method.split_at_mut)
- [Rustonomicon: references](https://doc.rust-lang.org/nomicon/references.html)
