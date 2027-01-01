---
title: "19 · Производительность и память"
lang: ru
track: rust
kind: module
doc: overview
slug: 19-performance-and-memory
part: 3
levels: [1, 2, 3, 4]
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 19 · Производительность и память

🌐 **Русский** · [English](overview.en.md)

> Rust даёт предсказуемую производительность без сборщика мусора, но не делает программу быстрой сам: решают алгоритм, выделения памяти и настройки сборки, а проверяется всё измерением.

## Коротко

Профили, число выделений памяти, раскладка типов и простое измерение проверены запуском на Rust 1.100.1 под Windows x86-64.

## Ключевые идеи

- Измеряют только release-сборку.
- Сначала алгоритм и структура данных, потом микрооптимизации.
- Лишние выделения — частая и легко исправимая потеря.
- Перечисление занимает столько, сколько самый большой вариант.
- `black_box` не даёт оптимизатору выбросить измеряемую работу.

## Минимальный пример

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

fn main() {
    count("push into Vec::new", || {
        let mut v = Vec::new();
        for i in 0..1000u32 {
            v.push(i);
        }
        v
    });
    count("with_capacity", || {
        let mut v = Vec::with_capacity(1000);
        for i in 0..1000u32 {
            v.push(i);
        }
        v
    });
    count("collect a range", || (0..1000u32).collect::<Vec<_>>());
}
```

```text
push into Vec::new: 9
with_capacity: 1
collect a range: 1
```

## Когда использовать и когда нет

| Наблюдение | Что сделать |
|---|---|
| Медленно в `cargo run` | проверить `--release` |
| Много выделений | `with_capacity`, заимствование, переиспользование |
| Большие элементы в коллекции | вынести редкий большой вариант в `Box` |
| Долгая сборка | меньше дженериков и зависимостей, `dev`-настройки |
| Всё в норме по измерениям | ничего не менять |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | профили сборки, выделения памяти |
| [2. Продвинутая теория](advanced.ru.md) | раскладка типов, измерения, настройка сборки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 19-performance-and-memory level 5` |
| 6. Тесты | пока не создан — `/learn rust 19-performance-and-memory level 6` |

## Связанные материалы

- [04 · Коллекции и строки](../../modules/04-collections-and-strings/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [18 · Unsafe и FFI](../../modules/18-unsafe-and-ffi/overview.ru.md)
- [Производительность в C#](../../../csharp/modules/19-performance/overview.ru.md)
- [Производительность в Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Производительность в Python](../../../python/modules/18-performance/overview.ru.md)
- [11 · Диагностика и производительность (Rust async)](../../../rust-async/modules/11-diagnostics/overview.ru.md)
- [12 · Производительность и поставка (Rust web)](../../../rust-web/modules/12-delivery/overview.ru.md)
- [10 · Производительность утилиты (Rust CLI)](../../../rust-cli/modules/10-performance/overview.ru.md)
- [10 · SIMD и производительность (Rust systems)](../../../rust-systems/modules/10-simd-and-performance/overview.ru.md)
