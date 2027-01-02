---
title: "07 · Отладка: defmt, GDB, HardFault"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 07-debugging
part: 2
levels: [1, 2, 3, 4]
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# 07 · Отладка: defmt, GDB, HardFault

🌐 **Русский** · [English](overview.en.md)

> На столе — плата с одним светодиодом. Она не работает. Что происходит внутри?

## Коротко

Модуль показывает, как заглянуть в работающий контроллер: компактный журнал, остановка в отладчике, разбор аварии и запись причины, которая переживает перезапуск.

## Ключевые идеи

- `defmt` отправляет номера сообщений, а тексты остаются на компьютере.
- GDB останавливает процессор на строке и показывает переменные.
- HardFault — авария процессора; сохранённый адрес `pc` указывает на виновную команду.
- `addr2line` превращает адрес в файл и строку.
- Изделие без отладчика само записывает причину паники в память, которую не очищает сброс.

## Минимальный пример

`src/bin/log.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::debug;
use defmt::{Format, debug, error, info, warn};
use defmt_semihosting as _; // where the log goes: on a board it is defmt-rtt
use nrf51_pac as _;
use panic_probe as _;

#[derive(Format)]
enum Fan { Off, On { since: u32 } }

#[derive(Format)]
struct Room { tenths: i32, fan: Fan }

#[cortex_m_rt::entry]
fn main() -> ! {
    info!("started, limit {} tenths", 250);
    debug!("registers: {:#010x}", 0x2000_u32);
    warn!("{}", Room { tenths: 255, fan: Fan::On { since: 12 } });
    error!("sensor {=u8:#x} is silent, fan {}", 0x44, Fan::Off);
    let readings = [215, 221];
    let index = core::hint::black_box(2);
    info!("{}", readings[index]);
    loop {}
}

/// panic-probe ends with this fault; the emulator must stop here.
#[cortex_m_rt::exception]
unsafe fn HardFault(_: &cortex_m_rt::ExceptionFrame) -> ! { debug::exit(debug::EXIT_FAILURE); loop {} }
```

```bash
cargo run --release --bin log 2>/dev/null | sed -b 's/\r$//' | defmt-print -e target/thumbv6m-none-eabi/release/log
```

```text
INFO  started, limit 250 tenths
DEBUG registers: 0x00002000
WARN  Room { tenths: 255, fan: On { since: 12 } }
ERROR sensor 0x44 is silent, fan Off
ERROR panicked at src/bin/log.rs:25:5:
index out of bounds: the len is 2 but the index is 2
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| понять ход программы | `defmt` |
| «почему здесь такое значение» | GDB |
| плата замерла | обработчик HardFault и `addr2line` |
| авария у покупателя | чёрный ящик в `.uninit` или Flash |
| ошибка в логике | [тест на компьютере](../04-hal-and-gpio/advanced.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | журнал defmt, точки останова в GDB |
| [2. Продвинутая теория](advanced.ru.md) | разбор HardFault, чёрный ящик после паники |
| [3. Экспертная теория](expert.ru.md) | как устроен defmt, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 07-debugging level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 07-debugging level 6` |

## Связанные материалы

- [Инструменты и память](../02-toolchain-and-memory/overview.ru.md)
- [Прерывания](../05-interrupts/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
