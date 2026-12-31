---
title: "Квиз: 12 · Проектирование асинхронных программ"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 12-design-patterns
part: 3
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Квиз: 12 · Проектирование асинхронных программ

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что видит код, который пользуется актором?

- A) канал и сообщения
- B) мьютекс
- C) дескриптор с асинхронными методами
- D) `JoinHandle`

<details>
<summary>Ответ</summary>


**C.** Канал спрятан внутри. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Когда актор останавливается?

<details>
<summary>Ответ</summary>


Когда уничтожен последний дескриптор и канал закрылся. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Чем `try_acquire` отличается от `acquire`?

<details>
<summary>Ответ</summary>


Не ждёт, а сразу отказывает. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему `total` не `async`?

<details>
<summary>Ответ</summary>


Она ничего не ждёт. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как вызвать асинхронную функцию из синхронной программы?

<details>
<summary>Ответ</summary>


Создать исполнитель и вызвать `block_on`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Зачем супервизору растущая пауза?

<details>
<summary>Ответ</summary>


Чтобы постоянный сбой не вызывал непрерывных перезапусков. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Сколько раз спросят поставщика сто одновременных покупателей с `OnceCell`?

<details>
<summary>Ответ</summary>


Один. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Кто задаёт темп конвейера?

<details>
<summary>Ответ</summary>


Самая медленная стадия, через заполненные каналы. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем грозят два актора, ждущие ответов друг от друга?

<details>
<summary>Ответ</summary>


Взаимной блокировкой. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Три уровня делают по три попытки. Сколько запросов дойдёт до нижнего?

<details>
<summary>Ответ</summary>


До 27. → [Экспертная теория](expert.ru.md)


</details>
