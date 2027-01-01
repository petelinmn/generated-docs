---
title: "04 · FFI: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 04-ffi
part: 1
tags: [rust, ffi, c-interop, bindgen, abi]
versions: "Rust 1.101, cc 1, bindgen 0.73"
status: draft
updated: 2027-01-01
---

# 04 · FFI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Rust as a library for C

The reverse task: an old C program needs a price calculation in Rust.

```toml
[package]
name = "price"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"] # a library for other languages; "staticlib" gives a .a file
```

```rust
use std::{
    ffi::{CStr, CString, c_char, c_int},
    panic::catch_unwind,
    ptr,
};

/// Writes the price with a discount to `out`. Returns 0, 1 for bad arguments, 2 for a panic inside.
///
/// # Safety
/// `out` must be null or point to a place for one uint64_t.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn price_discount(price: u64, percent: u64, out: *mut u64) -> c_int {
    if out.is_null() || percent > 100 {
        return 1;
    }
    let Ok(result) = catch_unwind(|| price - price.checked_mul(percent).expect("too big") / 100) else {
        return 2;
    };
    // SAFETY: not null, and the caller promised that the place is valid.
    unsafe { out.write(result) };
    0
}

/// Returns a new string; give it back to `price_free`.
#[unsafe(no_mangle)]
pub extern "C" fn price_text(price: u64) -> *mut c_char {
    CString::new(format!("{} rubles", price / 100)).map_or(ptr::null_mut(), CString::into_raw)
}

/// # Safety
/// `text` must be null or come from `price_text` and not be freed yet.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn price_free(text: *mut c_char) {
    if !text.is_null() {
        // SAFETY: promised by the caller.
        drop(unsafe { CString::from_raw(text) });
    }
}

/// # Safety
/// `text` must be a string that ends with a zero.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn price_parse(text: *const c_char) -> i64 {
    // SAFETY: promised by the caller.
    let text = unsafe { CStr::from_ptr(text) };
    text.to_str().ok().and_then(|t| t.trim().parse().ok()).unwrap_or(-1)
}
```

```c
#include <stdint.h>
#include <stdio.h>

int price_discount(uint64_t price, uint64_t percent, uint64_t *out);
char *price_text(uint64_t price);
void price_free(char *text);
int64_t price_parse(const char *text);

int main(void) {
    uint64_t price = 0;
    int code = price_discount(90000, 10, &price);
    printf("%d %llu\n", code, (unsigned long long)price);

    char *text = price_text(price);
    puts(text);
    price_free(text); /* not free(): another allocator */

    printf("%d %d\n", price_discount(1, 200, &price), price_discount(UINT64_MAX, 50, &price));
    printf("%lld %lld\n", (long long)price_parse(" 450 "), (long long)price_parse("tea"));
}
```

```bash
cargo build -q
clang main.c -Ltarget/debug -lprice -o target/debug/app
./target/debug/app
```

```text
thread '<unnamed>' (45240) panicked at src\lib.rs:16:73:
too big
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
0 81000
810 rubles
1 2
450 -1
```

In Linux name the folder of the library before the start: `LD_LIBRARY_PATH=target/debug`.

- `#[unsafe(no_mangle)]` leaves the name as it is. It is `unsafe` because two identical names in a program break it without warnings.
- The result is written through a pointer, and a code is returned: C has no `Result`.
- The overflow caused a panic, `catch_unwind` turned it into code 2. The message of the panic stayed in stderr.
- `price_free` frees the string.

`cbindgen` generates a header. For Python PyO3 is handier, for Node napi-rs, for several languages at once UniFFI.

## The ABI

An **ABI** is an agreement about a call: in which registers the arguments are, who cleans the stack. That of `extern "Rust"` is not promised and changes. So two libraries built by different versions of Rust talk only through `extern "C"` and `repr(C)` types.

| ABI | A panic |
|---|---|
| `"C"` | the process stops |
| `"C-unwind"` | goes further: when there is Rust or C++ exceptions on the other side |
| `"system"` | as `"C"`, in 32-bit Windows `stdcall` |

## A dangling string

The best known mistake of FFI:

