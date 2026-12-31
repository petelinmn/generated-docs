---
title: "Квиз: 05 · Ошибки и middleware"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 05-errors-and-middleware
part: 1
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 05 · Ошибки и middleware

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Товара не хватает. Какой статус уместен?

- A) 200
- B) 409
- C) 500
- D) 301

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `call_next`?

<details>
<summary>Ответ</summary>


Передаёт запрос дальше и возвращает ответ. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какая middleware встретит запрос первой?

<details>
<summary>Ответ</summary>


Объявленная последней. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чужой origin в примере получил 200. Прочитает ли его скрипт ответ?

<details>
<summary>Ответ</summary>


Нет: нет заголовка разрешения. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Как поймать 404 несуществующего маршрута?

<details>
<summary>Ответ</summary>


Обработчик `HTTPException` из Starlette. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что вернуть при `RuntimeError`?

<details>
<summary>Ответ</summary>


500 без деталей. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Получит ли 500 от непредвиденной ошибки заголовки пользовательской middleware?

<details>
<summary>Ответ</summary>


Нет: ответ строит внешний служебный слой. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `HTTPException` в middleware:

<details>
<summary>Ответ</summary>


Обработчики его не поймают; возвращают ответ. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Чем ограничена `BaseHTTPMiddleware`?

<details>
<summary>Ответ</summary>


Изменения `contextvars` из обработчика не распространяются наверх. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Надёжно ли ограничивать тело по `Content-Length`?

<details>
<summary>Ответ</summary>


Нет: заголовка может не быть. → [Экспертная теория](expert.ru.md)


</details>
