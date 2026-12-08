---
title: "18 · Unsafe и FFI: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 18-unsafe-and-ffi
part: 3
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 18 · Unsafe и FFI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## MaybeUninit и инвариант

```rust
use std::mem::MaybeUninit;

struct Stack<const N: usize> {
    items: [MaybeUninit<String>; N],
    len: usize, // invariant: items[..len] are initialized, the rest are not
}

impl<const N: usize> Stack<N> {
    fn new() -> Self {
        Stack {
            items: [const { MaybeUninit::uninit() }; N],
            len: 0,
        }
    }

    fn push(&mut self, value: String) -> Result<(), String> {
        if self.len == N {
            return Err(value);
        }
        self.items[self.len].write(value);
        self.len += 1;
        Ok(())
    }

    fn pop(&mut self) -> Option<String> {
        self.len = self.len.checked_sub(1)?;
        // SAFETY: the slot at the old top was initialized and is now out of range.
        Some(unsafe { self.items[self.len].assume_init_read() })
    }
}

impl<const N: usize> Drop for Stack<N> {
    fn drop(&mut self) {
        while self.pop().is_some() {} // MaybeUninit never drops on its own
    }
}

fn main() {
    let mut stack: Stack<2> = Stack::new();
    println!("{:?}", stack.push("a".into()));
    println!("{:?}", stack.push("b".into()));
    println!("{:?}", stack.push("c".into()));
    println!("{:?}", stack.pop());
}
```

```text
Ok(())
Ok(())
Err("c")
Some("b")
```

Корректность `unsafe` здесь зависит от всего модуля: любой код, меняющий `len`, может её нарушить. Поэтому поля держат приватными.

## Представление в памяти

```rust
#[repr(C)]
union Word {
    number: u32,
    bytes: [u8; 4],
}

#[repr(C)]
struct Header {
    kind: u8,
    length: u32,
    flag: u8,
}

fn main() {
    let word = Word {
        number: 0x0102_0304,
    };
    // SAFETY: every bit pattern is a valid [u8; 4].
    println!("{:?}", unsafe { word.bytes }); // depends on the byte order

    // Safe functions cover most uses of `transmute`.
    println!("{:?}", 0x0102_0304u32.to_be_bytes());
    println!("{:#010x}", 1.5f32.to_bits());
    println!("{}", u32::from_le_bytes([1, 0, 0, 0]));

    println!("repr(C): {} bytes", size_of::<Header>());
}
```

```text
[4, 3, 2, 1]
[1, 2, 3, 4]
0x3fc00000
1
repr(C): 12 bytes
```

Порядок полей обычной (`repr(Rust)`) структуры не определён; для FFI нужен `repr(C)`.

## static mut

```rust
static mut TOTAL: u32 = 0;

fn main() {
    // SAFETY: only this thread exists.
    unsafe {
        TOTAL += 1;
        println!("{TOTAL}");
    }
}
```

```text
error: creating a shared reference to mutable static
 --> main.rs:7:20
  |
7 |         println!("{TOTAL}");
  |                    ^^^^^ shared reference to mutable static
  |
  = note: shared references to mutable statics are dangerous; it's undefined behavior if the static is mutated or if a mutable reference is created for it while the shared reference lives
  = help: use a type that relies on "interior mutability" instead; to read more on this, visit <https://doc.rust-lang.org/reference/interior-mutability.html>
  = note: for more information, see <https://doc.rust-lang.org/edition-guide/rust-2024/static-mut-references.html>
  = note: `#[deny(static_mut_refs)]` (part of `#[deny(rust_2024_compatibility)]`) on by default
```

Формат `{TOTAL}` берёт ссылку, а на этом компиляторе ссылка на `static mut` отклоняется по умолчанию (lint `static_mut_refs`). Почти всегда лучше атомик, `Mutex` или `OnceLock`:

```rust
use std::sync::atomic::{AtomicU32, Ordering};

static TOTAL: AtomicU32 = AtomicU32::new(0);

fn main() {
    TOTAL.fetch_add(1, Ordering::Relaxed);
    println!("{}", TOTAL.load(Ordering::Relaxed));
}
```

```text
1
```

## unsafe impl и NonNull

```rust
use std::ptr::NonNull;
use std::thread;

struct Owned(NonNull<i32>); // a hand-written Box<i32>

// SAFETY: `Owned` is the only owner of the allocation, like Box<i32>.
unsafe impl Send for Owned {}

impl Owned {
    fn new(value: i32) -> Self {
        Owned(NonNull::from(Box::leak(Box::new(value))))
    }

    fn get(&self) -> i32 {
        // SAFETY: the allocation lives until drop.
        unsafe { *self.0.as_ref() }
    }
}

impl Drop for Owned {
    fn drop(&mut self) {
        // SAFETY: created from a Box in `new` and freed only here.
        drop(unsafe { Box::from_raw(self.0.as_ptr()) });
    }
}

