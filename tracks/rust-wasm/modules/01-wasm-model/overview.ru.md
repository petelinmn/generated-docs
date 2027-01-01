---
title: "01 · Модель WebAssembly"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 01-wasm-model
part: 1
levels: [1, 2, 3, 4]
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# 01 · Модель WebAssembly

🌐 **Русский** · [English](overview.en.md)

> WebAssembly — маленький компьютер внутри программы: свой код, своя память и ни одного выхода наружу, кроме тех, что ему дали.

## Коротко

Модуль WebAssembly (WASM) — файл с функциями, который выполняют браузер, Node.js или отдельная среда. Здесь показано, из чего он состоит и как две стороны обмениваются данными.

## Ключевые идеи

- Файл не зависит от процессора и системы.
- Через границу проходят только числа.
- **Линейная память** — массив байтов, который видят обе стороны.
- **Импорты** — всё, что модуль может сделать снаружи.
- Ошибка внутри — **ловушка**: вызов прерван, хозяин цел.

## Минимальный пример

`src/lib.rs`:

```rust
/// The price of a line of the order in kopecks.
#[unsafe(no_mangle)]
pub extern "C" fn total(price: u32, count: u32) -> u32 {
    price * count
}

/// A place in the memory of the module where JavaScript puts the prices.
static mut PRICES: [u32; 100] = [0; 100];

#[unsafe(no_mangle)]
pub extern "C" fn prices() -> *mut u32 {
    &raw mut PRICES as *mut u32
}

#[unsafe(no_mangle)]
pub extern "C" fn sum(count: usize) -> u32 {
    // SAFETY: the module has one thread, and JavaScript does not write during the call.
    let prices = unsafe { &*(&raw const PRICES) };
    prices[..count].iter().sum()
}
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
cp target/wasm32-unknown-unknown/release/price.wasm .
wasm-tools print price.wasm | grep -E "^  \(export"
```

```text
  (export "memory" (memory 0))
  (export "prices" (func $prices))
  (export "sum" (func $sum))
  (export "total" (func $total))
```

## Когда применять и когда нет

| Задача | Подходит ли |
|---|---|
| расчёты, разбор, изображения, шифрование | да |
| один код на сервере и в браузере | да |
| чужие плагины, которым не доверяют | да |
| кнопки и формы на обычной странице | нет: JavaScript проще |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что такое модуль, вызов функции, линейная память |
| [2. Продвинутая теория](advanced.ru.md) | импорты, рост памяти, ловушки, границы типов |
| [3. Экспертная теория](expert.ru.md) | устройство файла, стековая машина, возможности, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 01-wasm-model level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 01-wasm-model level 6` |

## Связанные материалы

- [Первый модуль в браузере](../02-first-module/overview.ru.md)
- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)
- [Граница с другим языком](../../../rust-systems/modules/04-ffi/overview.ru.md)
- [WebAssembly в Blazor](../../../blazor/modules/16-webassembly-in-depth/overview.ru.md)
