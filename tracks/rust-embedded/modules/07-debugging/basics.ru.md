---
title: "07 · Отладка: defmt, GDB, HardFault: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 07-debugging
part: 2
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# 07 · Отладка: defmt, GDB, HardFault: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-no-std/basics.ru.md), [модуль 02](../02-toolchain-and-memory/basics.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Контроллер склада собран, но вентилятор молчит. Экрана и файла журнала у платы нет. К концу модуля читатель умеет:

- вести журнал через `defmt`;
- остановить программу на нужной строке;
- посмотреть переменные и цепочку вызовов.

## Модель: номера вместо писем

Полярник экономит на телеграммах. Вместо «температура на складе 25,5, вентилятор включён» он посылает «17, 255, 1», а дома лежит книга: 17 — «температура на складе…».

Так работает **defmt**. Строки журнала не попадают в контроллер: программа отправляет номер строки и числа, а `defmt-print` на компьютере находит текст в файле программы.

```mermaid
flowchart LR
  P["контроллер"] -->|"номер и числа"| D["отладчик: RTT"] --> H["defmt-print"] --> S["INFO started, limit 250"]
  E["файл программы ELF:<br>номер → текст"] --> H
```

**RTT** — буфер в RAM, который отладчик читает, не останавливая процессор. В эмуляторе его заменяет semihosting.

## Подготовка

`memory.x` — из [модуля 01](../01-no-std/basics.ru.md). В `.cargo/config.toml` добавьте к `rustflags` строку `"-C", "link-arg=-Tdefmt.x"`: она собирает таблицу строк.

`Cargo.toml`:

```toml
[package]
name = "log"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
defmt = "1"
defmt-semihosting = "0.4"
panic-probe = { version = "1", features = ["print-defmt"] }
nrf51-pac = { version = "0.12", features = ["rt"] }

[profile.release]
debug = true # lines of the code for messages; stays on the computer
```

```bash
cargo install defmt-print
```

