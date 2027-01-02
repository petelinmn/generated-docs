---
title: "08 · Async и Embassy: продвинутая теория"
lang: ru
track: rust-embedded
kind: module
doc: advanced
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 08 · Async и Embassy: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Каналы, сигналы и select

Одна задача мерит, другая следит за дверью, третья решает:

`src/bin/fan.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_futures::select::{Either, select};
use embassy_sync::{blocking_mutex::raw::CriticalSectionRawMutex, channel::Channel, signal::Signal};
use embassy_time::{Duration, Ticker, Timer};
use panic_semihosting as _;

static READINGS: Channel<CriticalSectionRawMutex, i32, 4> = Channel::new();
static DOOR: Signal<CriticalSectionRawMutex, bool> = Signal::new();

#[embassy_executor::task]
async fn measure() {
    let mut ticker = Ticker::every(Duration::from_millis(20));
    for tenths in [215, 252, 241, 228] { // in place of the sensor
        ticker.next().await;
        READINGS.send(tenths).await;
    }
}

#[embassy_executor::task]
async fn door() {
    Timer::after_millis(50).await; // in place of the button
    DOOR.signal(true);
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    spawner.spawn(measure().unwrap());
    spawner.spawn(door().unwrap());
    let (mut on, mut seen) = (false, 0);
    while seen < 4 {
        match select(READINGS.receive(), DOOR.wait()).await {
            Either::First(tenths) => {
                on = if tenths > 250 { true } else if tenths < 230 { false } else { on };
                seen += 1;
                hprintln!("{}.{} C, fan {}", tenths / 10, tenths % 10, if on { "on" } else { "off" });
            }
            Either::Second(open) => hprintln!("door open: {}", open),
        }
    }
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin fan
```

```text
21.5 C, fan off
25.2 C, fan on
door open: true
24.1 C, fan on
22.8 C, fan off
```

- `Channel` хранит до четырёх значений и ничего не теряет: при полном канале `send` ждёт.
- `Signal` хранит одно последнее значение. Для состояния двери этого достаточно: старое никому не нужно.
- `select` ждёт оба события и продолжает с первым. Второе ожидание отменяется, но данные остаются в канале: `receive` их ещё не забрал.
- `Ticker` держит ритм. `Timer::after` в цикле отсчитывал бы паузу от конца работы и понемногу отставал.
- Параметр `CriticalSectionRawMutex` позволяет писать в канал из прерывания. Если все задачи на одном исполнителе, хватит `NoopRawMutex`.

| Средство | Хранит | Когда |
|---|---|---|
| `Channel` | очередь | команды, показания |
| `Signal` | последнее значение | «появилось новое» |
| `Watch` | последнее, для многих читателей | настройки |
| `PubSubChannel` | очередь для каждого подписчика | события для многих |
| `Mutex` | доступ к ресурсу | общая шина через `.await` |

## Предел ожидания

`src/bin/timeout.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_sync::{blocking_mutex::raw::CriticalSectionRawMutex, signal::Signal};
use embassy_time::{Duration, Timer, with_timeout};
use panic_semihosting as _;

static ANSWER: Signal<CriticalSectionRawMutex, i32> = Signal::new();

#[embassy_executor::task]
async fn slow_sensor() {
    Timer::after_millis(70).await;
    ANSWER.signal(215);
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    spawner.spawn(slow_sensor().unwrap());
    for attempt in 1..=3 {
        match with_timeout(Duration::from_millis(30), ANSWER.wait()).await {
            Ok(tenths) => hprintln!("attempt {}: {} tenths", attempt, tenths),
            Err(_) => hprintln!("attempt {}: no answer", attempt),
        }
    }
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin timeout
```

```text
attempt 1: no answer
attempt 2: no answer
attempt 3: 215 tenths
```

Датчик отвечает через 70 мс, предел — 30. Две попытки кончились ничем, третья успела. У каждого обращения к внешнему миру должен быть предел: провод может отвалиться.

`with_timeout` отменяет future, то есть удаляет его. Безопасно ли это, зависит от драйвера: операция с DMA должна остановить передачу в `Drop`. Подробнее — в [модуле об отмене](../../../rust-async/modules/04-select-and-cancellation/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `Mutex` из `embassy-sync` удерживают через долгое ожидание | остальные стоят | брать на одну операцию |
| `select` в цикле с `read_exact` | отменённое чтение теряет байты | отдельная задача и канал |
| `Signal` для команд | вторая команда стирает первую | `Channel` |
| `try_send(…).unwrap()` | паника при наплыве | решить, что терять |
| задача завершилась | дело молча перестало делаться | `-> !` и `loop` |

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Future и исполнитель](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)
- [select и отмена](../../../rust-async/modules/04-select-and-cancellation/overview.ru.md)

## Источники

- [embassy-sync](https://docs.rs/embassy-sync/latest/embassy_sync/)
- [embassy-futures: select](https://docs.rs/embassy-futures/latest/embassy_futures/select/index.html)
- [embedded-hal-async](https://docs.rs/embedded-hal-async/latest/embedded_hal_async/)
