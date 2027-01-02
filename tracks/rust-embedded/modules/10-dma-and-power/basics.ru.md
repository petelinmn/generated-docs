---
title: "10 · DMA и энергопотребление: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 10-dma-and-power
part: 3
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 10 · DMA и энергопотребление: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-interrupts/basics.ru.md), [владение](../../../rust/modules/02-ownership-and-borrowing/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Датчик чая переезжает на полку без розетки: работать он будет от батарейки CR2032. К концу модуля читатель умеет:

- передать буфер устройству и получить его обратно;
- объяснить, почему буфер на стеке не годится;
- посчитать срок работы батареи.

## Модель: грузчик

Кладовщик может сам носить коробки по одной. А может показать грузчику полку, сказать «шестьдесят четыре коробки» и заняться накладными. Грузчик позовёт, когда закончит.

```mermaid
sequenceDiagram
  participant P as программа
  participant D as DMA
  participant B as буфер
  P->>D: отдаю буфер, 64 байта
  loop без процессора
    D->>B: байт за байтом
  end
  Note over P: считает или спит
  D->>P: готово, буфер твой
```

**DMA** (direct memory access) — этот грузчик: блок чипа, который сам пишет в память. Компилятор о нём не знает. Если убрать полку, пока грузчик работает, коробки упадут на пол.

## Подготовка

Файлы `.cargo/config.toml` и `memory.x` — из [модуля 01](../01-no-std/basics.ru.md).

`Cargo.toml`:

```toml
[package]
name = "dma"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
critical-section = "1"
portable-atomic = { version = "1", features = ["critical-section"] }
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
```

У чипа nRF51 на плате трека DMA есть только внутри некоторых устройств, и эмулятор его не изображает. Поэтому роль грузчика играет прерывание таймера: каждые 100 мкс оно кладёт в память один байт. Для программы разницы нет: кто-то пишет в её буфер без спроса. Настоящий DMA показан в [экспертной части](expert.ru.md).

## Безопасный канал

`src/lib.rs`:

```rust
#![no_std]

//! Copies bytes into memory by itself, as a DMA channel does. The timer moves one byte
//! every 100 microseconds, past the compiler and its rules.

use core::{marker::PhantomData, mem::ManuallyDrop, sync::atomic::{Ordering::*, compiler_fence}};
use nrf51_pac::{Interrupt, NVIC, TIMER0, interrupt};
use portable_atomic::{AtomicPtr, AtomicUsize};

static PLACE: AtomicPtr<u8> = AtomicPtr::new(core::ptr::null_mut());
static LEFT: AtomicUsize = AtomicUsize::new(0);

#[interrupt]
fn TIMER0() {
    // SAFETY: only this handler clears the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() }
    let left = LEFT.load(Acquire);
    if left == 0 { return }
    let place = PLACE.load(Relaxed);
    // SAFETY: whoever started the channel promised that the memory stays.
    unsafe { place.write_volatile(0xAA) }
    PLACE.store(place.wrapping_add(1), Relaxed);
    LEFT.store(left - 1, Release);
}

pub struct Channel(());

impl Channel {
    pub fn new(timer: TIMER0) -> Self {
        // SAFETY: 1 MHz, a period of 100 microseconds.
        unsafe {
            timer.prescaler.write(|w| w.prescaler().bits(4));
            timer.cc[0].write(|w| w.bits(100));
            timer.shorts.write(|w| w.compare0_clear().enabled());
            timer.intenset.write(|w| w.compare0().set());
            timer.tasks_start.write(|w| w.bits(1));
            NVIC::unmask(Interrupt::TIMER0);
        }
        Self(())
    }

    fn start(&mut self, place: *mut u8, length: usize) {
        PLACE.store(place, Relaxed);
        compiler_fence(Release); // everything written before the start is visible to the device
        LEFT.store(length, Release);
    }

    /// Wrong: a borrow ends when the value is forgotten, the device does not know about it.
    pub fn read_borrowed<'a>(&'a mut self, buffer: &'a mut [u8]) -> Borrowed<'a> {
        self.start(buffer.as_mut_ptr(), buffer.len());
        Borrowed(PhantomData)
    }

    /// Right: the buffer belongs to the transfer until the end and lives forever.
    pub fn read(mut self, buffer: &'static mut [u8]) -> Transfer {
        self.start(buffer.as_mut_ptr(), buffer.len());
        Transfer { channel: ManuallyDrop::new(self), buffer: ManuallyDrop::new(buffer) }
    }
}

pub struct Borrowed<'a>(PhantomData<&'a mut [u8]>);

impl Drop for Borrowed<'_> {
    fn drop(&mut self) { LEFT.store(0, Release) } // stops the device, if it is called at all
}

pub struct Transfer { channel: ManuallyDrop<Channel>, buffer: ManuallyDrop<&'static mut [u8]> }

impl Transfer {
    pub fn left(&self) -> usize { LEFT.load(Acquire) }

    pub fn wait(self) -> (Channel, &'static mut [u8]) {
        while self.left() > 0 { cortex_m::asm::wfi() }
        compiler_fence(Acquire); // what the device wrote is read only after this line
        (ManuallyDrop::into_inner(self.channel), ManuallyDrop::into_inner(self.buffer))
    }
}
```

Сейчас важен метод `read`:

1. `read(mut self, …)` забирает сам канал. Запустить вторую передачу поверх первой нельзя.
2. `&'static mut [u8]` — буфер, который существует всё время работы программы и на время передачи отдан целиком.
3. `wait` возвращает и канал, и буфер. До этого прочитать буфер не получится: его просто нет в руках.

Код примера — в [обзоре](overview.ru.md). Пока байты приходили, `main` успел больше сотни раз проверить остаток; мог бы и спать. `singleton!` из `cortex-m` создаёт статический буфер и отдаёт `&'static mut` один раз.

## Буфер на стеке

`src/bin/local.rs`:

```rust
#![no_std]
#![no_main]

use dma::Channel;
use nrf51_pac::Peripherals;
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let channel = Channel::new(Peripherals::take().unwrap().TIMER0);
    let mut buffer = [0; 64]; // lives on the stack
    let _transfer = channel.read(&mut buffer);
    loop {}
}
```

```bash
cargo build -q --release --bin local
```

```text
error[E0597]: `buffer` does not live long enough
  --> src/bin/local.rs:12:34
   |
11 |     let mut buffer = [0; 64]; // lives on the stack
   |         ---------- binding `buffer` declared here
12 |     let _transfer = channel.read(&mut buffer);
   |                     -------------^^^^^^^^^^^-
   |                     |            |
   |                     |            borrowed value does not live long enough
   |                     argument requires that `buffer` is borrowed for `'static`
13 |     loop {}
14 | }
   | - `buffer` dropped here while still borrowed

