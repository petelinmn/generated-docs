---
title: "08 · Async и Embassy: экспертная теория"
lang: ru
track: rust-embedded
kind: module
doc: expert
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 08 · Async и Embassy: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Свои часы

`embassy-time` не знает, какой таймер есть у чипа. Ему нужен **драйвер времени**: текущий момент в тиках и обещание разбудить. Ниже он сделан на 16-битном `TIMER0`:

`src/lib.rs`:

```rust
#![no_std]

//! The clock for embassy-time on TIMER0: ticks of one microsecond.

use core::{cell::RefCell, task::Waker};
use critical_section::{CriticalSection, Mutex};
use embassy_time_driver::Driver;
use embassy_time_queue_utils::Queue;
use nrf51_pac::{Interrupt, NVIC, TIMER0, interrupt};

const SLICE: u64 = 50_000; // the counter has 16 bits, 65 ms: wake up at least this often

struct State { base: u64, last: u16, queue: Queue }

struct Clock(Mutex<RefCell<State>>);

embassy_time_driver::time_driver_impl!(static CLOCK: Clock =
    Clock(Mutex::new(RefCell::new(State { base: 0, last: 0, queue: Queue::new() }))));

fn timer() -> &'static nrf51_pac::timer0::RegisterBlock {
    // SAFETY: only this file works with TIMER0, always inside a critical section.
    unsafe { &*TIMER0::ptr() }
}

impl State {
    fn now(&mut self) -> u64 {
        timer().tasks_capture[1].write(|w| unsafe { w.bits(1) });
        let counter = timer().cc[1].read().bits() as u16;
        self.base += u64::from(counter.wrapping_sub(self.last)); // the part added since the last look
        self.last = counter;
        self.base
    }

    /// Wakes those whose time has come and sets the alarm for the next one.
    fn plan(&mut self) {
        loop {
            let now = self.now();
            let next = self.queue.next_expiration(now);
            let wait = next.saturating_sub(now).clamp(20, SLICE);
            timer().cc[0].write(|w| unsafe { w.bits(u32::from(self.last.wrapping_add(wait as u16))) });
            if self.now() - now < wait { return } // the moment is still ahead: the alarm will not be missed
        }
    }
}

impl Driver for Clock {
    fn now(&self) -> u64 {
        critical_section::with(|cs| self.0.borrow_ref_mut(cs).now())
    }

    fn schedule_wake(&self, at: u64, waker: &Waker) {
        critical_section::with(|cs| {
            let mut state = self.0.borrow_ref_mut(cs);
            if state.queue.schedule_wake(at, waker) { state.plan() }
        });
    }
}

#[interrupt]
fn TIMER0() {
    critical_section::with(|cs: CriticalSection| {
        timer().events_compare[0].reset();
        CLOCK.0.borrow_ref_mut(cs).plan();
    });
}

/// Call once, before the first wait.
pub fn start_clock(_timer: TIMER0) {
    timer().prescaler.write(|w| unsafe { w.prescaler().bits(4) }); // 16 MHz / 2^4
    timer().intenset.write(|w| w.compare0().set());
    timer().tasks_start.write(|w| unsafe { w.bits(1) });
    critical_section::with(|cs| CLOCK.0.borrow_ref_mut(cs).plan());
    // SAFETY: the state is ready, the handler may run.
    unsafe { NVIC::unmask(Interrupt::TIMER0) }
}
```

- `now` складывает 64-битное время из кусочков: сколько прибавилось с прошлого взгляда. Это верно, если смотреть чаще полного круга счётчика, поэтому будильник ставится не дальше чем на 50 мс.
- `Queue` хранит, кого и когда будить. `next_expiration` будит созревших и возвращает следующий срок.
- В `plan` после установки будильника время проверяется снова. Иначе срок, который прошёл за эти микросекунды, ждал бы целый круг счётчика.
- `time_driver_impl!` регистрирует драйвер на всю программу. Второго быть не может: компоновщик найдёт два одинаковых имени.

В HAL так же устроены драйверы для nRF и STM32, но на часах RTC или 32-битных таймерах: чип просыпается реже.

## Пул задач

`src/bin/pool.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_time::{Instant, Timer};
use panic_semihosting as _;

#[embassy_executor::task(pool_size = 2)]
async fn watch(room: &'static str, pause: u64) {
    loop {
        Timer::after_millis(pause).await;
        hprintln!("{}", room);
    }
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    let start = Instant::now();
    spawner.spawn(watch("tea", 40).unwrap());
    spawner.spawn(watch("coffee", 65).unwrap());
    hprintln!("the third: {}", if watch("cocoa", 10).is_err() { "no place" } else { "started" });
    Timer::at(start + embassy_time::Duration::from_millis(100)).await;
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin pool
```

