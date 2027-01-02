---
title: "05 · Прерывания: экспертная теория"
lang: ru
track: rust-embedded
kind: module
doc: expert
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 05 · Прерывания: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Приоритеты

Обработчик может прервать другой обработчик, если важнее его:

`src/bin/priority.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::{Peripherals, asm::isb, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, interrupt};
use panic_semihosting as _;

/// Cortex-M0 has four levels in the two upper bits; a smaller number is more important.
const HIGH: u8 = 0 << 6;
const LOW: u8 = 2 << 6;

#[interrupt]
fn SWI0() { // interrupts SWI0…SWI5 of nRF51 belong to no device: they are for programs
    hprintln!("  slow work begins");
    NVIC::pend(Interrupt::SWI1);
    isb();
    hprintln!("  slow work ends");
}

#[interrupt]
fn SWI1() { hprintln!("    urgent") }

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut nvic = Peripherals::take().unwrap().NVIC;
    for urgent in [LOW, HIGH] {
        hprintln!("{}", if urgent == LOW { "equal:" } else { "urgent is higher:" });
        // SAFETY: no critical section relies on the priorities.
        unsafe {
            nvic.set_priority(Interrupt::SWI0, LOW);
            nvic.set_priority(Interrupt::SWI1, urgent);
            NVIC::unmask(Interrupt::SWI0);
            NVIC::unmask(Interrupt::SWI1);
        }
        NVIC::pend(Interrupt::SWI0);
        isb();
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin priority
```

```text
equal:
  slow work begins
  slow work ends
    urgent
urgent is higher:
  slow work begins
    urgent
  slow work ends
```

При равных приоритетах «срочное» ждёт конца. С более высоким — вклинивается. У Cortex-M0 четыре уровня в двух старших разрядах; **меньшее число важнее**. `NVIC::pend` вызывает прерывание из программы, `isb` даёт процессору его заметить.

`set_priority` — `unsafe`: код, который полагался на порядок обработчиков, можно сломать, не тронув его.

## Забытое событие

`src/bin/forgot.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::peripheral::NVIC;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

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
    static mut TIMES: u32 = 0;
    *TIMES += 1; // the event is not cleared: the handler is called again at once
    if *TIMES == 100_000 {
        hprintln!("100000 calls and not one step of main");
        debug::exit(debug::EXIT_SUCCESS);
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    start_ticks(&p.TIMER0);
    for n in 1_u32.. { if n == 20_000_000 { hprintln!("main works") } }
    loop {}
}
```

```bash
cargo run -q --release --bin forgot
```

```text
100000 calls and not one step of main
```

Сто тысяч вызовов — и ни одного шага `main`. На плате это выглядит как зависание. Первое, что проверяют: снято ли событие и то ли.

## Нет атомарного прибавления

`examples/rmw.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::{AtomicU32, Ordering::Relaxed};
use nrf51_pac as _;
use panic_semihosting as _;

static COUNT: AtomicU32 = AtomicU32::new(0);

#[cortex_m_rt::entry]
fn main() -> ! {
    COUNT.fetch_add(1, Relaxed);
    loop {}
}
```

```bash
cargo build -q --example rmw
```

```text
error[E0599]: no method named `fetch_add` found for struct `Atomic<T>` in the current scope
  --> examples\rmw.rs:12:11
   |
12 |     COUNT.fetch_add(1, Relaxed);
   |           ^^^^^^^^^ method not found in `Atomic<u32>`

```

У Cortex-M0 есть атомарные чтение и запись слова, но нет команд для «прочитать и изменить». Crate `portable-atomic` подставит критическую секцию:

`src/bin/portable.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac as _;
use panic_semihosting as _;
use portable_atomic::{AtomicU32, Ordering::Relaxed}; // a critical section inside

static COUNT: AtomicU32 = AtomicU32::new(0);

#[cortex_m_rt::entry]
fn main() -> ! {
    COUNT.fetch_add(5, Relaxed);
    hprintln!("{}", COUNT.load(Relaxed));
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin portable
```

