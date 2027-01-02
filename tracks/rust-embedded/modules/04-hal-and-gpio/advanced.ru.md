---
title: "04 · HAL и выводы GPIO: продвинутая теория"
lang: ru
track: rust-embedded
kind: module
doc: advanced
slug: 04-hal-and-gpio
part: 1
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# 04 · HAL и выводы GPIO: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Драйвер, который не знает платы

Логика склада не зависит от чипа. Поэтому она живёт в отдельном crate, где известны только трейты:

`Cargo.toml`:

```toml
[package]
name = "thermostat"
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

use embedded_hal::digital::{InputPin, OutputPin};

/// Turns a fan on above `on` and off below `off` (tenths of a degree).
pub struct Thermostat<P> { fan: P, off: i32, on: i32 }

impl<P: OutputPin> Thermostat<P> {
    pub fn new(fan: P, off: i32, on: i32) -> Self {
        assert!(off < on, "the gap keeps the fan from twitching");
        Self { fan, off, on }
    }

    pub fn update(&mut self, tenths: i32) -> Result<(), P::Error> {
        if tenths > self.on { self.fan.set_high()? }
        if tenths < self.off { self.fan.set_low()? }
        Ok(()) // between the limits: as it was
    }
}

/// A button that bounces: believes a level that was the same `N` times in a row.
pub struct Button<P, const N: u8> { pin: P, same: u8, pressed: bool }

impl<P: InputPin, const N: u8> Button<P, N> {
    pub fn new(pin: P) -> Self { Self { pin, same: 0, pressed: false } }

    /// Call every few milliseconds. `true` once for every press.
    pub fn poll(&mut self) -> Result<bool, P::Error> {
        let low = self.pin.is_low()?; // the button connects the pin with the ground
        if low == self.pressed { self.same = 0; return Ok(false) }
        self.same += 1;
        if self.same < N { return Ok(false) }
        (self.pressed, self.same) = (low, 0);
        Ok(low)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use embedded_hal_mock::eh1::digital::{Mock, State::{High, Low}, Transaction};

    #[test]
    fn the_fan_does_not_twitch() {
        let pin = Mock::new(&[Transaction::set(High), Transaction::set(Low)]); // exactly these calls
        let mut room = Thermostat::new(pin.clone(), 230, 250);
        for t in [240, 251, 240, 249, 229, 240] { room.update(t).unwrap() }
        pin.clone().done();
    }

    #[test]
    fn a_bounce_is_one_press() {
        let levels = [High, Low, High, Low, Low, Low, Low, High, High, High];
        let pin = Mock::new(&levels.map(Transaction::get));
        let mut button = Button::<_, 3>::new(pin.clone());
        let presses = levels.iter().filter(|_| button.poll().unwrap()).count();
        assert_eq!(presses, 1);
        pin.clone().done();
    }
}
```

- `Thermostat<P: OutputPin>` примет любой выход: вывод чипа, расширитель на I2C, подделку в тесте.
- Два порога вместо одного — **гистерезис**: около 25,0 °C вентилятор не включается и не выключается каждую секунду.
- Ошибка вывода не проглочена, а возвращена: решает приложение.
- Кнопка **дребезжит**: контакты несколько миллисекунд отскакивают. `Button` верит уровню, который повторился `N` раз.

## Тесты без платы

Первая строка файла отключает `std` только вне тестов. Тесты идут на компьютере:

```bash
cargo test -q --lib
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

`embedded-hal-mock` проверяет не только результат, но и сами обращения: лишнее включение вентилятора провалило бы тест. `done()` убеждается, что все ожидаемые обращения случились.

## Тот же драйвер на плате

`src/bin/room.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_hal::{gpio::{Level, p0}, pac::{GPIO, Peripherals}};
use panic_semihosting as _;
use thermostat::Thermostat;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let pins = p0::Parts::new(p.GPIO);
    let mut room = Thermostat::new(pins.p0_13.into_push_pull_output(Level::Low), 230, 250);

    for tenths in [240, 255, 245, 225] {
        room.update(tenths).unwrap();
        // SAFETY: only reading; this is how the example looks at the pin that the thermostat owns.
        let on = unsafe { (*GPIO::ptr()).out.read().pin13().is_high() };
        hprintln!("{}.{} C, fan: {}", tenths / 10, tenths % 10, on);
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin room
```

```text
24.0 C, fan: false
25.5 C, fan: true
24.5 C, fan: true
22.5 C, fan: false
```

24,0 — вентилятор ещё выключен; 25,5 — включился; 24,5 — продолжает работать; 22,5 — выключился. В `thermostat` не изменилось ни строки.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| драйвер принимает тип из HAL | годится одному чипу | обобщение по трейту |
| `unwrap` внутри драйвера | паника из-за плохого контакта | вернуть ошибку |
| `delay_ms` внутри опроса | всё остальное ждёт | считать вызовы или время |
| один порог | реле щёлкает и изнашивается | гистерезис |
| версии `embedded-hal` 0.2 и 1.0 вперемешку | «трейт не реализован» | одна версия, иначе `embedded-hal-compat` |

## Связанные материалы

- [Регистры и PAC](../03-registers-and-pac/overview.ru.md)
- [Трейты и обобщения](../../../rust/modules/08-traits-and-generics/overview.ru.md)

## Источники

- [embedded-hal: for driver authors](https://docs.rs/embedded-hal/latest/embedded_hal/#for-driver-authors)
- [embedded-hal-mock](https://docs.rs/embedded-hal-mock/latest/embedded_hal_mock/)
- [awesome-embedded-rust: драйверы](https://github.com/rust-embedded/awesome-embedded-rust#driver-crates)
