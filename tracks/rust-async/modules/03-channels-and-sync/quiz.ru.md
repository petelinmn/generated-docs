---
title: "Квиз: 03 · Каналы и синхронизация"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 03-channels-and-sync
part: 1
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Квиз: 03 · Каналы и синхронизация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько получателей у `mpsc`?

<details>
<summary>Ответ</summary>


Один. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `send().await` на полной очереди?

- A) паникует
- B) ждёт места
- C) выбрасывает старое
- D) расширяет очередь

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Когда `recv` вернёт `None`?

<details>
<summary>Ответ</summary>


Когда отправителей не осталось и очередь пуста. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что вернёт `try_send` на полной очереди?

<details>
<summary>Ответ</summary>


`Err(Full)` с самим сообщением. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как актор отвечает на запрос?

<details>
<summary>Ответ</summary>


Через `oneshot` из команды. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что узнаёт отставший подписчик `broadcast`?

<details>
<summary>Ответ</summary>


Сколько значений пропущено. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что видит получатель `watch` после двух отправок?

<details>
<summary>Ответ</summary>


Только последнее значение. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `mpsc::channel(0)`?

<details>
<summary>Ответ</summary>


Паника. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Отравляется ли `tokio::sync::Mutex`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем опасен цикл ограниченных каналов?

<details>
<summary>Ответ</summary>


Взаимной блокировкой. → [Экспертная теория](expert.ru.md)


</details>
