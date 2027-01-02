---
title: "02 · Инструменты и память: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 02 · Инструменты и память: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-no-std/basics.ru.md) · **Время:** ~35 мин

## О чём этот модуль

Контроллер чайного склада запускается. Теперь ему нужны таблица поправок и журнал показаний, а памяти всего 256 КБ Flash и 16 КБ RAM. К концу модуля читатель умеет:

- сказать, куда попадёт переменная;
- измерить программу;
- найти, что занимает место.

## Модель: склад и рабочий стол

Flash — склад: места много, товар лежит и без света, но менять его неудобно. RAM — рабочий стол: маленький, быстрый и пустеет, когда выключили питание. Перед началом дня `Reset` приносит со склада на стол то, что будет меняться.

```mermaid
flowchart LR
  subgraph F["Flash, 256 КБ"]
    V[".vector_table"] --- T[".text: код"] --- R[".rodata: константы"] --- D0["начальные значения .data"]
  end
  subgraph M["RAM, 16 КБ"]
    D[".data"] --- B[".bss: нули"] --- G["свободно"] --- S["стек, растёт вниз"]
  end
  D0 -->|"копирует Reset"| D
```

**Секция** — часть программы с одинаковой судьбой. **Компоновщик (linker)** собирает секции из всех библиотек и раскладывает их по адресам из `memory.x`.

| Секция | Что в ней | Flash | RAM |
|---|---|---|---|
| `.text` | машинный код | да | нет |
| `.rodata` | константы, строки, неизменяемые `static` | да | нет |
| `.data` | изменяемые `static` с ненулевым началом | да | да |
| `.bss` | изменяемые `static`, начинающиеся с нуля | нет | да |

## Подготовка

Файлы `.cargo/config.toml` и `memory.x` — из [модуля 01](../01-no-std/basics.ru.md). Для измерений нужны две программы:

```bash
rustup component add llvm-tools
cargo install cargo-binutils
```

`Cargo.toml`:

```toml
[package]
name = "memory"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
panic-semihosting = { version = "0.7", features = ["exit"] }

[profile.release]
opt-level = "s"
lto = true
codegen-units = 1
debug = true # only in the file on the computer, not in Flash
```

## Куда попала переменная

`src/bin/places.rs`:

```rust
#![no_std]
#![no_main]

use core::{hint::black_box, sync::atomic::{AtomicU32, Ordering::Relaxed}};
use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

static TABLE: [u16; 512] = [7; 512]; // never changes: .rodata, only Flash
static LIMIT: AtomicU32 = AtomicU32::new(250); // begins with a number: .data, Flash and RAM
static COUNT: AtomicU32 = AtomicU32::new(0); // begins with zero: .bss, only RAM
static LOG: [AtomicU32; 256] = [const { AtomicU32::new(0) }; 256]; // .bss, 1 KB

#[cortex_m_rt::entry]
fn main() -> ! {
    COUNT.store(TABLE[black_box(3)].into(), Relaxed);
    LOG[black_box(5)].store(LIMIT.load(Relaxed), Relaxed);
    let local = COUNT.load(Relaxed); // the stack

    hprintln!("TABLE in Flash: {}", (&raw const TABLE as usize) < 0x4_0000);
    hprintln!("LIMIT in RAM:   {}", LIMIT.as_ptr() as usize >= 0x2000_0000);
    hprintln!("LOG: {}, local in the last 256 bytes of RAM: {}", LOG[5].load(Relaxed), &raw const local as usize > 0x2000_3f00);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin places
```

```text
TABLE in Flash: true
LIMIT in RAM:   true
LOG: 250, local in the last 256 bytes of RAM: true
```

- `TABLE` никогда не меняется и лежит во Flash: 1 КБ RAM сбережён.
- `LIMIT` меняется и начинается с 250: копия во Flash и место в RAM.
- `COUNT` и `LOG` начинаются с нулей: хранить во Flash нечего, `Reset` просто очистит память.
- `local` живёт в стеке у самого верха RAM.

