---
title: "08 · Async и Embassy: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 08 · Async и Embassy: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-interrupts/basics.ru.md), [Future и исполнитель](../../../rust-async/modules/01-futures-and-executor/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Контроллер мигает лампой каждые 40 мс, раз в секунду мерит температуру и слушает дверь. В одном цикле с отметками времени это превращается в клубок. К концу модуля читатель умеет:

- разделить программу на задачи;
- ждать время без занятого процессора;
- находить задачу, которая мешает остальным.

## Модель: один повар, много кастрюль

Повар один, блюд несколько. Он ставит кастрюлю, заводит таймер и переходит к следующей. Ждать у плиты незачем. Когда всё варится, он садится отдохнуть, пока не зазвонит какой-нибудь таймер.

```mermaid
flowchart LR
  E["исполнитель"] --> A["задача blink"] -->|".await"| E
  E --> B["задача main"] -->|".await"| E
  E -->|"все ждут"| S["сон wfe"]
  T["прерывание таймера"] -->|"будит задачу"| E
```

- **Исполнитель (executor)** — повар: по очереди продолжает задачи, которым есть что делать.
- **Задача** — рецепт с паузами, `async fn` с `#[embassy_executor::task]`.
- **Waker** — таймер на кастрюле: прерывание говорит, какую задачу продолжить.

В отличие от [потоков](../../../operating-systems/overview.ru.md), у задач нет своих стеков: каждая занимает ровно столько, сколько нужно её переменным.

## Подготовка

`.cargo/config.toml` и `memory.x` — из [модуля 01](../01-no-std/basics.ru.md).

`Cargo.toml`:

```toml
[package]
name = "sensor"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
critical-section = "1"
embassy-executor = { version = "0.10", features = ["platform-cortex-m", "executor-thread"] }
embassy-futures = "0.1"
embassy-sync = "0.9"
embassy-time = { version = "0.5", features = ["tick-hz-1_000_000"] }
embassy-time-driver = { version = "0.2", features = ["tick-hz-1_000_000"] }
embassy-time-queue-utils = { version = "0.3", features = ["generic-queue-8"] }
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
```

Embassy нужны часы. Для настоящих плат их приносит HAL: `embassy-nrf`, `embassy-stm32`, `embassy-rp`. Для micro:bit в QEMU они написаны отдельно: возьмите `src/lib.rs` из [экспертной части](expert.ru.md#свои-часы) и пока не разбирайте.

## Две задачи

Код — в [обзоре](overview.ru.md).

1. `#[embassy_executor::main]` создаёт исполнителя и первую задачу.
2. `start_clock` запускает таймер. С HAL вместо этого пишут `let p = embassy_nrf::init(Default::default());`.
3. `spawner.spawn(blink(start).unwrap())` запускает вторую задачу. Она начнёт работать, когда `main` дойдёт до `.await`.
4. `Timer::after_millis(40).await` отдаёт процессор на 40 мс.

По выводу видно чередование: 40, 60, 80, 120. Две задачи ждали одновременно, а процессор почти всё время спал.

## Кто не отдаёт процессор

`src/bin/block.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_futures::yield_now;
use embassy_time::{Instant, Timer};
use panic_semihosting as _;

/// Long calculations. With `polite` it gives others a turn after each part.
async fn report(polite: bool) {
    for _ in 0..10 {
        let part = Instant::now();
        while part.elapsed().as_millis() < 10 {} // a part of the work without a single await
        if polite { yield_now().await }
    }
}

/// How late the pulse of 5 ms comes at worst.
async fn pulse() -> u64 {
    let mut worst = 0;
    for _ in 0..4 {
        let start = Instant::now();
        Timer::after_millis(5).await;
        worst = worst.max(start.elapsed().as_millis() - 5);
    }
    worst
}

#[embassy_executor::main]
async fn main(_spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    for polite in [false, true] {
        let (worst, ()) = embassy_futures::join::join(pulse(), report(polite)).await;
        hprintln!("polite {}: late by more than 50 ms: {}", polite, worst > 50);
    }
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin block
```

```text
polite false: late by more than 50 ms: true
polite true: late by more than 50 ms: false
```

Отчёт считает 10 раз по 10 мс. Без `.await` он держит процессор все 100 мс, и импульс на 5 мс опаздывает больше чем на 50. С `yield_now().await` после каждой части другие задачи получают ход.

Исполнитель не отбирает процессор сам: это **кооперативная многозадачность**.

## Когда использовать

| | Цикл и отметки | Embassy | RTIC | FreeRTOS |
|---|---|---|---|---|
| задачи | автомат руками | `async fn` | обработчики и `async` | потоки |
| память на задачу | поля | переменные задачи | один стек на всех | стек на каждый поток |
| прерывает долгую задачу | нет | нет, нужен второй исполнитель | да | да |
| драйверы | любые | свои и `embedded-hal-async` | любые | на C |

**Подходит:** датчики, связь, кнопки — дела, которые ждут. **Не подходит:** один непрерывный расчёт.

## Попробуйте сами

<details>
<summary>Замените в `blink` ожидание на `cortex_m::asm::delay(1_000_000)`.</summary>


Лампа замигает подряд, а `main` продолжится только после третьего раза.


</details>

<details>
<summary>Запустите `blink` дважды.</summary>


Второй вызов вернёт ошибку: место отведено под одну копию. Сколько их нужно, говорит `pool_size`.


</details>

## Ошибки новичка

- ❌ `delay_ms` из HAL внутри задачи → ✅ `Timer::after_millis(…).await`.
- ❌ Ждать флаг в пустом цикле → ✅ `Signal` или канал.
- ❌ Долгий расчёт одним куском → ✅ части и `yield_now().await`.
- ❌ Забыть `.await` → ✅ не игнорировать предупреждение: future без него ничего не делает.

## Итоги

- Каждое дело — отдельная задача, паузы пишутся как паузы.
- Пока все ждут, процессор спит.
- Задачи обязаны регулярно отдавать процессор.

**Дальше:** что делать, если срочное не может ждать чужого `.await`, — [модуль 09](../../overview.ru.md#дорожная-карта).

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Future и исполнитель](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)
- [select и отмена](../../../rust-async/modules/04-select-and-cancellation/overview.ru.md)

## Источники

- [Embassy book](https://embassy.dev/book/)
- [embassy-executor](https://docs.rs/embassy-executor/latest/embassy_executor/)
- [embassy-time](https://docs.rs/embassy-time/latest/embassy_time/)
