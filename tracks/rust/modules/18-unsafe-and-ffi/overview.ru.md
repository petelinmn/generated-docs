---
title: "18 · Unsafe и FFI"
lang: ru
track: rust
kind: module
doc: overview
slug: 18-unsafe-and-ffi
part: 3
levels: [1, 2, 3, 4]
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 18 · Unsafe и FFI

🌐 **Русский** · [English](overview.en.md)

> `unsafe` не выключает проверки Rust, а разрешает несколько операций, корректность которых компилятор доказать не может. Доказательство переходит к вам.

## Коротко

Сырые указатели, безопасные обёртки, вызовы C и экспорт функций проверены запуском на Rust 1.100.1 под Windows (MSVC).

## Ключевые идеи

- Блок `unsafe` — обещание, что условия выполнены.
- Безопасная функция обязана быть корректной при любых аргументах.
- Инвариант записывают комментарием `// SAFETY:`.
- Неопределённое поведение — это не «странный результат», а отсутствие гарантий для всей программы.
- Чаще всего нужное уже есть в стандартной библиотеке.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Вызвать библиотеку на C | `unsafe extern`, обёртка поверх |
| Отдать функцию другому языку | `extern "C"`, `#[unsafe(no_mangle)]` |
| Своя структура данных | сначала `std`; затем `unsafe` с тестами и Miri |
| «Быстрее без проверки границ» | сначала измерить |
| Обойти borrow checker | почти всегда не нужно |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | unsafe, сырые указатели, вызов C |
| [2. Продвинутая теория](advanced.ru.md) | инварианты, MaybeUninit, экспорт, неопределённое поведение |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 18-unsafe-and-ffi level 5` |
| 6. Тесты | пока не создан — `/learn rust 18-unsafe-and-ffi level 6` |

## Связанные материалы

- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [12 · Многопоточность](../../modules/12-concurrency/overview.ru.md)
- [Span и Memory](../../../csharp/modules/12a-span-and-memory/overview.ru.md)
- [Рефлексия, unsafe и кодогенерация в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)
- [Производительность и память в Rust](../19-performance-and-memory/overview.ru.md)
- [10 · Pin и самоссылки (Rust async)](../../../rust-async/modules/10-pin-and-self-references/overview.ru.md)
- [04 · FFI (Rust systems)](../../../rust-systems/modules/04-ffi/overview.ru.md)
- [02 · Сырые указатели (Rust systems)](../../../rust-systems/modules/02-raw-pointers/overview.ru.md)
- [02 · Первый модуль в браузере (Rust Wasm)](../../../rust-wasm/modules/02-first-module/overview.ru.md)
- [01 · Программа без операционной системы (Rust embedded)](../../../rust-embedded/modules/01-no-std/overview.ru.md)
