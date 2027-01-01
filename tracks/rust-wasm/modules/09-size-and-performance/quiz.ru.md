---
title: "Квиз: 09 · Размер и скорость"
lang: ru
track: rust-wasm
kind: module
doc: quiz
slug: 09-size-and-performance
part: 3
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# Квиз: 09 · Размер и скорость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что сделать первым, если `.wasm` велик?

- A) переписать на C
- B) посмотреть, что занимает место
- C) убрать тесты
- D) включить SIMD

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Какой размер важен для покупателя?

- A) папки `target`
- B) сжатого файла
- C) исходников
- D) отладочной сборки

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем `lto = true`?

<details>
<summary>Ответ</summary>


Все crate оптимизируются вместе, и лишнее между ними удаляется. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему функция из одной строки дала 50 КБ?

- A) плохой компилятор
- B) `format!` и печать дробей, распределитель
- C) из-за `wasm-bindgen.js`
- D) из-за имени

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему `panic = "abort"` ничего не дал?

- A) ошибка в записи
- B) для этой цели он и так включён
- C) нужен nightly
- D) он только для Windows

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что быстрее: миллион вызовов `add` или один `sum`?

- A) миллион
- B) один
- C) одинаково
- D) зависит от цвета

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Где Rust выиграет заметнее всего?

- A) смена текста на странице
- B) 64-битный хеш
- C) сложение тысячи чисел
- D) `JSON.parse`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Один и тот же массив считают сто раз. Как убрать копии?

<details>
<summary>Ответ</summary>


Хранить его в структуре на стороне Rust. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Файл с SIMD открыли в старом браузере. Что будет?

- A) медленная работа
- B) файл не загрузится
- C) неверный ответ
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Почему первый замер показал плохую скорость?

<details>
<summary>Ответ</summary>


Работала быстрая черновая компиляция, оптимизированный код появляется позже. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Память выросла до 500 МБ и больше не нужна. Как вернуть?

- A) `drop`
- B) завершить Worker или создать экземпляр заново
- C) `memory.shrink`
- D) `gc()`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 В каком порядке запускать инструменты?

- A) `wasm-opt`, затем `wasm-bindgen`
- B) `wasm-bindgen`, затем `wasm-opt`
- C) всё равно
- D) только один

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
