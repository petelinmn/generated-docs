---
title: "Квиз: 04 · select! и отмена"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Квиз: 04 · select! и отмена

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что станет с будущим, которое `select!` не выбрал?

- A) доработает в фоне
- B) будет уничтожено
- C) встанет в очередь
- D) вернёт ошибку

<details>
<summary>Ответ</summary>


**B.** Фоновой остаётся только задача, запущенная через `spawn`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Освободятся ли ресурсы отменённого будущего?

<details>
<summary>Ответ</summary>


Да, для локальных переменных вызывается `Drop`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Где может произойти отмена?

<details>
<summary>Ответ</summary>


Только на `await`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что нужно, если важны все результаты?

<details>
<summary>Ответ</summary>


`join!`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему в цикле пишут `&mut stop`?

<details>
<summary>Ответ</summary>


Чтобы будущее не переместилось в первый же `select!`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Функция дважды вызывает `recv` и стоит в ветви `select!`. Что может случиться?

<details>
<summary>Ответ</summary>


Первое сообщение потеряется при отмене между вызовами. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 С какой ветви начинается опрос?

<details>
<summary>Ответ</summary>


Со случайной, а при `biased` — с первой. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Когда выполняется `else`?

<details>
<summary>Ответ</summary>


Когда все ветви отключены. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем заменить `send` в ветви `select!`?

<details>
<summary>Ответ</summary>


`reserve`, затем отправкой через разрешение. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему нельзя асинхронно закрыть соединение в `Drop`?

<details>
<summary>Ответ</summary>


`Drop` синхронный, `await` в нём нет. → [Экспертная теория](expert.ru.md)


</details>
