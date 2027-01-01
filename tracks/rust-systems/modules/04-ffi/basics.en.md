---
title: "04 · FFI: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 04-ffi
part: 1
tags: [rust, ffi, c-interop, bindgen, abi]
versions: "Rust 1.101, cc 1, bindgen 0.73"
status: draft
updated: 2027-01-01
---

# 04 · FFI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [safe abstractions](../03-safe-abstractions/overview.en.md), [calling C: a first look](../../../rust/modules/18-unsafe-and-ffi/overview.en.md) · **Time:** ~55 min

## What this module is about

The shop has a warehouse library in C: it is fifteen years old, almost no mistakes are left in it, and nobody will let it be rewritten. The new service is written in Rust. By the end of the module the reader can:

- declare and call a C function;
- pass a string and get a result;
- not confuse who frees the memory.

## Model: customs

Two countries with different rules. In Rust every thing has an owner and papers (types, lifetimes). In C there are only things. At the border there is customs, your **wrapper**: it checks everything that comes in and draws up the papers. Only what is understood there goes abroad.

| Rust | C |
|---|---|
| `c_int`, `i32` | `int`, `int32_t` |
| `usize` | `size_t` |
| `&CStr`, `CString` | `const char *` |
| `*mut T`, `Option<NonNull<T>>` | `T *` |
| `Option<extern "C" fn()>` | a pointer to a function |
| `#[repr(C)] struct` | `struct` |
| `String`, `&str`, `Vec`, slices | **do not pass** |

## Declare and call

The example is in the [overview](overview.en.md):

- `unsafe extern "C"` is a promise: "these functions exist, and the types are right". If you are wrong, the compiler does not notice.
- `safe fn abs` may be called without `unsafe`: nothing breaks with any number.
- `CString::new` adds a zero at the end and refuses if there is a zero inside already.
- `c"…"` is a C string right in the code.
- `CStr::from_ptr` reads up to a zero. The result is copied at once: the pointer from `getenv` is not ours.

## The warehouse library

The project `tea`:

```text
tea/
├── Cargo.toml
├── build.rs          builds the C
├── native/tea.h      the agreement
├── native/tea.c
└── src/main.rs, store.rs
```

The header is the only thing the library promises:

```c
#include <stddef.h>
#include <stdint.h>

typedef struct tea_store tea_store;              /* the contents are hidden */

enum tea_status { TEA_OK = 0, TEA_FULL = 1, TEA_BAD_NAME = 2 };

tea_store *tea_open(size_t limit);               /* NULL if there is no memory */
void tea_close(tea_store *store);                /* the store must not be used after this */
int tea_put(tea_store *store, const char *name, uint32_t count); /* copies the name */
int64_t tea_count(const tea_store *store, const char *name);     /* -1 if there is none */
void tea_each(const tea_store *store,
              void (*visit)(void *context, const char *name, uint32_t count),
              void *context);
```

The comments hold the most important: who owns, what is copied, what returns on an error. C types cannot express this.

The crate `cc` runs the C compiler during a build:

```toml
[package]
name = "tea"
version = "0.1.0"
edition = "2024"

[build-dependencies]
cc = "1"
```

```rust
fn main() {
    cc::Build::new().file("native/tea.c").compile("tea"); // libtea.a, linked automatically
    println!("cargo::rerun-if-changed=native");
}
```

<details>
<summary>native/tea.c</summary>

```c
#include "tea.h"
#include <stdlib.h>
#include <string.h>

typedef struct { char name[32]; uint32_t count; } item;
struct tea_store { size_t limit, len; item *items; };

tea_store *tea_open(size_t limit) {
    tea_store *s = malloc(sizeof *s);
    if (!s) return NULL;
    s->limit = limit; s->len = 0;
    s->items = calloc(limit ? limit : 1, sizeof(item));
    if (!s->items) { free(s); return NULL; }
    return s;
}
void tea_close(tea_store *s) { if (s) { free(s->items); free(s); } }

static item *find(const tea_store *s, const char *name) {
    for (size_t i = 0; i < s->len; i++)
        if (strcmp(s->items[i].name, name) == 0) return &s->items[i];
    return NULL;
}
int tea_put(tea_store *s, const char *name, uint32_t count) {
    size_t n = strlen(name);
    if (n == 0 || n >= sizeof s->items->name) return TEA_BAD_NAME;
    item *it = find(s, name);
    if (!it) {
        if (s->len == s->limit) return TEA_FULL;
        it = &s->items[s->len++];
        memcpy(it->name, name, n + 1);
    }
    it->count = count;
    return TEA_OK;
}
int64_t tea_count(const tea_store *s, const char *name) {
    item *it = find(s, name);
    return it ? (int64_t)it->count : -1;
}
void tea_each(const tea_store *s, void (*visit)(void *, const char *, uint32_t), void *context) {
    for (size_t i = 0; i < s->len; i++) visit(context, s->items[i].name, s->items[i].count);
}
```

</details>

## The wrapper

