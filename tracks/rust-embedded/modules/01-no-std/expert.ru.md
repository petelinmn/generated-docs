---
title: "01 · Программа без операционной системы: экспертная теория"
lang: ru
track: rust-embedded
kind: module
doc: expert
slug: 01-no-std
part: 1
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# 01 · Программа без операционной системы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Что происходит до main

```bash
cargo build -q --release --bin hello
rust-objdump -s -j .vector_table target/thumbv6m-none-eabi/release/hello | head -6
rust-nm target/thumbv6m-none-eabi/release/hello | grep -E " (Reset|main|__sbss|__ebss|_stack_start|DefaultHandler_|HardFault)$"
```

```text
target/thumbv6m-none-eabi/release/hello:	file format elf32-littlearm
Contents of section .vector_table:
 0000 00400020 c1000000 67030000 61120000  .@. ....g...a...
 0010 00000000 00000000 00000000 00000000  ................
 0020 00000000 00000000 00000000 67030000  ............g...
00000366 T DefaultHandler_
00001260 T HardFault
000000c0 T Reset
2000000c B __ebss
20000000 B __sbss
20004000 A _stack_start
0000016c T main
```

Flash начинается с **таблицы векторов**. Числа записаны младшим байтом вперёд:

- `00400020` → `0x20004000` — начальный указатель стека, верх RAM;
- `c1000000` → `0xC1` — адрес `Reset`. Сама функция лежит по `0xC0`, единица в младшем бите означает набор команд Thumb;
- дальше — обработчики NMI и HardFault.

Процессор читает первые два слова сам. `Reset` из `cortex-m-rt` копирует `.data` из Flash в RAM, заполняет нулями `.bss` и зовёт `main`.

`src/bin/before.rs`:

```rust
#![no_std]
#![no_main]

use core::{panic::PanicInfo, sync::atomic::{AtomicU32, Ordering::Relaxed}};
use cortex_m_rt::entry;
use cortex_m as _; // critical sections, which printing needs
use cortex_m_semihosting::{debug, hprintln};

static ZERO: AtomicU32 = AtomicU32::new(0); // .bss: filled with zeros at the start
static LIMIT: AtomicU32 = AtomicU32::new(250); // .data: copied from flash at the start

#[entry]
fn main() -> ! {
    hprintln!("zero: {}, limit: {}", ZERO.load(Relaxed), LIMIT.load(Relaxed));
    hprintln!("they live in RAM: {:p}", &LIMIT);
    let local = 1;
    hprintln!("the stack is at the top: {}", &raw const local as usize > 0x2000_3f00);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}

#[panic_handler]
fn panic(_: &PanicInfo) -> ! { loop {} }
```

```bash
cargo run -q --release --bin before
```

```text
zero: 0, limit: 250
they live in RAM: 0x20000000
the stack is at the top: true
```

250 лежало во Flash и оказалось в RAM раньше первой строки `main`. Стек начинается сверху и растёт вниз, навстречу статическим переменным.

## Справочник

| Что | Зачем |
|---|---|
| `#[entry]` | точка входа; `static mut` внутри неё становится безопасной `&mut` |
| `#[exception]` | обработчик исключения процессора |
| `#[interrupt]` | обработчик прерывания устройства |
| `panic-halt` | при панике остановиться |
| `panic-semihosting` | напечатать через отладчик |
| `panic-probe` | напечатать через `defmt` |
| `panic-persist` | сохранить текст до перезапуска |

| Цель | Процессоры |
|---|---|
| `thumbv6m-none-eabi` | Cortex-M0, M0+ |
| `thumbv7m-none-eabi` | Cortex-M3 |
| `thumbv7em-none-eabi[hf]` | Cortex-M4, M7; `hf` — с блоком дробей |
| `thumbv8m.main-none-eabi[hf]` | Cortex-M33 |
| `riscv32imc-unknown-none-elf` | RISC-V, например ESP32-C3 |

## Подвохи

- **Нет `panic_handler`** или их два — ошибка сборки, а не работы.
- **`loop {}`** держит процессор на полной скорости. В изделии внутри — `wfi`.
- **`#[entry]` переименовывает функцию**: обратиться к ней по имени `main` нельзя.
- **Атомарное `fetch_add`** на `thumbv6m` не соберётся: у Cortex-M0 нет таких команд, есть только `load` и `store`.
- **Код выхода** есть у QEMU, а не у платы.
- **Отладочная сборка** может не поместиться во Flash: даже для опытов ставят `opt-level = "s"`.

## Вопросы с собеседований

<details>
<summary>Чем `core` отличается от `std`?</summary>


Не требует операционной системы и кучи.


</details>

<details>
<summary>Зачем `#![no_main]`?</summary>


Обычный запуск ждёт систему, которая вызовет программу.


</details>

<details>
<summary>Почему `main` возвращает `!`?</summary>


Возвращаться некуда.


</details>

<details>
<summary>Что лежит в начале Flash?</summary>


Указатель стека и адреса обработчиков.


</details>

<details>
<summary>Кто заполняет статические переменные?</summary>


`Reset` из `cortex-m-rt`.


</details>

<details>
<summary>Почему адрес `Reset` нечётный?</summary>


Младший бит означает режим Thumb.


</details>

<details>
<summary>Можно ли пользоваться кучей?</summary>


Да, со своим аллокатором и риском дробления.


</details>

<details>
<summary>Почему избегают `f32` на Cortex-M0?</summary>


Нет блока дробей: медленно и занимает Flash.


</details>

<details>
<summary>Что такое semihosting?</summary>


Просьба к отладчику выполнить ввод-вывод.


</details>

<details>
<summary>Что делать при панике в изделии?</summary>


Сохранить причину, привести выходы в безопасное состояние, перезапустить.


</details>

## Чек-лист code review

- Паника ведёт к безопасному состоянию.
- В готовой сборке нет semihosting.
- Переполнение буферов обработано.
- Промежуточные числа помещаются в тип.
- Большие буферы — в `static`.
- Размер Flash и RAM проверяется в CI.

## Связанные материалы

- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)
- [unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [The Embedonomicon](https://docs.rust-embedded.org/embedonomicon/)
- [Platform support: thumb targets](https://doc.rust-lang.org/rustc/platform-support/arm-none-eabi.html)
- [Panicking, The Embedded Rust Book](https://docs.rust-embedded.org/book/start/panicking.html)
