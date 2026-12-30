---
title: "Квиз: 01 · Первое API"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 01 · Первое API

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что принимает сетевые соединения?

- A) FastAPI
- B) Uvicorn
- C) Pydantic
- D) `TestClient`

<details>
<summary>Ответ</summary>


**B.** FastAPI — приложение, которое вызывает сервер. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `GET /products/abc` при `product_id: int`:

- A) 404
- B) 422
- C) 500
- D) функция получит строку

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Путь есть, метода нет:

- A) 404
- B) 405
- C) 403
- D) 501

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Параметр `name: str` не входит в путь. Откуда он берётся?

- A) из тела
- B) из строки запроса
- C) из заголовка
- D) из переменной окружения

<details>
<summary>Ответ</summary>


**B.** Простые типы вне пути — параметры запроса. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `/users/{user_id}` объявлен раньше `/users/me`. Что выполнится на `GET /users/me`?

- A) `/users/me`
- B) `/users/{user_id}` с `user_id="me"`
- C) оба
- D) ошибка при запуске

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 `HEAD` на маршрут, объявленный `app.get`:

- A) 200
- B) 405
- C) 404
- D) 301

<details>
<summary>Ответ</summary>


**A.** Обработчик `GET` отвечает и на `HEAD`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что делает `include_in_schema=False`?

- A) запрещает доступ
- B) скрывает маршрут из OpenAPI
- C) удаляет маршрут
- D) отключает проверку параметров

<details>
<summary>Ответ</summary>


**B.** Маршрут работает и без аутентификации доступен всем. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Где выполняется обработчик `def` (без `async`)?

- A) в цикле событий
- B) в пуле потоков
- C) в отдельном процессе
- D) в клиенте

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Два обработчика `GET /price`. Ответ даст:

- A) первый
- B) второй
- C) оба по очереди
- D) 500

<details>
<summary>Ответ</summary>


**A.** → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Во что превратится `Decimal("9.90")` в ответе без модели?

<details>
<summary>Ответ</summary>


В число `9.9`: клиент прочитает его как `float`. → [Экспертная теория](expert.ru.md)


</details>
