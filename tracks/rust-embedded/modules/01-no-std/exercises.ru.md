---
title: "Упражнения: 01 · Программа без операционной системы"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 01-no-std
part: 1
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# Упражнения: 01 · Программа без операционной системы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Среднее последних показаний

**Задача:** храните последние N показаний датчика без кучи и без сдвига массива, верните среднее или «ещё нет данных».

<details>
<summary>Подсказка</summary>


Кольцо: номер следующего места и число заполненных.


</details>

<details>
<summary>Решение</summary>


`src/bin/ex1.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

/// The last N readings; no heap, no shifting.
struct Window<const N: usize> { values: [i16; N], next: usize, len: usize }

impl<const N: usize> Window<N> {
    const fn new() -> Self { Self { values: [0; N], next: 0, len: 0 } }

    fn push(&mut self, value: i16) {
        self.values[self.next] = value;
        self.next = (self.next + 1) % N;
        self.len = (self.len + 1).min(N);
    }

    fn average(&self) -> Option<i16> {
        let sum: i32 = self.values[..self.len].iter().map(|v| i32::from(*v)).sum(); // i16 would overflow
        (self.len > 0).then(|| (sum / self.len as i32) as i16)
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut window = Window::<3>::new();
    hprintln!("{:?}", window.average());
    for value in [300, 210, 220, 230] {
        window.push(value);
        hprintln!("{} -> {:?}", value, window.average());
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin ex1
```

```text
None
300 -> Some(300)
210 -> Some(255)
220 -> Some(243)
230 -> Some(220)
```

Сумма считается в `i32`: три числа по 300 ещё поместились бы в `i16`, но двести таких уже нет.


</details>

## 2. Формула без дробей

**Задача:** датчик даёт напряжение: 10 мВ на градус, 500 мВ при 0 °C. АЦП — 10 бит, опорное напряжение 3000 мВ. Напишите перевод в десятые доли градуса.

<details>
<summary>Подсказка</summary>


Сначала милливольты с запасом точности, деление — последним.


</details>

<details>
<summary>Решение</summary>

Температура в десятых градуса численно равна милливольтам минус 500: 10 мВ на градус — это 1 мВ на десятую.

```rust
fn tenths(raw: u16) -> i32 {
    (i32::from(raw) * 3000 + 511) / 1023 - 500
}
```

Наибольшее промежуточное число — около 3 миллионов, в `i32` помещается. Прибавка 511 округляет к ближайшему. Для `raw = 256` выходит 251, то есть 25,1 °C.

</details>

## 3. Поведение при панике

**Задача:** контроллер управляет нагревателем. Паника в примере модуля останавливает программу в `loop {}`. Чем это опасно и что сделать?

<details>
<summary>Подсказка</summary>


Что останется на выводе, который включает нагреватель?


</details>

<details>
<summary>Решение</summary>

Вывод сохранит последнее значение: нагреватель может остаться включённым навсегда.

Обработчик паники сначала выключает нагреватель, затем записывает причину и перезапускает устройство (`cortex_m::peripheral::SCB::sys_reset()`). Ещё нужны сторожевой таймер на случай зависания без паники и отдельный тепловой предохранитель: программе нельзя доверять безопасность целиком.

</details>