```text
the third: no place
tea
coffee
tea
```

`#[task(pool_size = 2)]` отводит в `static` место под две копии. Третья получает ошибку, а не память из кучи. Поэтому `spawn` не бывает неожиданностью через месяц: если места хватило в проверке, хватит и потом.

Сколько это занимает:

```bash
rust-size target/thumbv6m-none-eabi/release/two target/thumbv6m-none-eabi/release/fan
```

```text
   text	   data	    bss	    dec	    hex	filename
  10444	      0	    352	  10796	   2a2c	target/thumbv6m-none-eabi/release/two
  10088	      0	    472	  10560	   2940	target/thumbv6m-none-eabi/release/fan
```

Две программы с исполнителем, часами, очередями и печатью помещаются в 11 КБ Flash и полкилобайта RAM.

## Справочник

| Средство | Действие |
|---|---|
| `Timer::after`, `Timer::at` | через время; в назначенный момент |
| `Ticker::every` | ровный ритм |
| `with_timeout`, `with_deadline` | предел ожидания |
| `select`, `select3`, `select_array` | первое из событий |
| `join`, `join_array` | все вместе, в одной задаче |
| `yield_now` | отдать один ход |
| `block_on` | дождаться одного future без исполнителя |

| Исполнитель | Где работает |
|---|---|
| `thread` | вместо `main`, спит по `wfe` |
| `InterruptExecutor` | в прерывании с выбранным приоритетом |
| `raw::Executor` | свой вариант: другое ядро, игровой цикл |

Два исполнителя дают вытеснение: задачи `InterruptExecutor` прерывают задачи основного.

## Подвохи

- **Тики**: частоту `tick-hz-…` задают один раз на программу, и она должна совпадать с драйвером времени.
- **Переменные через `.await`** хранятся в задаче: буфер на 1 КБ увеличит её на 1 КБ навсегда.
- **`Spawner` не передать в прерывание**: для этого есть `SendSpawner`, и задача должна быть `Send`.
- **`join` не параллелен**: ветки идут по очереди внутри одной задачи.
- **Сон и отладчик**: исполнитель усыпляет процессор, и журнал на некоторых чипах рвётся.
- **Версии** crate Embassy обновляют вместе: несовпавший `embassy-time-driver` не скомпонуется.

## Вопросы с собеседований

<details>
<summary>Чем исполнитель отличается от планировщика RTOS?</summary>


Не отнимает процессор: переключение только на `.await`.


</details>

<details>
<summary>Где хранится состояние задачи?</summary>


В статической памяти, размер известен при сборке.


</details>

<details>
<summary>Как процессор засыпает?</summary>


Когда нет готовых задач, исполнитель выполняет `wfe`.


</details>

<details>
<summary>Кто будит задачу?</summary>


Прерывание через `Waker`.


</details>

<details>
<summary>Чем `Signal` отличается от `Channel`?</summary>


Хранит только последнее значение.


</details>

<details>
<summary>Зачем `Ticker`, если есть `Timer::after`?</summary>


Не накапливает опоздание.


</details>

<details>
<summary>Что произойдёт при запуске второй копии задачи без `pool_size`?</summary>


Ошибка: место занято.


</details>

<details>
<summary>Как получить вытеснение в Embassy?</summary>


Второй исполнитель в прерывании с более высоким приоритетом.


</details>

<details>
<summary>Что опасного в `with_timeout`?</summary>


Отменённая операция могла быть выполнена наполовину.


</details>

<details>
<summary>Почему не Tokio?</summary>


Ему нужны операционная система, куча и потоки.


</details>

## Чек-лист code review

- В задачах нет блокирующих задержек и пустых циклов.
- Каждое внешнее ожидание имеет предел.
- Ритм держит `Ticker`.
- Отменяемые операции безопасны для отмены.
- Буферы не переживают `.await` без нужды.
- Завершение задачи обработано или невозможно.

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Future и исполнитель](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)
- [select и отмена](../../../rust-async/modules/04-select-and-cancellation/overview.ru.md)

## Источники

- [embassy-time-driver](https://docs.rs/embassy-time-driver/latest/embassy_time_driver/)
- [embassy-time-queue-utils](https://docs.rs/embassy-time-queue-utils/latest/embassy_time_queue_utils/)
- [embassy-nrf](https://docs.embassy.dev/embassy-nrf/)
- [Embassy: примеры](https://github.com/embassy-rs/embassy/tree/main/examples)
