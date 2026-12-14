---
title: "18 · Unsafe и FFI: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 18-unsafe-and-ffi
part: 3
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 18 · Unsafe и FFI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Что разрешает `unsafe` и как обернуть это в безопасный код.

## Сырые указатели

`*const T` и `*mut T` не проверяются: они могут быть нулевыми, висячими, пересекаться. Создать их безопасно, разыменовать — нет.

```rust
fn main() {
    let mut value = 10;
    let pointer = &raw mut value; // creating a raw pointer is safe

    // SAFETY: `pointer` comes from a live local that nothing else is borrowing.
    unsafe {
        *pointer += 1;
        println!("{}", *pointer);
    }
    println!("{value} {}", pointer.is_null());
}
```

```text
11
11 false
```

```rust
fn main() {
    let value = 10;
    let pointer = &raw const value;
    println!("{}", *pointer);
}
```

```text
error[E0133]: dereference of raw pointer is unsafe and requires unsafe block
 --> main.rs:4:20
  |
4 |     println!("{}", *pointer);
  |                    ^^^^^^^^ dereference of raw pointer
  |
  = note: raw pointers may be null, dangling or unaligned; they can violate aliasing rules and cause data races: all of these are undefined behavior
```

## Что разрешает unsafe

| Операция | Пример |
|---|---|
| разыменовать сырой указатель | `*pointer` |
| вызвать `unsafe`-функцию | `get_unchecked` |
| обратиться к `static mut` | `TOTAL += 1` |
| реализовать `unsafe`-трейт | `unsafe impl Send` |
| читать поле `union` | `word.bytes` |

Проверки типов и заимствований внутри блока продолжают действовать.

## Безопасная обёртка

Компилятор не понимает, что две половины среза не пересекаются:

```rust
fn main() {
    let mut data = [1, 2, 3, 4];
    let left = &mut data[..2];
    let right = &mut data[2..];
    left[0] += right[0];
}
```

```text
error[E0499]: cannot borrow `data` as mutable more than once at a time
 --> main.rs:4:22
  |
3 |     let left = &mut data[..2];
  |                     ---- first mutable borrow occurs here
4 |     let right = &mut data[2..];
  |                      ^^^^ second mutable borrow occurs here
5 |     left[0] += right[0];
  |     ------- first borrow later used here
  |
  = help: use `.split_at_mut(position)` to obtain two mutable non-overlapping sub-slices
```

Это можно доказать самим:

```rust
// A safe function over unsafe code: the caller cannot misuse it.
fn split_at_mut(values: &mut [i32], mid: usize) -> (&mut [i32], &mut [i32]) {
    let len = values.len();
    let pointer = values.as_mut_ptr();
    assert!(mid <= len); // the check that makes the unsafe block correct

    // SAFETY: both ranges are inside the slice and do not overlap.
    unsafe {
        (
            std::slice::from_raw_parts_mut(pointer, mid),
            std::slice::from_raw_parts_mut(pointer.add(mid), len - mid),
        )
    }
}

fn main() {
    let mut data = [1, 2, 3, 4];
    let (left, right) = split_at_mut(&mut data, 2);
    left[0] += right[0];
    right[1] += left[1];
    println!("{data:?}");
}
```

```text
[4, 2, 3, 6]
```

В `std` такая функция уже есть: `split_at_mut`.

## unsafe fn

```rust
/// Returns the element without a bounds check.
///
/// # Safety
///
/// `index` must be less than `values.len()`.
unsafe fn at(values: &[u32], index: usize) -> u32 {
    debug_assert!(index < values.len());
    // SAFETY: guaranteed by the caller.
    unsafe { *values.get_unchecked(index) }
}

fn main() {
    let values = [5, 6, 7];
    let index = 1;
    if index < values.len() {
        // SAFETY: checked on the line above.
        println!("{}", unsafe { at(&values, index) });
    }
}
```

```text
6
```

Раздел `# Safety` в документации перечисляет обязанности вызывающего.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
