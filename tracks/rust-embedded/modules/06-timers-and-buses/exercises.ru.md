---
title: "Упражнения: 06 · Таймеры и шины: UART, I2C, SPI"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 06-timers-and-buses
part: 2
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Упражнения: 06 · Таймеры и шины: UART, I2C, SPI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Внешняя Flash на SPI

**Задача:** напишите драйвер: команда `9F` читает три байта номера, `05` — байт состояния, в котором младший бит значит «занята». Сделайте ожидание с пределом попыток и проверьте его.

<details>
<summary>Подсказка</summary>


Команда и ответ должны быть одной транзакцией.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "flash-chip"
version = "0.1.0"
edition = "2024"

[dependencies]
embedded-hal = "1"

[dev-dependencies]
embedded-hal-mock = { version = "0.11", features = ["eh1"] }
```

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

use embedded_hal::{delay::DelayNs, spi::{Operation, SpiDevice}};

#[derive(Debug, PartialEq)]
pub enum Error<E> { Bus(E), Timeout }

/// An external flash chip with the usual commands.
pub struct Flash<S>(pub S);

impl<S: SpiDevice> Flash<S> {
    /// The maker and the model.
    pub fn id(&mut self) -> Result<[u8; 3], Error<S::Error>> {
        let mut id = [0; 3];
        // One transaction: the chip is selected from the command to the last byte.
        self.0.transaction(&mut [Operation::Write(&[0x9F]), Operation::Read(&mut id)]).map_err(Error::Bus)?;
        Ok(id)
    }

    /// Erasing takes up to hundreds of milliseconds: asks, but not forever.
    pub fn wait(&mut self, delay: &mut impl DelayNs, tries: u32) -> Result<(), Error<S::Error>> {
        for _ in 0..tries {
            let mut status = [0];
            self.0.transaction(&mut [Operation::Write(&[0x05]), Operation::Read(&mut status)]).map_err(Error::Bus)?;
            if status[0] & 1 == 0 { return Ok(()) }
            delay.delay_ms(1);
        }
        Err(Error::Timeout)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use embedded_hal_mock::eh1::{delay::NoopDelay, spi::{Mock, Transaction as T}};

    fn exchange(command: u8, answer: &[u8]) -> [T<u8>; 4] {
        [T::transaction_start(), T::write(command), T::read_vec(answer.to_vec()), T::transaction_end()]
    }

    #[test]
    fn reads_the_id() {
        let mut spi = Mock::new(&exchange(0x9F, &[0xEF, 0x40, 0x18]));
        assert_eq!(Flash(&mut spi).id(), Ok([0xEF, 0x40, 0x18]));
        spi.done();
    }

    #[test]
    fn a_hung_chip_does_not_hang_the_program() {
        let mut spi = Mock::new(&[exchange(0x05, &[1]), exchange(0x05, &[1])].concat());
        assert_eq!(Flash(&mut spi).wait(&mut NoopDelay::new(), 2), Err(Error::Timeout));
        spi.done();
    }
}
```

```bash
cargo test -q --lib
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Подделка проверяет и начало, и конец транзакции, то есть работу CS. Тест зависшей микросхемы на настоящем железе почти не сделать.


</details>

## 2. Формат сообщения

**Задача:** контроллеры передают показания по UART. Придумайте сообщение так, чтобы приёмник нашёл его начало после обрыва, заметил помеху и не принял мусор за длину.

<details>
<summary>Подсказка</summary>


Что будет, если метка начала встретится внутри данных?


</details>

<details>
<summary>Решение</summary>

Один из вариантов:

| Поле | Байт | Зачем |
|---|---|---|
| данные после COBS | 2…N | внутри нет нулей |
| конец `00` | 1 | начало следующего сообщения находится всегда |

До кодирования COBS: тип (1 байт), номер сообщения (1 байт), данные, CRC-16.

- Ноль может быть только концом: после обрыва приёмник ждёт ближайший ноль и продолжает.
- CRC ловит помеху, номер — потерянные и повторные сообщения.
- Длина не передаётся: мусор не заставит ждать 65 535 байт.

В Rust это готовые crate: `postcard` с `to_slice_crc32` и COBS.

</details>

## 3. Сколько займёт опрос

**Задача:** восемь датчиков SHT3x на I2C 100 кбит/с. Измерение — 15 мс. Сколько длится опрос по очереди и как его ускорить?

<details>
<summary>Подсказка</summary>


Байт на I2C — 9 тактов. Посчитайте отдельно передачу и ожидание.


</details>

<details>
<summary>Решение</summary>

Запись — адрес и 2 байта, чтение — адрес и 6 байт: 10 байт × 9 тактов = 90 тактов, или 0,9 мс. Вместе с ожиданием — около 16 мс, на восемь датчиков — 128 мс.

Почти всё время занимает ожидание. Отправьте команду всем восьми, подождите 15 мс один раз и соберите ответы: 7,2 + 15 ≈ 22 мс. Ускорять шину до 400 кбит/с после этого почти незачем.

У SHT3x только два адреса, поэтому восьми датчикам нужен ещё переключатель шины, например TCA9548A.

</details>
