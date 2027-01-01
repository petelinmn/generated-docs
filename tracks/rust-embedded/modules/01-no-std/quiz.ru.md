---
title: "Квиз: 01 · Программа без операционной системы"
lang: ru
track: rust-embedded
kind: module
doc: quiz
slug: 01-no-std
part: 1
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# Квиз: 01 · Программа без операционной системы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что доступно с `#![no_std]`?

- A) файлы и потоки
- B) `core`: числа, срезы, итераторы
- C) ничего
- D) только `unsafe`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему `main` имеет тип `-> !`?

<details>
<summary>Ответ</summary>


Операционной системы нет, возвращаться некуда. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Кто вызывает функцию с `#[entry]`?

- A) QEMU
- B) код запуска `cortex-m-rt`
- C) Cargo
- D) обработчик паники

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Для чего `memory.x`?

- A) для тестов
- B) сообщает компоновщику адреса Flash и RAM
- C) хранит переменные
- D) включает кучу

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Программа с `hprintln!` на плате без отладчика…

- A) работает молча
- B) зависает или падает
- C) печатает в UART
- D) не соберётся

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 В `heapless::Vec<i32, 4>` кладут пятое число. Что будет?

- A) паника
- B) `Err` с этим числом
- C) буфер вырастет
- D) пропадёт первое

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему формула без `f32` меньше?

<details>
<summary>Ответ</summary>


У Cortex-M0 нет блока дробей, и с `f32` в программу попадают библиотечные функции. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем опасна куча в устройстве, которое работает годами?

- A) ничем
- B) дроблением и неожиданной нехваткой памяти
- C) медленным чтением Flash
- D) её нет в Rust

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Где разместить буфер на 4 КБ при 16 КБ RAM?

- A) в `main`
- B) в `static`
- C) во Flash
- D) в `String`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Первое слово Flash — `0x20004000`. Что это?

- A) адрес `main`
- B) начальный указатель стека
- C) размер программы
- D) контрольная сумма

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `static LIMIT: AtomicU32 = AtomicU32::new(250)`. Где лежит 250 до запуска?

<details>
<summary>Ответ</summary>


Во Flash; `Reset` копирует его в RAM. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 `fetch_add` не собирается для `thumbv6m`. Почему?

- A) нужен nightly
- B) у процессора нет атомарного изменения
- C) нет `std`
- D) мало памяти

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
