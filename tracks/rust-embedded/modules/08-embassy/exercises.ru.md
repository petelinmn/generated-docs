---
title: "Упражнения: 08 · Async и Embassy"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Упражнения: 08 · Async и Embassy

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Кнопка без дребезга

**Задача:** напишите `stable_level`: функция возвращает уровень кнопки, когда он не менялся 20 мс. Контакты изображает отдельная задача.

<details>
<summary>Подсказка</summary>


`select` между новым фронтом и таймером.


</details>

<details>
<summary>Решение</summary>


`src/bin/button.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_futures::select::{Either, select};
use embassy_sync::{blocking_mutex::raw::CriticalSectionRawMutex, signal::Signal};
use embassy_time::Timer;
use panic_semihosting as _;

static EDGE: Signal<CriticalSectionRawMutex, bool> = Signal::new();

/// Returns a level only after it has been still for 20 ms.
async fn stable_level() -> bool {
    let mut level = EDGE.wait().await;
    loop {
        match select(EDGE.wait(), Timer::after_millis(20)).await {
            Either::First(new) => level = new, // bounced again: wait from the beginning
            Either::Second(()) => return level,
        }
    }
}

#[embassy_executor::task]
async fn contacts() {
    for (pause, level) in [(10, true), (2, false), (3, true), (60, false), (4, true), (4, false)] {
        Timer::after_millis(pause).await;
        EDGE.signal(level);
    }
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    spawner.spawn(contacts().unwrap());
    for _ in 0..2 { hprintln!("pressed: {}", stable_level().await) }
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin button
```

```text
pressed: true
pressed: false
```

Каждый новый фронт начинает отсчёт заново. Сравните с `Button` из [модуля 04](../04-hal-and-gpio/advanced.ru.md): там то же самое записано счётчиком вызовов.


</details>

## 2. Датчик с повторами

**Задача:** напишите функцию, которая делает до трёх попыток чтения, каждую не дольше 30 мс, с паузой 10 мс между ними.

<details>
<summary>Подсказка</summary>


Функция `async`, внутри `with_timeout`.


</details>

<details>
<summary>Решение</summary>

```rust
async fn read_patiently<F>(mut read: impl FnMut() -> F) -> Option<i32>
where
    F: Future<Output = Result<i32, BusError>>,
{
    for _ in 0..3 {
        if let Ok(Ok(tenths)) = with_timeout(Duration::from_millis(30), read()).await {
            return Some(tenths);
        }
        Timer::after_millis(10).await;
    }
    None
}
```

`Ok(Ok(…))`: внешний результат — успели ли, внутренний — ответил ли датчик. Наибольшее время известно заранее: 3 × 40 = 120 мс, и его сравнивают со сторожевым таймером.

</details>

## 3. Разделить на задачи

**Задача:** контроллер читает датчик раз в секунду, управляет вентилятором, принимает команды по UART, показывает состояние на экране и держит сторожевой таймер. Предложите задачи и связи.

<details>
<summary>Подсказка</summary>


Одна задача — одно ожидание и один хозяин устройства.


</details>

<details>
<summary>Решение</summary>

| Задача | Ждёт | Владеет | Связь |
|---|---|---|---|
| measure | `Ticker` 1 с | датчик, I2C | `Watch` с температурой |
| control | температуру или порог | вентилятор | `Watch` с состоянием |
| commands | байты UART | UART | `Signal` с новым порогом |
| screen | новое состояние | экран | читает `Watch` |
| watchdog | `Ticker` 2 с | сторожевой таймер | проверяет отметки остальных |

Экран обычно медленный: отдельная задача не задерживает вентилятор, а `Watch` позволяет ей пропустить промежуточные значения. Если экран висит на той же I2C, шину делят через `Mutex` из `embassy-sync` или `I2cDevice` из `embassy-embedded-hal`.

</details>
