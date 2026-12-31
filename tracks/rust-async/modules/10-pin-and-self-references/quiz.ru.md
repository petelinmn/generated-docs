---
title: "Квиз: 10 · Pin и самоссылки"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · Pin и самоссылки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что опасного в перемещении опрошенного будущего?

- A) потеряется `Waker`
- B) внутренняя ссылка укажет на старый адрес
- C) выполнение начнётся сначала
- D) ничего

<details>
<summary>Ответ</summary>


**B.** Поля автомата могут ссылаться друг на друга. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Можно ли вернуть неопрошенное будущее из функции?

<details>
<summary>Ответ</summary>


Да, самоссылок в нём ещё нет. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Нужен ли `Pin` для обычного `f().await`?

<details>
<summary>Ответ</summary>


Нет, компилятор закрепляет сам. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Является ли `Vec<i32>` `Unpin`?

<details>
<summary>Ответ</summary>


Да, как почти все типы. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как хранить будущие разных типов в одном векторе?

<details>
<summary>Ответ</summary>


`Vec<Pin<Box<dyn Future<Output = T>>>>`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что даёт `#[pin]` в `pin_project!`?

<details>
<summary>Ответ</summary>


Проекция поля будет `Pin<&mut F>`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему счётчик опросов таймера равен двум?

<details>
<summary>Ответ</summary>


Первый опрос заводит таймер, второй происходит после пробуждения. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Когда вместо проекции хватит `Pin<Box<…>>`?

<details>
<summary>Ответ</summary>


Когда одно выделение памяти не важно. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Что запрещает `pin_project!` писать обычным способом?

<details>
<summary>Ответ</summary>


`impl Drop`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что будет при опросе завершённого `async`-блока?

<details>
<summary>Ответ</summary>


Паника. → [Экспертная теория](expert.ru.md)


</details>
