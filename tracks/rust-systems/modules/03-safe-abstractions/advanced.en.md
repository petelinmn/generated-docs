---
title: "03 · Safe abstractions: advanced"
lang: en
track: rust-systems
kind: module
doc: advanced
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 03 · Safe abstractions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## A panic in the middle of work

An invariant is broken temporarily: a value was taken, the new one is not put yet. If **foreign** code is called at this moment, it may panic:

```rust
use std::ptr;

/// Applies a function to every element in place. WRONG.
fn map_in_place<T>(values: &mut [T], change: impl Fn(T) -> T) {
    for value in values {
        unsafe {
            let old = ptr::read(value);
            ptr::write(value, change(old)); // if `change` panics, `old` is dropped here and by the owner
        }
    }
}

fn main() {
    std::panic::set_hook(Box::new(|_| ())); // do not print the message of the panic
    let result = std::panic::catch_unwind(|| {
        let mut names = vec![String::from("sencha")];
        map_in_place(&mut names, |_| panic!("no such tea"));
    });
    println!("{}", result.is_err());
}
```

```text
error: Undefined Behavior: constructing invalid value of type &mut [u8]: encountered a dangling reference (use-after-free)
   --> /rustc/…/library/core/src/ptr/mod.rs:848:24
    |
848 |     unsafe { drop_glue(&mut *to_drop) }
    |                        ^^^^^^^^^^^^^ Undefined Behavior occurred here
```

`change` destroyed the string, the panic unwound the stack, and the `Vec` destroyed it once more. Foreign code is closures, `Clone`, `Ord`, `Drop` and `Deref` of a generic type.

The technique: consider that there are no elements while working.

```rust
use std::ptr;

/// Applies a function to every element in place.
fn map_in_place<T>(values: &mut Vec<T>, change: impl Fn(T) -> T) {
    let len = values.len();
    // SAFETY: 0 is not more than the capacity. While we work, the vector considers itself empty:
    // in case of a panic the remaining elements leak, but nothing is dropped twice.
    unsafe { values.set_len(0) };
    let start = values.as_mut_ptr();
    for i in 0..len {
        // SAFETY: i < len, every element is read once and written back.
        unsafe { ptr::write(start.add(i), change(ptr::read(start.add(i)))) };
    }
    // SAFETY: all len elements are written again.
    unsafe { values.set_len(len) };
}

fn main() {
    let mut names = vec![String::from("sencha"), String::from("puer")];
    map_in_place(&mut names, |name| name + " 100 g");
    println!("{names:?}");

    std::panic::set_hook(Box::new(|_| ()));
    let result = std::panic::catch_unwind(move || map_in_place(&mut names, |_| panic!("no such tea")));
    println!("the panic did no harm: {}", result.is_err());
}
```

```text
["sencha 100 g", "puer 100 g"]
the panic did no harm: true
```

With a panic the string leaked, but nothing broke. This is called leak amplification. If a leak is unacceptable, a guard is made: a type whose `Drop` restores order. `Vec::retain` and `drain` are built so.

## Threads

A raw pointer is neither `Send` nor `Sync`, and your type is not either:

```rust
use std::ptr::NonNull;

struct Owner {
    value: NonNull<u64>, // allocated by us and used only by us
}

fn main() {
    let owner = Owner { value: Box::into_non_null(Box::new(5)) };
    std::thread::spawn(move || {
        let owner = owner;
        println!("{}", unsafe { *owner.value.as_ptr() });
    });
}
```

```text
error[E0277]: `NonNull<u64>` cannot be sent between threads safely
  --> src/main.rs:9:24
   |
 9 |       std::thread::spawn(move || {
   |       ------------------ ^------
   |       |                  |
   |  _____|__________________within this `{closure@src/main.rs:9:24: 9:31}`
   | |     |
   | |     required by a bound introduced by this call
10 | |         let owner = owner;
11 | |         println!("{}", unsafe { *owner.value.as_ptr() });
12 | |     });
   | |_____^ `NonNull<u64>` cannot be sent between threads safely
   |
   = help: within `{closure@src/main.rs:9:24: 9:31}`, the trait `Send` is not implemented for `NonNull<u64>`
```

The compiler does not know who else holds this address. If you are the only owner, say so:

