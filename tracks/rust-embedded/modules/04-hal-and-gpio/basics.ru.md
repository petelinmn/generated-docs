---
title: "04 · HAL и выводы GPIO: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 04-hal-and-gpio
part: 1
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# 04 · HAL и выводы GPIO: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-registers-and-pac/basics.ru.md), [трейты](../../../rust/modules/08-traits-and-generics/overview.ru.md) · **Время:** ~35 мин

## О чём этот модуль

PAC дал регистрам имена, но разрешает бессмыслицу: включить вывод, который настроен входом, или взять один вывод дважды. К концу модуля читатель умеет:

- получить вывод и настроить его;
- прочитать кнопку;
- сделать паузу.

## Модель: ключи от комнат

PAC отдаёт один ключ от целого этажа: блок `GPIO` со всеми выводами. HAL меняет его на связку: у каждой комнаты свой ключ. Ключ от вывода 13 можно отдать вентилятору, а от вывода 17 — кнопке, и они не помешают друг другу.

```mermaid
flowchart TB
  A["приложение"] --> D["драйверы: вентилятор, датчик"]
  D --> E["трейты embedded-hal"]
  E --> H["HAL чипа: nrf51-hal"]
  H --> P["PAC: nrf51-pac"]
  P --> R["регистры"]
```

На ключе ещё и написано, что за дверью: `P0_13<Output<PushPull>>` — выход, `P0_17<Input<PullUp>>` — вход с подтяжкой.

**Подтяжка** — внутренний резистор, который тянет свободный вывод к питанию (pull-up) или к земле (pull-down). Без неё вход с неподключённым проводом читает случайные значения.

## Подготовка

Файлы `.cargo/config.toml` и `memory.x` — из [модуля 01](../01-no-std/basics.ru.md).

`Cargo.toml`:

```toml
[package]
name = "board"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
panic-semihosting = { version = "0.7", features = ["exit"] }
embedded-hal = "1"
nrf51-hal = "0.19"
thermostat = { path = "../thermostat" }
```

`thermostat` — свой crate из [продвинутой части](advanced.ru.md). Если она ещё впереди, уберите эту строку.

## Выход

Код — в [обзоре](overview.ru.md).

1. `p0::Parts::new(p.GPIO)` забирает блок и возвращает 32 отдельных значения.
2. `into_push_pull_output(Level::Low)` настраивает выход сразу с нужным уровнем: вентилятор не дёрнется при включении.
3. `toggle` и `is_set_high` пришли из трейта `StatefulOutputPin`. Методы возвращают `Result`: вывод может стоять на внешней микросхеме, связь с которой прерывается.
4. `delay_ms` из `DelayNs` ждёт, считая такты таймера.

## Вход

`src/bin/input.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use embedded_hal::digital::InputPin;
use nrf51_hal::{gpio::p0, pac::Peripherals};
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let pins = p0::Parts::new(Peripherals::take().unwrap().GPIO);
    // Nothing is connected: the inner resistor decides.
    let mut up = pins.p0_17.into_pullup_input();
    hprintln!("pulled up: {}", up.is_high().unwrap());
    let mut down = up.into_pulldown_input(); // the old value is gone, the type is new
    hprintln!("pulled down: {}", down.is_high().unwrap());
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin input
```

```text
pulled up: true
pulled down: false
```

К выводу ничего не подключено, и ответ определяет подтяжка. Кнопку обычно включают между выводом и землёй: с подтяжкой к питанию нажатие даёт низкий уровень.

Вторая настройка забрала `up` и вернула новое значение другого типа. Старым пользоваться уже нельзя.

## Ошибка, которую находит компилятор

`examples/wrong.rs`:

```rust
#![no_std]
#![no_main]

use embedded_hal::digital::OutputPin;
use nrf51_hal::{gpio::p0, pac::Peripherals};
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let pins = p0::Parts::new(Peripherals::take().unwrap().GPIO);
    let mut button = pins.p0_17.into_pullup_input();
    button.set_high().unwrap(); // an input cannot be driven
    loop {}
}
```

```bash
cargo build -q --example wrong
```

```text
error[E0599]: no method named `set_high` found for struct `P0_17<MODE>` in the current scope
  --> examples\wrong.rs:12:12
   |
12 |     button.set_high().unwrap(); // an input cannot be driven
   |            ^^^^^^^^ method not found in `P0_17<Input<PullUp>>`

For more information about this error, try `rustc --explain E0599`.
error: could not compile `board` (example "wrong") due to 1 previous error
```

У входа нет `set_high`. На плате такая ошибка выглядела бы как «почему-то не работает».

## Когда использовать

| | HAL чипа | `embedded-hal` | Arduino-подобные библиотеки |
|---|---|---|---|
| что это | код под семейство чипов | набор трейтов | функции с номерами выводов |
| режим вывода проверен | при сборке | при сборке | нет |
| перенос на другой чип | правки в `main` | без правок | часто без правок |

**Подходит:** почти любое приложение. **Не подходит:** импульсы точностью в десятки наносекунд; для них нужны таймер и DMA.

## Попробуйте сами

<details>
<summary>Используйте `pins.p0_13` дважды.</summary>


Ошибка сборки: значение уже перемещено. Два драйвера не поделят один вывод.


</details>

<details>
<summary>Замените `into_pullup_input` на `into_floating_input`.</summary>


В эмуляторе получится какой-то постоянный ответ, а на плате он зависел бы от наводок.


</details>

## Ошибки новичка

- ❌ Вход без подтяжки → ✅ `into_pullup_input` или внешний резистор.
- ❌ Ждать, что нажатие — это `is_high` → ✅ проверить схему: обычно `is_low`.
- ❌ Импортировать тип, но не трейт → ✅ `use embedded_hal::digital::OutputPin`.
- ❌ Управлять мотором прямо с вывода → ✅ через транзистор или реле: вывод даёт лишь несколько миллиампер.

## Итоги

- HAL раздаёт выводы по одному, с режимом в типе.
- Настройка забирает старое значение и возвращает новое.
- Общие методы приходят из трейтов `embedded-hal`.

**Дальше:** программа проверяет всё по кругу; как ей спать и просыпаться по событию — [модуль 05](../05-interrupts/overview.ru.md).

## Связанные материалы

- [Регистры и PAC](../03-registers-and-pac/overview.ru.md)
- [Трейты и обобщения](../../../rust/modules/08-traits-and-generics/overview.ru.md)

## Источники

- [embedded-hal](https://docs.rs/embedded-hal/latest/embedded_hal/)
- [nrf51-hal](https://docs.rs/nrf51-hal/latest/nrf51_hal/)
- [The Embedded Rust Book: portability](https://docs.rust-embedded.org/book/portability/index.html)
