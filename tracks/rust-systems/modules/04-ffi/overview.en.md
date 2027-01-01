---
title: "04 · FFI"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 04-ffi
part: 1
levels: [1, 2, 3, 4]
tags: [rust, ffi, c-interop, bindgen, abi]
versions: "Rust 1.101, cc 1, bindgen 0.73"
status: draft
updated: 2027-01-01
---

# 04 · FFI

🌐 [Русский](overview.ru.md) · **English**

> The border with C is a place where the Rust compiler takes your word for it. A good wrapper makes it believe only once.

## In brief

The module calls a C library from Rust, hides it behind a safe type and does the reverse: gives a C program functions written in Rust.

## Key ideas

- FFI (foreign function interface) is calling functions of another language.
- C strings end with a zero: `CString` there, `CStr` back.
- Whoever allocated the memory frees it.
- Declarations are written not by hand but by `bindgen` from a header.
- A panic must not go across the border.

## Minimal example

```rust
use std::ffi::{CStr, CString, c_char, c_int};

unsafe extern "C" {
    safe fn abs(value: c_int) -> c_int; // nothing can go wrong: may be called without unsafe
    fn strlen(text: *const c_char) -> usize; // the caller answers for the pointer
    fn getenv(name: *const c_char) -> *const c_char;
}

fn main() {
    println!("{}", abs(-5));

    let name = CString::new("sencha").expect("no zero bytes inside"); // adds a zero at the end
    // SAFETY: `name` is a live string that ends with a zero.
    println!("{}", unsafe { strlen(name.as_ptr()) });

    // SAFETY: the name ends with a zero; the answer is either null or a string with a zero.
    let home = unsafe {
        let value = getenv(c"HOME_OF_TEA".as_ptr());
        if value.is_null() { None } else { Some(CStr::from_ptr(value).to_string_lossy().into_owned()) }
    };
    println!("{home:?}");
    println!("{:?}", CString::new("sen\0cha").is_err());
}
```

```text
5
6
None
true
```

## When to use it and when not

| Case | Decision |
|---|---|
| there is a Rust library | take it |
| a C library proven for years | FFI and a wrapper |
| run a foreign program once | a [process](../../../rust-cli/modules/07-processes-and-signals/overview.en.md) |
| the OS | `libc`, `rustix`, `windows-sys` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | calling C from Rust, strings, ownership |
| [2. Advanced](advanced.en.md) | bindgen, a safe wrapper, a callback |
| [3. Expert](expert.en.md) | Rust as a library for C, a panic at the border, the ABI, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 04-ffi level 5` |
| 6. Tests | not created yet — `/learn rust-systems 04-ffi level 6` |

## Related materials

- [Safe abstractions](../03-safe-abstractions/overview.en.md)
- [OS interfaces](../08-os-interfaces/overview.en.md)
- [Calling native code from .NET](../../../csharp/modules/20a-interop-and-unsafe/overview.en.md)
- [07 · The component model (Rust Wasm)](../../../rust-wasm/modules/07-component-model/overview.en.md)
