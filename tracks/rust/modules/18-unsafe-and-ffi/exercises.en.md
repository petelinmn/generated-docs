---
title: "Exercises: 18 · Unsafe and FFI"
lang: en
track: rust
kind: module
doc: exercises
slug: 18-unsafe-and-ffi
part: 3
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 18 · Unsafe and FFI

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Sum through a pointer

**Task:** write a safe function adding up a slice with pointer arithmetic.

**Expected result:** `10`.

<details><summary>Hint</summary>

`as_ptr().add(i)` with `i < len`.

</details>

<details><summary>Solution</summary>

```rust
fn sum(values: &[i32]) -> i32 {
    let start = values.as_ptr();
    let mut total = 0;
    for index in 0..values.len() {
        // SAFETY: index < len, so the element is inside the slice.
        total += unsafe { *start.add(index) };
    }
    total
}

fn main() {
    println!("{}", sum(&[1, 2, 3, 4]));
}
```

```text
10
```

</details>

## 2. A wrapper over strlen

**Task:** make a safe `c_length(&str)` returning `None` for a string with an interior nul.

**Expected result:** `Some(4) None`.

<details><summary>Hint</summary>

`CString::new(...).ok()?`.

</details>

<details><summary>Solution</summary>

```rust
use std::ffi::{CString, c_char};

unsafe extern "C" {
    fn strlen(text: *const c_char) -> usize;
}

fn c_length(text: &str) -> Option<usize> {
    let owned = CString::new(text).ok()?; // must stay alive during the call
    // SAFETY: nul-terminated and alive.
    Some(unsafe { strlen(owned.as_ptr()) })
}

fn main() {
    println!("{:?} {:?}", c_length("rust"), c_length("a\0b"));
}
```

```text
Some(4) None
```

</details>

## 3. A panic into an error code

**Task:** an exported division function returns `-1` instead of aborting.

**Expected result:** `5 -1`.

<details><summary>Hint</summary>

`checked_div` beats `catch_unwind`.

</details>

<details><summary>Solution</summary>

```rust
#[unsafe(no_mangle)]
pub extern "C" fn divide(a: i32, b: i32) -> i32 {
    a.checked_div(b).unwrap_or(-1) // never panics, so nothing can cross the boundary
}

fn main() {
    println!("{} {}", divide(10, 2), divide(1, 0));
}
```

```text
5 -1
```

</details>
