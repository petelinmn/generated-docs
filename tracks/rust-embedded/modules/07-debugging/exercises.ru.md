---
title: "Упражнения: 07 · Отладка: defmt, GDB, HardFault"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 07-debugging
part: 2
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# Упражнения: 07 · Отладка: defmt, GDB, HardFault

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Последние события

**Задача:** перед аварией важен конец журнала. Напишите кольцо на N последних событий: добавление, обход от старых к новым, число потерянных.

<details>
<summary>Подсказка</summary>


Храните общее число добавленных: место — остаток от деления.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "ring-log"
version = "0.1.0"
edition = "2024"
```

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

/// The last N events. Old ones are overwritten: the end matters before a crash.
pub struct RingLog<T, const N: usize> { items: [Option<T>; N], total: usize }

impl<T: Copy, const N: usize> RingLog<T, N> {
    pub const fn new() -> Self { Self { items: [None; N], total: 0 } }

    pub fn push(&mut self, item: T) {
        self.items[self.total % N] = Some(item);
        self.total += 1;
    }

    /// From the oldest to the newest.
    pub fn iter(&self) -> impl Iterator<Item = T> + '_ {
        (self.total.saturating_sub(N)..self.total).filter_map(|n| self.items[n % N])
    }

    pub fn lost(&self) -> usize { self.total.saturating_sub(N) }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn keeps_the_end() {
        let mut log = RingLog::<_, 3>::new();
        assert_eq!(log.iter().count(), 0);
        for n in 1..=5 { log.push(n) }
        assert!(log.iter().eq([3, 4, 5]));
        assert_eq!(log.lost(), 2);
    }
}
```

```bash
cargo test -q --lib
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Положите такое кольцо в `.uninit` рядом с текстом паники, и запись об аварии расскажет, что ей предшествовало.


</details>

## 2. Найти причину аварии

**Задача:** плата прислала: `HardFault: pc 0x1a4, lr 0x3f1, r0 0x20000105`. По адресу `0x1a4` — команда `ldr r0, [r0]`. Процессор — Cortex-M0. Что случилось?

<details>
<summary>Подсказка</summary>


Посмотрите на последнюю цифру адреса.


</details>

<details>
<summary>Решение</summary>

`ldr` читает слово из 4 байт, а адрес `0x20000105` не делится на 4. Cortex-M0 не умеет невыровненное чтение.

В Rust такое бывает только из `unsafe`: указатель на байты привели к `*const u32`. Исправление — `read_unaligned()` или `u32::from_le_bytes`. Место вызова даст `addr2line` для `0x3f0`.

</details>

## 3. Сторожевой таймер для трёх задач

**Задача:** программа опрашивает датчик раз в секунду, отвечает по UART и управляет вентилятором. Сторожевой таймер — 8 секунд. Как кормить его так, чтобы зависание любой задачи вызвало перезапуск?

<details>
<summary>Подсказка</summary>


Каждая задача оставляет отметку.


</details>

<details>
<summary>Решение</summary>

1. У каждой задачи есть свой флаг «жива», который она ставит после полезной работы, а не просто при вызове.
2. Раз в секунду главный цикл проверяет: прошло ли у каждой задачи меньше её предела (датчик — 3 с, вентилятор — 2 с). UART может законно молчать, для него отметка — «цикл приёма прошёл».
3. Все живы — накормить. Иначе записать в чёрный ящик имя застрявшей задачи и ждать перезапуска.

Кормить из прерывания нельзя: оно работает и тогда, когда всё остальное стоит. Таймер включают в самом начале `main`, чтобы он поймал и зависание при запуске.

</details>
