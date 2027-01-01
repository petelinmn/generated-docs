---
title: "Exercises: 03 · Safe abstractions"
lang: en
track: rust-systems
kind: module
doc: exercises
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · Safe abstractions

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A queue without the heap

**Task:** write a ring queue of `N` elements over `[MaybeUninit<T>; N]`. On overflow return the value back.

<details>
<summary>Hint</summary>


The invariant: which cells are alive?


</details>

<details>
<summary>Solution</summary>


```rust
use std::mem::MaybeUninit;

/// A queue of at most N elements without the heap.
struct Ring<T, const N: usize> {
    cells: [MaybeUninit<T>; N],
    first: usize,
    len: usize, // invariant: cells first..first+len (in a circle) are initialised
}

impl<T, const N: usize> Ring<T, N> {
    fn new() -> Self {
        Self { cells: [const { MaybeUninit::uninit() }; N], first: 0, len: 0 }
    }

    fn push(&mut self, value: T) -> Result<(), T> {
        if self.len == N {
            return Err(value);
        }
        self.cells[(self.first + self.len) % N].write(value);
        self.len += 1;
        Ok(())
    }

    fn pop(&mut self) -> Option<T> {
        if self.len == 0 {
            return None;
        }
        // SAFETY: the cell is initialised by the invariant and leaves it right now.
        let value = unsafe { self.cells[self.first].assume_init_read() };
        self.first = (self.first + 1) % N;
        self.len -= 1;
        Some(value)
    }
}

impl<T, const N: usize> Drop for Ring<T, N> {
    fn drop(&mut self) {
        while self.pop().is_some() {}
    }
}

fn main() {
    let mut orders = Ring::<String, 2>::new();
    println!("{:?} {:?}", orders.push("1001".into()), orders.push("1002".into()));
    println!("{:?}", orders.push("1003".into()));
    println!("{:?}", orders.pop());
    println!("{:?}", orders.push("1003".into()));
}
```

```text
Ok(()) Ok(())
Err("1003")
Some("1001")
Ok(())
```

`assume_init_read` takes the value without touching the cell. `Drop` is needed: otherwise the remaining strings leak.


</details>

## 2. An iterator by value

**Task:** describe `IntoIter` for `List`: which fields are needed, what `next` does, what `Drop` does if the iterator was abandoned halfway?

<details>
<summary>Hint</summary>


`List` must not destroy the elements itself any more.


</details>

<details>
<summary>Solution</summary>

The fields: `start`, `capacity`, `next: usize`, `len`. Creation: `let list = ManuallyDrop::new(self)`: `Drop` of the list does not run, the fields move to the iterator.

`next`: if `next < len`, read the cell `next` with `read` and increase the counter (first the counter, then give the value away).

`Drop`: destroy `next..len` and return the memory. The invariant: the cells `next..len` are alive.

</details>

## 3. Find the hole

**Task:** why is the type unsound?

```rust
pub struct Bytes { start: *const u8, pub len: usize }

impl Bytes {
    pub fn new(text: &'static str) -> Self {
        Self { start: text.as_ptr(), len: text.len() }
    }
    pub fn get(&self, i: usize) -> Option<u8> {
        (i < self.len).then(|| unsafe { *self.start.add(i) })
    }
}
```

<details>
<summary>Hint</summary>


Write safe code that reads too much.


</details>

<details>
<summary>Solution</summary>

The field `len` is public: `b.len = 1_000_000; b.get(5000)` reads someone else's memory without a single `unsafe`. Make the field private and give a function `len()`.

The `unsafe` block itself is written correctly: the mistake is in the word `pub`.

</details>