`black_box` не даёт компилятору вычислить ответ заранее и выбросить таблицу.

## Сколько это занимает

```bash
cargo size -q --release --bin places -- -A | grep -E "section|vector_table|\.text|\.rodata|\.data|\.bss|uninit"
```

```text
section              size        addr
.vector_table         192         0x0
.text                3112        0xc0
.rodata              1636       0xce8
.data                   4  0x20000000
.bss                 1040  0x20000004
.uninit                 0  0x20000414
```

Второй столбец — байты. В `.bss` 1040 байт: 1024 — журнал, остальное — счётчик и служебные данные. В `.data` четыре байта — `LIMIT`.

Кто занял место, показывает список имён:

```bash
cargo nm -q --release --bin places -- -C --print-size --size-sort | tail -5
```

```text
000005ec 00000170 t <core::fmt::Formatter>::pad_integral
00000b5a 00000186 t compiler_builtins::int::specialized_div_rem::u32_div_rem (.llvm.6640816133511423907)
00000350 0000029c t <core::fmt::Formatter>::pad
20000004 00000400 b places::LOG
00000ce8 00000400 r places::TABLE
```

Столбцы: адрес, размер (шестнадцатеричный), вид, имя. Буква `r` — константа, `b` — `.bss`, `t` — код. Самые большие внизу. Одна и та же таблица в `static mut` или в ячейке попала бы в `.data` и заняла бы 1 КБ RAM.

## Когда использовать

| Вопрос | Средство | Что даёт |
|---|---|---|
| поместится ли программа | `cargo size -- -A` | размер секций |
| кто занял место | `cargo nm -- --size-sort` | размер каждого имени |
| какие команды получились | `cargo objdump -- -d` | дизассемблер |
| какие crate виноваты | [cargo-bloat](https://github.com/RazrFalcon/cargo-bloat) | сводка по crate |

**Не подходит:** размер файла на диске. ELF-файл содержит отладочные сведения, в контроллер они не попадают.

## Попробуйте сами

<details>
<summary>Поменяйте тип `TABLE` на `[AtomicU16; 512]` с числом 7.</summary>


Таблица станет изменяемой и перейдёт в `.data`: `.rodata` уменьшится на 1 КБ, `.data` вырастет на 1 КБ.


</details>

<details>
<summary>Начните `LOG` не с нулей, а с единиц.</summary>


1 КБ перейдёт из `.bss` в `.data`, и теперь занимает ещё и Flash.


</details>

<details>
<summary>Увеличьте `LOG` до 5000 элементов.</summary>


Не соберётся: компоновщик скажет, что `.bss` не помещается в RAM.


</details>

## Ошибки новичка

- ❌ Смотреть на размер файла → ✅ на вывод `cargo size`.
- ❌ Таблица в изменяемой переменной → ✅ неизменяемая `static`.
- ❌ Большой буфер в функции → ✅ `static`: тогда о нехватке места скажет компоновщик.
- ❌ Проверять размер один раз перед выпуском → ✅ в CI при каждом изменении.

## Итоги

- Неизменяемое лежит во Flash и не тратит RAM.
- Ненулевое начало стоит места в обеих памятях.
- О нехватке места под `static` узнают при сборке, о нехватке стека — в работе.

**Дальше:** как числа по особым адресам включают вентилятор — [модуль 03](../03-registers-and-pac/overview.ru.md).

## Связанные материалы

- [Программа без операционной системы](../01-no-std/overview.ru.md)
- [Операционные системы: память процесса](../../../operating-systems/overview.ru.md)
- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)

## Источники

- [cortex-m-rt: memory.x](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/#memoryx)
- [cargo-binutils](https://github.com/rust-embedded/cargo-binutils)
- [Embedonomicon: memory layout](https://docs.rust-embedded.org/embedonomicon/memory-layout.html)
