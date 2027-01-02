---
title: "05 · Прерывания: продвинутая теория"
lang: ru
track: rust-embedded
kind: module
doc: advanced
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 05 · Прерывания: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Отдать устройство обработчику

Чтобы обойтись без `unsafe`, таймер перемещают в общую ячейку:

`src/bin/share.rs`:

```rust
#![no_std]
#![no_main]

use core::cell::RefCell;
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use critical_section::Mutex;
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

/// What the handler and the main loop share.
struct Alarm { timer: TIMER0, left: u32, fired: bool }

static ALARM: Mutex<RefCell<Option<Alarm>>> = Mutex::new(RefCell::new(None));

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
    critical_section::with(|cs| {
        let mut alarm = ALARM.borrow_ref_mut(cs);
        let Some(alarm) = alarm.as_mut() else { return };
        alarm.timer.events_compare[0].reset(); // no unsafe: the timer is ours
        alarm.left = alarm.left.saturating_sub(1);
        alarm.fired |= alarm.left == 0;
    });
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    critical_section::with(|cs| {
        start_ticks(&p.TIMER0);
        ALARM.replace(cs, Some(Alarm { timer: p.TIMER0, left: 30, fired: false }));
    });
    while !critical_section::with(|cs| ALARM.borrow_ref(cs).as_ref().is_some_and(|a| a.fired)) { wfi() }
    hprintln!("the door has been open for 30 ms");
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin share
```

```text
the door has been open for 30 ms
```

Три слоя, и у каждого своя работа:

- `critical_section::Mutex` пускает внутрь только с пропуском `cs`, который существует лишь внутри критической секции;
- `RefCell` даёт `&mut` изнутри `static`;
- `Option` пуст, пока `main` не подготовил таймер.

Это не замок операционной системы: никто никого не ждёт, прерывания просто отложены.

## Очередь без блокировок

Обработчик кладёт показания, основной цикл забирает:

`src/bin/queue.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use core::cell::RefCell;
use critical_section::Mutex;
use heapless::spsc::{Producer, Queue};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

static WRITER: Mutex<RefCell<Option<Producer<'static, u32>>>> = Mutex::new(RefCell::new(None));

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
    static mut WRITER_HERE: Option<Producer<'static, u32>> = None; // #[interrupt] makes it &mut
    static mut NUMBER: u32 = 0;
    // SAFETY: only this handler touches the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() }

    if WRITER_HERE.is_none() { *WRITER_HERE = critical_section::with(|cs| WRITER.take(cs)) } // once
    if let Some(writer) = WRITER_HERE {
        *NUMBER += 1;
        if writer.enqueue(*NUMBER).is_err() { /* full: this reading is lost, the handler goes on */ }
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    static mut QUEUE: Queue<u32, 8> = Queue::new(); // #[entry] makes it &'static mut
    let p = Peripherals::take().unwrap();
    let (writer, mut reader) = QUEUE.split(); // after this no locks are needed
    critical_section::with(|cs| WRITER.replace(cs, Some(writer)));
    start_ticks(&p.TIMER0);

    let (mut sum, mut count) = (0, 0);
    while count < 20 {
        match reader.dequeue() {
            Some(n) => { sum += n; count += 1 }
            None => wfi(),
        }
    }
    hprintln!("{} readings, sum {}, lost: {}", count, sum, sum != 210);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin queue
```

```text
20 readings, sum 210, lost: false
```

- `split()` делит очередь на писателя и читателя. Каждый меняет только свой указатель, поэтому секция не нужна. Отсюда название **SPSC**: один производитель, один потребитель.
- `static mut` внутри `#[interrupt]` и `#[entry]` — безопасная особенность этих макросов: переменная видна одной функции.
- Ёмкость очереди из 8 мест — 7: одно место отличает полную от пустой.
- Что делать при переполнении, решает обработчик. Здесь новое показание теряется, но обработчик не ждёт.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| долгая критическая секция | пропущенные байты UART | секция на несколько команд |
| ожидание внутри обработчика | взаимная остановка с `main` | только попытка: `enqueue`, `try_…` |
| `borrow_ref_mut` дважды | паника `RefCell` | одно заимствование на секцию |
| разрешить прерывание до подготовки данных | обработчик видит `None` | `unmask` последним |
| счётчик миллисекунд в `u32` сравнивают через `<` | ошибка через 49 дней | `wrapping_sub` |

## Связанные материалы

- [HAL и выводы GPIO](../04-hal-and-gpio/overview.ru.md)
- [Атомарные типы](../../../rust-systems/modules/06-atomics/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [The Embedded Rust Book: concurrency](https://docs.rust-embedded.org/book/concurrency/index.html)
- [heapless::spsc](https://docs.rs/heapless/latest/heapless/spsc/index.html)
- [critical_section::Mutex](https://docs.rs/critical-section/latest/critical_section/struct.Mutex.html)
