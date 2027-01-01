---
title: "Exercises: 05 · Aliasing and Miri"
lang: en
track: rust-systems
kind: module
doc: exercises
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Exercises: 05 · Aliasing and Miri

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A lazy value

**Task:** write `Lazy`: a function is called at the first `get`, later a reference to the ready value is given. What if the function calls `get` itself?

<details>
<summary>Hint</summary>


Hold no references to the contents while the function runs.


</details>

<details>
<summary>Solution</summary>


```rust
use std::cell::{Cell, UnsafeCell};

/// A value computed once on the first request, like OnceCell.
struct Lazy<T, F> {
    value: UnsafeCell<Option<T>>,
    make: Cell<Option<F>>,
}

impl<T, F: FnOnce() -> T> Lazy<T, F> {
    fn new(make: F) -> Self {
        Self { value: UnsafeCell::new(None), make: Cell::new(Some(make)) }
    }

    fn get(&self) -> &T {
        // SAFETY: a shared look; nobody holds `&mut` now, see below.
        if let Some(value) = unsafe { &*self.value.get() } {
            return value;
        }
        // The function may call `get` again: then `take` returns None, and we panic instead of UB.
        let make = self.make.take().expect("the function needs its own result");
        let value = make(); // code of others runs while we hold no references
        // SAFETY: the value is still None, so nobody has a reference to the inside.
        unsafe { (*self.value.get()).insert(value) }
    }
}

fn main() {
    let price = Lazy::new(|| {
        println!("computing");
        450
    });
    println!("{} {}", price.get(), price.get());
}
```

```text
computing
450 450
```

The ready type is `LazyCell`. For threads it is `LazyLock`.


</details>

## 2. Read a report

**Task:** what is wrong, and how to fix it?

```text
error: Undefined Behavior: attempting a write access using <612> at alloc5[0x8],
       but that tag does not exist in the borrow stack for this location
  |     *p.add(1) = 7;
help: <612> was created by a SharedReadWrite retag at offsets [0x0..0x8]
  |     let p = &mut v[0] as *mut u64;
```

<details>
<summary>Hint</summary>


Compare the offset of the access and the borders at creation.


</details>

<details>
<summary>Solution</summary>

The pointer comes from a reference to element 0: a right to bytes 0–8. The write goes to byte 8, the neighbouring element. The fix: `let p = v.as_mut_ptr();`.

</details>

## 3. Is the wrapper sound

**Task:** judge it.

```rust
pub struct Counter { hits: UnsafeCell<Vec<u32>> }
impl Counter {
    pub fn with<R>(&self, f: impl FnOnce(&mut Vec<u32>) -> R) -> R {
        f(unsafe { &mut *self.hits.get() })
    }
}
```

<details>
<summary>Hint</summary>


What can `f` do?


</details>

<details>
<summary>Solution</summary>

It is not: `c.with(|a| c.with(|b| a.push(b.len() as u32)))` gives two live `&mut` to one `Vec` from safe code.

The fixes: a "busy" mark with a panic (this is `RefCell`); take the `Vec` out with `mem::take` for the time of the call and return it later; or give ready operations instead of a closure.

</details>
