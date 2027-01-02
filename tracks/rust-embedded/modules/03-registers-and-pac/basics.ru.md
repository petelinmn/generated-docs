---
title: "03 · Регистры и PAC: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 03-registers-and-pac
part: 1
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 03 · Регистры и PAC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-toolchain-and-memory/basics.ru.md), [unsafe](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Контроллер чайного склада считает температуру, но пока ничего не может с ней сделать: вентилятор подключён к выводу 13. К концу модуля читатель умеет:

- включить вывод записью по адресу;
- объяснить, зачем нужна volatile-запись;
- сделать то же через PAC.

## Модель: щит с выключателями

Представьте стену с пронумерованными ящиками. В большинстве лежат бумаги: это память. Но за дверцами с особыми номерами — выключатели и лампочки. Положил «1» в ящик 0x50000508 — зажёгся свет в цеху.

```mermaid
flowchart LR
  C["процессор"] -->|"0x0000_0000"| F["Flash"]
  C -->|"0x2000_0000"| R["RAM"]
  C -->|"0x4000_0000"| P["UART, таймеры, датчики"]
  C -->|"0x5000_0000"| G["GPIO"] --> V["вентилятор"]
```

**Регистр** устройства — такая ячейка с особым адресом. **GPIO** — выводы общего назначения: каждый можно сделать входом или выходом. Такой способ общения называется **вводом-выводом через память (memory-mapped I/O)**.

Адреса берут из справочного руководства чипа (reference manual).

## Подготовка

Файлы `.cargo/config.toml` и `memory.x` — из [модуля 01](../01-no-std/basics.ru.md).

`Cargo.toml`:

```toml
[package]
name = "registers"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
panic-semihosting = { version = "0.7", features = ["exit"] }
nrf51-pac = { version = "0.12", features = ["rt"] }
volatile-register = "0.2"
```

## Включить вывод вручную

`src/bin/raw.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac as _; // the table of interrupts of this chip
use panic_semihosting as _;

// From the reference manual of nRF51, the chapter GPIO.
const GPIO: usize = 0x5000_0000;
const OUT: *mut u32 = (GPIO + 0x504) as *mut u32; // the state of all outputs
const OUTSET: *mut u32 = (GPIO + 0x508) as *mut u32; // a one turns an output on
const OUTCLR: *mut u32 = (GPIO + 0x50C) as *mut u32; // a one turns an output off
const DIRSET: *mut u32 = (GPIO + 0x518) as *mut u32; // a one makes a pin an output

const FAN: u32 = 1 << 13;

#[cortex_m_rt::entry]
fn main() -> ! {
    // SAFETY: the addresses are registers of this chip, and nobody else touches them.
    unsafe {
        DIRSET.write_volatile(FAN);
        OUTSET.write_volatile(FAN);
        hprintln!("on:  {:#x}", OUT.read_volatile());
        OUTCLR.write_volatile(FAN);
        hprintln!("off: {:#x}", OUT.read_volatile());
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin raw
```

```text
on:  0x2000
off: 0x0
```

`0x2000` — единица в разряде 13. Отдельные регистры «включить» и «выключить» удобны: не надо читать остальные 31 вывод, чтобы не испортить их.

Почему не просто `*OUTSET = FAN`? Компилятор видит обычную память. Две записи подряд по одному адресу он сочтёт лишними и оставит последнюю. **Volatile** значит «это обращение важно само по себе»: его нельзя выбросить, повторить или поменять местами с другим таким же.

`src/bin/volatile.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use nrf51_pac as _;
use panic_semihosting as _;

const OUTSET: *mut u32 = 0x5000_0508 as *mut u32;
const OUTCLR: *mut u32 = 0x5000_050C as *mut u32;

#[unsafe(no_mangle)]
#[inline(never)]
fn plain() {
    // SAFETY: registers of this chip.
    unsafe { *OUTSET = 1; *OUTSET = 1; *OUTCLR = 1 }
}

#[unsafe(no_mangle)]
#[inline(never)]
fn honest() {
    // SAFETY: registers of this chip.
    unsafe { OUTSET.write_volatile(1); OUTSET.write_volatile(1); OUTCLR.write_volatile(1) }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    plain();
    honest();
    loop {}
}
```

```bash
cargo build -q --release --bin volatile
```

```text
plain: 2 writes
honest: 3 writes
```

Обычный вариант потерял одну запись из трёх.

## То же через PAC

Ошибиться в адресе легко, а компилятор промолчит. **PAC** — crate, созданный программой `svd2rust` из файла SVD, который выпускает производитель чипа. Код — в [обзоре](overview.ru.md).

1. `Peripherals::take()` отдаёт все устройства. Второй вызов вернул `None`, поэтому хозяин у них один.
2. `write(|w| w.dir().output())` записывает регистр целиком: поля, которые не названы, получают начальные значения.
3. `modify` читает, меняет названные поля и записывает обратно. Поэтому вывод остался выходом.
4. `read().pin13().is_high()` — вопрос словами вместо маски.

Запись `write` без имени поля, `bits(...)`, требует `unsafe`: компилятор не знает, годится ли число.

## Когда использовать

| | Голые адреса | PAC | HAL |
|---|---|---|---|
| проверка имён | нет | есть | есть |
| проверка режима вывода | нет | нет | есть |
| переносимость на другой чип | нет | нет | частичная |
| доступны все возможности | да | да | не всегда |
| `unsafe` | везде | местами | почти нет |

**Подходит:** драйвер устройства, которого нет в HAL; точная настройка таймера. **Не подходит:** обычное приложение. Возьмите HAL и спускайтесь к PAC в одном месте, где это нужно.

## Попробуйте сами

<details>
<summary>Замените второй вызов `modify` на `write(|w| w.drive().h0h1())`.</summary>


Последняя строка станет `false`: `write` вернул направлению начальное значение «вход».


</details>

<details>
<summary>В `raw.rs` не записывайте `DIRSET`.</summary>


В эмуляторе вывод `OUT` не изменится: регистр хранит число. Но на плате провод остался бы неподключённым: вывод — вход.


</details>

## Ошибки новичка

- ❌ `*ptr = 1` для регистра → ✅ `write_volatile` или PAC.
- ❌ `write`, когда надо поменять одно поле → ✅ `modify`.
- ❌ `Peripherals::steal()` в каждой функции → ✅ передать устройство по значению или ссылке.
- ❌ Адрес из руководства соседней модели → ✅ PAC точно под свой чип.

## Итоги

- Устройством управляют чтением и записью особых адресов.
- Volatile запрещает компилятору выбрасывать такие обращения.
- PAC даёт адресам имена, а устройству — одного хозяина.

**Дальше:** как запретить запись в вывод, который настроен входом, — [модуль 04](../04-hal-and-gpio/overview.ru.md).

## Связанные материалы

- [Инструменты и память](../02-toolchain-and-memory/overview.ru.md)
- [unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [The Embedded Rust Book: registers](https://docs.rust-embedded.org/book/start/registers.html)
- [svd2rust](https://docs.rs/svd2rust/latest/svd2rust/)
- [nrf51-pac](https://docs.rs/nrf51-pac/latest/nrf51_pac/)
- [std::ptr::write_volatile](https://doc.rust-lang.org/std/ptr/fn.write_volatile.html)
