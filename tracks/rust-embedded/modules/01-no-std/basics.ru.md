---
title: "01 · Программа без операционной системы: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 01-no-std
part: 1
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# 01 · Программа без операционной системы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модули и crate в Rust](../../../rust/overview.ru.md), [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

На складе интернет-магазина чай хранят при определённой температуре. За ней следит маленький контроллер с датчиком. Компьютер с Linux для этого дорог и ест много энергии. К концу модуля читатель умеет:

- собрать программу для процессора без операционной системы;
- запустить её в QEMU;
- прочитать сообщение о панике.

## Модель: сторож без начальства

Обычная программа — работник в большой фирме: кто-то дал ему стол, открыл дверь, убрал за ним. Программа в контроллере — сторож на отдельном складе. Он приходит первым, сам включает свет и никогда не уходит.

```mermaid
flowchart LR
  P["питание"] --> R["Reset<br>cortex-m-rt"] --> M["подготовка памяти"] --> E["main"] --> L["вечный цикл"]
```

**Микроконтроллер** — процессор, память и внешние устройства в одной микросхеме. Программа лежит во **Flash**: она сохраняется без питания. Переменные живут в **RAM**.

## Подготовка

Плата трека — BBC micro:bit первой версии: процессор nRF51822 (Cortex-M0), 256 КБ Flash, 16 КБ RAM. Покупать её не нужно: QEMU умеет её изображать.

```bash
rustup target add thumbv6m-none-eabi
```

Установите [QEMU](https://www.qemu.org/download/) для архитектуры ARM: нужна программа `qemu-system-arm`.

`Cargo.toml`:

```toml
[package]
name = "sensor"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"          # start-up code and the table of interrupts
cortex-m-semihosting = "0.6" # printing through the debugger or QEMU
```

`.cargo/config.toml`:

```toml
[build]
target = "thumbv6m-none-eabi" # Cortex-M0, no operating system

[target.thumbv6m-none-eabi]
runner = "qemu-system-arm -machine microbit -nographic -semihosting-config enable=on,target=native -kernel"
rustflags = ["-C", "link-arg=-Tlink.x"] # the linker script from cortex-m-rt
```

`memory.x`:

```text
MEMORY
{
  FLASH : ORIGIN = 0x00000000, LENGTH = 256K
  RAM   : ORIGIN = 0x20000000, LENGTH = 16K
}
```

Последний файл говорит компоновщику, где у этого процессора какая память.

## Разбор программы

Код — в [обзоре](overview.ru.md), файл `src/bin/hello.rs`.

1. `#![no_std]` отключает `std`. Остаются `core`: числа, срезы, итераторы, `Option`.
2. `#![no_main]` говорит, что обычного запуска нет. `#[entry]` отмечает функцию, которую позовёт `cortex-m-rt`.
3. `use cortex_m as _` подключает crate, из которого не берут имён: он даёт критические секции, нужные для печати.
4. `-> !` — функция не возвращается.
5. `hprintln!` печатает через **semihosting**: процессор останавливается и просит отладчик вывести строку. На плате без отладчика такая программа зависнет, поэтому это средство только для опытов.
6. Температура хранится в десятых долях градуса. Дробные числа этот процессор считает программно и медленно.

## Паника

`src/bin/broken.rs`:

```rust
#![no_std]
#![no_main]

use core::panic::PanicInfo;
use cortex_m as _; // critical sections, which printing needs
use cortex_m_semihosting::{debug, hprintln};

#[cortex_m_rt::entry]
fn main() -> ! {
    let readings = [215, 221];
    let index = core::hint::black_box(2);
    hprintln!("{}", readings[index]);
    loop {}
}

#[panic_handler]
fn panic(info: &PanicInfo) -> ! {
    hprintln!("{}", info);
    debug::exit(debug::EXIT_FAILURE);
    loop {}
}
```

```bash
cargo run -q --bin broken 2>/dev/null || echo "exit code: $?"
```

```text
panicked at src/bin/broken.rs:12:21:
index out of bounds: the len is 2 but the index is 2
exit code: 1
```

`black_box` скрыл число от компилятора, иначе ошибка нашлась бы при сборке. Обработчик `#[panic_handler]` должен быть в программе ровно один. В готовых изделиях он записывает причину и перезапускает устройство.

## Если забыть no_std

```bash
cargo build -q --target thumbv6m-none-eabi
```

```text
error[E0463]: can't find crate for `std`
  |
  = note: the `thumbv6m-none-eabi` target may not support the standard library
  = note: `std` is required by `plain` because it does not declare `#![no_std]`

error: cannot resolve a prelude import

error: cannot find macro `println` in this scope
 --> src/main.rs:2:5
  |
2 |     println!("hello");
  |     ^^^^^^^

error: `#[panic_handler]` function required, but not found

For more information about this error, try `rustc --explain E0463`.
error: could not compile `plain` (bin "plain") due to 4 previous errors
```

Первая строка главная: для такой цели стандартной библиотеки нет.

## Когда использовать

| | Rust без ОС | C | MicroPython | Linux |
|---|---|---|---|---|
| память | килобайты | килобайты | от сотен КБ | десятки МБ |
| ошибки памяти | ловит компилятор | на совести автора | нет | зависит от языка |
| скорость реакции | микросекунды | микросекунды | миллисекунды | не обещана |
| готовых драйверов | много | больше всего | много | почти всё |

**Не подходит:** одноразовый опыт на вечер. MicroPython даст ответ быстрее.

## Попробуйте сами

<details>
<summary>Уберите `loop {}` в конце `main`.</summary>


Не соберётся: функция обещала `!`, а тело заканчивается.


</details>

<details>
<summary>Поставьте в `broken.rs` индекс 1.</summary>


Напечатается 221, а затем программа останется в цикле: остановите QEMU клавишами Ctrl+A, затем X.


</details>

## Ошибки новичка

- ❌ Собирать для своей машины → ✅ цель в `.cargo/config.toml`.
- ❌ `f32` для температуры → ✅ целое число десятых.
- ❌ `println!` → ✅ `hprintln!` для опытов, `defmt` или UART для работы.
- ❌ Оставить `hprintln!` в изделии → ✅ убрать: без отладчика он остановит процессор.

## Итоги

- Без ОС программа начинается со сброса и не заканчивается.
- `core` хватает для большей части логики.
- QEMU заменяет плату, пока не нужны настоящие устройства.

**Дальше:** куда попадает каждый байт программы — [модуль 02](../02-toolchain-and-memory/overview.ru.md).

## Связанные материалы

- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)
- [unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [The Embedded Rust Book: QEMU](https://docs.rust-embedded.org/book/start/qemu.html)
- [Crate cortex-m-rt](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/)
- [QEMU: micro:bit](https://www.qemu.org/docs/master/system/arm/nrf.html)
