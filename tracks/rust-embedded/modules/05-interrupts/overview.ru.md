---
title: "05 · Прерывания"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 05-interrupts
part: 2
levels: [1, 2, 3, 4]
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 05 · Прерывания

🌐 **Русский** · [English](overview.en.md)

> Не надо каждую секунду подходить к двери и проверять, не пришёл ли кто. Для этого есть звонок.

## Коротко

Модуль показывает, как устройство само зовёт программу, как процессору спать в ожидании и как обработчику и основному циклу не портить общие данные.

## Ключевые идеи

- Прерывание останавливает программу в любом месте и вызывает обработчик.
- Обработчик снимает событие, делает самое нужное и возвращается.
- `wfi` усыпляет процессор до прерывания.
- Чтение, изменение и запись общего числа — три шага; между ними может вклиниться обработчик.
- Критическая секция ненадолго откладывает прерывания, очередь обходится без неё.

## Минимальный пример

`src/bin/tick.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::{AtomicU32, Ordering::Relaxed};
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

static MILLIS: AtomicU32 = AtomicU32::new(0);

/// An interrupt from TIMER0 every millisecond.
fn start_ticks(timer: &TIMER0) {
    timer.prescaler.write(|w| unsafe { w.prescaler().bits(4) }); // 16 MHz / 2^4 = 1 MHz
    timer.cc[0].write(|w| unsafe { w.bits(1000) }); // 1000 steps: a millisecond
    timer.shorts.write(|w| w.compare0_clear().enabled()); // begin again by itself
    timer.intenset.write(|w| w.compare0().set());
    timer.tasks_start.write(|w| unsafe { w.bits(1) });
    // SAFETY: everything the handler uses is ready.
    unsafe { NVIC::unmask(Interrupt::TIMER0) }
}

#[interrupt]
fn TIMER0() {
    // SAFETY: only this handler touches the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() } // "I have seen it"
    MILLIS.store(MILLIS.load(Relaxed) + 1, Relaxed); // the only writer: nothing is lost
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    start_ticks(&p.TIMER0);

    let mut next = 50;
    while next <= 150 {
        while MILLIS.load(Relaxed) < next { wfi() } // sleep until any interrupt
        hprintln!("measure at {} ms", next);
        next += 50;
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin tick
```

```text
measure at 50 ms
measure at 100 ms
measure at 150 ms
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| ждать события и экономить энергию | прерывание и `wfi` |
| байты приходят в любую минуту | прерывание и очередь |
| много независимых дел с ожиданием | [Embassy](../../overview.ru.md#дорожная-карта) |
| важны приоритеты и сроки | [RTIC](../../overview.ru.md#дорожная-карта) |
| одно редкое измерение | простой опрос |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | обработчик, сон wfi, критическая секция |
| [2. Продвинутая теория](advanced.ru.md) | общее состояние, очередь без блокировок |
| [3. Экспертная теория](expert.ru.md) | приоритеты, атомарные операции на Cortex-M0, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 05-interrupts level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 05-interrupts level 6` |

## Связанные материалы

- [HAL и выводы GPIO](../04-hal-and-gpio/overview.ru.md)
- [Атомарные типы](../../../rust-systems/modules/06-atomics/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
