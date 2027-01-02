---
title: "07 · Отладка: defmt, GDB, HardFault: экспертная теория"
lang: ru
track: rust-embedded
kind: module
doc: expert
slug: 07-debugging
part: 2
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# 07 · Отладка: defmt, GDB, HardFault: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Чем платят за журнал

Та же программа с обычной печатью через `core::fmt`:

`src/bin/text.rs`:

```rust
#![no_std]
#![no_main]

use core::panic::PanicInfo;
use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac as _;

#[derive(Debug)]
#[allow(dead_code)]
enum Fan { Off, On { since: u32 } }

#[derive(Debug)]
#[allow(dead_code)]
struct Room { tenths: i32, fan: Fan }

#[cortex_m_rt::entry]
fn main() -> ! {
    hprintln!("started, limit {} tenths", 250);
    hprintln!("{:?}", Room { tenths: 255, fan: Fan::On { since: 12 } });
    hprintln!("sensor {:#x} is silent, fan {:?}", 0x44, Fan::Off);
    let readings = [215, 221];
    let index = core::hint::black_box(2);
    hprintln!("{}", readings[index]);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}

#[panic_handler]
fn panic(info: &PanicInfo) -> ! { hprintln!("{}", info); loop {} }
```

```bash
rust-size target/thumbv6m-none-eabi/release/log target/thumbv6m-none-eabi/release/text
```

```text
   text	   data	    bss	    dec	    hex	filename
   6976	      0	     20	   6996	   1b54	target/thumbv6m-none-eabi/release/log
   8572	      0	     12	   8584	   2188	target/thumbv6m-none-eabi/release/text
```

`defmt` меньше на полтора килобайта уже на четырёх строках, хотя в нём есть и кодирование. С ростом журнала разница увеличивается: каждая новая строка `defmt` — несколько команд и номер, а каждая строка `core::fmt` — ещё и текст. Второй выигрыш — время: по проводу идут единицы байт вместо десятков.

Строки лежат в секции `.defmt` файла ELF, которая не загружается в контроллер. Номер сообщения — адрес строки в этой секции. Поэтому прочитать журнал можно только тем файлом, из которого прошита плата.

## Справочник

| Формат `defmt` | Смысл |
|---|---|
| `{}` | тип с `Format` |
| `{=u8}`, `{=i32}` | число известного типа, ровно столько байт |
| `{:#x}`, `{:08b}`, `{:?}` | вид при печати |
| `{=[u8]:a}` | байты как ASCII |
| `{=0..4}` | разряды числа |
| `{=u32:us}`, `{:ms}` | время |
| `defmt::timestamp!("{}", …)` | метка времени каждой строки |
| `Debug2Format(&x)` | печать через `Debug`, дорого |

| Команда GDB | Действие |
|---|---|
| `break f`, `tbreak`, `watch x` | остановка на функции, одноразовая, при изменении |
| `continue`, `next`, `step`, `finish` | дальше, строка, внутрь, до конца функции |
| `info registers`, `info locals` | регистры, переменные |
| `x/8xw адрес` | восемь слов памяти |
| `monitor …` | команда самому отладчику: сброс, стирание |

| Регистр аварии (Cortex-M3+) | Что в нём |
|---|---|
| `CFSR` | причина: шина, память, команда |
| `HFSR` | поднялась ли авария из другой |
| `BFAR`, `MMFAR` | адрес, к которому обращались |

У Cortex-M0 этих регистров нет: причину выводят из `pc` и команды под ним.

## Подвохи

- **Ошибка исчезает под отладчиком.** Он меняет время и включает такты, которые программа забыла включить. Проверяйте и без него.
- **Сон отключает отладку** на некоторых чипах: журнал рвётся на первом `wfi`. Помогает `probe-rs` с `--connect-under-reset` и режим отладки во сне.
- **Точка останова не останавливает таймеры**, пока это не настроено: после `continue` все сроки пропущены.
- **Число точек останова** в железе мало: четыре у Cortex-M0.
- **Встроенные функции** в `release` исчезают: `break имя` не найдёт их, пишите файл и строку.
- **RTT теряет сообщения**, когда отладчик не успевает читать; блокирующий режим меняет поведение программы.

## Вопросы с собеседований

<details>
<summary>Как `defmt` экономит Flash?</summary>


Строки остаются в ELF-файле, по проводу идёт номер.


</details>

<details>
<summary>Зачем хранить ELF каждой версии?</summary>


Без него не прочесть ни журнал, ни адреса аварии.


</details>

<details>
<summary>Что такое HardFault?</summary>


Исключение процессора, когда команду нельзя выполнить и более точного обработчика нет.


</details>

<details>
<summary>Что процессор кладёт в стек при исключении?</summary>


`r0`–`r3`, `r12`, `lr`, `pc`, `xpsr`.


</details>

<details>
<summary>Как по `pc` найти строку?</summary>


`addr2line -e файл.elf адрес`.


</details>

<details>
<summary>Чем RTT лучше semihosting?</summary>


Не останавливает процессор.


</details>

<details>
<summary>Как узнать причину паники без отладчика?</summary>


Записать её в память, которая переживает сброс, или во Flash.


</details>

<details>
<summary>Программа работает только под отладчиком. Что проверить?</summary>


Semihosting, тактирование, гонки и время запуска внешних микросхем.


</details>

<details>
<summary>Что делает сторожевой таймер?</summary>


Перезапускает чип, если программа долго не подтверждала работу.


</details>

<details>
<summary>Где кормить сторожевой таймер?</summary>


В главном цикле после проверки, что все задачи живы, а не в прерывании таймера.


</details>

## Чек-лист code review

- В изделии нет semihosting.
- HardFault и паника записывают причину и перезапускают.
- ELF выпущенных версий сохраняется в CI.
- Сторожевой таймер кормит не прерывание.
- В журнале нет секретов и персональных данных.
- Быстрые циклы не печатают на каждом шаге.

## Связанные материалы

- [Инструменты и память](../02-toolchain-and-memory/overview.ru.md)
- [Прерывания](../05-interrupts/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [defmt: форматы](https://defmt.ferrous-systems.com/hints)
- [RTT, SEGGER](https://www.segger.com/products/debug-probes/j-link/technology/about-real-time-transfer/)
- [Crate addr2line](https://docs.rs/addr2line/latest/addr2line/)
- [GDB: документация](https://sourceware.org/gdb/current/onlinedocs/gdb.html/)
