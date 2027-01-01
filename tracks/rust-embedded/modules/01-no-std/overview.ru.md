---
title: "01 · Программа без операционной системы"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 01-no-std
part: 1
levels: [1, 2, 3, 4]
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# 01 · Программа без операционной системы

🌐 **Русский** · [English](overview.en.md)

> Ни файлов, ни потоков, ни `main` в привычном смысле. Включили питание — и процессор выполняет вашу функцию, пока питание не выключат.

## Коротко

Модуль показывает первую программу на Rust для микроконтроллера и запускает её в эмуляторе QEMU, без платы.

## Ключевые идеи

- `#![no_std]` — только `core`, без операционной системы.
- `#![no_main]` и `#[entry]` — точка входа от `cortex-m-rt`.
- `main` возвращает `!`: выходить некуда.
- Обработчик паники пишут или подключают сами.
- Памяти мало, поэтому размеры известны при сборке.

## Минимальный пример

`src/bin/hello.rs`:

```rust
#![no_std] // no operating system: no files, threads and heap
#![no_main] // nobody calls an ordinary `main` here

use core::panic::PanicInfo;
use cortex_m_rt::entry;
use cortex_m as _; // critical sections, which printing needs
use cortex_m_semihosting::{debug, hprintln};

/// Tenths of a degree: the processor has no fractions.
const READINGS: [i32; 4] = [215, 221, 219, 240];

#[entry]
fn main() -> ! {
    let sum: i32 = READINGS.iter().sum();
    let average = sum / READINGS.len() as i32;
    hprintln!("average: {}.{} C", average / 10, average % 10);

    debug::exit(debug::EXIT_SUCCESS); // stops QEMU; a real board goes on
    loop {} // there is nowhere to return
}

#[panic_handler]
fn panic(info: &PanicInfo) -> ! {
    hprintln!("{}", info);
    debug::exit(debug::EXIT_FAILURE);
    loop {}
}
```

```bash
cargo run -q --bin hello
```

```text
average: 22.3 C
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| датчик, реле, батарея, килобайты памяти | Rust без ОС |
| нужны сеть, файлы, экран | Linux на одноплатном компьютере |
| готовая библиотека только на C | C или связка через [FFI](../../../rust-systems/modules/04-ffi/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | no_std, no_main, обработчик паники, запуск в QEMU |
| [2. Продвинутая теория](advanced.ru.md) | данные без кучи, дробные числа, куча при желании |
| [3. Экспертная теория](expert.ru.md) | что происходит до main, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 01-no-std level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 01-no-std level 6` |

## Связанные материалы

- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)
- [unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
