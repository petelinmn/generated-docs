---
title: "Квиз: 03 · wasm-bindgen"
lang: ru
track: rust-wasm
kind: module
doc: quiz
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# Квиз: 03 · wasm-bindgen

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где лежит `struct Cart` после `new Cart()` в JavaScript?

- A) в куче JavaScript
- B) в памяти Rust, у JavaScript — номер
- C) в обеих
- D) в JSON

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Чем станет `Option<u32>` со значением `None`?

- A) `null`
- B) `undefined`
- C) 0
- D) исключением

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как сообщить JavaScript об ошибке ввода?

<details>
<summary>Ответ</summary>


Вернуть `Result<_, JsError>`: на той стороне будет исключение `Error`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что нужно на странице до первого вызова?

- A) `free()`
- B) `await init()`
- C) `npm install`
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Сообщение о разных версиях. Что делать?

- A) править `.js`
- B) поставить `wasm-bindgen-cli` той же версии, что crate
- C) собрать без `release`
- D) удалить `.d.ts`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Функция на JavaScript может бросить исключение. Что добавить к импорту?

- A) `unsafe`
- B) `catch` и `Result`
- C) `start`
- D) `skip`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Передать объект с вложенным списком. Чем?

<details>
<summary>Ответ</summary>


`serde-wasm-bindgen::from_value` в структуру с `Deserialize`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Забыли `free()` у большой корзины. Что будет?

- A) немедленная утечка навсегда
- B) освободит сборщик мусора, но неизвестно когда
- C) паника
- D) ничего, память в JavaScript

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Какая цель подходит странице без сборщика?

- A) `bundler`
- B) `web`
- C) `nodejs`
- D) любая

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Внутри `update(&mut self, f)` функция `f` читает `cart.total`. Что случится?

- A) прочитает старое
- B) ошибка «recursive use»
- C) взаимная блокировка
- D) UB

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Что такое `JsValue` внутри?

<details>
<summary>Ответ</summary>


Номер в таблице ссылок на объекты JavaScript. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему нельзя отметить `struct Page<T>`?

- A) можно
- B) у WASM нет дженериков: нужен конкретный тип
- C) нужен nightly
- D) из-за `serde`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
