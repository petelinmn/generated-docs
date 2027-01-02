---
title: "10 · DMA и энергопотребление"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 10-dma-and-power
part: 3
levels: [1, 2, 3, 4]
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 10 · DMA и энергопотребление

🌐 **Русский** · [English](overview.en.md)

> Батарея-таблетка кормит контроллер два дня или четыре года. Разница — в том, чем он занят, пока ничего не происходит.

## Коротко

Модуль показывает, как переносить данные без участия процессора, почему буфер при этом должен принадлежать передаче и как посчитать и уменьшить расход энергии.

## Ключевые идеи

- DMA копирует данные между устройством и памятью сам; процессор считает или спит.
- Буфер занят до конца передачи: программа не должна его трогать и освобождать.
- Владение и `'static` гарантируют это при сборке, заём — нет.
- Средний ток определяет сон, а не работа.
- Событие между проверкой и `wfi` можно проспать; есть простой приём против этого.

## Минимальный пример

`src/bin/transfer.rs`:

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
    let channel = Channel::new(Peripherals::take().unwrap().TIMER0);
    let buffer = singleton!(: [u8; 64] = [0; 64]).unwrap();

    let transfer = channel.read(buffer);
    let mut readings = 0; // the processor is free
    while transfer.left() > 0 { readings += 1; }
    hprintln!("did something else meanwhile: {}", readings > 100);

    let (_channel, buffer) = transfer.wait();
    hprintln!("{} bytes, all in place: {}", buffer.len(), buffer.iter().all(|b| *b == 0xAA));
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin transfer
```

```text
did something else meanwhile: true
64 bytes, all in place: true
```

Библиотека `dma` — из [базовой части](basics.ru.md).

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| сотни байт подряд: экран, звук, АЦП | DMA |
| несколько байт команды | прерывание или ожидание |
| питание от батареи | сон и редкие пробуждения |
| питание от сети | просто `wfi` в цикле |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | передача без процессора, расчёт батареи |
| [2. Продвинутая теория](advanced.ru.md) | два полубуфера, сон без пропуска события |
| [3. Экспертная теория](expert.ru.md) | почему заём не защищает буфер, настоящий DMA, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 10-dma-and-power level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 10-dma-and-power level 6` |

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Async и Embassy](../08-embassy/overview.ru.md)
- [Владение и заимствование](../../../rust/modules/02-ownership-and-borrowing/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
