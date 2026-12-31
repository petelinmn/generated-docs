---
title: "10 · Pin and self-references: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# 10 · Pin and self-references: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-futures-and-executor/basics.en.md), [module 04](../04-select-and-cancellation/basics.en.md), [lifetimes](../../../rust/modules/09-lifetimes/basics.en.md) · **Time:** ~1 h

## What this module is about

A `select!` loop needed `tokio::pin!`, streams needed `Box::pin`, and compiler errors mentioned `Unpin`. So far these were spells. By the end of the module the reader can:

- explain why a future must not be moved;
- choose between `pin!` and `Box::pin`;
- read the signature of `poll`.

## Model: an arrow on a map

A sheet holds a map with the caption "the treasure is here, in square 40 from the left edge of the **table**". While the sheet lies still, the caption is right. Shift the sheet, and the arrow points into nowhere. The caption "in the third square of this sheet" knows no such trouble.

A reference in Rust is a caption of the first kind: an absolute address. A future storing a reference to its own field is such a sheet. To **pin** is to glue the sheet to the table.

```mermaid
flowchart LR
  subgraph A["address 100"]
    C1["cup"]
    L1["last → 108"]
  end
  subgraph B["after a move: address 500"]
    C2["cup is at 508 now"]
    L2["last → 108 (old place!)"]
  end
  A -->|move| B
```

## Setup

The project of [module 02](../02-runtime-and-tasks/basics.en.md). `Pin` is in the standard library.

## A move changes the address

```rust
struct Note {
    text: [u8; 4],
}

impl Note {
    fn address(&self) -> usize {
        self.text.as_ptr() as usize
    }
}

fn main() {
    let note = Note { text: *b"tea!" };
    let before = note.address();
    let moved = Box::new(note); // the bytes are copied to the heap
    println!("same address after a move: {}", before == moved.address());

    let on_heap = moved.address();
    let again = moved; // only the pointer moves
    println!("same address inside a Box: {}", on_heap == again.address());
    println!("{}", String::from_utf8_lossy(&again.text));
}
```

```text
same address after a move: false
same address inside a Box: true
tea!
```

Assignment, passing to a function and `Box::new` copy the bytes to a new place. Ordinary values do not care: the [borrow checker](../../../rust/modules/09-lifetimes/basics.en.md) forbids referring to them during a move. The second experiment shows the way out: a value on the heap has a constant address, only the pointer moves.

## Where a self-reference comes from

```rust
async fn brew() -> &'static str {
    let cup = [1, 2, 3];
    let last = &cup[2];
    tokio::task::yield_now().await;
    if *last == 3 { "tea" } else { "broken cup" }
}
```

[A future is a state machine](../01-futures-and-executor/advanced.en.md) that keeps the local variables inside itself during an `await`. Here they are `cup` and `last`, and the latter points at the former. Move the machine, and `last` points at the old place.

But before the first poll nothing has run and there are no references. So a new future **may** be moved: it is returned from functions and passed to `spawn`. The ban starts with the first `poll`.

## How the types express it

```rust
use std::future::Future;
use std::task::{Context, Waker};

async fn brew() -> &'static str {
    tokio::task::yield_now().await;
    "tea"
}

fn main() {
    let mut future = brew();
    let mut context = Context::from_waker(Waker::noop());
    let _ = future.poll(&mut context);
}
```

```text
error[E0599]: no method named `poll` found for opaque type `impl Future<Output = &'static str>` in the current scope
  --> src/main.rs:12:20
   |
12 |     let _ = future.poll(&mut context);
   |                    ^^^^ method not found in `impl Future<Output = &'static str>`
   |
   = help: method `poll` found on `Pin<&mut impl Future<Output = &'static str>>`, see documentation for `std::pin::Pin`
   = help: self type must be pinned to call `Future::poll`, see https://rust-lang.github.io/async-book/part-reference/pinning.html
help: consider pinning the expression
```

Only `Pin<&mut Future>` has the `poll` method. **`Pin`** is a wrapper over a pointer with a promise: the value behind it will not move until it is destroyed.

```rust
use std::future::Future;
use std::pin::pin;
use std::task::{Context, Poll, Waker};

async fn brew() -> &'static str {
    let cup = [1, 2, 3];
    let last = &cup[2]; // a reference into the future itself
    tokio::task::yield_now().await;
    if *last == 3 { "tea" } else { "broken cup" }
}

