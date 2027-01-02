---
title: "06 · Таймеры и шины: UART, I2C, SPI: продвинутая теория"
lang: ru
track: rust-embedded
kind: module
doc: advanced
slug: 06-timers-and-buses
part: 2
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 06 · Таймеры и шины: UART, I2C, SPI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Команды по UART

Человек печатает `set 235`, контроллер меняет порог. Байт приходит каждые 87 мкс, и ждать его в цикле нельзя: программа занята другим. Поэтому приём живёт в прерывании.

`Cargo.toml`:

```toml
[package]
name = "bus"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
critical-section = "1"
embedded-hal = "1"
heapless = "0.9"
nrf51-hal = "0.19"
panic-semihosting = { version = "0.7", features = ["exit"] }
```

`src/bin/commands.rs`:

```rust
#![no_std]
#![no_main]

use core::{cell::RefCell, fmt::Write};
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::debug;
use critical_section::Mutex;
use heapless::{Vec, spsc::{Producer, Queue}};
use nrf51_hal::pac::{Interrupt, Peripherals, UART0, interrupt};
use panic_semihosting as _;

static RECEIVED: Mutex<RefCell<Option<Producer<'static, u8>>>> = Mutex::new(RefCell::new(None));

/// A byte must be taken before the next ones fill the small buffer of the device.
#[interrupt]
fn UART0() {
    // SAFETY: receiving belongs to this handler, sending to the main loop.
    let uart = unsafe { &*UART0::ptr() };
    critical_section::with(|cs| {
        let mut queue = RECEIVED.borrow_ref_mut(cs);
        while uart.events_rxdrdy.read().bits() != 0 {
            uart.events_rxdrdy.reset();
            let byte = uart.rxd.read().rxd().bits();
            if let Some(queue) = queue.as_mut() { let _ = queue.enqueue(byte); } // full: the byte is lost
        }
    });
}

struct Out<'a>(&'a UART0);

impl Write for Out<'_> {
    fn write_str(&mut self, text: &str) -> core::fmt::Result {
        for byte in text.bytes() {
            self.0.events_txdrdy.reset();
            // SAFETY: the register takes any byte.
            self.0.txd.write(|w| unsafe { w.txd().bits(byte) });
            while self.0.events_txdrdy.read().bits() == 0 {}
        }
        Ok(())
    }
}

fn answer(out: &mut Out, line: &str, limit: &mut i32) -> core::fmt::Result {
    match line.split_once(' ').unwrap_or((line, "")) {
        ("get", "") => writeln!(out, "limit {limit}"),
        ("set", value) => match value.parse() {
            Ok(n @ 0..=400) => { *limit = n; writeln!(out, "ok") }
            _ => writeln!(out, "error: 0..400"),
        },
        ("stop", "") => { debug::exit(debug::EXIT_SUCCESS); Ok(()) } // only for the emulator
        _ => writeln!(out, "error: get, set N"),
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    static mut QUEUE: Queue<u8, 64> = Queue::new();
    let uart = Peripherals::take().unwrap().UART0;
    let (writer, mut reader) = QUEUE.split();
    critical_section::with(|cs| RECEIVED.replace(cs, Some(writer)));

    // SAFETY: numbers of pins and ones that start tasks are valid values.
    unsafe {
        uart.pseltxd.write(|w| w.bits(24));
        uart.pselrxd.write(|w| w.bits(25));
        uart.baudrate.write(|w| w.baudrate().baud115200());
        uart.enable.write(|w| w.enable().enabled());
        uart.intenset.write(|w| w.rxdrdy().set());
        NVIC::unmask(Interrupt::UART0);
        uart.tasks_starttx.write(|w| w.bits(1));
        uart.tasks_startrx.write(|w| w.bits(1));
    }

    let (mut out, mut limit, mut line) = (Out(&uart), 250, Vec::<u8, 32>::new());
    loop {
        match reader.dequeue() {
            None => wfi(),
            Some(b'\n') => {
                let text = core::str::from_utf8(&line).unwrap_or("?").trim_end();
                answer(&mut out, text, &mut limit).unwrap();
                line.clear();
            }
            Some(byte) => if line.push(byte).is_err() { line.clear() } // too long: not a command
        }
    }
}
```

```bash

```

```text
$ cargo run --release --bin commands
> get
limit 250
> set 235
ok
> get
limit 235
> set 9999
error: 0..400
> hello
error: get, set N
> stop
```

Строки с `>` набраны на клавиатуре, остальные ответил контроллер.

- Обработчик забирает байты в цикле, пока есть события: за время ожидания их могло накопиться несколько.
- Он не разбирает строку: это долго. Разбор делает основной цикл.
- Слишком длинная строка отбрасывается целиком. Иначе её хвост выполнился бы как команда.
- `n @ 0..=400` проверяет границы прямо в разборе.
- Ответ пишется с ожиданием: пока он уходит, приём продолжает прерывание.

## Одна шина, два датчика

Драйвер забирает шину себе. Второму датчику она тоже нужна. Тест `two_sensors_on_one_bus` из [базовой части](basics.ru.md) показывает решение: `RefCellDevice` притворяется шиной и на время обращения берёт настоящую взаймы.

| Обёртка `embedded-hal-bus` | Когда |
|---|---|
| `RefCellDevice` | всё в одном основном цикле |
| `CriticalSectionDevice` | шиной пользуется и прерывание |
| `MutexDevice` | есть операционная система и потоки |
| `ExclusiveDevice` (SPI) | на шине одно устройство |

Для SPI такая обёртка ещё и управляет проводом CS: опускает его перед обменом и поднимает после.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| два устройства с одним адресом I2C | отвечают оба сразу | вывод выбора адреса или переключатель шины |
| приём UART опросом | потерянные байты | прерывание или DMA |
| чужая скорость UART | мусор вместо текста | сверить, проверить точность такта |
| режим SPI наугад | сдвиг на разряд | CPOL и CPHA из документации |
| CS поднят между командой и ответом | чип забыл вопрос | одна `transaction` |

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [HAL и выводы GPIO](../04-hal-and-gpio/overview.ru.md)
- [Компьютерные сети](../../../networks/overview.ru.md)

## Источники

- [embedded-hal-bus](https://docs.rs/embedded-hal-bus/latest/embedded_hal_bus/)
- [embedded-hal: sharing SPI](https://docs.rs/embedded-hal/latest/embedded_hal/spi/index.html#bus-vs-device)
- [embedded-io](https://docs.rs/embedded-io/latest/embedded_io/)
