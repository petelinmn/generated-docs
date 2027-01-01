---
title: "Квиз: 04 · Web API"
lang: ru
track: rust-wasm
kind: module
doc: quiz
slug: 04-web-apis
part: 1
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# Квиз: 04 · Web API

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Компилятор не находит `web_sys::Storage`. Почему?

- A) его нет в браузере
- B) не включён в `features`
- C) нужен nightly
- D) нужен `unsafe`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `dyn_into::<HtmlInputElement>()`?

- A) создаёт поле
- B) проверяет, что элемент — поле ввода
- C) меняет тип в HTML
- D) копирует элемент

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что случится без `forget()` в примере?

<details>
<summary>Ответ</summary>


`Closure` удалится в конце функции, и при событии будет исключение. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем вывести имя, которое ввёл пользователь?

- A) `set_inner_html`
- B) `set_text_content`
- C) `eval`
- D) `document.write`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Ускорит ли Rust обращения к DOM?

- A) да, в десятки раз
- B) нет, они идут через JavaScript
- C) только с SIMD
- D) только в Worker

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 `fetch` вернул 404. Что получит `JsFuture`?

- A) ошибку
- B) обычный `Response`, `ok()` = `false`
- C) `None`
- D) панику

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему один обработчик на весь список?

<details>
<summary>Ответ</summary>


Кнопки появляются и исчезают, а родитель постоянен: не нужно создавать и освобождать замыкания. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `borrow_mut()` держат во время `.await`. Чем опасно?

- A) ничем
- B) другое событие попробует занять ячейку — паника
- C) утечка
- D) не соберётся

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Чем запустить асинхронную работу из обычного обработчика?

- A) `block_on`
- B) `spawn_local`
- C) `thread::spawn`
- D) `tokio::spawn`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Как остановить анимацию и не оставить мусора?

<details>
<summary>Ответ</summary>


Не просить следующий кадр и разорвать кольцо: вынуть `Closure` из ячейки. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Внутри обработчика `click` вызвали `button.click()`. Что будет?

- A) второй вызов встанет в очередь
- B) «closure invoked recursively»
- C) ничего
- D) бесконечный круг

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 `web_sys::window()` вернул `None`. Где выполняется код?

<details>
<summary>Ответ</summary>


Вне страницы: в Web Worker или Node.js. → [Экспертная теория](expert.ru.md)


</details>
