---
title: "06 · Таймеры и шины: UART, I2C, SPI: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 06-timers-and-buses
part: 2
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 06 · Таймеры и шины: UART, I2C, SPI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-hal-and-gpio/basics.ru.md), [модуль 05](../05-interrupts/basics.ru.md) · **Время:** ~45 мин

## О чём этот модуль

До сих пор температура чая была числом в коде. Настоящий датчик — отдельная микросхема. К концу модуля читатель умеет:

- выбрать шину;
- написать драйвер датчика по документации;
- проверить его на компьютере.

## Модель: три способа разговаривать

- **UART** — телефон: два собеседника, каждый говорит по своему проводу. Скорость оговорена заранее.
- **I2C** — совещание с ведущим: на общей линии ведущий называет номер, отвечает один.
- **SPI** — учитель у доски: он дирижирует тактом и показывает, чья очередь отвечать. Говорят одновременно в обе стороны.

```mermaid
flowchart LR
  M["контроллер"] ---|"SDA, SCL"| A["датчик чая 0x44"]
  A --- B["датчик кофе 0x45"]
  M ---|"SCK, MOSI, MISO"| F["Flash"]
  M ---|"CS"| F
  M ---|"TX, RX"| L["компьютер"]
```

| | UART | I2C | SPI |
|---|---|---|---|
| проводов | 2 | 2 на всех | 3 и ещё по одному на устройство |
| обычная скорость | 115 200 бит/с | 100–400 кбит/с | единицы и десятки Мбит/с |
| кто начинает | любой | ведущий | ведущий |
| как выбрать устройство | никак | адрес, 7 бит | провод CS |
| есть ли подтверждение | нет | на каждый байт | нет |

## Подготовка

Драйвер — отдельный crate, плата ему не нужна:

`Cargo.toml`:

```toml
[package]
name = "sht3x"
version = "0.1.0"
edition = "2024"

[dependencies]
embedded-hal = "1"

[dev-dependencies]
embedded-hal-bus = "0.3"
embedded-hal-mock = { version = "0.11", features = ["eh1"] }
```

## Что говорит документация

Датчик SHT3x отвечает на адрес `0x44` или `0x45`. Чтобы измерить один раз, нужно:

1. записать команду из двух байт: `24 00`;
2. подождать до 15 мс;
3. прочитать шесть байт: температура, её контрольная сумма, влажность, её контрольная сумма.

Температура получается по формуле −45 + 175 · t / 65535, где t — первые два байта.

## Драйвер

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

use embedded_hal::{delay::DelayNs, i2c::I2c};

#[derive(Debug, PartialEq)]
pub enum Error<E> { Bus(E), Checksum }

#[derive(Debug, PartialEq)]
pub struct Reading { pub tenths: i32, pub humidity: u32 }

/// A sensor of temperature and humidity SHT3x. Knows nothing about the board.
pub struct Sht3x<I> { i2c: I, address: u8 }

impl<I: I2c> Sht3x<I> {
    pub fn new(i2c: I, address: u8) -> Self { Self { i2c, address } }

    pub fn measure(&mut self, delay: &mut impl DelayNs) -> Result<Reading, Error<I::Error>> {
        self.i2c.write(self.address, &[0x24, 0x00]).map_err(Error::Bus)?; // one measurement, high precision
        delay.delay_ms(16);
        let mut answer = [0; 6]; // two numbers, a checksum after each
        self.i2c.read(self.address, &mut answer).map_err(Error::Bus)?;
        let [a, b, c, d, e, f] = answer;
        if crc(&[a, b]) != c || crc(&[d, e]) != f { return Err(Error::Checksum) }
        let (t, h) = (u16::from_be_bytes([a, b]), u16::from_be_bytes([d, e]));
        Ok(Reading {
            tenths: -450 + (i32::from(t) * 1750 + 32767) / 65535, // from the datasheet: -45 + 175 * t / 65535
            humidity: u32::from(h) * 100 / 65535,
        })
    }
}

/// CRC-8 with the polynomial 0x31, as in the datasheet.
fn crc(bytes: &[u8]) -> u8 {
    bytes.iter().fold(0xFF, |crc, b| {
        (0..8).fold(crc ^ b, |crc, _| if crc & 0x80 != 0 { (crc << 1) ^ 0x31 } else { crc << 1 })
    })
}

#[cfg(test)]
mod tests {
    use super::*;
    use core::cell::RefCell;
    use embedded_hal::i2c::ErrorKind::ArbitrationLoss;
    use embedded_hal_bus::i2c::RefCellDevice;
    use embedded_hal_mock::eh1::{delay::NoopDelay, i2c::{Mock, Transaction}};

    fn answer(address: u8, bytes: [u8; 6]) -> [Transaction; 2] {
        [Transaction::write(address, vec![0x24, 0x00]), Transaction::read(address, bytes.to_vec())]
    }

    const WARM: [u8; 6] = [0x66, 0x66, 0x93, 0x80, 0x00, 0xA2];

