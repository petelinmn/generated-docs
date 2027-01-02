---
title: "Упражнения: 03 · Регистры и PAC"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 03-registers-and-pac
part: 1
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Упражнения: 03 · Регистры и PAC

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Случайные числа

**Задача:** напишите драйвер генератора случайных чисел `RNG`: байт, число от нуля до предела без перекоса, остановка в `Drop`.

<details>
<summary>Подсказка</summary>


Остаток от деления 256 на 6 не ноль: лишние байты надо отбросить.


</details>

<details>
<summary>Решение</summary>


`src/bin/ex1.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Peripherals, RNG};
use panic_semihosting as _;

/// Random numbers from noise of the chip.
struct Random(RNG);

impl Random {
    fn new(rng: RNG) -> Self {
        rng.config.write(|w| w.dercen().enabled()); // even out zeros and ones
        // SAFETY: a one starts the task.
        rng.tasks_start.write(|w| unsafe { w.bits(1) });
        Self(rng)
    }

    fn byte(&mut self) -> u8 {
        while self.0.events_valrdy.read().bits() == 0 {}
        self.0.events_valrdy.reset();
        self.0.value.read().value().bits()
    }

    /// Without a tilt towards small numbers: an unsuitable byte is thrown away.
    fn below(&mut self, limit: u8) -> u8 {
        let fair = u8::MAX - u8::MAX % limit;
        loop {
            let byte = self.byte();
            if byte < fair { return byte % limit }
        }
    }
}

impl Drop for Random {
    // SAFETY: a one starts the task "stop".
    fn drop(&mut self) { self.0.tasks_stop.write(|w| unsafe { w.bits(1) }) }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut random = Random::new(Peripherals::take().unwrap().RNG);
    let mut counts = [0_u32; 6];
    for _ in 0..600 { counts[usize::from(random.below(6))] += 1 }
    hprintln!("all sides come up: {}", counts.iter().all(|n| (50..170).contains(n)));
    hprintln!("sum: {}", counts.iter().sum::<u32>());
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin ex1
```

```text
all sides come up: true
sum: 600
```

`byte % 6` без отбрасывания чаще давал бы 0–3: 256 не делится на 6. Генератор останавливается сам, когда драйвер больше не нужен, и не тратит энергию.


</details>

## 2. Найти ошибки

**Задача:** что не так?

```rust
const CTRL: *mut u32 = 0x4000_2500 as *mut u32;

fn enable() {
    unsafe {
        *CTRL |= 4;
        while *CTRL & 8 == 0 {}
    }
}
```

<details>
<summary>Подсказка</summary>


Что компилятор имеет право сделать с циклом?


</details>

<details>
<summary>Решение</summary>

1. Обращения не volatile. Компилятор прочтёт `*CTRL` один раз и превратит `while` в вечный цикл или уберёт его.
2. `|=` — чтение и запись: прерывание между ними потеряет изменение.
3. Ожидание без предела: при неисправности программа зависнет.
4. Нет `SAFETY` и ссылки на руководство, числа 4 и 8 без имён.

```rust
const ENABLE: u32 = 1 << 2;
const READY: u32 = 1 << 3;

fn enable() -> Result<(), Timeout> {
    critical_section::with(|_| {
        // SAFETY: CTRL is a register of this chip, see the manual, 12.3.
        unsafe { CTRL.write_volatile(CTRL.read_volatile() | ENABLE) }
    });
    for _ in 0..10_000 {
        // SAFETY: the same.
        if unsafe { CTRL.read_volatile() } & READY != 0 { return Ok(()) }
    }
    Err(Timeout)
}
```

</details>

## 3. Выбрать уровень

**Задача:** в HAL есть драйвер таймера, но нет режима захвата внешнего сигнала. Как добавить его, не отказываясь от HAL?

<details>
<summary>Подсказка</summary>


У большинства драйверов HAL есть способ вернуть устройство.


</details>

<details>
<summary>Решение</summary>

1. Проверить, нет ли возможности в новой версии HAL или в списке задач проекта.
2. Написать маленький драйвер, который владеет `TIMER1` из PAC, пока HAL пользуется `TIMER0`.
3. Если нужен тот же таймер — забрать его у HAL методом вроде `free()`, а не через `steal()`.
4. Предложить изменение в HAL: `unsafe` будет жить и проверяться в одном месте.

</details>