На плате с отладчиком эмулятор и `defmt-print` заменяет один инструмент — [probe-rs](https://probe.rs/): `runner = "probe-rs run --chip nRF51822_xxAA"` прошивает, запускает и показывает журнал, а вместо `defmt-semihosting` подключают `defmt-rtt`.

> ⚠️ Проверить: запуск через `probe-rs` требует платы и описан по документации; остальное в модуле запущено в QEMU.

## Журнал

Код — в [обзоре](overview.ru.md).

1. Уровни — `trace`, `debug`, `info`, `warn`, `error`. Переменная `DEFMT_LOG` при сборке решает, какие попадут в программу. Без неё остаются только ошибки.
2. `#[derive(Format)]` учит `defmt` печатать свой тип.
3. `{=u8:#x}` называет тип числа: отправится ровно один байт.
4. `panic-probe` печатает панику с файлом и строкой. Затем он вызывает аварию процессора, чтобы `probe-rs` увидел неудачу; в эмуляторе её обрабатывает функция `HardFault` в конце файла.

`sed` в команде нужен только в Windows: QEMU заменяет там байт `0A` на два и портит сообщения. В Linux он ничего не меняет.

## Остановиться на строке

В программе ниже ошибка: адрес датчика неверен.

`src/bin/fault.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_rt::ExceptionFrame;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac as _;
use panic_semihosting as _;

#[inline(never)]
fn read_sensor(address: usize) -> u32 {
    // SAFETY: none: this is the mistake we look for.
    unsafe { (address as *const u32).read_volatile() }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let value = read_sensor(0x3000_0000); // there is nothing at this address
    hprintln!("{}", value);
    loop {}
}

#[cortex_m_rt::exception]
unsafe fn HardFault(frame: &ExceptionFrame) -> ! {
    hprintln!("HardFault: pc {:#x}, lr {:#x}, r0 {:#x}", frame.pc(), frame.lr(), frame.r0());
    debug::exit(debug::EXIT_FAILURE);
    loop {}
}
```

Отладчик **GDB** подключается к QEMU. Первая команда запускает эмулятор с остановленным процессором, вторая — отладчик в другом окне:

```bash
qemu-system-arm -machine microbit -nographic -semihosting-config enable=on,target=native -s -S -kernel target/thumbv6m-none-eabi/release/fault
arm-none-eabi-gdb -ex "target remote :1234" target/thumbv6m-none-eabi/release/fault
```

```bash

```

```text
$ arm-none-eabi-gdb target/thumbv6m-none-eabi/release/fault
0x000000a8 in Reset ()
(gdb) break fault.rs:11
Breakpoint 1 at 0xe8: file src/bin/fault.rs, line 13.
(gdb) continue
Breakpoint 1, fault::read_sensor (address=805306368) at src/bin/fault.rs:13
13	    unsafe { (address as *const u32).read_volatile() }
(gdb) backtrace
#0  fault::read_sensor (address=805306368) at src/bin/fault.rs:13
#1  0x000000fa in fault::__cortex_m_rt_main () at src/bin/fault.rs:18
#2  0x00000164 in fault::__cortex_m_rt_main_trampoline () at src/bin/fault.rs:16
(gdb) print/x address
$1 = 0x30000000
(gdb) x/2xw 0
0x0:	0x20004000	0x000000a9
```

- Процессор остановлен в `Reset`: `main` ещё не начался.
- `break fault.rs:11` — точка останова; GDB выбрал ближайшую строку с командами, 13.
- `backtrace` показывает, кто кого вызвал.
- `print/x address` — переменная: `0x30000000`. По карте памяти чипа там ничего нет, ошибка найдена.
- `x/2xw 0` читает два слова Flash с адреса 0: указатель стека и адрес `Reset` из [таблицы векторов](../01-no-std/expert.ru.md).

`debug = true` в профиле `release` обязателен: без него нет ни строк, ни переменных.

## Когда использовать

| | `hprintln!` | `defmt` + RTT | GDB | Логический анализатор |
|---|---|---|---|---|
| одно сообщение | миллисекунды | микросекунды | остановка | не мешает |
| место во Flash | много | мало | нет | нет |
| нужен отладчик | да | да | да | нет |
| для чего | первый опыт | всегда | непонятное значение | сигналы на проводах |

**Не подходит:** точка останова в программе, которая держит связь или крутит мотор. Остальной мир не остановится. Там помогает журнал.

## Попробуйте сами

<details>
<summary>Соберите журнал с `DEFMT_LOG=warn`.</summary>


Строки `INFO` и `DEBUG` исчезнут не только с экрана, но и из программы: она станет меньше.


</details>

<details>
<summary>Поставьте в GDB `break rust_begin_unwind` для программы с паникой.</summary>


Программа остановится в обработчике паники, и `backtrace` покажет виновную строку.


</details>

## Ошибки новичка

- ❌ Отлаживать сборку `debug`, а выпускать `release` → ✅ `release` с `debug = true`.
- ❌ Читать журнал чужим файлом ELF → ✅ хранить ELF каждой выпущенной версии.
- ❌ Оставить `DEFMT_LOG` пустым и ждать `info!` → ✅ задать уровень при сборке.
- ❌ Печатать в каждом шаге быстрого цикла → ✅ раз в секунду или при изменении.

## Итоги

- `defmt` даёт подробный журнал почти даром: тексты остаются на компьютере.
- GDB отвечает на вопрос «что здесь сейчас».
- ELF-файл выпущенной версии — часть продукта.

**Дальше:** программа делает всё больше дел одновременно; как описать их по отдельности — [модуль 08](../08-embassy/overview.ru.md).

## Связанные материалы

- [Инструменты и память](../02-toolchain-and-memory/overview.ru.md)
- [Прерывания](../05-interrupts/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [defmt book](https://defmt.ferrous-systems.com/)
- [probe-rs](https://probe.rs/docs/overview/about-probe-rs/)
- [QEMU: GDB usage](https://www.qemu.org/docs/master/system/gdb.html)
