---
title: "Квиз: 07 · Компонентная модель"
lang: ru
track: rust-wasm
kind: module
doc: quiz
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Квиз: 07 · Компонентная модель

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что описывает WIT?

- A) код функций
- B) функции и типы на границе
- C) размер памяти
- D) права

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Чем станет `variant refusal { empty, too-many(u32) }` в Rust?

<details>
<summary>Ответ</summary>


`enum Refusal { Empty, TooMany(u32) }`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какая цель сразу даёт компонент?

- A) `wasm32-unknown-unknown`
- B) `wasm32-wasip1`
- C) `wasm32-wasip2`
- D) `wasm64`

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как узнать интерфейс чужого `.wasm`?

- A) спросить автора
- B) `wasm-tools component wit файл`
- C) запустить
- D) никак

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что такое импорт компонента?

- A) то, что он отдаёт
- B) то, что ему нужно от других
- C) список crate
- D) файл `.js`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Касса запущена без плагина скидок. Когда это обнаружится?

- A) при первой покупке
- B) при запуске
- C) при сборке Rust
- D) никогда

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Чем станет `Err(...)` после `jco`?

- A) `null`
- B) исключением с `payload`
- C) строкой
- D) кодом 1

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 В `record line` добавили поле. Совместимо ли это?

- A) да
- B) нет, нужна новая старшая версия пакета
- C) только для Rust
- D) только в конце

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Функцию вызывают миллион раз со строкой. Что посоветовать?

<details>
<summary>Ответ</summary>


Передать один список одним вызовом: каждая строка копируется. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 После `merge(ann, bob)` вызвали `ann.total()`. Почему ошибка?

<details>
<summary>Ответ</summary>


Владение ушло в компонент, номер больше не действует. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Компонент A видит память компонента B?

- A) да
- B) нет, среда копирует данные
- C) только чтение
- D) через `resource`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как передать дерево категорий?

- A) рекурсивным `record`
- B) списком узлов с номером родителя или ресурсом
- C) нельзя
- D) указателем

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
