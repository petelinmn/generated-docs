---
title: "06 · Таймеры и шины: UART, I2C, SPI"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 06-timers-and-buses
part: 2
levels: [1, 2, 3, 4]
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 06 · Таймеры и шины: UART, I2C, SPI

🌐 **Русский** · [English](overview.en.md)

> Датчик температуры стоит копейки и говорит по двум проводам. Осталось выучить его язык.

## Коротко

Модуль показывает три шины, по которым контроллер разговаривает с соседними микросхемами, и драйвер датчика, написанный и проверенный без самого датчика.

## Ключевые идеи

- UART — два устройства, без общего такта; I2C — много устройств на двух проводах; SPI — быстро, но по проводу на каждое устройство.
- Драйвер пишут по документации датчика поверх трейтов `embedded-hal`.
- Контрольная сумма отличает помеху от настоящего ответа.
- Байты UART принимает прерывание и складывает в очередь.
- Общую шину делят обёртками из `embedded-hal-bus`.

## Минимальный пример

`src/bin/who.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use embedded_hal::i2c::I2c;
use nrf51_hal::{gpio::p0, pac::Peripherals, twi::{Frequency, Pins, Twi}};
use panic_semihosting as _;

const ACCELEROMETER: u8 = 0x1D; // MMA8653FC on the board micro:bit
const WHO_AM_I: u8 = 0x0D;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let port = p0::Parts::new(p.GPIO);
    let pins = Pins { scl: port.p0_00.into_floating_input().degrade(), sda: port.p0_30.into_floating_input().degrade() };
    let mut i2c = Twi::new(p.TWI0, pins, Frequency::K100);

    let mut id = [0];
    i2c.write_read(ACCELEROMETER, &[WHO_AM_I], &mut id).unwrap(); // the number of a register, then the answer
    hprintln!("WHO_AM_I: {:#x}", id[0]);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin who
```

```text
WHO_AM_I: 0x5a
```

Микросхема акселерометра на плате micro:bit ответила своим номером модели.

## Когда применять и когда нет

| Случай | Шина |
|---|---|
| датчики рядом, редкие измерения | I2C |
| экран, внешняя Flash, быстрый АЦП | SPI |
| журнал, модуль связи, компьютер | UART |
| метры провода в цеху | RS-485 или CAN |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | три шины, драйвер датчика, чтение по I2C |
| [2. Продвинутая теория](advanced.ru.md) | приём по UART в прерывании, общая шина |
| [3. Экспертная теория](expert.ru.md) | секундомер на таймере, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 06-timers-and-buses level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 06-timers-and-buses level 6` |

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [HAL и выводы GPIO](../04-hal-and-gpio/overview.ru.md)
- [Компьютерные сети](../../../networks/overview.ru.md)
