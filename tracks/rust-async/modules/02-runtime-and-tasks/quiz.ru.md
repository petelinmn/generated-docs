---
title: "Квиз: 02 · Runtime и задачи"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 02-runtime-and-tasks
part: 1
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Квиз: 02 · Runtime и задачи

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько займут два `await` по 100 мс подряд?

<details>
<summary>Ответ</summary>


Около 200 мс. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Где выполняет будущие `join!`?

<details>
<summary>Ответ</summary>


В текущей задаче. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 В каком порядке `join_next` отдаёт результаты?

- A) запуска
- B) готовности
- C) обратном
- D) случайном всегда

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что вернёт `await` задачи с паникой?

<details>
<summary>Ответ</summary>


`Err(JoinError)`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Куда отправить блокирующий вызов?

<details>
<summary>Ответ</summary>


В `spawn_blocking`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему `Rc` мешает `spawn`?

<details>
<summary>Ответ</summary>


Будущее становится не `Send`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Отменяет ли задачу `drop(JoinHandle)`?

<details>
<summary>Ответ</summary>


Нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Где действует `abort`?

<details>
<summary>Ответ</summary>


На точке `await`. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Можно ли прервать запущенный `spawn_blocking`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что такое бюджет кооперации?

<details>
<summary>Ответ</summary>


Механизм, заставляющий задачу периодически уступать. → [Экспертная теория](expert.ru.md)


</details>