```rust
use std::{
    ffi::{CStr, CString, c_char, c_int, c_void},
    marker::{PhantomData, PhantomPinned},
    ptr::NonNull,
};

mod sys { // exactly what is written in tea.h
    use super::*;

    #[repr(C)]
    pub struct TeaStore { // an opaque type: only pointers to it exist
        _data: [u8; 0],
        _marker: PhantomData<(*mut u8, PhantomPinned)>,
    }

    pub type Visit = unsafe extern "C" fn(context: *mut c_void, name: *const c_char, count: u32);

    unsafe extern "C" {
        pub safe fn tea_open(limit: usize) -> *mut TeaStore;
        pub fn tea_close(store: *mut TeaStore);
        pub fn tea_put(store: *mut TeaStore, name: *const c_char, count: u32) -> c_int;
        pub fn tea_count(store: *const TeaStore, name: *const c_char) -> i64;
        pub fn tea_each(store: *const TeaStore, visit: Visit, context: *mut c_void);
    }
}

#[derive(Debug, PartialEq)]
pub enum Error {
    NoMemory,
    Full,
    BadName,
    Unknown(c_int),
}

/// Owns the store of the C library. Invariant: the pointer came from tea_open and is not closed.
pub struct Store(NonNull<sys::TeaStore>);

impl Store {
    pub fn open(limit: usize) -> Result<Self, Error> {
        NonNull::new(sys::tea_open(limit)).map(Self).ok_or(Error::NoMemory)
    }

    pub fn put(&mut self, name: &str, count: u32) -> Result<(), Error> {
        let name = CString::new(name).map_err(|_| Error::BadName)?;
        // SAFETY: the store is open; `name` lives until the end of the call, and C copies it.
        match unsafe { sys::tea_put(self.0.as_ptr(), name.as_ptr(), count) } {
            0 => Ok(()),
            1 => Err(Error::Full),
            2 => Err(Error::BadName),
            code => Err(Error::Unknown(code)), // the library may be newer than we are
        }
    }

    pub fn count(&self, name: &str) -> Result<Option<u32>, Error> {
        let name = CString::new(name).map_err(|_| Error::BadName)?;
        // SAFETY: as above; the function only reads.
        let count = unsafe { sys::tea_count(self.0.as_ptr(), name.as_ptr()) };
        Ok(u32::try_from(count).ok())
    }

    pub fn each<F: FnMut(&str, u32)>(&self, mut visit: F) {
        unsafe extern "C" fn call<F: FnMut(&str, u32)>(context: *mut c_void, name: *const c_char, count: u32) {
            // SAFETY: `context` is the closure passed below; C gives a string with a zero at the end.
            let (visit, name) = unsafe { (&mut *context.cast::<F>(), CStr::from_ptr(name)) };
            visit(&name.to_string_lossy(), count);
        }
        // SAFETY: the closure lives until the end of the call, and C does not keep it.
        unsafe { sys::tea_each(self.0.as_ptr(), call::<F>, (&raw mut visit).cast()) }
    }
}

impl Drop for Store {
    fn drop(&mut self) {
        // SAFETY: the store is closed once, and nobody has the pointer after this.
        unsafe { sys::tea_close(self.0.as_ptr()) }
    }
}
```

What customs does:

- `sys` is the bare declarations, not seen outside.
- `Store` owns the pointer: `tea_close` is called exactly once, in `Drop`.
- `&mut self` of `put` and `&self` of `count`: now the compiler watches that nobody reads during a write.
- Codes are turned into `Result`, `-1` into `None`.

## Outside it is ordinary Rust

```rust
mod store;

use store::{Error, Store};

fn main() -> Result<(), Error> {
    let mut store = Store::open(2)?;
    store.put("sencha", 5)?;
    store.put("oolong", 3)?;
    println!("{:?} {:?}", store.count("sencha")?, store.count("puer")?);
    println!("{:?}", store.put("puer", 1));
    println!("{:?}", store.put("sen\0cha", 1));

    let mut total = 0;
    store.each(|name, count| {
        println!("{name}: {count}");
        total += count;
    });
    println!("total: {total}");
    Ok(())
} // tea_close is called here
```

```bash
cargo run -q
```

```text
Some(5) None
Err(Full)
Err(BadName)
sencha: 5
oolong: 3
total: 8
```

There is not a single `unsafe` in `main.rs`.

## Who frees

| Case | Who |
|---|---|
| `tea_open` returned a pointer | `tea_close`, not `free` and not a `Box` |
| `name.as_ptr()` was passed | Rust, after the call |
| C "remembered" the pointer | someone who lives longer has to own it: read the documentation |
| `CString::into_raw` was given away | only `CString::from_raw` |

The allocators of C and Rust are different: freeing someone else's is memory corruption.

## When to use

| | FFI | A separate process | The network |
|---|---|---|---|
| a call costs | nanoseconds | milliseconds | hundreds of microseconds and more |
| a mistake in C | brings you down | brings it down | brings it down |
| the build | a C compiler is needed | no | no |

**Does not fit:** FFI for the sake of one simple function that Rust has.

## Try it yourself

<details>
<summary>Remove `impl Drop`.</summary>


The program prints the same, but the memory of C leaks.


</details>

<details>
<summary>Declare `count` in `tea_put` as `u64`.</summary>


It builds and perhaps works, but it is UB: the types do not match C. This is why declarations are generated.


</details>

## Beginner mistakes

- ❌ `CString::new(x).unwrap().as_ptr()` into a variable → ✅ save the `CString` first.
- ❌ Passing a `&str` → ✅ it has no zero at the end.
- ❌ Not checking for `NULL` → ✅ `NonNull::new`.
- ❌ `unsafe` all over the program → ✅ in one module.

## Summary

- Bare declarations inside, a safe type outside.
- Ownership is stated in the agreement and fixed in `Drop`.
- Strings are converted at the border.

**Next:** why two `&mut` to one place break even code that looks right is in [module 05](../05-aliasing-and-miri/overview.en.md).

## Related materials

- [Safe abstractions](../03-safe-abstractions/overview.en.md)
- [OS interfaces](../08-os-interfaces/overview.en.md)
- [Calling native code from .NET](../../../csharp/modules/20a-interop-and-unsafe/overview.en.md)

## Sources

- [Rustonomicon: FFI](https://doc.rust-lang.org/nomicon/ffi.html)
- [std::ffi](https://doc.rust-lang.org/std/ffi/)
- [cc](https://docs.rs/cc/latest/cc/)
