---
title: "05 · Прерывания: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 05 · Прерывания: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-hal-and-gpio/basics.ru.md), [атомарные типы](../../../rust-systems/modules/06-atomics/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Контроллер проверяет температуру по кругу, миллионы раз в секунду, и сажает батарею. Чаю достаточно одного измерения в минуту. К концу модуля читатель умеет:

- получать прерывание от таймера;
- усыплять процессор;
- безопасно считать события.

## Модель: звонок в дверь

Кладовщик пишет накладную. Звонит звонок. Он кладёт ручку там, где остановился, открывает дверь, принимает коробку и дописывает ту же строку.

```mermaid
sequenceDiagram
  participant M as main
  participant C as процессор
  participant T as таймер
  M->>C: wfi, сплю
  T->>C: событие
  C->>C: запоминает место в main
  C->>C: выполняет TIMER0()
  C->>M: продолжает
```

**Прерывание (interrupt)** — такой звонок. **Обработчик** — функция, которую вызовет процессор. Их адреса лежат в [таблице векторов](../01-no-std/expert.ru.md). Какие звонки слышны, решает блок **NVIC**: каждое прерывание надо разрешить.

## Подготовка

Файлы `.cargo/config.toml` и `memory.x` — из [модуля 01](../01-no-std/basics.ru.md).

`Cargo.toml`:

```toml
[package]
name = "interrupts"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
critical-section = "1"
heapless = "0.9"
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
portable-atomic = { version = "1", features = ["critical-section"] }
```

## Часы на таймере

Код — в [обзоре](overview.ru.md).

1. Таймер считает микросекунды: 16 МГц, делённые на 2⁴.
2. Дойдя до 1000, он создаёт событие `compare0` и по настройке `shorts` начинает сначала.
3. `intenset` разрешает таймеру звонить, `NVIC::unmask` — процессору слышать. Нужны оба.
4. `#[interrupt] fn TIMER0()` связывает функцию с прерыванием по имени. Ошибка в имени не соберётся.
5. Обработчик первым делом снимает событие. Иначе, едва вернувшись, он будет вызван снова.
6. `wfi` (wait for interrupt) останавливает процессор. Его разбудит любое прерывание, поэтому условие проверяют заново в цикле.

## Почему общий счётчик врёт

Обработчик и `main` прибавляют по единице к одному числу:

`src/bin/lost.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::{AtomicU32, Ordering::Relaxed};
use cortex_m::peripheral::NVIC;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

static TICKS: AtomicU32 = AtomicU32::new(0); // how many times the handler worked
static BARE: AtomicU32 = AtomicU32::new(0);
static GUARDED: AtomicU32 = AtomicU32::new(0);

#[inline(never)]
fn next(n: u32) -> u32 { n + 1 } // some computing between reading and writing

fn add(cell: &AtomicU32) { cell.store(next(cell.load(Relaxed)), Relaxed) } // three steps, not one

/// An interrupt from TIMER0 every 50 microseconds.
fn start_ticks(timer: &TIMER0) {
    timer.prescaler.write(|w| unsafe { w.prescaler().bits(4) }); // 16 MHz / 2^4 = 1 MHz
    timer.cc[0].write(|w| unsafe { w.bits(50) });
    timer.shorts.write(|w| w.compare0_clear().enabled()); // begin again by itself
    timer.intenset.write(|w| w.compare0().set());
    timer.tasks_start.write(|w| unsafe { w.bits(1) });
    // SAFETY: everything the handler uses is ready.
    unsafe { NVIC::unmask(Interrupt::TIMER0) }
}

#[interrupt]
fn TIMER0() {
    // SAFETY: only this handler touches the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() }
    add(&TICKS);
    add(&BARE);
    add(&GUARDED);
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    start_ticks(&p.TIMER0);

    let mut steps = 0;
    while TICKS.load(Relaxed) < 500 { // until the handler has worked 500 times
        steps += 1;
        add(&BARE);
        critical_section::with(|_| add(&GUARDED)); // the handler waits
    }
    cortex_m::interrupt::disable();
    let expected = steps + TICKS.load(Relaxed);
    hprintln!("bare: something is lost: {}", BARE.load(Relaxed) < expected);
    hprintln!("guarded: exact: {}", GUARDED.load(Relaxed) == expected);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin lost
```

```text
bare: something is lost: true
guarded: exact: true
```

Прибавление — это чтение, сложение и запись. Если прерывание случилось после чтения, `main` запишет своё старое число поверх нового, и шаг обработчика пропал.

`critical_section::with` откладывает прерывания на время замыкания. Они не теряются, а ждут. **Критическая секция** должна быть короткой: пока она идёт, звонков никто не слышит.

В `MILLIS` из обзора секция не нужна: пишет только обработчик, а `main` читает.

## Когда использовать

| | Опрос | Прерывание | DMA |
|---|---|---|---|
| кто ждёт | процессор | устройство | устройство |
| сон | нет | да | да |
| сложность | малая | общие данные | владение буфером |
| когда | редко и просто | событие, байт | много байт подряд |

**Не подходит:** долгая работа внутри обработчика. Пусть он поставит отметку, а работу сделает `main`.

## Попробуйте сами

<details>
<summary>Уберите `wfi()` из минимального примера.</summary>


Вывод тот же, но процессор всё время занят: на батарее это разница в сотни раз.


</details>

<details>
<summary>Уберите `NVIC::unmask`.</summary>


Программа уснёт навсегда: событие есть, но процессору о нём не сообщили.


</details>

## Ошибки новичка

- ❌ Не снять событие → ✅ `reset()` первой строкой обработчика.
- ❌ `hprintln!` в обработчике изделия → ✅ отметка или очередь.
- ❌ `wfi()` без цикла → ✅ `while !готово { wfi() }`.
- ❌ `static mut` на двоих → ✅ атомарный тип или критическая секция.

## Итоги

- Устройство зовёт программу само, процессор может спать.
- Разрешить прерывание надо и у устройства, и в NVIC.
- Изменение общего числа защищают критической секцией.

**Дальше:** устройства, с которыми придётся говорить: UART, I2C и SPI — [модуль 06](../06-timers-and-buses/overview.ru.md).

## Связанные материалы

- [HAL и выводы GPIO](../04-hal-and-gpio/overview.ru.md)
- [Атомарные типы](../../../rust-systems/modules/06-atomics/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [The Embedded Rust Book: interrupts](https://docs.rust-embedded.org/book/start/interrupts.html)
- [cortex-m-rt: interrupt](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/attr.interrupt.html)
- [critical-section](https://docs.rs/critical-section/latest/critical_section/)
