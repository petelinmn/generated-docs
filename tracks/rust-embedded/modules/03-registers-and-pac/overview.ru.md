---
title: "03 · Регистры и PAC"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 03-registers-and-pac
part: 1
levels: [1, 2, 3, 4]
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 03 · Регистры и PAC

🌐 **Русский** · [English](overview.en.md)

> Чтобы включить вентилятор, программа записывает число в память. Только это не память, а провод.

## Коротко

Модуль показывает, как процессор управляет внешними устройствами через адреса и как crate PAC заменяет адреса проверяемыми именами.

## Ключевые идеи

- Регистры устройств видны как ячейки памяти с особыми адресами.
- Чтение и запись регистра — только `read_volatile` и `write_volatile`.
- PAC (peripheral access crate) создан из описания чипа: у каждого регистра и поля есть имя и тип.
- `Peripherals::take()` отдаёт устройства один раз: у регистра один хозяин.
- Всё это исчезает при сборке: остаётся одна команда записи.

## Минимальный пример

`src/bin/pac.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::Peripherals;
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap(); // the only copy
    hprintln!("a second time: {}", Peripherals::take().is_some());

    let gpio = p.GPIO;
    gpio.pin_cnf[13].write(|w| w.dir().output()); // a field has names instead of bits
    gpio.outset.write(|w| w.pin13().set());
    hprintln!("on: {}", gpio.out.read().pin13().is_high());

    // `modify` reads, changes one field and writes everything back.
    gpio.pin_cnf[13].modify(|_, w| w.drive().h0h1());
    hprintln!("still an output: {}", gpio.pin_cnf[13].read().dir().is_output());

    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin pac
```

```text
a second time: false
on: true
still an output: true
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| для чипа есть HAL, и его возможностей хватает | HAL, [модуль 04](../04-hal-and-gpio/overview.ru.md) |
| нужна возможность, которой нет в HAL | PAC |
| нет даже PAC | свой блок регистров или `svd2rust` |
| учебный опыт | голые адреса |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | регистры по адресам, volatile, имена из PAC |
| [2. Продвинутая теория](advanced.ru.md) | свой драйвер UART, владение устройством |
| [3. Экспертная теория](expert.ru.md) | цена абстракций, блок регистров руками, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 03-registers-and-pac level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 03-registers-and-pac level 6` |

## Связанные материалы

- [Инструменты и память](../02-toolchain-and-memory/overview.ru.md)
- [unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