```rust
use std::ffi::{CString, c_char};

fn length(text: *const c_char) -> usize { // like a function of C
    let mut len = 0;
    while unsafe { *text.add(len) } != 0 {
        len += 1;
    }
    len
}

fn main() {
    let name = CString::new("sencha").unwrap().as_ptr(); // the string dies right here
    println!("{}", length(name));
}
```

```text
error: Undefined Behavior: memory access failed: alloc1 has been freed, so this pointer is dangling
  --> src/main.rs:5:20
   |
 5 |     while unsafe { *text.add(len) } != 0 {
   |                    ^^^^^^^^^^^^^^ Undefined Behavior occurred here
help: alloc1 was allocated here:
  --> src/main.rs:12:16
   |
12 |     let name = CString::new("sencha").unwrap().as_ptr(); // the string dies right here
   |                ^^^^^^^^^^^^^^^^^^^^^^
help: alloc1 was deallocated here:
  --> src/main.rs:12:56
   |
12 |     let name = CString::new("sencha").unwrap().as_ptr(); // the string dies right here
   |                                                        ^
```

`CString` is a temporary value, it dies at the end of the line. New versions have a warning `dangling_pointers_from_temporaries`, but only if it sees the whole path.

## An opaque type

`TeaStore` in the wrapper is `repr(C)` with an empty array and a marker. It cannot be created and is not `Send`, `Sync` or `Unpin`. `enum TeaStore {}` does not fit here: a reference to an impossible value is UB. `*mut c_void` would do, but it becomes easy to confuse two different pointers.

## Gotchas

- **`errno`** is read right after the call: `io::Error::last_os_error()`. Any `println!` in between may change it.
- **Functions with a variable number of arguments** (`printf`) can be called, but an `f32` has to be converted to `f64`, and nobody checks the types.
- **`longjmp` across Rust frames** with destructors is UB.
- **Static data in C** make a "safe" library unsafe for threads.
- **Miri does not run C** in the usual setup: wrappers are checked with AddressSanitizer (`-Zsanitizer=address`) and Valgrind.

## Interview questions

<details>
<summary>What does a block `unsafe extern "C"` promise?</summary>


That functions with such types exist. The compiler cannot check it.


</details>

<details>
<summary>How does `CString` differ from `CStr`?</summary>


The first owns, the second borrows, like `String` and `str`.


</details>

<details>
<summary>May memory from `malloc` be freed through a `Box`?</summary>


No: it is another allocator.


</details>

<details>
<summary>How to pass a closure to C?</summary>


An adapter function and a pointer to the closure in `context`.


</details>

<details>
<summary>What happens on a panic in an `extern "C" fn`?</summary>


The process stops.


</details>

<details>
<summary>Why `#[unsafe(no_mangle)]`?</summary>


For C to find the function by its name.


</details>

<details>
<summary>Why is an enum from C taken as a number?</summary>


An unknown value is UB for a Rust enum.


</details>

<details>
<summary>What is a `-sys` crate?</summary>


Bare declarations and the build of a C library, without a wrapper.


</details>

<details>
<summary>Which types may be passed?</summary>


Those with a promised layout: numbers, pointers, `repr(C)`.


</details>

<details>
<summary>Who owns a pointer?</summary>


The one named by the documentation; in Rust this is fixed by a type with `Drop`.


</details>

## Code review checklist

- Declarations are generated and not written.
- The owner of every pointer is named.
- `NULL` and error codes are checked.
- No raw pointer goes outside.
- A panic is caught in functions for C.
- `Send` and `Sync` agree with the documentation of the library.

## Related materials

- [Safe abstractions](../03-safe-abstractions/overview.en.md)
- [OS interfaces](../08-os-interfaces/overview.en.md)
- [Calling native code from .NET](../../../csharp/modules/20a-interop-and-unsafe/overview.en.md)

## Sources

- [Rust Reference: ABI](https://doc.rust-lang.org/reference/items/functions.html#extern-function-qualifier)
- [cbindgen](https://github.com/mozilla/cbindgen)
- [std::panic::catch_unwind](https://doc.rust-lang.org/std/panic/fn.catch_unwind.html)