#[tokio::main]
async fn main() {
    let mut future = pin!(brew()); // on the stack
    let mut context = Context::from_waker(Waker::noop());
    let mut polls = 0;
    let drink = loop {
        polls += 1;
        if let Poll::Ready(drink) = future.as_mut().poll(&mut context) {
            break drink;
        }
    };
    println!("{drink} after {polls} polls");

    let boxed = Box::pin(brew()); // on the heap: can be stored and returned
    let mut queue = vec![boxed, Box::pin(brew())];
    println!("{} {}", queue.pop().unwrap().await, queue.pop().unwrap().await);
}
```

```text
tea after 2 polls
tea tea
```

Walkthrough:

- `pin!` puts the future on the stack and gives a pinned reference. The future itself is now unreachable, and there is nothing to move it with.
- `as_mut()` lends the `Pin` for one call so as not to give it away for good.
- `Box::pin` pins on the heap. Such a pointer is stored in a vector and returned: the `Box` moves, not the future.

An attempt to take the value out does not build:

```rust
use std::pin::pin;

async fn brew() -> u8 {
    1
}

#[tokio::main]
async fn main() {
    let future = pin!(brew());
    let plain = *future;
    plain.await;
}
```

```text
error[E0507]: cannot move out of dereference of `Pin<&mut impl Future<Output = u8>>`
  --> src/main.rs:10:17
   |
10 |     let plain = *future;
   |                 ^^^^^^^ move occurs because value has type `impl Future<Output = u8>`, which does not implement the `Copy` trait
   |
help: consider removing the dereference here
   |
10 -     let plain = *future;
10 +     let plain = future;
   |
```

## Types that do not care

```rust
use std::marker::PhantomPinned;

fn needs_unpin<T: Unpin>(_: &T) -> &'static str {
    "Unpin"
}

fn main() {
    println!("number: {}", needs_unpin(&5));
    println!("Vec: {}", needs_unpin(&vec![1]));
    println!("Box of a future: {}", needs_unpin(&Box::pin(async { 1 })));
    let _never_unpin = PhantomPinned;
}
```

```text
number: Unpin
Vec: Unpin
Box of a future: Unpin
```

**`Unpin`** means "I may be moved even when pinned". Almost everything has it, and `Pin` over such types forbids nothing. `async` blocks and functions do not have it. `Pin<Box<…>>` is `Unpin` again: it is just a pointer.

## When to use

| Criterion | `.await` | `pin!` | `Box::pin` |
|---|---|---|---|
| who pins | the compiler | you, on the stack | you, on the heap |
| memory allocation | no | no | yes |
| returning from a function, storing | — | no | yes |
| different types together | no | no | yes, `Pin<Box<dyn Future>>` |

In C# and JavaScript the question does not arise: the state of an asynchronous function lies on the heap, and the garbage collector corrects the references. Rust pays with complexity for having no mandatory allocation.

## Try it yourself

<details>
<summary>Remove the reference `last` from `brew`. Does `pin!` become unnecessary?</summary>


No: the compiler does not tell such cases apart and gives `Unpin` to no `async` block.


</details>

<details>
<summary>Replace `pin!(brew())` with `Box::pin(brew())`. What else has to change?</summary>


Nothing: `Pin<Box<T>>` has `as_mut()` too.


</details>

## Beginner mistakes

- ❌ `Box::pin` for every `await` → ✅ the compiler pins by itself.
- ❌ "`Pin` fixes the memory" → ✅ it only forbids safe code to move the value.
- ❌ `unsafe` for the sake of `get_unchecked_mut` → ✅ `pin-project-lite`.

## Summary

- A future may refer to itself.
- After the first poll it must not be moved.
- `Pin` turns this rule into a type.
- `Unpin` lifts the restriction for ordinary types.

**Next:** how to find a stuck task and a bottleneck: [module 11](../11-diagnostics/overview.en.md).

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [unsafe and FFI (Rust)](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Lifetimes (Rust)](../../../rust/modules/09-lifetimes/overview.en.md)

## Sources

- [std::pin](https://doc.rust-lang.org/std/pin/index.html)
- [Async book: pinning](https://rust-lang.github.io/async-book/04_pinning/01_chapter.html)
