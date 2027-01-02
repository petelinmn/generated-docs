---
title: "09 · RTIC: приоритеты и ресурсы"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 09-rtic
part: 3
levels: [1, 2, 3, 4]
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 09 · RTIC: приоритеты и ресурсы

🌐 **Русский** · [English](overview.en.md)

> Кто важнее — решено заранее, общие данные защищены настолько, насколько нужно, и всё это проверено при сборке.

## Коротко

Модуль показывает RTIC: программу как набор задач с приоритетами, где макрос сам расставляет блокировки и доказывает, что взаимной остановки не будет.

## Ключевые идеи

- Задача — обработчик прерывания устройства или `async fn`, запущенная из программы.
- Важная задача прерывает менее важную сразу, не дожидаясь `.await`.
- `shared` — общие данные, доступ через `lock`; `local` — данные одной задачи, без блокировок.
- Блокировка откладывает задачи только до нужного приоритета: более важные работают.
- Взаимная остановка невозможна по построению.

## Минимальный пример

`src/bin/app.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    use cortex_m_semihosting::{debug, hprintln};
    use nrf51_pac::TIMER0;

    #[shared]
    struct Shared { limit: i32, alarms: u32 }

    #[local]
    struct Local { timer: TIMER0, tick: usize }

    #[init]
    fn init(cx: init::Context) -> (Shared, Local) {
        let timer = cx.device.TIMER0;
        // SAFETY: 1 MHz, a period of 10 ms, the counter goes back to zero by itself.
        unsafe {
            timer.prescaler.write(|w| w.prescaler().bits(4));
            timer.cc[0].write(|w| w.bits(10_000));
            timer.shorts.write(|w| w.compare0_clear().enabled());
            timer.intenset.write(|w| w.compare0().set());
            timer.tasks_start.write(|w| w.bits(1));
        }
        (Shared { limit: 250, alarms: 0 }, Local { timer, tick: 0 })
    }

    /// Hardware calls it. Short: takes a reading and passes it on.
    #[task(binds = TIMER0, local = [timer, tick], priority = 3)]
    fn measure(cx: measure::Context) {
        cx.local.timer.events_compare[0].reset();
        const READINGS: [i32; 4] = [215, 252, 241, 262]; // in place of the sensor
        if let Some(&tenths) = READINGS.get(*cx.local.tick) {
            check::spawn(tenths).unwrap();
        } else {
            finish::spawn().ok();
        }
        *cx.local.tick += 1;
    }

    /// Software calls it: `measure` with `spawn`.
    #[task(shared = [limit, alarms], priority = 2)]
    async fn check(mut cx: check::Context, tenths: i32) {
        let limit = cx.shared.limit.lock(|limit| *limit);
        if tenths > limit {
            cx.shared.alarms.lock(|alarms| *alarms += 1);
            hprintln!("{} is above {}", tenths, limit);
        }
    }

    #[task(shared = [alarms], priority = 1)]
    async fn finish(mut cx: finish::Context) {
        hprintln!("alarms: {}", cx.shared.alarms.lock(|alarms| *alarms));
        debug::exit(debug::EXIT_SUCCESS);
    }
}
```

```bash
cargo run -q --release --bin app
```

```text
252 is above 250
262 is above 250
alarms: 2
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| есть сроки, которые нельзя пропустить | RTIC |
| дела в основном ждут связи и датчиков | [Embassy](../08-embassy/overview.ru.md) |
| одно прерывание и главный цикл | [критическая секция](../05-interrupts/overview.ru.md) |
| динамическое число задач | RTOS |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | задачи с приоритетами, общие и свои данные |
| [2. Продвинутая теория](advanced.ru.md) | каналы, занятая задача, короткие блокировки |
| [3. Экспертная теория](expert.ru.md) | потолок приоритета, сравнение с Embassy, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 09-rtic level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 09-rtic level 6` |

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Async и Embassy](../08-embassy/overview.ru.md)
- [Операционные системы: планирование](../../../operating-systems/overview.ru.md)
