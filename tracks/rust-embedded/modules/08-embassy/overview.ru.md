---
title: "08 · Async и Embassy"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 08-embassy
part: 2
levels: [1, 2, 3, 4]
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 08 · Async и Embassy

🌐 **Русский** · [English](overview.en.md)

> Мигать, мерить и слушать кнопку одновременно — без операционной системы и без ручного автомата состояний.

## Коротко

Модуль показывает Embassy: исполнитель `async`-задач для контроллеров, его ожидание времени и средства связи между задачами.

## Ключевые идеи

- Каждое дело — своя `async`-задача, написанная подряд, сверху вниз.
- `.await` отдаёт процессор другим; когда все ждут, он спит.
- Задачи живут в статической памяти: куча не нужна.
- Связь — каналы и сигналы из `embassy-sync`.
- Задача без `.await` задерживает всех.

## Минимальный пример

`src/bin/two.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_time::{Instant, Timer};
use panic_semihosting as _;

#[embassy_executor::task]
async fn blink(start: Instant) {
    for n in 1..=3 {
        Timer::after_millis(40).await;
        hprintln!("{} ms: lamp {}", start.elapsed().as_millis() / 10 * 10, n);
    }
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    let start = Instant::now();
    spawner.spawn(blink(start).unwrap());
    Timer::after_millis(60).await;
    hprintln!("{} ms: the sensor is ready", start.elapsed().as_millis() / 10 * 10);
    Timer::after_millis(100).await;
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin two
```

```text
40 ms: lamp 1
60 ms: the sensor is ready
80 ms: lamp 2
120 ms: lamp 3
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| много дел, которые в основном ждут | Embassy |
| одно простое дело | цикл и `wfi` |
| жёсткие сроки в микросекундах | прерывание или [RTIC](../../overview.ru.md#дорожная-карта) |
| нужны потоки и чужие библиотеки на C | RTOS: FreeRTOS, Zephyr |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | задачи, ожидание времени, сон процессора |
| [2. Продвинутая теория](advanced.ru.md) | каналы, сигналы, select, тайм-ауты |
| [3. Экспертная теория](expert.ru.md) | свои часы для Embassy, пул задач, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 08-embassy level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 08-embassy level 6` |

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Future и исполнитель](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)
- [select и отмена](../../../rust-async/modules/04-select-and-cancellation/overview.ru.md)
