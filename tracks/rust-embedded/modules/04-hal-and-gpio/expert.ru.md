---
title: "04 · HAL и выводы GPIO: экспертная теория"
lang: ru
track: rust-embedded
kind: module
doc: expert
slug: 04-hal-and-gpio
part: 1
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# 04 · HAL и выводы GPIO: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Типы-состояния изнутри

Приём, на котором стоит HAL, помещается в один файл:

`src/bin/state.rs`:

```rust
#![no_std]
#![no_main]

use core::{convert::Infallible, marker::PhantomData};
use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use embedded_hal::digital::{ErrorType, OutputPin};
use nrf51_hal::pac::{GPIO, Peripherals};
use panic_semihosting as _;

struct Input;
struct Output;

/// A pin takes no memory: the number and the mode live in the type.
struct Pin<const N: usize, Mode>(PhantomData<Mode>);

impl<const N: usize> Pin<N, Input> {
    fn into_output(self, gpio: &GPIO) -> Pin<N, Output> {
        gpio.pin_cnf[N].write(|w| w.dir().output());
        Pin(PhantomData)
    }
}

impl<const N: usize> ErrorType for Pin<N, Output> { type Error = Infallible; }

impl<const N: usize> OutputPin for Pin<N, Output> {
    fn set_high(&mut self) -> Result<(), Infallible> {
        // SAFETY: OUTSET changes only the bits with a one; this pin belongs to `self`.
        unsafe { (*GPIO::ptr()).outset.write(|w| w.bits(1 << N)) }
        Ok(())
    }
    fn set_low(&mut self) -> Result<(), Infallible> {
        // SAFETY: the same for OUTCLR.
        unsafe { (*GPIO::ptr()).outclr.write(|w| w.bits(1 << N)) }
        Ok(())
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let gpio = Peripherals::take().unwrap().GPIO;
    let pin: Pin<13, Input> = Pin(PhantomData); // a real HAL gives every pin out only once
    let mut pin = pin.into_output(&gpio);
    pin.set_high().unwrap();
    hprintln!("out: {:#x}, a pin takes {} bytes", gpio.out.read().bits(), size_of_val(&pin));
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin state
```

```text
out: 0x2000, a pin takes 0 bytes
```

- Номер вывода — параметр-константа, режим — параметр-тип. Значение занимает 0 байт: всё известно компилятору.
- `into_output(self, …)` уничтожает вывод-вход. Обратного пути без нового преобразования нет.
- `OutputPin` реализован только для `Pin<N, Output>`, отсюда и ошибка «нет метода».
- `type Error = Infallible` говорит, что ошибки невозможны: компилятор выбросит их обработку.
- Создание `Pin(PhantomData)` в примере открыто. В настоящем HAL его прячет модуль, и вывод можно получить один раз.

Цена приёма — длинные типы в структурах. Для массива выводов тип стирают: `.degrade()` превращает `P0_13<Output<PushPull>>` в `Pin<Output<PushPull>>` с номером внутри, и он занимает байт.

## Справочник

| Трейт `embedded-hal` 1.0 | Методы |
|---|---|
| `digital::OutputPin` | `set_high`, `set_low`, `set_state` |
| `digital::StatefulOutputPin` | `is_set_high`, `is_set_low`, `toggle` |
| `digital::InputPin` | `is_high`, `is_low` |
| `delay::DelayNs` | `delay_ns`, `delay_us`, `delay_ms` |
| `pwm::SetDutyCycle` | `max_duty_cycle`, `set_duty_cycle`, `set_duty_cycle_percent` |
| `i2c::I2c` | `read`, `write`, `write_read`, `transaction` |
| `spi::SpiBus`, `spi::SpiDevice` | шина целиком; устройство со своим выводом выбора |

| Crate рядом | Что добавляет |
|---|---|
| `embedded-hal-async` | те же трейты с `async` |
| `embedded-hal-nb` | неблокирующие методы |
| `embedded-hal-bus` | общая шина для нескольких устройств |
| `embedded-io` | потоки байтов: UART, сокеты |

| Режим вывода | Для чего |
|---|---|
| push-pull | светодиод, вход другой микросхемы |
| open-drain | линии I2C, несколько устройств на одном проводе |
| floating | вход с внешним резистором, аналоговый сигнал |
| pull-up, pull-down | кнопки, переключатели |

## Подвохи

- **Вывод при сбросе** — вход. Внешнее реле в это время должно быть выключено резистором на плате, а не программой.
- **`set_high` у инвертированного реле** выключает его: смысл уровня знает схема.
- **`&mut P` тоже реализует `OutputPin`**: драйверу можно дать вывод взаймы.
- **Чтение выхода** (`is_set_high`) говорит, что записано, а не что на проводе.
- **`DelayNs`** обещает «не меньше», а не «ровно».
- **Часы без кварца** ошибаются на единицы процентов: UART на высокой скорости это замечает.

## Вопросы с собеседований

<details>
<summary>Чем HAL отличается от PAC?</summary>


PAC описывает регистры, HAL — действия, с проверкой режимов и владения.


</details>

<details>
<summary>Что такое тип-состояние (typestate)?</summary>


Режим записан в типе: недопустимое действие не компилируется.


</details>

<details>
<summary>Сколько памяти занимает вывод в HAL?</summary>


Обычно нисколько.


</details>

<details>
<summary>Зачем нужен `embedded-hal`?</summary>


Чтобы драйвер датчика работал с любым чипом.


</details>

<details>
<summary>Почему методы возвращают `Result`?</summary>


Вывод или шина могут быть внешними и отказать.


</details>

<details>
<summary>Что означает `Infallible`?</summary>


Ошибки этого типа не существует.


</details>

<details>
<summary>Зачем гистерезис?</summary>


Чтобы не переключаться от шума около порога.


</details>

<details>
<summary>Что такое дребезг?</summary>


Многократное замыкание контактов при одном нажатии.


</details>

<details>
<summary>Как проверить драйвер без платы?</summary>


Подделка трейтов `embedded-hal`, тесты на компьютере.


</details>

<details>
<summary>Как хранить разные выводы в массиве?</summary>


Стереть номер из типа: `degrade` или аналог.


</details>

## Чек-лист code review

- Драйверы обобщены по трейтам, без типов HAL.
- Ошибки выводов и шин возвращаются.
- Начальные уровни выходов безопасны.
- Входы имеют подтяжку.
- Есть гистерезис и защита от дребезга.
- Драйверы покрыты тестами с проверкой обращений.

## Связанные материалы

- [Регистры и PAC](../03-registers-and-pac/overview.ru.md)
- [Трейты и обобщения](../../../rust/modules/08-traits-and-generics/overview.ru.md)

## Источники

- [The Embedded Rust Book: typestate](https://docs.rust-embedded.org/book/static-guarantees/typestate-programming.html)
- [embedded-hal: миграция 0.2 → 1.0](https://github.com/rust-embedded/embedded-hal/blob/master/docs/migrating-from-0.2-to-1.0.md)
- [HAL design patterns](https://docs.rust-embedded.org/book/design-patterns/hal/index.html)
