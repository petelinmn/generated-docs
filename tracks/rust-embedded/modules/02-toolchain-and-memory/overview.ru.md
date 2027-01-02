---
title: "02 · Инструменты и память"
lang: ru
track: rust-embedded
kind: module
doc: overview
slug: 02-toolchain-and-memory
part: 1
levels: [1, 2, 3, 4]
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 02 · Инструменты и память

🌐 **Русский** · [English](overview.en.md)

> Переменная на 4 КБ — мелочь для компьютера и четверть всей памяти контроллера. Здесь полезно знать, где лежит каждый байт.

## Коротко

Модуль показывает, из каких частей состоит программа для контроллера, сколько они занимают и что случается, когда места не хватило.

## Ключевые идеи

- Код и константы живут во Flash, изменяемые данные — в RAM.
- `.data` занимает место дважды: начальные значения лежат во Flash, сами переменные — в RAM.
- `cargo size` показывает размер секций, `cargo nm` — размер каждого имени.
- Профиль `release` с `opt-level = "s"` и `lto` уменьшает программу в разы.
- Переполнение стека портит чужие данные молча; `flip-link` превращает его в явный сбой.

## Минимальный пример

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

Программа — из [базовой части](basics.ru.md). Во Flash попадают `.vector_table`, `.text`, `.rodata` и начальные значения `.data`, в RAM — `.data` и `.bss`.

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| программа не помещается во Flash | `cargo size`, `cargo nm`, настройки профиля |
| странные данные после долгой работы | проверка стека, `flip-link` |
| данные должны жить отдельно от программы | своя секция в `memory.x` |
| памяти в избытке | настройки по умолчанию |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | секции, Flash и RAM, размер программы |
| [2. Продвинутая теория](advanced.ru.md) | профили сборки, переполнение стека, flip-link |
| [3. Экспертная теория](expert.ru.md) | свои секции, настройки в отдельной странице, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-embedded 02-toolchain-and-memory level 5` |
| 6. Тесты | пока не создан — `/learn rust-embedded 02-toolchain-and-memory level 6` |

## Связанные материалы

- [Программа без операционной системы](../01-no-std/overview.ru.md)
- [Операционные системы: память процесса](../../../operating-systems/overview.ru.md)
- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)
