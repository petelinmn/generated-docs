---
title: "02 · Инструменты и память: экспертная теория"
lang: ru
track: rust-embedded
kind: module
doc: expert
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 02 · Инструменты и память: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Свои секции

Две задачи, которых `cortex-m-rt` не знает: настройки конкретного экземпляра должны меняться без пересборки программы, а число перезапусков — переживать сброс.

`memory.x`:

```text
MEMORY
{
  FLASH  : ORIGIN = 0x00000000, LENGTH = 255K
  CONFIG : ORIGIN = 0x0003FC00, LENGTH = 1K /* the last page of Flash */
  RAM    : ORIGIN = 0x20000000, LENGTH = 16K
}

SECTIONS
{
  .config ORIGIN(CONFIG) : { KEEP(*(.config)); } > CONFIG
} INSERT AFTER .rodata;
```

`build.rs`:

```rust
fn main() {
    // The linker looks for memory.x here; without this line a changed file would not cause a new build.
    println!("cargo:rustc-link-search={}", std::env::var("CARGO_MANIFEST_DIR").unwrap());
    println!("cargo:rerun-if-changed=memory.x");
}
```

`src/main.rs`:

```rust
#![no_std]
#![no_main]

use core::mem::MaybeUninit;
use cortex_m::peripheral::SCB;
use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

/// Settings of this very device: they can be replaced without building the program again.
#[repr(C)]
struct Settings { version: u32, limit: i32 }

#[unsafe(link_section = ".config")]
#[unsafe(no_mangle)]
static SETTINGS: Settings = Settings { version: 1, limit: 250 };

/// `.uninit` is not cleared at the start: it survives a reset but not loss of power.
#[unsafe(link_section = ".uninit.RESTARTS")]
static mut RESTARTS: MaybeUninit<[u32; 2]> = MaybeUninit::uninit();

const MAGIC: u32 = 0xB007_C0DE;

#[cortex_m_rt::entry]
fn main() -> ! {
    let place = (&raw mut RESTARTS).cast::<u32>();
    // SAFETY: one thread, no interrupts use it; any bits are a valid u32.
    let restarts = unsafe {
        let count = if place.read_volatile() == MAGIC { place.add(1).read_volatile() + 1 } else { 0 };
        place.write_volatile(MAGIC);
        place.add(1).write_volatile(count);
        count
    };
    // SAFETY: the page may be written by another tool, so the compiler must not guess the value.
    let settings = unsafe { (&raw const SETTINGS).read_volatile() };
    hprintln!("restarts: {}, limit: {} (version {})", restarts, settings.limit, settings.version);
    if restarts < 2 { SCB::sys_reset() }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release
rust-objdump -s -j .config target/thumbv6m-none-eabi/release/sections | tail -1
```

```text
restarts: 0, limit: 250 (version 1)
restarts: 1, limit: 250 (version 1)
restarts: 2, limit: 250 (version 1)
 3fc00 01000000 fa000000                    ........
```

- Последняя страница Flash вынесена в область `CONFIG`. `INSERT AFTER .rodata` добавляет секцию к сценарию `link.x`, не заменяя его.
- `KEEP` запрещает компоновщику выбросить секцию, на которую никто не ссылается.
- `#[unsafe(link_section)]` требует `unsafe`: ошибка в имени секции ломает раскладку памяти молча.
- `.uninit` не трогает никто: после сброса там прежнее значение, после включения питания — случайное. Поэтому рядом лежит метка `MAGIC`.
- Последняя строка вывода — содержимое страницы: версия 1 и `fa` = 250.

Настройки читаются через `read_volatile`. Иначе компилятор имеет право подставить 250 прямо в код: для него `static` не меняется.

## Справочник

| Запись | Смысл |
|---|---|
| `ORIGIN`, `LENGTH` | начало и размер области |
| `> FLASH` | адрес, по которому секция работает (VMA) |
| `> RAM AT > FLASH` | работает в RAM, хранится во Flash (LMA) |
| `KEEP(...)` | не выбрасывать |
| `_stack_start` | начало стека, по умолчанию конец RAM |
| `_stext` | начало `.text`; двигают, чтобы оставить место после таблицы векторов |
| `__sheap` | первое свободное слово RAM после статических данных |

| Настройка профиля | Действие |
|---|---|
| `opt-level = "s"` / `"z"` | меньше размер; `"z"` ещё и не разворачивает циклы |
| `lto = true` | оптимизация через границы crate |
| `codegen-units = 1` | crate компилируется целиком |
| `panic = "abort"` | для `thumb*-none-*` и так по умолчанию |
| `overflow-checks = true` | проверка переполнения в рабочей сборке |

## Подвохи

- **Файл ELF больше Flash** — это нормально: отладочные секции не загружаются.
- **Два `memory.x`**: один в проекте, другой приносит HAL. Побеждает первый найденный, и программа собирается под чужую плату.
- **Без `rerun-if-changed`** правка `memory.x` не вызывает новую сборку.
- **`static` с обычным числом** компилятор подставит в код; поменять его во Flash бесполезно без `read_volatile`.
- **Стек и куча** делят один промежуток: куча добавляет ещё одного претендента.
- **`{:?}` больших структур** тянет за собой код форматирования для каждого поля.

## Вопросы с собеседований

<details>
<summary>Почему `.data` занимает и Flash, и RAM?</summary>


Начальные значения надо где-то хранить без питания, а менять — в RAM.


</details>

<details>
<summary>Чем `.bss` дешевле `.data`?</summary>


Во Flash не хранит ничего: память просто очищается.


</details>

<details>
<summary>Кто копирует `.data`?</summary>


Код запуска `Reset` из `cortex-m-rt`.


</details>

<details>
<summary>Как узнать, что занимает Flash?</summary>


`cargo size` по секциям, `cargo nm --size-sort` по именам.


</details>

<details>
<summary>Что произойдёт при переполнении стека на Cortex-M0?</summary>


Стек начнёт писать поверх статических данных, без ошибки.


</details>

<details>
<summary>Что меняет `flip-link`?</summary>


Помещает стек под данными: переполнение выходит за RAM и вызывает сбой.


</details>

<details>
<summary>Зачем `.uninit`?</summary>


Данные переживают сброс, потому что код запуска их не трогает.


</details>

<details>
<summary>Зачем рядом с такими данными метка?</summary>


После включения питания в RAM мусор.


</details>

<details>
<summary>Что даёт `lto`?</summary>


Удаление лишнего и встраивание функций между crate.


</details>

<details>
<summary>Почему настройки читают через `read_volatile`?</summary>


Компилятор считает `static` неизменным и подставляет известное ему значение.


</details>

## Чек-лист code review

- Таблицы неизменяемы и лежат во Flash.
- Нет рекурсии и больших массивов по значению.
- Запас стека измерен, а не угадан.
- Включён `flip-link` или защита памяти (MPU).
- У `.uninit` есть метка.
- CI сравнивает размер с пределом.

## Связанные материалы

- [Программа без операционной системы](../01-no-std/overview.ru.md)
- [Операционные системы: память процесса](../../../operating-systems/overview.ru.md)
- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)

## Источники

- [LLD: linker scripts](https://lld.llvm.org/ELF/linker_script.html)
- [cortex-m-rt](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/)
- [Rust Reference: link_section](https://doc.rust-lang.org/reference/abi.html#the-link_section-attribute)
