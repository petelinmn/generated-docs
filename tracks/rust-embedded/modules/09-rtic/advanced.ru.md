---
title: "09 · RTIC: приоритеты и ресурсы: продвинутая теория"
lang: ru
track: rust-embedded
kind: module
doc: advanced
slug: 09-rtic
part: 3
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 09 · RTIC: приоритеты и ресурсы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Канал между задачами

Общая ячейка хранит одно значение. Если показаний много, их передаёт канал из `rtic-sync`:

`src/bin/channel.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    use cortex_m_semihosting::{debug, hprintln};
    use rtic_sync::{channel::{Receiver, Sender}, make_channel};

    #[shared]
    struct Shared {}

    #[local]
    struct Local {}

    #[init]
    fn init(_: init::Context) -> (Shared, Local) {
        let (to_report, readings) = make_channel!(i32, 2);
        report::spawn(readings).unwrap();
        measure::spawn(to_report).unwrap();
        (Shared {}, Local {})
    }

    #[task(priority = 2)]
    async fn measure(_: measure::Context, mut to_report: Sender<'static, i32, 2>) {
        for tenths in [215, 216, 218, 221] {
            hprintln!("measured {}", tenths);
            to_report.send(tenths).await.unwrap(); // full: gives the processor away
        }
    } // the sender is dropped: the receiver learns about it

    #[task(priority = 1)]
    async fn report(_: report::Context, mut readings: Receiver<'static, i32, 2>) {
        while let Ok(tenths) = readings.recv().await { hprintln!("    reported {}", tenths) }
        hprintln!("no more readings");
        debug::exit(debug::EXIT_SUCCESS);
    }
}
```

```bash
cargo run -q --release --bin channel
```

```text
measured 215
measured 216
measured 218
measured 221
    reported 215
    reported 216
    reported 218
    reported 221
no more readings
```

Ёмкость канала — 2. `measure` важнее, поэтому успевает положить два показания, пока `report` ждёт. На третьем `send` останавливается и отдаёт процессор.

Дальше видно вытеснение: `report` забрал первое показание, в канале появилось место, и `measure` сразу вклинилась, раньше, чем `report` успел напечатать. Поэтому «measured 221» стоит перед «reported 215».

Отправитель удалён — `recv` возвращает ошибку, и приёмник знает, что данных больше не будет.

## Задача занята

`src/bin/full.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0])]
mod app {
    use cortex_m_semihosting::{debug, hprintln};

    #[shared]
    struct Shared {}

    #[local]
    struct Local {}

    #[init]
    fn init(_: init::Context) -> (Shared, Local) {
        hprintln!("first: {:?}", send::spawn(215));
        hprintln!("second: {:?}", send::spawn(252)); // the first one has not started yet
        (Shared {}, Local {})
    }

    #[task(priority = 1)]
    async fn send(_: send::Context, tenths: i32) { hprintln!("sent {}", tenths); }

    #[idle]
    fn idle(_: idle::Context) -> ! {
        hprintln!("idle: now {:?}", send::spawn(216));
        debug::exit(debug::EXIT_SUCCESS);
        loop { cortex_m::asm::wfi() }
    }
}
```

```bash
cargo run -q --release --bin full
```

```text
first: Ok(())
second: Err(252)
sent 215
sent 216
idle: now Ok(())
```

Место под задачу одно. Пока первая не началась, второй запуск возвращает `Err` с тем же значением: оно не пропало, можно решить, что с ним делать. После завершения место свободно.

`#[idle]` — самая неважная задача: работает, когда остальным делать нечего. Без неё RTIC сам усыпляет процессор.

## Сколько держать блокировку

`src/bin/late.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[inline(always)]
fn micros(timer: &nrf51_pac::TIMER1) -> u16 {
    // SAFETY: a one copies the counter into CC[0].
    timer.tasks_capture[0].write(|w| unsafe { w.bits(1) });
    timer.cc[0].read().bits() as u16
}

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    use crate::micros;
    use cortex_m_semihosting::{debug, hprintln};
    use nrf51_pac::{Interrupt, TIMER1};

    #[shared]
    struct Shared { total: u32 }

    #[local]
    struct Local { timer: TIMER1 }

    #[init]
    fn init(cx: init::Context) -> (Shared, Local) {
        let timer = cx.device.TIMER1;
        timer.prescaler.write(|w| unsafe { w.prescaler().bits(4) });
        timer.tasks_start.write(|w| unsafe { w.bits(1) });
        slow::spawn().unwrap();
        (Shared { total: 0 }, Local { timer })
    }

    #[task(shared = [total], local = [timer], priority = 1)]
    async fn slow(mut cx: slow::Context) {
        let work = |timer: &TIMER1| { let start = micros(timer); while micros(timer).wrapping_sub(start) < 3000 {} };
        hprintln!("the whole work under the lock");
        cx.shared.total.lock(|total| {
            rtic::pend(Interrupt::RADIO);
            rtic::pend(Interrupt::RNG);
            work(cx.local.timer);
            hprintln!("  slow: end of the lock");
            *total += 1;
        });
        hprintln!("only the change under the lock");
        rtic::pend(Interrupt::RADIO);
        work(cx.local.timer);
        hprintln!("  slow: end of the work");
        cx.shared.total.lock(|total| *total += 1);
        debug::exit(debug::EXIT_SUCCESS);
    }

    #[task(binds = RADIO, shared = [total], priority = 2)]
    fn user_of_total(mut cx: user_of_total::Context) {
        cx.shared.total.lock(|total| *total += 1);
        hprintln!("  radio: uses total");
    }

    #[task(binds = RNG, priority = 3)]
    fn stranger(_: stranger::Context) { hprintln!("  rng: does not use total"); }
}
```

```bash
cargo run -q --release --bin late
```

```text
the whole work under the lock
  rng: does not use total
  slow: end of the lock
  radio: uses total
only the change under the lock
  radio: uses total
  slow: end of the work
```

Пока `slow` держит `total`, обработчик `RADIO` ждёт: он тоже пользуется `total`, и его приоритет — 2. А `RNG` с приоритетом 3 проходит сразу, хотя критическая секция из модуля 05 остановила бы всех. Если под блокировкой только само изменение, не ждёт никто.

Закрываются все задачи с приоритетом до самого важного пользователя ресурса включительно, даже если сам ресурс им не нужен. На Cortex-M0 RTIC выключает их прерывания по одному, маской, на Cortex-M3 и старше записывает предел в регистр `BASEPRI`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| расчёт внутри `lock` | важная задача опоздала | скопировать, посчитать, записать |
| `spawn().unwrap()` на частом событии | паника, когда задача занята | обработать `Err` или взять канал |
| бесконечный цикл без `.await` в программной задаче | все задачи этого и низших приоритетов стоят | ждать или закончить |
| данные прячут в `static mut` | проверок нет | ресурс |
| большой `init` | прерывания закрыты всё это время | только настройка, работа — в задачах |

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Async и Embassy](../08-embassy/overview.ru.md)
- [Операционные системы: планирование](../../../operating-systems/overview.ru.md)

## Источники

- [RTIC: программные задачи](https://rtic.rs/2/book/en/by-example/software_tasks.html)
- [RTIC: каналы](https://rtic.rs/2/book/en/by-example/channel.html)
- [rtic-sync](https://docs.rs/rtic-sync/latest/rtic_sync/)
