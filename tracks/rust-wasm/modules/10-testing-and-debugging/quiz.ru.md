---
title: "Квиз: 10 · Тестирование и отладка"
lang: ru
track: rust-wasm
kind: module
doc: quiz
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# Квиз: 10 · Тестирование и отладка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где проверять правило скидки?

- A) в браузере
- B) обычным `cargo test`
- C) только вручную
- D) в Playwright

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Чем проверить, что ошибка стала исключением?

<details>
<summary>Ответ</summary>


Тестом с `#[wasm_bindgen_test]` в Node.js. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Тест создаёт элемент, а `window()` вернул `None`. Что забыли?

- A) `async`
- B) `run_in_browser`
- C) `unwrap`
- D) `rlib`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Тесты в `tests/` не видят crate. Почему?

- A) нужен `pub(crate)`
- B) в `crate-type` нет `rlib`
- C) нужен nightly
- D) нет `main`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Сколько тестов скидок делать через страницу?

- A) все
- B) один-два, остальные в ядре
- C) ни одного никогда
- D) половину

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 В консоли только «RuntimeError: unreachable». Что добавить?

- A) `try`
- B) `console_error_panic_hook::set_once()`
- C) `debugger`
- D) `opt-level = 0`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 После паники вызов вернул верный ответ. Можно ли продолжать?

<details>
<summary>Ответ</summary>


Нет: деструкторы не выполнились, состояние могло остаться в середине изменения. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как читать отчёты с сайта, где имена удалены?

- A) никак
- B) хранить файл с отладкой той же сборки
- C) просить покупателя
- D) по размеру

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Тест иногда падает из-за `setTimeout`. Что делать?

- A) увеличить паузу
- B) ждать события или `Promise`
- C) удалить тест
- D) запускать трижды

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Обычные тесты проходят, на сайте сумма неверна при больших числах. Первая догадка?

<details>
<summary>Ответ</summary>


`usize` в WASM 32-битный. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `addr2line` показал пустую строку кода. Почему?

- A) ошибка программы
- B) файл не тот, что на сайте
- C) нет прав
- D) нужен Linux

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как узнать до выпуска, что файл использует SIMD?

<details>
<summary>Ответ</summary>


`wasm-tools validate --features=-simd`: проверка не пройдёт. → [Экспертная теория](expert.ru.md)


</details>
