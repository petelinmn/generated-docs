---
title: "Квиз: 08 · Async в трейтах и замыканиях"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 08-async-traits-and-closures
part: 2
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · Async в трейтах и замыканиях

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужен ли крейт, чтобы объявить `async fn` в трейте?

- A) всегда `async-trait`
- B) нет, если не нужен `dyn`
- C) нужен nightly
- D) нужен `futures`

<details>
<summary>Ответ</summary>


**B.** Язык поддерживает это напрямую. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему `Vec<Box<dyn Supplier>>` не собрался?

<details>
<summary>Ответ</summary>


Размер будущего у реализаций разный. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Где ставить `#[async_trait]`?

<details>
<summary>Ответ</summary>


На трейте и на каждой реализации. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем платят за `async-trait`?

<details>
<summary>Ответ</summary>


Выделением памяти на вызов. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Когда перечисление лучше трейта?

<details>
<summary>Ответ</summary>


Когда вариантов мало и все они свои. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Как обещать `Send` без `async-trait`?

<details>
<summary>Ответ</summary>


`-> impl Future<Output = T> + Send`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Можно ли реализовать такой метод как `async fn`?

<details>
<summary>Ответ</summary>


Да, компилятор проверит `Send`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что умеет `async |x|` и не умеет `|x| async move`?

<details>
<summary>Ответ</summary>


Заимствовать захваченные переменные. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему массив в 4 КиБ увеличил будущее?

<details>
<summary>Ответ</summary>


Он живёт через `await` и хранится в нём. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Как сделать рекурсивную `async fn`?

<details>
<summary>Ответ</summary>


Обернуть рекурсивный вызов в `Box::pin`. → [Экспертная теория](expert.ru.md)


</details>