```rust
use std::ptr::NonNull;

struct Owner<T> {
    value: NonNull<T>,
}

// SAFETY: Owner<T> is the only owner of the value, like Box<T>.
unsafe impl<T: Send> Send for Owner<T> {}
// SAFETY: &Owner<T> gives only &T.
unsafe impl<T: Sync> Sync for Owner<T> {}

impl<T> Owner<T> {
    fn new(value: T) -> Self {
        Self { value: Box::into_non_null(Box::new(value)) }
    }
    fn get(&self) -> &T {
        // SAFETY: the value lives until drop, and there is no way to change it.
        unsafe { self.value.as_ref() }
    }
}

impl<T> Drop for Owner<T> {
    fn drop(&mut self) {
        // SAFETY: the pointer came from a Box, and drop is called once.
        drop(unsafe { Box::from_non_null(self.value) });
    }
}

fn main() {
    let price = Owner::new(450);
    std::thread::spawn(move || println!("in another thread: {}", price.get())).join().unwrap();
}
```

```text
in another thread: 450
```

The conditions `T: Send` are required. Without them an `Owner<Rc<…>>` would go to another thread and break the counter with safe code.

| Your type is like | `Send` if | `Sync` if |
|---|---|---|
| `Box<T>`, `Vec<T>` | `T: Send` | `T: Sync` |
| `Arc<T>` | `T: Send + Sync` | `T: Send + Sync` |
| `Cell<T>` | `T: Send` | never |
| `Mutex<T>` | `T: Send` | `T: Send` |

## An iterator and PhantomData

```rust
use std::{marker::PhantomData, ptr::NonNull};

/// An iterator over a slice, as slice::Iter.
struct Iter<'a, T> {
    next: NonNull<T>,
    left: usize,
    borrow: PhantomData<&'a T>, // "as if it held a reference": the slice stays borrowed
}

impl<'a, T> Iter<'a, T> {
    fn new(values: &'a [T]) -> Self {
        Self { next: NonNull::from(values).cast(), left: values.len(), borrow: PhantomData }
    }
}

impl<'a, T> Iterator for Iter<'a, T> {
    type Item = &'a T;
    fn next(&mut self) -> Option<&'a T> {
        if self.left == 0 {
            return None;
        }
        self.left -= 1;
        // SAFETY: there was at least one element left; the slice is borrowed for 'a.
        unsafe {
            let item = self.next.as_ref();
            self.next = self.next.add(1);
            Some(item)
        }
    }
}

fn main() {
    let prices = vec![450, 900, 1200];
    println!("{}", Iter::new(&prices).sum::<i32>());
    println!("the marker takes {} bytes", size_of::<PhantomData<&u8>>());
}
```

```text
2550
the marker takes 0 bytes
```

The structure has no reference, and without `PhantomData` the compiler does not understand that the slice is taken. With it, it does:

```rust
use std::{marker::PhantomData, ptr::NonNull};

struct Iter<'a, T> {
    next: NonNull<T>,
    borrow: PhantomData<&'a T>,
}

fn iter<'a, T>(values: &'a [T]) -> Iter<'a, T> {
    Iter { next: NonNull::from(values).cast(), borrow: PhantomData }
}

fn main() {
    let mut prices = vec![450, 900];
    let it = iter(&prices);
    prices.push(1200); // may move the elements to another place
    println!("{}", unsafe { it.next.as_ref() });
}
```

```text
error[E0502]: cannot borrow `prices` as mutable because it is also borrowed as immutable
  --> src/main.rs:15:5
   |
14 |     let it = iter(&prices);
   |                   ------- immutable borrow occurs here
15 |     prices.push(1200); // may move the elements to another place
   |     ^^^^^^^^^^^^^^^^^ mutable borrow occurs here
16 |     println!("{}", unsafe { it.next.as_ref() });
   |                             ------- immutable borrow later used here
```

`PhantomData` weighs nothing, it only says: "consider that I contain this".

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `unsafe impl<T> Send` without conditions | races from safe code | `T: Send` |
| calling a closure with a broken invariant | UB on a panic | put things in order first |
| trusting the length of an `ExactSizeIterator` | it is safe and may lie | check when writing |
| `&mut self` is missing where things change | two writers | changing functions take `&mut self` |
| a lifetime out of thin air | a dangling reference | tie it to `&self` |

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Allocators](../07-allocators/overview.en.md)
- [Concurrency in Rust](../../../rust/modules/12-concurrency/overview.en.md)

## Sources

- [Rustonomicon: Exception safety](https://doc.rust-lang.org/nomicon/exception-safety.html)
- [Rustonomicon: Send and Sync](https://doc.rust-lang.org/nomicon/send-and-sync.html)
- [std::marker::PhantomData](https://doc.rust-lang.org/std/marker/struct.PhantomData.html)