```text
5
```

На Cortex-M3 и старше работают обычные `fetch_add` и `compare_exchange`.

## Справочник

| Средство | Действие |
|---|---|
| `NVIC::unmask`, `NVIC::mask` | разрешить, запретить одно прерывание |
| `NVIC::pend`, `NVIC::unpend` | вызвать из программы, отменить ожидающее |
| `cortex_m::interrupt::free` | критическая секция для одного ядра |
| `asm::wfi`, `asm::wfe` | ждать прерывания, ждать события |
| `asm::isb`, `asm::dsb` | дождаться команд, дождаться записей |
| `#[exception] SysTick` | системный таймер процессора |

| Общие данные | Когда |
|---|---|
| атомарный `load`/`store` | один писатель, одно слово |
| `Mutex<RefCell<…>>` | структура, устройство |
| `spsc::Queue` | поток значений в одну сторону |
| `portable-atomic` | счётчики с обеих сторон |
| ресурсы RTIC | приоритеты важны |

## Подвохи

- **Сравнение и `wfi`**: событие между ними можно проспать. Разбор — в [модуле 10](../../overview.ru.md#дорожная-карта).
- **Прерывание во время критической секции** не теряется, но несколько одинаковых сливаются в одно.
- **Сброс события перед выходом**: запись доходит до устройства не мгновенно, и обработчик может вызваться ещё раз. Снимайте в начале.
- **`critical-section-single-core`** неверен для двух ядер (RP2040): нужна реализация из HAL чипа.
- **Большой массив в обработчике** занимает стек поверх стека `main` и других обработчиков.
- **Дроби в обработчике** на Cortex-M4F заставляют сохранять регистры дробей: вход медленнее.

## Вопросы с собеседований

<details>
<summary>Что делает процессор при прерывании?</summary>


Сохраняет часть регистров в стек, берёт адрес из таблицы векторов и выполняет обработчик.


</details>

<details>
<summary>Что делает `wfi`?</summary>


Останавливает процессор до прерывания.


</details>

<details>
<summary>Почему `wfi` ставят в цикл с условием?</summary>


Разбудить может любое прерывание, не только нужное.


</details>

<details>
<summary>Почему `x += 1` опасно для общих данных?</summary>


Это три шага; обработчик между ними теряет изменение.


</details>

<details>
<summary>Что такое критическая секция?</summary>


Участок, на время которого прерывания отложены.


</details>

<details>
<summary>Чем критическая секция хуже очереди?</summary>


Увеличивает задержку всех прерываний.


</details>

<details>
<summary>Что такое SPSC?</summary>


Очередь с одним писателем и одним читателем: работает без блокировок.


</details>

<details>
<summary>Какое число означает высший приоритет на Cortex-M?</summary>


Ноль.


</details>

<details>
<summary>Почему `fetch_add` не собирается для Cortex-M0?</summary>


Нет команд монопольного доступа `LDREX`/`STREX`.


</details>

<details>
<summary>Обработчик вызывается без конца. Почему?</summary>


Не снят флаг события в устройстве.


</details>

## Чек-лист code review

- Событие снимается первым действием.
- Обработчик не ждёт, не печатает и не выделяет память.
- Критические секции — несколько команд.
- Прерывание разрешают после подготовки данных.
- Переполнение очереди обработано.
- Время сравнивают через `wrapping_sub`.

## Связанные материалы

- [HAL и выводы GPIO](../04-hal-and-gpio/overview.ru.md)
- [Атомарные типы](../../../rust-systems/modules/06-atomics/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [cortex-m: NVIC](https://docs.rs/cortex-m/latest/cortex_m/peripheral/struct.NVIC.html)
- [portable-atomic](https://docs.rs/portable-atomic/latest/portable_atomic/)
- [Rust Platform Support: thumbv6m](https://doc.rust-lang.org/rustc/platform-support/thumbv6m-none-eabi.html)
- [Cortex-M0 Generic User Guide](https://developer.arm.com/documentation/dui0497/latest/)