    #[test]
    fn the_checksum_is_as_in_the_datasheet() { assert_eq!(crc(&[0xBE, 0xEF]), 0x92) }

    #[test]
    fn a_reading() {
        let mut i2c = Mock::new(&answer(0x44, WARM));
        let reading = Sht3x::new(&mut i2c, 0x44).measure(&mut NoopDelay::new());
        assert_eq!(reading, Ok(Reading { tenths: 250, humidity: 50 }));
        i2c.done();
    }

    #[test]
    fn noise_and_a_broken_bus_are_different_errors() {
        let mut noisy = WARM;
        noisy[1] ^= 1;
        let mut i2c = Mock::new(&answer(0x44, noisy));
        assert_eq!(Sht3x::new(&mut i2c, 0x44).measure(&mut NoopDelay::new()), Err(Error::Checksum));
        i2c.done();

        let mut i2c = Mock::new(&[Transaction::write(0x44, vec![0x24, 0x00]).with_error(ArbitrationLoss)]);
        assert_eq!(Sht3x::new(&mut i2c, 0x44).measure(&mut NoopDelay::new()), Err(Error::Bus(ArbitrationLoss)));
        i2c.done();
    }

    #[test]
    fn two_sensors_on_one_bus() {
        let bus = RefCell::new(Mock::new(&[answer(0x44, WARM), answer(0x45, WARM)].concat()));
        let mut tea = Sht3x::new(RefCellDevice::new(&bus), 0x44);
        let mut coffee = Sht3x::new(RefCellDevice::new(&bus), 0x45);
        assert!(tea.measure(&mut NoopDelay::new()).is_ok() && coffee.measure(&mut NoopDelay::new()).is_ok());
        bus.borrow_mut().done();
    }
}
```

- `I: I2c` — любая шина: настоящая, программная, поддельная.
- Ответ — два числа старшим байтом вперёд, поэтому `from_be_bytes`.
- **CRC** — контрольная сумма: датчик считает её так же. Не совпало — значит, по дороге была помеха.
- `Error<E>` различает сбой шины и испорченные данные: в первом случае проверяют провод, во втором повторяют измерение.
- `tenths` округляется: 32767 — половина делителя.

```bash
cargo test -q --lib
```

```text
running 4 tests
....
test result: ok. 4 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Тест проверяет и байты на шине, и ответ. Число `0x92` для `BE EF` взято из документации: оно подтверждает, что CRC считается как у датчика.

## Настоящая шина

Пример в [обзоре](overview.ru.md) читает номер модели из регистра `0x0D` акселерометра. `write_read` отправляет номер регистра и без паузы читает ответ. Такая проверка — первое, что делают с новой платой: она показывает, что провода, адрес и скорость верны.

## Когда использовать

| Нужно | Выбор | Почему |
|---|---|---|
| пять датчиков в одном корпусе | I2C | два провода на всех |
| экран 320×240 | SPI | 150 КБ на кадр |
| связь с компьютером | UART через USB | готовые драйверы |
| датчик в 20 метрах | RS-485 | I2C рассчитан на десятки сантиметров |

**Не подходит:** писать драйвер, если он уже есть. Ищите на [crates.io](https://crates.io/keywords/embedded-hal-driver): важны версия `embedded-hal` и наличие тестов.

## Попробуйте сами

<details>
<summary>Поменяйте в тесте `0x66` на `0x67`, не меняя суммы.</summary>


`measure` вернёт `Err(Checksum)`.


</details>

<details>
<summary>Переставьте в драйвере запись и чтение.</summary>


Тест упадёт: подделка ждала сначала запись команды.


</details>

## Ошибки новичка

- ❌ Адрес из документации, сдвинутый на разряд (`0x88`) → ✅ `embedded-hal` ждёт 7 бит: `0x44`.
- ❌ I2C без подтягивающих резисторов → ✅ обычно 4,7 кОм на SDA и SCL.
- ❌ Читать сразу после команды → ✅ выдержать паузу из документации.
- ❌ `unwrap` на ответе датчика → ✅ повторить и только потом поднять тревогу.

## Итоги

- Шину выбирают по расстоянию, скорости и числу устройств.
- Драйвер — перевод документации в код с проверкой суммы.
- Тесту нужна не плата, а подделка шины.

**Дальше:** плата молчит, и непонятно почему — [модуль 07](../07-debugging/overview.ru.md).

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [HAL и выводы GPIO](../04-hal-and-gpio/overview.ru.md)
- [Компьютерные сети](../../../networks/overview.ru.md)

## Источники

- [embedded-hal: I2C](https://docs.rs/embedded-hal/latest/embedded_hal/i2c/index.html)
- [embedded-hal: SPI](https://docs.rs/embedded-hal/latest/embedded_hal/spi/index.html)
- [Sensirion SHT3x: документация](https://sensirion.com/products/catalog/SHT30-DIS-B)
