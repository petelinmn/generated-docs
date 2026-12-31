---
title: "Квиз: 10 · Надёжность"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 10-reliability
part: 3
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · Надёжность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает ограничитель одновременных запросов без `load_shed`?

- A) отклоняет лишние
- B) заставляет лишние ждать
- C) отключает маршрут
- D) перезапускает сервис

<details>
<summary>Ответ</summary>


**B.** Отказом ожидание становится только с `load_shed`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 База недоступна. Что отвечает `/live`?

<details>
<summary>Ответ</summary>


200: процесс исправен, перезапуск не поможет. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему `/health` не под общим пределом?

<details>
<summary>Ответ</summary>


Иначе перегруженный сервис сочтут мёртвым и перезапустят. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 С чего начинается остановка?

<details>
<summary>Ответ</summary>


Со снятия готовности. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Для чего `Retry-After`?

<details>
<summary>Ответ</summary>


Сообщает клиенту, когда повторить. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что разрешает полное ведро жетонов?

<details>
<summary>Ответ</summary>


Короткий всплеск запросов. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Два запроса с одним ключом идемпотентности пришли одновременно. Сколько платежей?

<details>
<summary>Ответ</summary>


Один: второй ждёт результата первого. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему IP — плохой ключ лимита?

<details>
<summary>Ответ</summary>


За одним адресом много людей, а заголовок прокси можно подделать. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем `ConcurrencyLimitLayer` в `Router::layer` удивит?

<details>
<summary>Ответ</summary>


Предел свой у каждого маршрута. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 300 запросов в секунду по 100 мс. Сколько одновременных?

<details>
<summary>Ответ</summary>


30. → [Экспертная теория](expert.ru.md)


</details>
