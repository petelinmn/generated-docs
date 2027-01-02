---
title: "Упражнения: 02 · Инструменты и память"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Упражнения: 02 · Инструменты и память

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Настройки без пересборки

**Задача:** в готовом файле программы из экспертной части поменяйте порог на 300, а версию — на 2. Исходный код не трогайте.

<details>
<summary>Подсказка</summary>


`rust-objcopy --update-section`, числа — младшим байтом вперёд.


</details>

<details>
<summary>Решение</summary>


```bash
cp target/thumbv6m-none-eabi/release/sections new.elf
printf '\x02\x00\x00\x00\x2c\x01\x00\x00' > settings.bin
rust-objcopy --update-section .config=settings.bin new.elf
qemu-system-arm -machine microbit -nographic -semihosting-config enable=on,target=native -kernel new.elf
```

```text
restarts: 0, limit: 300 (version 2)
restarts: 1, limit: 300 (version 2)
restarts: 2, limit: 300 (version 2)
```

`2c 01 00 00` — это 300. На заводе так же готовят страницу с номером и калибровкой каждого экземпляра: программа у всех одна.


</details>

## 2. Посчитать память

**Задача:** у программы такие статические данные: `[u8; 2048]` нулей, неизменяемая таблица `[u32; 300]`, `AtomicU32` с числом 5, `[AtomicU16; 100]` с числом 1. Сколько байт Flash и RAM они займут?

<details>
<summary>Подсказка</summary>


Разнесите по секциям.


</details>

<details>
<summary>Решение</summary>

| Данные | Секция | Flash | RAM |
|---|---|---|---|
| 2048 нулей | `.bss` | 0 | 2048 |
| таблица | `.rodata` | 1200 | 0 |
| счётчик 5 | `.data` | 4 | 4 |
| сто единиц | `.data` | 200 | 200 |

Всего 1404 байта Flash и 2252 байта RAM, не считая выравнивания.

</details>

## 3. Не хватает Flash

**Задача:** программа занимает 270 КБ из 256. Составьте порядок действий от дешёвых к дорогим.

<details>
<summary>Подсказка</summary>


Сначала измерить, потом настройки, потом код.


</details>

<details>
<summary>Решение</summary>

1. Проверить, что собирается `release`, а не `debug`.
2. Включить `opt-level = "s"`, `lto = true`, `codegen-units = 1`; сравнить с `"z"`.
3. Посмотреть `cargo nm --size-sort`: таблицы, `f32`/`f64`, форматирование строк.
4. Заменить печать через `core::fmt` на `defmt`, дроби — на целые.
5. Убрать размножение обобщённых функций: тонкая обобщённая обёртка, внутри — обычная функция.
6. Взять чип с большей памятью: при малой партии это дешевле недели работы.

</details>
