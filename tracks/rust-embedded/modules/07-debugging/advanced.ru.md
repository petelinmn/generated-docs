---
title: "07 · Отладка: defmt, GDB, HardFault: продвинутая теория"
lang: ru
track: rust-embedded
kind: module
doc: advanced
slug: 07-debugging
part: 2
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# 07 · Отладка: defmt, GDB, HardFault: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## HardFault: авария процессора

Программа `fault.rs` из [базовой части](basics.ru.md) читает адрес, где ничего нет. Процессор сохраняет восемь регистров в стек и вызывает `HardFault`. Обработчик печатает самое важное:

```bash

```

```text
$ cargo run --release --bin fault
HardFault: pc 0xec, lr 0xfb, r0 0x30000000
$ arm-none-eabi-addr2line -f -C -e target/thumbv6m-none-eabi/release/fault 0xec 0xfb
core::ptr::read_volatile::<u32>
…/library/core/src/ptr/mod.rs:2159
fault::__cortex_m_rt_main
src/bin/fault.rs:18
```

- `pc` — адрес команды, на которой случилась авария; `lr` — куда функция собиралась вернуться; `r0` — первый аргумент, здесь неверный адрес.
- `arm-none-eabi-addr2line` превратил числа в имена и строки.
- Второй адрес — место после вызова, поэтому строка указывает на вызов `read_sensor`.

Частые причины:

| Причина | Как узнать |
|---|---|
| обращение по несуществующему адресу | `pc` указывает на чтение или запись, адрес — в регистре |
| невыровненное обращение на Cortex-M0 | адрес слова не делится на 4 |
| переполнение стека с [flip-link](../02-toolchain-and-memory/advanced.ru.md) | `sp` рядом с началом RAM |
| semihosting без отладчика | `pc` указывает на команду `bkpt` |
| переход по неверному указателю на функцию | `pc` вне Flash |

Если `addr2line` отвечает чепухой вроде чужого файла и строки 0, добавьте в `rustflags` ключ `"-C", "link-arg=-zdead-reloc-in-nonalloc=.debug_*=0xffffffff"`. Компоновщик оставляет в отладочных сведениях выброшенные функции с адресом 0, и в маленькой программе они накрывают настоящие.

## Чёрный ящик

У покупателя нет отладчика. Паника записывает причину в память, которую [не очищает сброс](../02-toolchain-and-memory/expert.ru.md), и перезапускает контроллер:

`src/bin/blackbox.rs`:

```rust
#![no_std]
#![no_main]

use core::{fmt::Write, mem::MaybeUninit, panic::PanicInfo};
use cortex_m::peripheral::SCB;
use cortex_m_semihosting::{debug, hprintln};
use heapless::String;
use nrf51_pac as _;

const MAGIC: u32 = 0xDEAD_10CC;

struct Record { magic: u32, text: String<120> }

/// Not cleared at the start: the reason of a crash survives a reset.
#[unsafe(link_section = ".uninit.BOX")]
static mut BOX: MaybeUninit<Record> = MaybeUninit::uninit();

#[panic_handler]
fn panic(info: &PanicInfo) -> ! {
    cortex_m::interrupt::disable();
    let mut text = String::new();
    let _ = write!(text, "{info}"); // what does not fit is cut off
    // SAFETY: interrupts are off, nobody else uses the record.
    unsafe { (&raw mut BOX).cast::<Record>().write(Record { magic: MAGIC, text }) }
    SCB::sys_reset()
}

/// Takes the record of the last crash, if there is one.
fn last_crash() -> Option<String<120>> {
    let place = (&raw mut BOX).cast::<Record>();
    // SAFETY: the mark is checked before the text is read; the mark is removed, so this happens once.
    unsafe {
        if (&raw const (*place).magic).read_volatile() != MAGIC { return None }
        (&raw mut (*place).magic).write_volatile(0);
        Some((&raw const (*place).text).read())
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    match last_crash() {
        None => {
            hprintln!("a clean start");
            let count: u32 = core::hint::black_box("12x").parse().expect("a number from the sensor");
            hprintln!("{}", count);
        }
        Some(text) => hprintln!("the last time: {}", text),
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin blackbox
```

```text
a clean start
the last time: panicked at src/bin/blackbox.rs:44:67:
a number from the sensor: ParseIntError { kind: InvalidDigit }
```

Одна команда запуска — две жизни программы. Во второй она знает, почему кончилась первая, и может отправить текст на сервер. Метку стирают после чтения, иначе одна авария попадёт в отчёты много раз.

Готовые варианты — `panic-persist` и запись во Flash, если запись должна пережить и отключение питания.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `HardFault` по умолчанию | плата молча замерла | свой обработчик: записать и перезапустить |
| паника перезапускает без записи | вечные перезапуски без причины | чёрный ящик и счётчик перезапусков |
| журнал пропадает с питанием | редкая ошибка не найдена | последние события во Flash |
| нет сторожевого таймера | зависание без паники навсегда | watchdog, который кормит главный цикл |

## Связанные материалы

- [Инструменты и память](../02-toolchain-and-memory/overview.ru.md)
- [Прерывания](../05-interrupts/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [cortex-m-rt: ExceptionFrame](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/struct.ExceptionFrame.html)
- [panic-probe](https://docs.rs/panic-probe/latest/panic_probe/)
- [panic-persist](https://docs.rs/panic-persist/latest/panic_persist/)
