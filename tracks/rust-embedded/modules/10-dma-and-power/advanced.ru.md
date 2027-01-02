---
title: "10 · DMA и энергопотребление: продвинутая теория"
lang: ru
track: rust-embedded
kind: module
doc: advanced
slug: 10-dma-and-power
part: 3
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 10 · DMA и энергопотребление: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Поток без остановки: два полубуфера

АЦП или микрофон не ждёт, пока программа обработает буфер. DMA пишет по кругу, а буфер делят пополам: пока заполняется одна половина, программа читает другую.

`src/bin/halves.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::Ordering::*;
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER1, interrupt};
use panic_semihosting as _;
use portable_atomic::{AtomicI16, AtomicUsize};

const N: usize = 8;
static BUFFER: [AtomicI16; 2 * N] = [const { AtomicI16::new(0) }; 2 * N];
static WRITTEN: AtomicUsize = AtomicUsize::new(0); // all samples since the start

/// In place of the converter with DMA: goes around the buffer and never stops.
#[interrupt]
fn TIMER1() {
    // SAFETY: only this handler clears the event.
    unsafe { (*TIMER1::ptr()).events_compare[0].reset() }
    let n = WRITTEN.load(Relaxed);
    BUFFER[n % (2 * N)].store(200 + (n as i16) % 50, Relaxed);
    WRITTEN.store(n + 1, Release);
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let timer = Peripherals::take().unwrap().TIMER1;
    // SAFETY: 1 MHz, a period of 500 microseconds.
    unsafe {
        timer.prescaler.write(|w| w.prescaler().bits(4));
        timer.cc[0].write(|w| w.bits(500));
        timer.shorts.write(|w| w.compare0_clear().enabled());
        timer.intenset.write(|w| w.compare0().set());
        timer.tasks_start.write(|w| w.bits(1));
        NVIC::unmask(Interrupt::TIMER1);
    }
    let mut half = 0; // how many halves are processed
    while half < 8 {
        while WRITTEN.load(Acquire) < (half + 1) * N { wfi() }
        let first = half % 2 * N;
        let sum: i32 = BUFFER[first..first + N].iter().map(|s| i32::from(s.load(Relaxed))).sum();
        if half == 3 { // a long pause: the writer makes a full circle
            let until = WRITTEN.load(Acquire) + 3 * N;
            while WRITTEN.load(Acquire) < until { wfi() }
        }
        // While the half was read, the writer must not have come back to it.
        let late = WRITTEN.load(Acquire) > (half + 2) * N;
        hprintln!("half {}: {}", half % 2, if late { "overwritten, thrown away" } else if sum > 0 { "ready" } else { "empty" });
        half += 1;
        if late { half = WRITTEN.load(Acquire) / N } // skips to fresh data
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin halves
```

```text
half 0: ready
half 1: ready
half 0: ready
half 1: overwritten, thrown away
half 1: ready
```

- Счётчик `WRITTEN` растёт без конца, место в буфере — остаток от деления. Так видно не только «где сейчас», но и «сколько пропущено».
- Половина читается, когда записано на целую половину больше.
- После чтения программа проверяет, не вернулся ли писатель. На четвёртой половине она задумалась надолго, и данные оказались смесью старых и новых: их выбрасывают.
- Ячейки — атомарные, потому что пишет прерывание. С настоящим DMA чтение идёт через `read_volatile`, а роль `WRITTEN` играют события «половина» и «конец».

Размер буфера выбирают по самой долгой задержке программы: она должна быть короче половины.

## Сон без пропущенных событий

Цикл «проверить и уснуть» содержит щель:

`src/bin/sleep.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::Ordering::*;
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;
use portable_atomic::{AtomicBool, AtomicU32};

static READY: AtomicBool = AtomicBool::new(false);
static TICKS: AtomicU32 = AtomicU32::new(0);

#[interrupt]
fn RNG() { READY.store(true, Release) } // the data has come

/// Something else wakes the processor up every 20 ms.
#[interrupt]
fn TIMER0() {
    // SAFETY: only this handler clears the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() }
    TICKS.fetch_add(1, Relaxed);
}

/// 1 MHz, an interrupt every `period` microseconds.
fn every(timer: &TIMER0, period: u32) {
    // SAFETY: the values fit the fields.
    unsafe {
        timer.prescaler.write(|w| w.prescaler().bits(4));
        timer.cc[0].write(|w| w.bits(period));
        timer.shorts.write(|w| w.compare0_clear().enabled());
        timer.intenset.write(|w| w.compare0().set());
        timer.tasks_start.write(|w| w.bits(1));
        NVIC::unmask(Interrupt::TIMER0);
    }
}

fn data_comes_now() { NVIC::pend(Interrupt::RNG) }

#[cortex_m_rt::entry]
fn main() -> ! {
    every(&Peripherals::take().unwrap().TIMER0, 20_000);
    // SAFETY: the handlers are ready.
    unsafe { NVIC::unmask(Interrupt::RNG) }

    wfi(); // from the beginning of a period
    let start = TICKS.load(Relaxed);
    while !READY.load(Acquire) {
        data_comes_now(); // between the check and the sleep
        wfi();
    }
    hprintln!("check, then sleep: overslept {}", TICKS.load(Relaxed) > start);

    READY.store(false, Release);
    let start = TICKS.load(Relaxed);
    while !READY.load(Acquire) {
        cortex_m::interrupt::free(|_| {
            data_comes_now();
            if !READY.load(Acquire) { wfi() } // a waiting interrupt wakes up, though its handler cannot run yet
        });
    }
    hprintln!("under the lock: overslept {}", TICKS.load(Relaxed) > start);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin sleep
```

```text
check, then sleep: overslept true
under the lock: overslept false
```

Данные пришли после проверки, но до `wfi`. Обработчик уже отработал, будить больше некому, и процессор спит до чужого прерывания, здесь до 20 мс. В настоящей программе это редкая необъяснимая задержка.

Во втором варианте прерывания закрыты на время проверки. Сигнал остаётся ждать, а `wfi` просыпается и от ждущего прерывания, даже закрытого. Обработчик выполнится сразу после секции.

Embassy и RTIC делают это сами. Исполнитель Embassy пользуется парой `sev`/`wfe`: у `wfe` есть память об одном событии.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| проверка и `wfi` без защиты | редкие задержки | проверка внутри критической секции |
| половина меньше задержки программы | рваные данные | считать по худшему случаю |
| входы без подтяжки во сне | лишние десятки мкА | отключить или подтянуть |
| датчик питается постоянно | расход во сне | включать его питание выводом или командой сна |
| журнал через RTT в изделии | чип не засыпает глубоко | отключить в сборке |

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Async и Embassy](../08-embassy/overview.ru.md)
- [Владение и заимствование](../../../rust/modules/02-ownership-and-borrowing/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [cortex-m: wfi](https://docs.rs/cortex-m/latest/cortex_m/asm/fn.wfi.html)
- [cortex-m: wfe](https://docs.rs/cortex-m/latest/cortex_m/asm/fn.wfe.html)
- [embassy-executor: исходный код cortex-m](https://github.com/embassy-rs/embassy/blob/main/embassy-executor/src/platform/cortex_m.rs)
