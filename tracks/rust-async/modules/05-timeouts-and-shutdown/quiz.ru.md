---
title: "Квиз: 05 · Таймауты и остановка"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# Квиз: 05 · Таймауты и остановка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `timeout(d, f).await` вернул `Ok(Err(e))`. Что это значит?

- A) время вышло
- B) операция закончилась вовремя, но с ошибкой
- C) операция отменена токеном
- D) такого не бывает

<details>
<summary>Ответ</summary>


**B.** Внешний `Result` говорит о времени, внутренний — об операции. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Прерывает ли `cancel()` задачу?

<details>
<summary>Ответ</summary>


Нет, она должна сама ждать `cancelled()`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Оплата прервана таймаутом. Списаны ли деньги?

<details>
<summary>Ответ</summary>


Неизвестно. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что нужно перед `tracker.wait()`?

<details>
<summary>Ответ</summary>


`tracker.close()`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что будет, если `main` закончится раньше задач?

<details>
<summary>Ответ</summary>


Исполнитель уничтожится вместе с ними. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем `timeout_at` удобнее для трёх шагов?

<details>
<summary>Ответ</summary>


Один срок на все. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Отменён дочерний токен. Что с родителем?

<details>
<summary>Ответ</summary>


Ничего. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Задача не отвечает на токен. Что делать при остановке?

<details>
<summary>Ответ</summary>


Подождать ограниченное время и прервать. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Какой сигнал, кроме `Ctrl+C`, нужно слушать в контейнере?

<details>
<summary>Ответ</summary>


`SIGTERM`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему закрывают соединение после таймаута на `write_all`?

<details>
<summary>Ответ</summary>


Неизвестно, сколько байтов ушло. → [Экспертная теория](expert.ru.md)


</details>
