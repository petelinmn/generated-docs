---
title: "06 · Таймеры и шины: UART, I2C, SPI: экспертная теория"
lang: ru
track: rust-embedded
kind: module
doc: expert
slug: 06-timers-and-buses
part: 2
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 06 · Таймеры и шины: UART, I2C, SPI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Секундомер

Таймер умеет не только звонить, но и измерять. Задача `capture` копирует счётчик в регистр, и его можно прочитать, не останавливая счёт:

`src/bin/watch.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_hal::pac::{Peripherals, TIMER1};
use panic_semihosting as _;

/// Counts microseconds, up to 65 ms.
struct Watch(TIMER1);

impl Watch {
    fn new(timer: TIMER1) -> Self {
        // SAFETY: 16 MHz / 2^4 = 1 MHz; a one starts the task.
        timer.prescaler.write(|w| unsafe { w.prescaler().bits(4) });
        timer.tasks_start.write(|w| unsafe { w.bits(1) });
        Self(timer)
    }

    fn now(&self) -> u16 {
        // SAFETY: a one copies the counter into the register CC[0]: the counter itself cannot be read.
        self.0.tasks_capture[0].write(|w| unsafe { w.bits(1) });
        self.0.cc[0].read().bits() as u16
    }

    /// Right even if the counter went through zero once.
    fn since(&self, start: u16) -> u16 { self.now().wrapping_sub(start) }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let watch = Watch::new(Peripherals::take().unwrap().TIMER1);
    for _ in 0..20 { // 100 ms together: the counter overflows on the way
        let start = watch.now();
        while watch.since(start) < 5000 {}
        assert!(watch.since(start) < 60_000);
    }
    hprintln!("20 times 5 ms");
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin watch
```

```text
20 times 5 ms
```

Счётчик 16-битный и переполняется каждые 65 мс, то есть внутри измерения. `wrapping_sub` всё равно верна, пока интервал короче полного круга. Для длинных времён переполнения считает обработчик; так устроены [часы Embassy](../../overview.ru.md#дорожная-карта).

Захват может запускать и сам вывод: тогда длительность импульса измеряется без участия программы, с точностью до такта. В nRF для этого связывают событие GPIO и задачу таймера через блок **PPI**.

## Справочник

| Трейт `I2c` | Что на проводах |
|---|---|
| `write(a, &[…])` | старт, адрес+W, байты, стоп |
| `read(a, &mut […])` | старт, адрес+R, байты, стоп |
| `write_read(a, …, …)` | запись, повторный старт, чтение |
| `transaction(a, &mut […])` | любая последовательность без стопа внутри |

| Ошибка `i2c::ErrorKind` | Вероятная причина |
|---|---|
| `NoAcknowledge(Address)` | не тот адрес, нет питания |
| `NoAcknowledge(Data)` | устройство занято или не знает команду |
| `ArbitrationLoss` | на шине второй ведущий или помеха |
| `Bus` | линия прижата к земле |
| `Overrun` | не успели забрать байты |

| Режим SPI | CPOL | CPHA | Читают по фронту |
|---|---|---|---|
| 0 | 0 | 0 | нарастающему |
| 1 | 0 | 1 | спадающему |
| 2 | 1 | 0 | спадающему |
| 3 | 1 | 1 | нарастающему |

## Подвохи

- **Зависшая I2C.** Сброс посреди чтения оставляет датчик с прижатой SDA. Девять импульсов на SCL освобождают линию.
- **Растягивание такта**: устройство I2C вправе придержать SCL. Без предела ожидания программа зависнет вместе с ним.
- **SPI ничего не подтверждает**: отключённый чип «отвечает» `FF FF FF` или нулями. Проверяйте номер модели.
- **UART не знает о потерях**: в протоколе нужны длина и контрольная сумма.
- **Самонагрев датчика**: частые измерения завышают температуру.
- **Запись во внешнюю Flash или EEPROM** кончается не с последним байтом: спрашивайте о готовности.

## Вопросы с собеседований

<details>
<summary>Чем I2C отличается от SPI?</summary>


Два провода и адреса против отдельного CS и высокой скорости.


</details>

<details>
<summary>Зачем I2C подтягивающие резисторы?</summary>


Устройства умеют только прижимать линию к земле, вверх её тянет резистор.


</details>

<details>
<summary>Что такое повторный старт?</summary>


Новое обращение без стопа: никто другой не вклинится между запросом и ответом.


</details>

<details>
<summary>Почему UART требует точного такта?</summary>


Общего провода такта нет, приёмник отмеряет биты сам.


</details>

<details>
<summary>Чем `SpiBus` отличается от `SpiDevice`?</summary>


Второй управляет своим CS и делит шину с другими.


</details>

<details>
<summary>Зачем CRC в ответе датчика?</summary>


Отличить помеху от измерения.


</details>

<details>
<summary>Как проверить драйвер без датчика?</summary>


Подделкой шины с ожидаемыми байтами.


</details>

<details>
<summary>Почему приём UART не опрашивают в главном цикле?</summary>


Буфер приёмника мал, байты потеряются.


</details>

<details>
<summary>Как измерить длительность импульса?</summary>


Захватом таймера по фронтам сигнала.


</details>

<details>
<summary>Датчик перестал отвечать. Что делать?</summary>


Повторить, сбросить шину, выключить и включить питание датчика, сообщить о неисправности.


</details>

## Чек-лист code review

- Драйвер обобщён по трейту и возвращает ошибки шины.
- Проверены CRC и номер модели.
- У каждого ожидания есть предел.
- Паузы взяты из документации и названы.
- Длина строки и границы чисел проверены.
- Обмен SPI идёт одной транзакцией.

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [HAL и выводы GPIO](../04-hal-and-gpio/overview.ru.md)
- [Компьютерные сети](../../../networks/overview.ru.md)

## Источники

- [Understanding the I2C Bus, TI](https://www.ti.com/lit/an/slva704/slva704.pdf)
- [embedded-hal: i2c::ErrorKind](https://docs.rs/embedded-hal/latest/embedded_hal/i2c/enum.ErrorKind.html)
- [embedded-hal: режимы SPI](https://docs.rs/embedded-hal/latest/embedded_hal/spi/struct.Mode.html)
