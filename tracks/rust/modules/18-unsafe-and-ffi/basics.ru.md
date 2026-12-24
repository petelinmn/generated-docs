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
updated: 2026-12-24
---

# 18 · Unsafe и FFI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Проверки владения и границ из модулей [02](../02-ownership-and-borrowing/basics.ru.md) и [11](../11-smart-pointers/basics.ru.md) не всеведущи: компилятор не умеет доказать некоторые верные программы, а код на C проверок не имеет вовсе. Блок `unsafe` позволяет взять ответственность на себя. К концу модуля читатель умеет:

- объяснить, что разрешает `unsafe` и что он не отключает;
- работать с сырыми указателями и писать комментарии `// SAFETY:`;
- прятать `unsafe` за безопасной функцией, как `split_at_mut`;
- вызывать функции C через `extern "C"` и `CString`.

## Модель: ручное управление в автомобиле с автопилотом

Безопасный Rust — автопилот: он не даёт совершить опасные действия. `unsafe` — ручной режим для коротких участков, где водитель берёт ответственность на себя. Компилятор по-прежнему проверяет типы и заимствования внутри блока, но не может проверить пять операций: разыменование сырого указателя, вызов `unsafe`-функции, доступ к `static mut`, реализацию `unsafe`-трейта и чтение поля `union`. Задача автора — доказать корректность и **ограничить** `unsafe` маленькой функцией с безопасным интерфейсом: тогда вызывающий код безопасен. **Неопределённое поведение (UB)** — нарушение контракта, при котором компилятор вправе генерировать любой код.

```mermaid
flowchart TD
  S["safe code"] --> W["safe wrapper: checks preconditions"]
  W --> U["unsafe block: small, with // SAFETY:"]
  U --> R["raw pointers / C functions"]
```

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

## Сценарий: вызов библиотеки C через безопасную обёртку

Функции C не знают о проверках Rust, поэтому каждое обращение к ним — `unsafe`. Практика: объявить функции один раз и спрятать контракт за безопасной функцией.

```rust
use std::ffi::{CStr, CString, c_char, c_int};

// Declarations of functions from the C standard library (edition 2024: `unsafe extern`).
unsafe extern "C" {
    fn strlen(s: *const c_char) -> usize;
    fn abs(n: c_int) -> c_int;
}

// A safe wrapper: the unsafe contract is checked once, here.
fn c_length(text: &str) -> Result<usize, std::ffi::NulError> {
    let c_text = CString::new(text)?; // fails if the text contains a NUL byte
    // SAFETY: `c_text` is a valid NUL-terminated string that lives through the call.
    Ok(unsafe { strlen(c_text.as_ptr()) })
}

// A callback C code could call: the C ABI, no name mangling.
#[unsafe(no_mangle)]
pub extern "C" fn double_it(n: c_int) -> c_int {
    n * 2
}

fn main() {
    println!("{:?}", c_length("hello"));
    println!("{}", c_length("a\0b").is_err());
    // SAFETY: `abs` has no preconditions for this argument.
    println!("{}", unsafe { abs(-5) });
    println!("{}", double_it(21));

    let owned = CString::new("round trip").unwrap();
    // SAFETY: the pointer comes from a live CString and is NUL-terminated.
    let back = unsafe { CStr::from_ptr(owned.as_ptr()) };
    println!("{}", back.to_str().unwrap());
}
```

```text
Ok(5)
true
5
42
round trip
```

### Разбор

- `unsafe extern "C"` объявляет функции из C (в редакции 2024 слово `unsafe` обязательно). Вызвать `strlen` или `abs` можно только в блоке `unsafe`.
- `CString::new` добавляет завершающий нулевой байт и отвергает текст с нулём внутри: во втором вызове `c_length("a\0b")` ошибка, строка до C не доходит. Так проверка обязательств переносится в безопасную функцию, и вызывающий код `unsafe` не пишет.
- `#[unsafe(no_mangle)] extern "C"` делает `double_it` доступной для C под своим именем; вызов из Rust обычный.
- `CStr::from_ptr` читает строку C обратно. Комментарий `// SAFETY:` перед каждым блоком объясняет, почему условия выполнены: это принятая практика.
- Если обязательства нарушены, например, разыменован указатель за границей объекта, возникает неопределённое поведение (undefined behavior, UB): программа может упасть, работать с мусором или «работать». Поведение не определено, поэтому показывать вывод такого кода бессмысленно.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| вызвать библиотеку C | `extern "C"` + безопасная обёртка | вызовы `unsafe` по всему коду |
| структура данных, которую не выразить заимствованиями | маленький `unsafe` в модуле | обычные типы и `Rc`/`RefCell` (если хватает) |
| ускорение, проверенное профилированием | `get_unchecked` с доказательством | преждевременная оптимизация |
| получить две непересекающиеся изменяемые части среза | `split_at_mut` из `std` | своя реализация |
| обойти ошибку заимствования «на глаз» | не подходит | переделать структуру данных |

Сравнение с аналогами: В [C#](../../../csharp/modules/12a-span-and-memory/overview.ru.md) аналог — `unsafe`-контекст и указатели, а в [Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md) — пакет `unsafe`. Отличие Rust: `unsafe` — исключение, выделенное в маленький блок с документированным контрактом, а не режим всей программы; остальной код сохраняет гарантии. Платой становится ответственность автора: проверить `unsafe` компилятор не может (помогает инструмент [Miri](https://github.com/rust-lang/miri)). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Какую проверку выполняет `assert!(mid <= len)` в `split_at_mut` и почему без неё блок `unsafe` некорректен?
2. Что случится, если убрать `unsafe` вокруг вызова `strlen`?
3. Почему `c_length("a\0b")` возвращает ошибку, а не передаёт строку в C?

<details>
<summary>Ответы</summary>

1. Она гарантирует, что оба диапазона лежат внутри среза: при `mid > len` вторая часть вышла бы за границу, и `from_raw_parts_mut` вызвал бы UB.
2. Ошибка компиляции `E0133: call to unsafe function is unsafe and requires unsafe block`: компилятор требует явно принять ответственность.
3. `CString::new` отвергает нулевой байт внутри текста: C считал бы строку оконченной на нём, и обрезал бы её молча.

</details>

## Итоги

- `unsafe` разрешает пять операций, но не отключает проверку типов и заимствований.
- Создание сырого указателя безопасно, его разыменование — нет.
- Безопасная обёртка проверяет предусловия и скрывает `unsafe`; каждый блок сопровождается `// SAFETY:`.
- `unsafe fn` документирует обязательства вызывающего в разделе `# Safety`.
- FFI: `unsafe extern "C"`, `CString`/`CStr` и `#[unsafe(no_mangle)]`; нарушение контракта — UB.

**Дальше:** как измерять и ускорять программы, не жертвуя безопасностью, — в [модуле 19](../19-performance-and-memory/basics.ru.md).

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
