---
title: "Квиз: 02 · Инструменты и память"
lang: ru
track: rust-embedded
kind: module
doc: quiz
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Квиз: 02 · Инструменты и память

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где лежит неизменяемая таблица `static TABLE: [u16; 512]`?

- A) в стеке
- B) в `.rodata`, во Flash
- C) в `.bss`
- D) в куче

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Журнал из 256 нулей. Сколько Flash он займёт?

- A) 1 КБ
- B) нисколько: это `.bss`
- C) 2 КБ
- D) зависит от имени

<details>
<summary>Ответ</summary>


**B.** Место нужно только в RAM. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какая секция занимает и Flash, и RAM?

<details>
<summary>Ответ</summary>


`.data`: начальные значения во Flash, переменные в RAM. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Какой командой узнать размер секций?

- A) `cargo size -- -A`
- B) `ls -l`
- C) `cargo tree`
- D) `cargo check`

<details>
<summary>Ответ</summary>


**A.** `ls` покажет файл с отладочными сведениями. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Кто раскладывает секции по адресам?

- A) Cargo
- B) компоновщик по `memory.x`
- C) процессор
- D) QEMU

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что сильнее всего уменьшило программу в примере?

- A) удаление комментариев
- B) переход от `debug` к `release`
- C) `debug = true`
- D) `opt-level = "z"` вместо `"s"`

<details>
<summary>Ответ</summary>


**B.** Разница между `s` и `z` — десятки байт, `debug = true` не влияет. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Стек переполнился без `flip-link`. Что увидит программа?

- A) панику
- B) ничего, но данные испорчены
- C) ошибку сборки
- D) перезапуск

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как `flip-link` ловит переполнение?

<details>
<summary>Ответ</summary>


Меняет местами стек и данные: стек выходит за начало RAM, и обращение к памяти, которой нет, вызывает сбой. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Зачем красят стек?

- A) для скорости
- B) чтобы узнать наибольшую занятую глубину
- C) для защиты от записи
- D) этого требует Rust

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Что будет со счётчиком в `.uninit` после `sys_reset`?

- A) ноль
- B) прежнее значение
- C) 250
- D) не определено

<details>
<summary>Ответ</summary>


**B.** RAM при сбросе питание не теряет, а код запуска `.uninit` не трогает. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Страницу настроек во Flash заменили, программа печатает старое число. Почему?

<details>
<summary>Ответ</summary>


Без `read_volatile` компилятор подставил число в код при сборке. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Зачем `KEEP` в сценарии компоновщика?

- A) чтобы секция попала в RAM
- B) чтобы её не выбросили как неиспользуемую
- C) для выравнивания
- D) для шифрования

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
