---
title: "03 · Регистры и PAC: экспертная теория"
lang: ru
track: rust-embedded
kind: module
doc: expert
slug: 03-registers-and-pac
part: 1
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 03 · Регистры и PAC: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Сколько стоит PAC

`src/bin/cost.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use nrf51_pac::GPIO;
use panic_semihosting as _;

#[unsafe(no_mangle)]
#[inline(never)]
fn fan_on(gpio: &GPIO) {
    gpio.outset.write(|w| w.pin13().set());
}

#[cortex_m_rt::entry]
fn main() -> ! {
    fan_on(&nrf51_pac::Peripherals::take().unwrap().GPIO);
    loop {}
}
```

```bash
cargo build -q --release --bin cost
rust-objdump -d --no-show-raw-insn --disassemble-symbols=fan_on target/thumbv6m-none-eabi/release/cost | tail -n +6
```

```text
00000120 <fan_on>:
     120:      	push	{r7, lr}
     122:      	add	r7, sp, #0x0
     124:      	movs	r0, #0x1
     126:      	lsls	r0, r0, #0xd
     128:      	ldr	r1, [pc, #0x4]          @ 0x130 <fan_on+0x10>
     12a:      	str	r0, [r1]
     12c:      	pop	{r7, pc}
     12e:      	mov	r8, r8
```

Замыкания, типы полей и ссылки исчезли. Осталась запись числа по адресу (`str`) и подготовка этих двух чисел.

## Блок регистров руками

Для устройства без PAC описывают его карту структурой:

`src/bin/block.rs`:

```rust
#![no_std]
#![no_main]

use core::mem::offset_of;
use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac as _;
use panic_semihosting as _;
use volatile_register::{RO, RW, WO};

/// The random number generator by hand. svd2rust makes the same from a description of a chip.
#[repr(C)]
struct Rng {
    start: WO<u32>,
    stop: WO<u32>,
    _gap1: [u32; 62],
    ready: RW<u32>,
    _gap2: [u32; 256],
    config: RW<u32>,
    value: RO<u32>,
}

// A mistake in a gap is found when building.
const _: () = assert!(offset_of!(Rng, ready) == 0x100 && offset_of!(Rng, value) == 0x508);

const RNG: *const Rng = 0x4000_D000 as *const Rng;

#[cortex_m_rt::entry]
fn main() -> ! {
    // SAFETY: the address and the layout are from the reference manual, there is one user.
    let rng = unsafe { &*RNG };
    // SAFETY: a one starts the task.
    unsafe { rng.start.write(1) }
    while rng.ready.read() == 0 {}
    hprintln!("a byte: {}", rng.value.read() < 256);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin block
```

```text
a byte: true
```

- `#[repr(C)]` сохраняет порядок полей. Промежутки заполнены массивами.
- `RO`, `RW`, `WO` запрещают писать в регистр только для чтения и наоборот.
- `offset_of!` в `const` проверяет смещения при сборке: ошибка в промежутке не дойдёт до платы.

Ссылка `&Rng` на регистры допустима, потому что внутри ячейки `UnsafeCell`. Обычная структура с `u32` разрешила бы компилятору считать значения неизменными.

## Справочник

| Запись PAC | Действие |
|---|---|
| `reg.read().bits()` | всё число |
| `reg.read().field().is_x()` | проверка поля |
| `reg.write(\|w\| …)` | записать всё, остальное — начальные значения |
| `reg.modify(\|r, w\| …)` | прочитать, изменить, записать |
| `reg.reset()` | начальное значение |
| `Peripherals::take()` | один раз за работу программы |
| `Peripherals::steal()` | `unsafe`: копия без проверки |
| `UART0::ptr()` | адрес блока, для обработчика прерывания |

| Средство | Для чего |
|---|---|
| `svd2rust` | PAC из файла SVD |
| `svdtools` | исправить ошибки производителя в SVD |
| `chiptool` | другой генератор, используется в Embassy |
| `volatile-register`, `tock-registers` | блоки руками |
| `bitfield-struct` | разбор полей внутри числа |

## Подвохи

- **Порядок volatile-записей** сохраняется между собой, но обычная запись в память может оказаться позже. Для DMA нужен барьер, [модуль 10](../../overview.ru.md#дорожная-карта).
- **`take()` требует критической секции**: без `critical-section-single-core` программа не скомпонуется.
- **Два PAC в одном проекте** спорят за таблицу векторов. Функция `rt` должна быть включена у одного.
- **Запись в выключенное устройство** пропадает молча: сначала включите его или его тактирование.
- **Ошибки в SVD** встречаются: сверяйте странное поведение с руководством.
- **Размер обращения** важен: регистр нельзя писать побайтно.

## Вопросы с собеседований

<details>
<summary>Что такое memory-mapped I/O?</summary>


Регистры устройств доступны по адресам, как память.


</details>

<details>
<summary>Зачем `volatile`?</summary>


Обращение имеет последствие вне программы: выбрасывать и объединять его нельзя.


</details>

<details>
<summary>Даёт ли `volatile` атомарность?</summary>


Нет. Это не средство общения между потоками и прерываниями.


</details>

<details>
<summary>Откуда берётся PAC?</summary>


Из SVD-файла производителя программой `svd2rust`.


</details>

<details>
<summary>Чем `write` отличается от `modify`?</summary>


Первое записывает весь регистр, второе сохраняет неназванные поля.


</details>

<details>
<summary>Почему `take()` возвращает `Option`?</summary>


Второго хозяина быть не должно.


</details>

<details>
<summary>Когда оправдан `steal()`?</summary>


В обработчике прерывания или панике, когда известно, что регистр больше никто не трогает.


</details>

<details>
<summary>Почему `bits()` — `unsafe`?</summary>


Не всякое число допустимо для регистра.


</details>

<details>
<summary>Чем удобна пара SET и CLR?</summary>


Меняет один вывод без чтения: нечего потерять при прерывании.


</details>

<details>
<summary>Зачем `#[repr(C)]` у блока регистров?</summary>


Иначе компилятор вправе переставить поля.


</details>

## Чек-лист code review

- Все обращения к регистрам — volatile.
- У каждого `unsafe` есть `SAFETY` со ссылкой на руководство.
- `modify` не делит регистр с прерыванием.
- Ожидания имеют предел.
- Устройство передаётся владением, `steal()` обоснован.
- Смещения проверены `offset_of!`.

## Связанные материалы

- [Инструменты и память](../02-toolchain-and-memory/overview.ru.md)
- [unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [volatile-register](https://docs.rs/volatile-register/latest/volatile_register/)
- [svdtools](https://github.com/rust-embedded/svdtools)
- [The Embedded Rust Book: a first attempt](https://docs.rust-embedded.org/book/peripherals/a-first-attempt.html)
- [Crate cortex-m](https://docs.rs/cortex-m/latest/cortex_m/)
