---
title: "Квиз: 12 · ASGI и устройство FastAPI"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 12-asgi-internals
part: 3
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 12 · ASGI и устройство FastAPI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какие аргументы получает ASGI-приложение?

- A) `request`, `response`
- B) `scope`, `receive`, `send`
- C) `environ`, `start_response`
- D) `self`, `request`

<details>
<summary>Ответ</summary>


**B.** Вариант C — это WSGI. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Каким сообщением начинается ответ?

<details>
<summary>Ответ</summary>


`http.response.start` со статусом и заголовками. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему Uvicorn запускает и FastAPI, и Django?

<details>
<summary>Ответ</summary>


Оба следуют ASGI. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что значит `more_body: True`?

<details>
<summary>Ответ</summary>


Тело пришло не целиком, нужен ещё `receive`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Кто превращает `"7"` в число?

<details>
<summary>Ответ</summary>


Pydantic, по аннотации, которую прочитал FastAPI. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Когда FastAPI читает сигнатуру обработчика?

<details>
<summary>Ответ</summary>


При регистрации маршрута, один раз. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Параметр — модель Pydantic, в пути его нет. Откуда он возьмётся?

<details>
<summary>Ответ</summary>


Из тела запроса. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему документация совпадает с проверкой?

<details>
<summary>Ответ</summary>


Обе строятся из одного плана параметров. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Middleware прочитала тело, и обработчик завис. Почему?

<details>
<summary>Ответ</summary>


Он ждёт `receive`, а тело уже отдано; middleware должна вернуть его. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 После своего декоратора обработчик требует параметры `args` и `kwargs`. Чего не хватает?

<details>
<summary>Ответ</summary>


`functools.wraps`: без него видна сигнатура обёртки. → [Экспертная теория](expert.ru.md)


</details>
