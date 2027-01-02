---
title: "Упражнения: 10 · DMA и энергопотребление"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 10-dma-and-power
part: 3
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · DMA и энергопотребление

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Два буфера по очереди

**Задача:** с библиотекой модуля примите 128 байт кусками по 32: пока один буфер заполняется, второй обрабатывается. Без `unsafe`.

<details>
<summary>Подсказка</summary>


`wait` возвращает и канал, и полный буфер: поменяйте буферы ролями.


</details>

<details>
<summary>Решение</summary>


`src/bin/chain.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::singleton;
use cortex_m_semihosting::{debug, hprintln};
use dma::Channel;
use nrf51_pac::Peripherals;
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut channel = Channel::new(Peripherals::take().unwrap().TIMER0);
    let mut writing: &'static mut [u8] = singleton!(: [u8; 32] = [0; 32]).unwrap();
    let mut spare: &'static mut [u8] = singleton!(: [u8; 32] = [0; 32]).unwrap();
    let mut total = 0;
    for _ in 0..4 {
        let transfer = channel.read(writing);
        spare.fill(0); // one buffer is filled while the other is processed
        let (free, full) = transfer.wait();
        total += full.iter().filter(|b| **b == 0xAA).count();
        (channel, writing, spare) = (free, spare, full);
    }
    hprintln!("{} bytes", total);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin chain
```

```text
128 bytes
```

Присваивание кортежа меняет хозяев, а не байты. Забыть о занятом буфере нельзя: пока идёт передача, в переменной `writing` ничего нет.


</details>

## 2. Посчитать батарею

**Задача:** батарея 1200 мА·ч. Раз в 10 минут: 50 мс работы при 8 мА и 2 с передачи при 120 мА. Сон — 15 мкА. Сколько проработает устройство? Что улучшать первым?

<details>
<summary>Подсказка</summary>


Считайте заряд за цикл в мкА·с.


</details>

<details>
<summary>Решение</summary>

За цикл 600 с:

| Часть | Заряд, мкА·с | Доля |
|---|---|---|
| работа | 8000 × 0,05 = 400 | 0,2 % |
| передача | 120 000 × 2 = 240 000 | 96 % |
| сон | 15 × 598 ≈ 8970 | 4 % |

Среднее — 249 370 / 600 ≈ 416 мкА, срок — 1 200 000 / 416 ≈ 2885 ч, то есть около 120 дней.

Улучшать надо передачу: копить шесть измерений и отправлять раз в час. Тогда среднее ≈ 83 мкА и срок почти в пять раз больше. Экономить такты процессора бесполезно.

</details>

## 3. Найти дыру в интерфейсе

**Задача:** чем опасна такая функция библиотеки?

```rust
pub fn start_read(&mut self, buffer: &mut [u8]) {
    self.regs.ptr.write(buffer.as_mut_ptr() as u32);
    self.regs.len.write(buffer.len() as u32);
    self.regs.start.write(1);
}

pub fn is_done(&self) -> bool { self.regs.done.read() == 1 }
```

<details>
<summary>Подсказка</summary>


Когда заканчивается заём буфера?


</details>

<details>
<summary>Решение</summary>

Заём закончился на выходе из `start_read`. Вызывающий может читать, менять и освобождать буфер, пока устройство в него пишет, и всё это без `unsafe`.

Исправления, от строгого к удобному:

1. Забрать `&'static mut [u8]` и вернуть `Transfer`, который отдаст буфер в `wait`.
2. Держать буферы внутри драйвера и возвращать `&[u8]` на готовую половину, связанный с `&mut self`.
3. Оставить как есть, но объявить функцию `unsafe` и описать условие: буфер жив и не тронут до `is_done`.

Ещё нужен `compiler_fence(Release)` перед `start` и `Acquire` после `is_done`.

</details>
