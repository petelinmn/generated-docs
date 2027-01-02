---
title: "Упражнения: 05 · Прерывания"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Прерывания

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Работа раз в период

**Задача:** напишите `Every`: `ready(now)` возвращает `true` раз в `period` тиков. Счётчик `u32` переполняется, вызовы могут опаздывать, ритм не должен сползать.

<details>
<summary>Подсказка</summary>


Разность `now.wrapping_sub(last)` верна и после переполнения.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "every"
version = "0.1.0"
edition = "2024"
```

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

/// Work repeated every `period` ticks of a counter that overflows.
pub struct Every { period: u32, last: u32 }

impl Every {
    pub const fn new(period: u32, now: u32) -> Self { Self { period, last: now } }

    /// `true` once per period. Missed periods are not caught up.
    pub fn ready(&mut self, now: u32) -> bool {
        let passed = now.wrapping_sub(self.last); // right even after the overflow
        if passed < self.period { return false }
        self.last = now.wrapping_sub(passed % self.period); // no slow drift
        true
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn survives_the_overflow_of_the_counter() {
        let start = u32::MAX - 15;
        let mut every = Every::new(10, start);
        let times: Vec<u32> = (0..40).filter(|n| every.ready(start.wrapping_add(*n))).collect();
        assert_eq!(times, [10, 20, 30]);
    }

    #[test]
    fn a_late_call_does_not_shift_the_rhythm() {
        let mut every = Every::new(10, 0);
        assert!(every.ready(37));
        assert!(!every.ready(39));
        assert!(every.ready(40));
    }
}
```

```bash
cargo test -q --lib
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Сравнение `now >= next` сломалось бы через 49 дней работы. Остаток от деления сохраняет ритм: после вызова в 37 следующий срок — 40, а не 47.


</details>

## 2. Найти ошибки в обработчике

**Задача:** что здесь не так?

```rust
#[interrupt]
fn UART0() {
    let uart = unsafe { &*UART0::ptr() };
    let byte = uart.rxd.read().rxd().bits();
    hprintln!("got {}", byte);
    while QUEUE.is_full() {}
    critical_section::with(|cs| QUEUE.borrow_ref_mut(cs).push(byte).unwrap());
}
```

<details>
<summary>Подсказка</summary>


Ищите то, что длится долго, и то, что не сделано.


</details>

<details>
<summary>Решение</summary>

1. Событие `RXDRDY` не снято: обработчик будет вызываться без конца.
2. `while` ждёт места, но освободить его может только `main`, а он стоит.
3. `hprintln!` останавливает процессор на миллисекунды: следующие байты пропадут.
4. `unwrap` на полной очереди — паника из-за чужих данных. Посчитайте потерю и вернитесь.
5. Чтение одного байта: за время ожидания их могло прийти несколько, читайте в цикле, пока есть события.

</details>

## 3. Кто прав в споре о приоритетах

**Задача:** три обработчика: приём UART (байт каждые 87 мкс), кнопка, расчёт отчёта (5 мс). Расставьте приоритеты и проверьте, не потеряются ли байты, если у UART запас в 6 байт.

<details>
<summary>Подсказка</summary>


Сравните самую долгую помеху с запасом приёмника.


</details>

<details>
<summary>Решение</summary>

Запас UART — 6 × 87 ≈ 520 мкс. Его нельзя задерживать дольше.

- UART — 0, высший: работа короткая, срок жёсткий.
- Кнопка — 1: человек не заметит и 50 мс.
- Отчёт — 3: 5 мс, его прерывают все. Ещё лучше перенести отчёт в `main`.

Приоритета мало: критические секции в любом месте программы тоже задерживают UART. Самая длинная из них вместе с другими обработчиками того же или высшего уровня должна уложиться в 520 мкс.

</details>
