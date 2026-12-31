---
title: "Квиз: 01 · Future и исполнитель"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 01-futures-and-executor
part: 1
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# Квиз: 01 · Future и исполнитель

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Когда выполняется тело `async fn`?

- A) при вызове
- B) при опросе будущего
- C) в фоновом потоке
- D) при компиляции

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что возвращает `poll`?

<details>
<summary>Ответ</summary>


`Poll::Ready(value)` или `Poll::Pending`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Кто вызывает `wake`?

<details>
<summary>Ответ</summary>


Источник события, получивший `Waker`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что делает исполнитель, когда опрашивать нечего?

<details>
<summary>Ответ</summary>


Спит до пробуждения. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 С какого места продолжается задача после `Pending`?

<details>
<summary>Ответ</summary>


С того `await`, где остановилась. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что делает будущее большим?

<details>
<summary>Ответ</summary>


Данные, живущие через `await`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Где возможно переключение между будущими?

<details>
<summary>Ответ</summary>


Там, где возвращается `Pending`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Допустимо ли лишнее пробуждение?

<details>
<summary>Ответ</summary>


Да, `poll` перепроверяет готовность. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Что нужно рекурсивной `async fn`?

<details>
<summary>Ответ</summary>


`Box::pin`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Нарушает ли повторный опрос после `Ready` безопасность памяти?

<details>
<summary>Ответ</summary>


Нет, но результат не определён контрактом. → [Экспертная теория](expert.ru.md)


</details>