fn main() {
    let value = Owned::new(5);
    let result = thread::spawn(move || value.get()).join().unwrap();
    println!("{result} {}", size_of::<Option<Owned>>());
}
```

```text
5 8
```

## Изменения edition 2024

```rust
unsafe fn read(pointer: *const u8) -> u8 {
    *pointer // edition 2024 wants an explicit unsafe block here
}

fn main() {
    let byte = 7;
    // SAFETY: the pointer refers to a live byte.
    println!("{}", unsafe { read(&byte) });
}
```

```text
warning[E0133]: dereference of raw pointer is unsafe and requires unsafe block
 --> main.rs:2:5
  |
2 |     *pointer // edition 2024 wants an explicit unsafe block here
  |     ^^^^^^^^ dereference of raw pointer
  |
  = note: raw pointers may be null, dangling or unaligned; they can violate aliasing rules and cause data races: all of these are undefined behavior
note: an unsafe function restricts its caller, but its body is safe by default
 --> main.rs:1:1
  |
1 | unsafe fn read(pointer: *const u8) -> u8 {
  | ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  = note: for more information, see <https://doc.rust-lang.org/edition-guide/rust-2024/unsafe-op-in-unsafe-fn.html>
  = note: `#[warn(unsafe_op_in_unsafe_fn)]` (part of `#[warn(rust_2024_compatibility)]`) on by default

warning: 1 warning emitted

For more information about this error, try `rustc --explain E0133`.
7
```

Кроме того, блоки `extern` пишутся `unsafe extern`, атрибуты `no_mangle`, `export_name`, `link_section` — как `#[unsafe(…)]`, а `std::env::set_var` стал `unsafe`.

## Неопределённое поведение

Примеры неопределённого поведения из Reference:

- разыменование висячего или невыровненного указателя;
- нарушение правил псевдонимов: изменение данных, на которые есть `&T` (вне `UnsafeCell`), или два активных `&mut`;
- создание недопустимого значения: `bool`, равный 3, неинициализированное целое, нулевая ссылка;
- гонка данных;
- выход за границы через `get_unchecked` или арифметику указателей;
- вызов функции с неверным ABI или сигнатурой.

Тесты, прошедшие один раз, не доказывают отсутствие UB. Miri (`cargo +nightly miri test`) исполняет программу в интерпретаторе и находит многие нарушения; санитайзеры тоже требуют nightly.

> ⚠️ Проверить: 

## Подвохи

- `CString::new(s)?.as_ptr()` в одном выражении с сохранением указателя даёт висячий указатель: временная строка уже уничтожена.
- `transmute` между типами с неопределённой раскладкой некорректен, даже если размеры совпали.
- `mem::zeroed` для ссылки или `NonZero` — немедленное UB.
- Указатель, полученный из `&T`, нельзя использовать для записи.
- `Vec::set_len` без инициализации элементов нарушает инвариант.
- Объявление `extern` с неверной сигнатурой компилируется и ломается во время выполнения.
- Небезопасный код внутри безопасной функции, не проверяющей аргументы, делает API нездоровым (unsound).

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что безопасно: создать или разыменовать сырой указатель?</summary>

Создать.

→ [основы](basics.ru.md#сырые-указатели)

</details>

<details><summary>2. Отключает ли `unsafe` borrow checker?</summary>

Нет.

→ [основы](basics.ru.md#что-разрешает-unsafe)

</details>

<details><summary>3. Что такое здоровая (sound) обёртка?</summary>

Никаким безопасным вызовом нельзя получить UB.

→ [основы](basics.ru.md#безопасная-обёртка)

</details>

<details><summary>4. Кто отвечает за условия `unsafe fn`?</summary>

Вызывающий.

→ [основы](basics.ru.md#unsafe-fn)

</details>

<details><summary>5. Чем `CString` отличается от `CStr`?</summary>

Владеет против заимствует.

→ [продвинутая](advanced.ru.md#вызов-c)

</details>

<details><summary>6. Кто освобождает память Rust?</summary>

Rust, через свою функцию.

→ [продвинутая](advanced.ru.md#непрозрачный-дескриптор)

</details>

<details><summary>7. Что делает паника на границе `extern "C"`?</summary>

Завершает процесс.

→ [продвинутая](advanced.ru.md#паника-на-границе)

</details>

<details><summary>8. Зачем `Drop` у `Stack`?</summary>

`MaybeUninit` не уничтожает содержимое.

→ [эксперт](expert.ru.md#maybeuninit-и-инвариант)

</details>

<details><summary>9. Зачем `repr(C)`?</summary>

Фиксирует раскладку как в C.

→ [эксперт](expert.ru.md#представление-в-памяти)

</details>

<details><summary>10. Доказывают ли тесты отсутствие UB?</summary>

Нет.

→ [эксперт](expert.ru.md#неопределённое-поведение)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
