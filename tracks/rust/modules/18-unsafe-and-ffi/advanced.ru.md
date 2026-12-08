---
title: "18 · Unsafe и FFI: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 18-unsafe-and-ffi
part: 3
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 18 · Unsafe и FFI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Вызов C

```rust
use std::ffi::{CString, c_char, c_int};

// The declaration is a promise about the C side that the compiler cannot check.
unsafe extern "C" {
    safe fn abs(value: c_int) -> c_int; // no preconditions
    fn strlen(text: *const c_char) -> usize; // needs a valid C string
}

fn main() {
    println!("{}", abs(-5));

    let text = CString::new("hello").expect("no interior zero bytes");
    // SAFETY: `text` is nul-terminated and outlives the call.
    println!("{}", unsafe { strlen(text.as_ptr()) });

    println!("{}", CString::new("a\0b").is_err());
}
```

```text
5
5
true
```

`std::ffi` даёт типы нужной ширины (`c_int`, `c_char`) и строки с завершающим нулём. `CString` владеет, `CStr` заимствует, `c"…"` — литерал.

## Обратные вызовы

```rust
use std::cmp::Ordering;
use std::ffi::{c_int, c_void};

type Compare = extern "C" fn(*const c_void, *const c_void) -> c_int;

unsafe extern "C" {
    fn qsort(base: *mut c_void, count: usize, size: usize, compare: Compare);
}

extern "C" fn by_value(a: *const c_void, b: *const c_void) -> c_int {
    // SAFETY: qsort passes pointers to elements of the i32 array given below.
    let (a, b) = unsafe { (*a.cast::<i32>(), *b.cast::<i32>()) };
    match a.cmp(&b) {
        Ordering::Less => -1,
        Ordering::Equal => 0,
        Ordering::Greater => 1,
    }
}

fn main() {
    let mut data: [i32; 5] = [3, 1, 5, 2, 4];
    // SAFETY: the pointer, count and element size describe `data` exactly.
    unsafe {
        qsort(
            data.as_mut_ptr().cast(),
            data.len(),
            size_of::<i32>(),
            by_value,
        );
    }
    println!("{data:?}");
}
```

```text
[1, 2, 3, 4, 5]
```

## Экспорт функций

```rust
use std::ffi::{CStr, c_char};

/// # Safety
///
/// `text` must be null or point to a nul-terminated string.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn count_vowels(text: *const c_char) -> i32 {
    if text.is_null() {
        return -1; // errors cross the boundary as codes
    }
    // SAFETY: non-null, and the caller promises a terminated string.
    let text = unsafe { CStr::from_ptr(text) };
    match text.to_str() {
        Ok(s) => s.chars().filter(|c| "aeiou".contains(*c)).count() as i32,
        Err(_) => -2, // not UTF-8
    }
}

fn main() {
    // SAFETY: valid literals and a null pointer are all allowed.
    unsafe {
        println!("{}", count_vowels(c"ownership".as_ptr()));
        println!("{}", count_vowels(std::ptr::null()));
        println!("{}", count_vowels(c"\xff".as_ptr()));
    }
}
```

```text
3
-1
-2
```

Чтобы собрать библиотеку для C, в `Cargo.toml` указывают `crate-type = ["cdylib"]` или `["staticlib"]`.

## Непрозрачный дескриптор

```rust
pub struct Counter {
    hits: u64,
}

impl Drop for Counter {
    fn drop(&mut self) {
        println!("dropped after {} hits", self.hits);
    }
}

pub extern "C" fn counter_new() -> *mut Counter {
    Box::into_raw(Box::new(Counter { hits: 0 })) // ownership leaves Rust
}

/// # Safety: `counter` comes from `counter_new` and is not freed yet.
pub unsafe extern "C" fn counter_hit(counter: *mut Counter) -> u64 {
    // SAFETY: the caller keeps the contract above.
    let counter = unsafe { &mut *counter };
    counter.hits += 1;
    counter.hits
}

/// # Safety: `counter` comes from `counter_new`; call at most once.
pub unsafe extern "C" fn counter_free(counter: *mut Counter) {
    if !counter.is_null() {
        // SAFETY: rebuilds the box that `into_raw` took apart.
        drop(unsafe { Box::from_raw(counter) });
    }
}

fn main() {
    let counter = counter_new();
    // SAFETY: used between creation and a single free.
    unsafe {
        counter_hit(counter);
        println!("{}", counter_hit(counter));
        counter_free(counter);
    }
}
```

```text
2
dropped after 2 hits
```

Кто выделил память, тот и освобождает: C-код не должен вызывать `free` для памяти Rust.

## Паника на границе

Паника, дошедшая до границы `extern "C"`, аварийно завершает процесс. Если раскрутка должна проходить через границу, используют ABI `"C-unwind"`; чтобы превратить панику в код ошибки, оборачивают тело в `std::panic::catch_unwind`.

> ⚠️ Проверить: 

## Генераторы привязок

Для больших интерфейсов объявления не пишут вручную: `bindgen` создаёт Rust-объявления из заголовков C, `cbindgen` — заголовки из Rust, крейт `cc` собирает C-код из `build.rs`.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [12 · Многопоточность](../../modules/12-concurrency/overview.ru.md)
- [Span и Memory](../../../csharp/modules/12a-span-and-memory/overview.ru.md)
- [Рефлексия, unsafe и кодогенерация в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)

## Источники

- [Reference: unsafety](https://doc.rust-lang.org/reference/unsafety.html)
- [Reference: behaviour considered undefined](https://doc.rust-lang.org/reference/behavior-considered-undefined.html)
- [The Rustonomicon: FFI](https://doc.rust-lang.org/nomicon/ffi.html)
- [std::ffi](https://doc.rust-lang.org/std/ffi/)
- [std::mem::MaybeUninit](https://doc.rust-lang.org/std/mem/union.MaybeUninit.html)
- [Edition Guide: unsafe extern](https://doc.rust-lang.org/edition-guide/rust-2024/unsafe-extern.html)
- [Miri](https://github.com/rust-lang/miri)
