---
title: "Exercises: 04 · FFI"
lang: en
track: rust-systems
kind: module
doc: exercises
slug: 04-ffi
part: 1
tags: [rust, ffi, c-interop, bindgen, abi]
versions: "Rust 1.101, cc 1, bindgen 0.73"
status: draft
updated: 2027-01-01
---

# Exercises: 04 · FFI

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Sorting from C

**Task:** sort a `&mut [i32]` with the function `qsort`, passing a comparison in Rust.

<details>
<summary>Hint</summary>


The type of the comparison: `unsafe extern "C" fn(*const c_void, *const c_void) -> c_int`.


</details>

<details>
<summary>Solution</summary>


```rust
use std::ffi::{c_int, c_void};

unsafe extern "C" {
    fn qsort(
        base: *mut c_void, count: usize, size: usize,
        compare: unsafe extern "C" fn(*const c_void, *const c_void) -> c_int,
    );
}

fn sort(values: &mut [i32]) {
    unsafe extern "C" fn compare(a: *const c_void, b: *const c_void) -> c_int {
        // SAFETY: qsort passes pointers to elements of the array of i32.
        let (a, b) = unsafe { (*a.cast::<i32>(), *b.cast::<i32>()) };
        a.cmp(&b) as c_int // not a - b: it overflows
    }
    // SAFETY: the pointer, the count and the size describe one slice; compare does not panic.
    unsafe { qsort(values.as_mut_ptr().cast(), values.len(), size_of::<i32>(), compare) }
}

fn main() {
    let mut prices = [900, i32::MIN, 450, i32::MAX];
    sort(&mut prices);
    println!("{prices:?}");
}
```

```text
[-2147483648, 450, 900, 2147483647]
```

`a - b` overflows on extreme numbers: a panic inside `extern "C"` stops the process. In life one takes `sort_unstable`: it is faster, the comparison is inlined.


</details>

## 2. Draw up an agreement

**Task:** a C function `char *tea_report(tea_store *s);` returns a report. Which questions to ask before writing a wrapper?

<details>
<summary>Hint</summary>


Ownership, threads, errors, the encoding.


</details>

<details>
<summary>Solution</summary>

1. Who frees the string and with what? Or does it live inside `s` until the next call?
2. What happens on an error: `NULL`, an empty string, `errno`?
3. Does the function change `s`? `&self` or `&mut self` depends on it.
4. May it be called from different threads?
5. What is the encoding?

If the string lives inside `s`, the wrapper is `fn report(&mut self) -> Option<&CStr>`: while the reference is alive, the next call does not compile.

</details>

## 3. Find the mistakes

**Task:** what is wrong?

```rust
unsafe extern "C" { fn save(data: *const u8, len: i32); }

#[unsafe(no_mangle)]
pub extern "C" fn on_event(name: *const c_char) {
    let name = unsafe { CStr::from_ptr(name) }.to_str().unwrap();
    let bytes = name.to_uppercase().as_ptr();
    unsafe { save(bytes, name.len() as i32) };
}
```

<details>
<summary>Hint</summary>


Several places.


</details>

<details>
<summary>Solution</summary>

1. `name` is not checked for `NULL`, and the function is not marked `unsafe` though it trusts the pointer.
2. `unwrap` on non-UTF-8 is a panic in `extern "C"`: the process stops.
3. `to_uppercase()` is a temporary string, `bytes` is dangling.
4. The length is taken from the original string: the capital form of `ß` is `SS`, and the lengths of other strings may differ too. Pass `upper.len()`, converting it to `i32` with `try_from`.

</details>
