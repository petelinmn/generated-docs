---
title: "02 · Инструменты и память: продвинутая теория"
lang: ru
track: rust-embedded
kind: module
doc: advanced
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 02 · Инструменты и память: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Профили сборки

Одна программа, четыре набора настроек. Число — байты Flash:

```bash

```

```text
debug                        11868
release, opt-level 3         6572
release, opt-level s, lto    4944
release, opt-level z, lto    4908
```

Разница между отладочной и рабочей сборкой — больше чем вдвое. `lto` разрешает компилятору выбросить лишнее из всех crate сразу, `codegen-units = 1` — видеть crate целиком. Между `s` и `z` разница обычно мала: выбирают измерением.

`debug = true` в `release` не стоит ничего: сведения остаются в файле на компьютере, зато [отладчик](../../overview.ru.md#дорожная-карта) показывает строки кода.

## Переполнение стека

Стек растёт вниз, статические данные лежат под ним. Границы между ними нет:

`src/bin/overflow.rs`:

```rust
#![no_std]
#![no_main]

use core::{hint::black_box, sync::atomic::{AtomicU32, Ordering::Relaxed}};
use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

static PRICES: [AtomicU32; 512] = [const { AtomicU32::new(450) }; 512]; // .data, at the beginning of RAM

/// Each call takes about 1 KB of stack.
#[inline(never)]
fn deep(level: u32) -> u32 {
    let buffer = [const { AtomicU32::new(0) }; 250];
    black_box(&buffer)[0].store(level, Relaxed);
    if level == 0 { 0 } else { deep(level - 1) + black_box(&buffer)[1].load(Relaxed) }
}

fn damaged() -> usize { PRICES.iter().filter(|p| p.load(Relaxed) != 450).count() }

#[cortex_m_rt::entry]
fn main() -> ! {
    hprintln!("before: {} wrong prices", damaged());
    black_box(deep(14)); // 15 levels: about 15 KB of 16, and 2 KB belong to the prices
    hprintln!("after: some prices are wrong: {}", damaged() > 0);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin overflow
```

```text
before: 0 wrong prices
after: some prices are wrong: true
```

Программа не упала, не напечатала ошибку, но испортила прайс. Компилятор не может проверить глубину вызовов, а процессор Cortex-M0 не следит за границей. Это опаснее паники: неверные цены обнаружат через неделю.

## flip-link: стек внизу

[flip-link](https://github.com/knurling-rs/flip-link) — обёртка над компоновщиком. Она меняет местами стек и данные: стек получает нижнюю часть RAM и растёт к её началу, за которым памяти нет.

```bash
cargo build -q --release --bin overflow
cargo nm -q --release --bin overflow -- -C | grep -E "_stack_start|PRICES"
RUSTFLAGS="-C link-arg=-Tlink.x -C linker=flip-link" cargo build -q --release --bin overflow
RUSTFLAGS="-C link-arg=-Tlink.x -C linker=flip-link" cargo nm -q --release --bin overflow -- -C | grep -E "_stack_start|PRICES"
```

```text
20000000 d overflow::PRICES
20004000 A _stack_start
200037f0 d overflow::PRICES
200037f0 A _stack_start
before: 0 wrong prices
qemu: fatal: Lockup: can't escalate 3 to HardFault (current priority -1)

R00=1fffff68 R01=000003e8 R02=20000758 R03=00000000
```

`_stack_start` переехал с `0x20004000` на `0x200037f0`, данные — выше него. Та же ошибка теперь выводит процессор за пределы RAM: он останавливается (в QEMU это видно как `Lockup`), а прайс цел. Устанавливают его командой `cargo install flip-link`, а включают строкой `"-C", "linker=flip-link"` в `rustflags`.

## Сколько стека занято на самом деле

Приём «покраски»: при запуске заполнить свободную память меткой, потом посмотреть, докуда метка стёрта.

`src/bin/paint.rs`:

```rust
#![no_std]
#![no_main]

use core::hint::black_box;
use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

const MARK: u32 = 0xAAAA_5555;

unsafe extern "C" { static __sheap: u32; } // from link.x: the first free word of RAM

/// Fills the free part of the stack with a mark.
fn paint() {
    let here = cortex_m::register::msp::read() as usize - 64; // keep away from the live part
    let mut p = (&raw const __sheap).cast_mut();
    while (p as usize) < here {
        // SAFETY: memory between the statics and the stack is used by nobody.
        unsafe { p.write_volatile(MARK); p = p.add(1) }
    }
}

/// The deepest place reached since `paint`.
fn used() -> usize {
    let mut p = &raw const __sheap;
    // SAFETY: reading of RAM; the loop ends at the latest at the live stack.
    while unsafe { p.read_volatile() } == MARK { p = unsafe { p.add(1) } }
    0x2000_4000 - p as usize
}

#[inline(never)]
fn work(level: u32) -> u32 {
    let buffer = black_box([level; 128]);
    if level == 0 { buffer[0] } else { work(level - 1) + buffer[1] }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    paint();
    let quiet = used();
    black_box(work(3));
    hprintln!("at rest: {} bytes", quiet);
    hprintln!("after four levels: {} bytes", used());
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin paint
```

```text
at rest: 96 bytes
after four levels: 4268 bytes
```

Четыре уровня по 512 байт должны занять около 2 КБ, а заняли вдвое больше: компилятор держал в каждом кадре две копии массива. Такие вещи видны только измерением. Покраску оставляют в опытных образцах и время от времени отправляют результат в журнал.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| рекурсия | глубина неизвестна | цикл или явный стек в `static` |
| большой массив по значению | копии в каждом кадре | ссылка или `static` |
| запас RAM считают только по `.bss` | стек налезает на данные | оставить место, измерить покраской |
| `opt-level = 3` везде | программа не помещается | `s`, а `3` — точечно для нужного crate |

## Связанные материалы

- [Программа без операционной системы](../01-no-std/overview.ru.md)
- [Операционные системы: память процесса](../../../operating-systems/overview.ru.md)
- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)

## Источники

- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [flip-link](https://github.com/knurling-rs/flip-link)
- [The Embedded Rust Book: speed vs size](https://docs.rust-embedded.org/book/unsorted/speed-vs-size.html)
