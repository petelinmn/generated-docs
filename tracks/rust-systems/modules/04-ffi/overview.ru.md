---
title: "04 · FFI"
lang: ru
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

🌐 **Русский** · [English](overview.en.md)

> Граница с C — место, где компилятор Rust верит вам на слово. Хорошая обёртка делает так, чтобы верить пришлось один раз.

## Коротко

Модуль вызывает из Rust библиотеку на C, прячет её за безопасным типом и делает обратное: даёт программе на C функции, написанные на Rust.

## Ключевые идеи

- FFI (foreign function interface) — вызов функций другого языка.
- Строки C кончаются нулём: `CString` туда, `CStr` обратно.
- Кто выделил память, тот и освобождает.
- Объявления пишут не руками, а `bindgen` по заголовку.
- Паника не должна выйти за границу.

## Минимальный пример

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

## Когда применять и когда нет

| Случай | Решение |
|---|---|
| есть библиотека на Rust | её |
| библиотека C проверена годами | FFI и обёртка |
| один раз запустить чужую программу | [процесс](../../../rust-cli/modules/07-processes-and-signals/overview.ru.md) |
| ОС | `libc`, `rustix`, `windows-sys` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вызвать C из Rust, строки, владение |
| [2. Продвинутая теория](advanced.ru.md) | bindgen, безопасная обёртка, обратный вызов |
| [3. Экспертная теория](expert.ru.md) | Rust как библиотека для C, паника на границе, ABI, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 04-ffi level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 04-ffi level 6` |

## Связанные материалы

- [Безопасные обёртки](../03-safe-abstractions/overview.ru.md)
- [Интерфейсы ОС](../08-os-interfaces/overview.ru.md)
- [Вызов нативного кода из .NET](../../../csharp/modules/20a-interop-and-unsafe/overview.ru.md)
- [07 · Компонентная модель (Rust Wasm)](../../../rust-wasm/modules/07-component-model/overview.ru.md)
