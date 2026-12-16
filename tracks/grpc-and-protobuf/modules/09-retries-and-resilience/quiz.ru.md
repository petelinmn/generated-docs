---
title: "Квиз: повторы и устойчивость"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 09-retries-and-resilience
part: 2
tags: [grpc, retry, hedging, health-check, idempotency]
status: draft
updated: 2026-12-16
---

# Квиз: повторы и устойчивость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где задана политика повторов в примере?

- A) В настройках канала
- B) В `.proto`
- C) В методе сервиса
- D) В Kestrel

<details><summary>Ответ</summary>

**A.** `ServiceConfig`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько раз сервер увидел `broken`?

- A) Бесконечно
- B) 4
- C) 1
- D) 3

<details><summary>Ответ</summary>

**B.** `MaxAttempts = 4`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что получил клиент после всех попыток?

- A) `Unknown`
- B) `Cancelled`
- C) `Unavailable`
- D) `OK`

<details><summary>Ответ</summary>

**C.** Последняя ошибка.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что напечатал health после `ready = false`?

- A) `Serving`
- B) `Unknown`
- C) Ничего
- D) `NotServing`

<details><summary>Ответ</summary>

**D.** Проверка не прошла.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что опасно повторять?

- A) Неидемпотентную запись
- B) Чтение по ключу
- C) Health check
- D) Список

<details><summary>Ответ</summary>

**A.** Двойное выполнение.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как сервер видит номер попытки?

- A) `grpc-status`
- B) `grpc-previous-rpc-attempts`
- C) `user-agent`
- D) `:path`

<details><summary>Ответ</summary>

**B.** Видно в выводе.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что такое hedging?

- A) Сжатие
- B) Кэш
- C) Параллельная копия запроса заранее
- D) Повтор через час

<details><summary>Ответ</summary>

**C.** Против хвостовых задержек.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем ограничены все повторы вместе?

- A) Ничем
- B) Размером сообщения
- C) Версией TLS
- D) Deadline вызова

<details><summary>Ответ</summary>

**D.** Срок общий.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Три уровня по три попытки дают до…

- A) 27 запросов
- B) 9 запросов
- C) 6 запросов
- D) 3 запросов

<details><summary>Ответ</summary>

**A.** 3×3×3.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Когда вызов уже нельзя повторить?

- A) Всегда можно
- B) Получены заголовки ответа
- C) Прошло 10 мс
- D) Был один повтор

<details><summary>Ответ</summary>

**B.** Он зафиксирован.
→ [Экспертная](expert.ru.md)

</details>