For more information about this error, try `rustc --explain E0597`.
error: could not compile `dma` (bin "local") due to 1 previous error
```

Функция закончится, стек займёт другая, а DMA продолжит писать. Компилятор не пускает такой буфер.

## Сколько проживёт батарея

Контроллер повторяет один цикл: проснулся, измерил, отправил, уснул. Средний ток — сумма «ток × время» за цикл, делённая на длину цикла.

`Cargo.toml`:

```toml
[package]
name = "battery"
version = "0.1.0"
edition = "2024"
```

`src/main.rs`:

```rust
/// A part of the work that repeats: current in microamperes, time in milliseconds.
struct Phase { name: &'static str, ua: f64, ms: f64 }

fn report(title: &str, period_ms: f64, sleep_ua: f64, phases: &[Phase]) {
    let busy: f64 = phases.iter().map(|p| p.ms).sum();
    let charge = |p: &Phase| p.ua * p.ms; // microamperes times milliseconds
    let total = phases.iter().map(charge).sum::<f64>() + sleep_ua * (period_ms - busy);
    let average = total / period_ms;
    println!("{title}: {average:.0} uA on average, {:.0} days from 220 mAh", 220_000.0 / average / 24.0);
    for p in phases { println!("  {:<8} {:>3.0} %", p.name, 100.0 * charge(p) / total) }
    println!("  {:<8} {:>3.0} %", "sleep", 100.0 * sleep_ua * (period_ms - busy) / total);
}

fn main() {
    let measure = || Phase { name: "sensor", ua: 1500.0, ms: 16.0 };
    let send = || Phase { name: "radio", ua: 10_000.0, ms: 3.0 };
    report("always awake", 1000.0, 4000.0, &[measure(), send()]);
    report("sleeps, every second", 1000.0, 5.0, &[measure(), send()]);
    report("sleeps, every minute", 60_000.0, 5.0, &[measure(), send()]);
    report("a resistor eats 30 uA", 60_000.0, 35.0, &[measure(), send()]);
}
```

```bash
cargo run -q
```

```text
always awake: 3978 uA on average, 2 days from 220 mAh
  sensor     1 %
  radio      1 %
  sleep     99 %
sleeps, every second: 59 uA on average, 156 days from 220 mAh
  sensor    41 %
  radio     51 %
  sleep      8 %
sleeps, every minute: 6 uA on average, 1554 days from 220 mAh
  sensor     7 %
  radio      8 %
  sleep     85 %
a resistor eats 30 uA: 36 uA on average, 255 days from 220 mAh
  sensor     1 %
  radio      1 %
  sleep     97 %
```

Числа примера круглые; настоящие берут из документации чипа и проверяют амперметром.

- Без сна батареи хватает на два дня.
- Со сном главный расход — датчик и радио. Поэтому следующий шаг — будить реже.
- При одном измерении в минуту работа почти ничего не стоит: 85 % забирает сон.
- Один резистор, который пропускает 30 мкА, сокращает срок в шесть раз. Код здесь уже не поможет.

Четыре года — число на бумаге: сама батарейка теряет заряд, а на холоде отдаёт меньше.

## Когда использовать

| | Ожидание | Прерывание на байт | DMA |
|---|---|---|---|
| процессор при передаче | занят | просыпается на каждый байт | свободен |
| настройка | простая | средняя | сложная |
| выгодно от | 1–4 байт | редких байт | десятков байт подряд |

**Не подходит:** DMA ради трёх байт команды. Настройка займёт больше времени, чем сама передача.

## Попробуйте сами

<details>
<summary>Прочитайте `buffer[0]` до вызова `transfer.wait()`.</summary>


Ошибка сборки: буфер перемещён в передачу.


</details>

<details>
<summary>Поменяйте период отправки на 10 минут.</summary>


Средний ток почти не изменится: 5 мкА сна уже дают почти всё. Дальше уменьшать надо ток сна.


</details>

## Ошибки новичка

- ❌ Буфер DMA на стеке → ✅ `static` или `singleton!`.
- ❌ Читать буфер во время передачи → ✅ дождаться и получить обратно.
- ❌ Считать батарею по току работы → ✅ по среднему за цикл.
- ❌ Забыть о светодиоде питания → ✅ он съедает больше всего чипа во сне.

## Итоги

- DMA освобождает процессор, но требует отдать буфер.
- Тип передачи владеет буфером, и ошибки находит компилятор.
- Срок батареи решают сон и частота пробуждений.

**Дальше:** контроллеров уже сотня, и в каждом нашлась ошибка — [модуль 11](../11-testing-and-updates/overview.ru.md).

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Async и Embassy](../08-embassy/overview.ru.md)
- [Владение и заимствование](../../../rust/modules/02-ownership-and-borrowing/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [The Embedonomicon: DMA](https://docs.rust-embedded.org/embedonomicon/dma.html)
- [cortex_m::singleton](https://docs.rs/cortex-m/latest/cortex_m/macro.singleton.html)
- [embassy-nrf: UARTE](https://docs.embassy.dev/embassy-nrf/)
