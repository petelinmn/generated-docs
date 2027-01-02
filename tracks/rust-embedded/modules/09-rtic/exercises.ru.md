---
title: "Упражнения: 09 · RTIC: приоритеты и ресурсы"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 09-rtic
part: 3
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Упражнения: 09 · RTIC: приоритеты и ресурсы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Кнопка и лампа

**Задача:** прерывание кнопки переключает лампу. Обработчик должен быть коротким, само переключение — в менее важной задаче, а `idle` печатает состояние.

<details>
<summary>Подсказка</summary>


`binds = GPIOTE`, внутри только `spawn`.


</details>

<details>
<summary>Решение</summary>


`src/bin/buttons.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    use cortex_m_semihosting::{debug, hprintln};
    use nrf51_pac::Interrupt;

    #[shared]
    struct Shared { on: bool }

    #[local]
    struct Local {}

    #[init]
    fn init(_: init::Context) -> (Shared, Local) { (Shared { on: false }, Local {}) }

    #[idle(shared = [on])]
    fn idle(mut cx: idle::Context) -> ! {
        for press in 1..=3 {
            rtic::pend(Interrupt::GPIOTE); // in place of a finger
            hprintln!("press {}: lamp {}", press, if cx.shared.on.lock(|on| *on) { "on" } else { "off" });
        }
        debug::exit(debug::EXIT_SUCCESS);
        loop { cortex_m::asm::wfi() }
    }

    #[task(binds = GPIOTE, priority = 2)]
    fn button(_: button::Context) { toggle::spawn().ok(); } // already waiting: one toggle is enough

    #[task(shared = [on], priority = 1)]
    async fn toggle(mut cx: toggle::Context) { cx.shared.on.lock(|on| *on = !*on); }
}
```

```bash
cargo run -q --release --bin buttons
```

```text
press 1: lamp on
press 2: lamp off
press 3: lamp on
```

`idle` видит результат сразу после `pend`: обе задачи важнее и успевают выполниться до следующей строки. `.ok()` у `spawn` здесь уместен: если переключение уже ждёт, второе за тот же миг — дребезг.


</details>

## 2. Назначить приоритеты

**Задача:** есть четыре задачи. Расставьте приоритеты для Cortex-M0 и найдите худшую задержку клапана. Клапан и отчёт делят ресурс, блокировка в отчёте — 30 мкс.

| Задача | Срок | Работа |
|---|---|---|
| клапан | 1 мс | 50 мкс |
| UART, раз в 87 мкс | 500 мкс | 5 мкс |
| управление вентилятором | 100 мс | 2 мс |
| отчёт | 10 с | 40 мс |

<details>
<summary>Подсказка</summary>


Чем короче срок, тем выше.


</details>

<details>
<summary>Решение</summary>

UART — 4, клапан — 3, вентилятор — 2, отчёт — 1.

Клапан ждёт блокировку отчёта, 30 мкс, и работает 50 мкс. За эти 80 мкс UART сработает один раз или два: 80 + 10 = 90 мкс. До срока 1 мс далеко.

Без общего ресурса блокировка отчёта на клапан не влияла бы вообще. Вентилятор и отчёт клапану не мешают: они менее важны.

</details>

## 3. Инверсия приоритетов

**Задача:** в программе с обычными мьютексами неважная задача L держит шину, важная H ждёт шину, а средняя M считает 50 мс. Сколько ждёт H? Что изменится с потолком приоритета?

<details>
<summary>Подсказка</summary>


Кто сейчас может работать?


</details>

<details>
<summary>Решение</summary>

С обычным мьютексом: H ждёт L, но L вытеснена задачей M. H получит шину через 50 мс и остаток работы L: средняя задача задержала важную, хотя шиной не пользуется. Такое случилось с марсоходом Pathfinder в 1997 году.

С потолком: L, взяв шину, получает приоритет H. M не может её прервать. H ждёт только конца блокировки L.

В RTIC это поведение — единственное возможное; в RTOS его надо включать для каждого мьютекса.

</details>
