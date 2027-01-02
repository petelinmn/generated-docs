---
title: "Квиз: 03 · Регистры и PAC"
lang: ru
track: rust-embedded
kind: module
doc: quiz
slug: 03-registers-and-pac
part: 1
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Квиз: 03 · Регистры и PAC

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое регистр устройства для программы?

- A) переменная в стеке
- B) ячейка с особым адресом
- C) файл
- D) поток

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что запрещает `write_volatile`?

- A) прерывания во время записи
- B) выбросить или объединить запись при оптимизации
- C) запись из двух мест
- D) чтение того же адреса

<details>
<summary>Ответ</summary>


**B.** Атомарности и защиты от прерываний он не даёт. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Откуда PAC знает адреса?

<details>
<summary>Ответ</summary>


Из файла SVD производителя: по нему `svd2rust` создаёт crate. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Второй вызов `Peripherals::take()` вернёт…

- A) копию
- B) `None`
- C) панику
- D) ошибку сборки

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Нужно поменять одно поле регистра. Что взять?

- A) `write`
- B) `modify`
- C) `reset`
- D) `read`

<details>
<summary>Ответ</summary>


**B.** `write` вернёт остальным полям начальные значения. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему `Uart::new` принимает `UART0` по значению?

<details>
<summary>Ответ</summary>


Чтобы у регистров был один хозяин: второй драйвер на том же порту не соберётся. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Событие `TXDRDY` не сняли перед отправкой. Что будет?

- A) паника
- B) ожидание закончится сразу, по старому событию
- C) байт отправится дважды
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `modify` одного регистра есть и в программе, и в прерывании. Чем это грозит?

- A) ошибкой сборки
- B) потерей одного из изменений
- C) ничем
- D) зависанием

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Что даёт реализация `core::fmt::Write`?

- A) скорость
- B) `write!` и `writeln!` для своего устройства
- C) чтение
- D) DMA

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Во что превратился `gpio.outset.write(|w| w.pin13().set())`?

- A) в вызов библиотеки
- B) в одну запись числа по адресу
- C) в цикл
- D) в прерывание

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Зачем `const _: () = assert!(offset_of!(…) == 0x100)`?

<details>
<summary>Ответ</summary>


Ошибка в размере промежутка найдётся при сборке, а не на плате. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Программа с `Peripherals::take()` не компонуется: нет `_critical_section_1_0_acquire`. Что делать?

- A) включить `critical-section-single-core` у `cortex-m`
- B) взять nightly
- C) удалить `memory.x`
- D) вызвать `steal()` везде

<details>
<summary>Ответ</summary>


**A.** `steal()` уберёт ошибку вместе с проверкой единственности. → [Экспертная теория](expert.ru.md)


</details>
