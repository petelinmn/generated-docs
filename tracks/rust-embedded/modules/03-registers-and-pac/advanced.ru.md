---
title: "03 · Регистры и PAC: продвинутая теория"
lang: ru
track: rust-embedded
kind: module
doc: advanced
slug: 03-registers-and-pac
part: 1
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 03 · Регистры и PAC: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Свой драйвер: UART

**UART** — последовательный порт: байты идут по одному проводу с заранее оговорённой скоростью. Драйвер владеет блоком регистров:

`src/lib.rs`:

```rust
#![no_std]

use core::{convert::Infallible, fmt};
use nrf51_pac::UART0;

/// A serial port. Owns the registers: nobody else can touch them.
pub struct Uart(UART0);

impl Uart {
    /// 115200 baud, the transmitting pin is number `tx`.
    pub fn new(uart: UART0, tx: u32) -> Self {
        // SAFETY: any number of a pin is a valid value of this register.
        uart.pseltxd.write(|w| unsafe { w.bits(tx) });
        uart.baudrate.write(|w| w.baudrate().baud115200());
        uart.enable.write(|w| w.enable().enabled());
        // SAFETY: a one starts the task, other bits mean nothing.
        uart.tasks_starttx.write(|w| unsafe { w.bits(1) });
        Self(uart)
    }

    pub fn send(&mut self, byte: u8) {
        self.0.events_txdrdy.reset();
        // SAFETY: the register takes any byte.
        self.0.txd.write(|w| unsafe { w.txd().bits(byte) });
        while self.0.events_txdrdy.read().bits() == 0 {} // until the byte has left
    }
}

impl fmt::Write for Uart {
    fn write_str(&mut self, text: &str) -> fmt::Result {
        text.bytes().for_each(|b| self.send(b));
        Ok(())
    }
}

impl Uart {
    pub fn close(self) -> Result<UART0, Infallible> {
        self.0.enable.reset();
        Ok(self.0)
    }
}
```

`src/bin/uart.rs`:

```rust
#![no_std]
#![no_main]

use core::fmt::Write;
use cortex_m as _;
use cortex_m_semihosting::debug;
use nrf51_pac::Peripherals;
use panic_semihosting as _;
use registers::Uart;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let mut uart = Uart::new(p.UART0, 24);
    writeln!(uart, "tea room: {}.{} C", 21, 4).unwrap();
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin uart
```

```text
tea room: 21.4 C
```

- `Uart` забирает `UART0` по значению: больше никто не сможет менять его регистры.
- Задачи и события — особенность nRF: запись единицы в `tasks_…` начинает работу, регистр `events_…` говорит, что она закончена. Событие снимают вручную до отправки, иначе можно принять старое за новое.
- Реализация `core::fmt::Write` сразу даёт `write!` и `writeln!`.
- `close` возвращает устройство: его можно настроить заново.

## Владение вместо договорённостей

`examples/twice.rs`:

```rust
#![no_std]
#![no_main]

use nrf51_pac::Peripherals;
use panic_semihosting as _;
use registers::Uart;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let _log = Uart::new(p.UART0, 24);
    let _radio = Uart::new(p.UART0, 25); // the same device again
    loop {}
}
```

```bash
cargo build -q --example twice
```

```text
error[E0382]: use of moved value: `p.UART0`
  --> examples\twice.rs:12:28
   |
11 |     let _log = Uart::new(p.UART0, 24);
   |                          ------- value moved here
12 |     let _radio = Uart::new(p.UART0, 25); // the same device again
   |                            ^^^^^^^ value used here after move
   |
   = note: move occurs because `p.UART0` has type `nrf51_pac::UART0`, which does not implement the `Copy` trait

For more information about this error, try `rustc --explain E0382`.
error: could not compile `registers` (example "twice") due to 1 previous error
```

В C два модуля могли бы молча перенастроить один порт. Здесь это ошибка сборки: устройство — обычное значение, и на него действуют правила владения.

## Прочитать, изменить, записать

`modify` — три действия. Если между чтением и записью сработает прерывание и тоже изменит регистр, его изменение пропадёт. Спасают отдельные регистры вроде `OUTSET`/`OUTCLR` или критическая секция из [модуля 05](../05-interrupts/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| событие не снято | отправка «закончилась» до начала | `reset()` перед задачей |
| `modify` в программе и в прерывании | потерянная запись | отдельные регистры или критическая секция |
| ожидание события без предела | зависание при обрыве провода | счётчик попыток или таймер |
| `write` для регистра с чужими полями | сброс настроек | `modify` |
| чтение регистра «для проверки» | у некоторых чтение снимает флаг | прочитать руководство |

## Связанные материалы

- [Инструменты и память](../02-toolchain-and-memory/overview.ru.md)
- [unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [svd2rust: API](https://docs.rs/svd2rust/latest/svd2rust/#peripheral-api)
- [nRF51 Series Reference Manual](https://docs.nordicsemi.com/bundle/nrf51-series/page/nrf51-series.html)
- [The Embedded Rust Book: peripherals](https://docs.rust-embedded.org/book/peripherals/index.html)
