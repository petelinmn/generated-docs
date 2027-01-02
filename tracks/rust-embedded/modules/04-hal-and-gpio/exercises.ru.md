---
title: "Упражнения: 04 · HAL и выводы GPIO"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 04-hal-and-gpio
part: 1
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · HAL и выводы GPIO

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Инвертированное реле

**Задача:** реле включается низким уровнем. Сделайте обёртку `Inverted<P>`, которая сама реализует `OutputPin`, и функцию, мигающую кодом ошибки. Проверьте без платы.

<details>
<summary>Подсказка</summary>


Обёртке нужны две реализации: `ErrorType` и `OutputPin`.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "signal"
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

use embedded_hal::{delay::DelayNs, digital::{ErrorType, OutputPin}};

/// A relay that is on when the pin is low.
pub struct Inverted<P>(pub P);

impl<P: ErrorType> ErrorType for Inverted<P> { type Error = P::Error; }

impl<P: OutputPin> OutputPin for Inverted<P> {
    fn set_high(&mut self) -> Result<(), P::Error> { self.0.set_low() }
    fn set_low(&mut self) -> Result<(), P::Error> { self.0.set_high() }
}

/// Blinks the code of an error: `code` short flashes.
pub fn blink<P: OutputPin>(led: &mut P, delay: &mut impl DelayNs, code: u8) -> Result<(), P::Error> {
    for _ in 0..code {
        led.set_high()?;
        delay.delay_ms(200);
        led.set_low()?;
        delay.delay_ms(300);
    }
    Ok(())
}

#[cfg(test)]
mod tests {
    use super::*;
    use embedded_hal_mock::eh1::{delay::NoopDelay, digital::{Mock, State::{High, Low}, Transaction}};

    #[test]
    fn two_flashes_of_an_inverted_led() {
        let set = Transaction::set;
        let pin = Mock::new(&[set(Low), set(High), set(Low), set(High)]);
        blink(&mut Inverted(pin.clone()), &mut NoopDelay::new(), 2).unwrap();
        pin.clone().done();
    }
}
```

```bash
cargo test -q --lib
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Остальная программа пишет `set_high`, когда хочет включить. Знание о схеме осталось в одном месте — там, где создаётся вывод.


</details>

## 2. Защита от частых включений

**Задача:** компрессор нельзя включать чаще раза в три минуты. Добавьте это в термостат, не читая время внутри драйвера.

<details>
<summary>Подсказка</summary>


Передавайте прошедшее время параметром.


</details>

<details>
<summary>Решение</summary>

```rust
pub fn update(&mut self, tenths: i32, passed_ms: u32) -> Result<(), P::Error> {
    self.rest_ms = self.rest_ms.saturating_sub(passed_ms);
    if tenths > self.on && !self.running && self.rest_ms == 0 {
        self.fan.set_high()?;
        self.running = true;
    }
    if tenths < self.off && self.running {
        self.fan.set_low()?;
        self.running = false;
        self.rest_ms = 180_000;
    }
    Ok(())
}
```

Поле `running` меняется после успешной записи: при ошибке следующий вызов попробует снова. Время приходит снаружи, поэтому тест трёх минут длится микросекунды. При запуске разумно начать с `rest_ms = 180_000`: неизвестно, когда компрессор работал до сброса.

</details>

## 3. Разобрать драйвер

**Задача:** что мешает использовать этот драйвер на другой плате и проверять его?

```rust
pub struct Door { pin: P0_17<Input<PullUp>>, timer: Timer<TIMER0> }

impl Door {
    pub fn is_open(&mut self) -> bool {
        self.timer.delay_ms(20);
        self.pin.is_high().unwrap()
    }
}
```

<details>
<summary>Подсказка</summary>


Типы, задержка, ошибка.


</details>

<details>
<summary>Решение</summary>

1. Типы конкретного HAL и конкретный вывод: нужны `P: InputPin` и `D: DelayNs`.
2. Драйвер забрал весь таймер ради паузы. Задержку берут взаймы: `delay: &mut impl DelayNs`.
3. Пауза перед одним чтением не защищает от дребезга: читать надо несколько раз.
4. `unwrap` превращает сбой связи в панику. Возвращайте `Result<bool, P::Error>`.
5. «Открыта = высокий уровень» — свойство схемы: вынести в обёртку или параметр.

</details>
