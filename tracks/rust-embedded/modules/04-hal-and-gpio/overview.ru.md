---
title: "04 · HAL и выводы GPIO"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 04-hal-and-gpio
part: 1
levels: [1, 2, 3, 4]
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# 04 · HAL и выводы GPIO

🌐 **Русский** · [English](overview.en.md)

> Вывод, настроенный входом, нельзя включить. В C это выясняют осциллографом, в Rust — при сборке.

## Коротко

Модуль показывает, как пользоваться готовым слоем HAL и как писать драйверы, которые не знают, на какой плате работают.

## Ключевые идеи

- HAL (hardware abstraction layer) превращает регистры в значения: вывод, таймер, порт.
- Режим вывода записан в его типе: у входа нет метода `set_high`.
- `embedded-hal` — общие трейты: `OutputPin`, `InputPin`, `DelayNs`, `I2c`, `SpiDevice`.
- Драйвер поверх этих трейтов работает на любой плате и проверяется на компьютере.
- Режимы не занимают памяти и не тратят время.

## Минимальный пример

`src/bin/fan.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use embedded_hal::{delay::DelayNs, digital::{OutputPin, StatefulOutputPin}};
use nrf51_hal::{gpio::{Level, p0}, pac::Peripherals, timer::Timer};
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let pins = p0::Parts::new(p.GPIO); // one register block became 32 separate values
    let mut fan = pins.p0_13.into_push_pull_output(Level::Low);
    let mut timer = Timer::new(p.TIMER0);

    for _ in 0..3 {
        fan.toggle().unwrap();
        hprintln!("the fan works: {}", fan.is_set_high().unwrap());
        timer.delay_ms(20);
    }
    fan.set_low().unwrap();
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin fan
```

```text
the fan works: true
the fan works: false
the fan works: true
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| обычное приложение | HAL своего чипа |
| драйвер датчика или реле | трейты `embedded-hal` |
| возможности в HAL нет | [PAC](../03-registers-and-pac/overview.ru.md) |
| программа ждёт многих событий сразу | [Embassy](../../overview.ru.md#дорожная-карта) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | выводы как значения, вход и выход, задержки |
| [2. Продвинутая теория](advanced.ru.md) | драйвер поверх embedded-hal, тесты без платы |
| [3. Экспертная теория](expert.ru.md) | как устроены типы-состояния, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 04-hal-and-gpio level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 04-hal-and-gpio level 6` |

## Связанные материалы

- [Регистры и PAC](../03-registers-and-pac/overview.ru.md)
- [Трейты и обобщения](../../../rust/modules/08-traits-and-generics/overview.ru.md)
