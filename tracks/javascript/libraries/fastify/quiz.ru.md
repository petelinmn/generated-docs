---
title: "Квиз: Fastify"
lang: ru
track: javascript
kind: library
doc: quiz
slug: fastify
part: 2
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-04
---

# Квиз: Fastify

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как вызвать маршрут в тесте без открытия порта?

- A) Нельзя
- B) `app.inject({ method, url })`
- C) `app.listen(0)` и `fetch`
- D) `app.call()`

<details><summary>Ответ</summary>

**B.** `inject` имитирует запрос внутри процесса.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что считается ответом `async`-обработчика?

- A) Последний `await`
- B) Только `reply.send`
- C) Возвращаемое значение
- D) `console.log`

<details><summary>Ответ</summary>

**C.** Объект сериализуется в JSON.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой статус у неизвестного пути?

- A) 500
- B) 400
- C) 200
- D) 404

<details><summary>Ответ</summary>

**D.** Fastify отвечает сам; поведение настраивается `setNotFoundHandler`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где лежат параметры пути `/users/:id`?

- A) `req.params.id`
- B) `req.query.id`
- C) `req.body.id`
- D) `req.id`

<details><summary>Ответ</summary>

**A.** `req.id` — идентификатор запроса.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает схема `response`?

- A) Ничего
- B) Сериализует по схеме и отбрасывает лишние поля
- C) Проверяет вход
- D) Включает кэш

<details><summary>Ответ</summary>

**B.** Вход проверяют схемы `body`, `querystring`, `params`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой хук срабатывает первым?

- A) `onSend`
- B) `onResponse`
- C) `onRequest`
- D) `preHandler`

<details><summary>Ответ</summary>

**C.** Порядок: `onRequest` → … → `onResponse`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт `register(plugin, { prefix })`?

- A) Глобальный хук
- B) Новый процесс
- C) Копию приложения на другом порту
- D) Дочерний контекст с префиксом маршрутов

<details><summary>Ответ</summary>

**D.** Хуки плагина не выходят за его контекст.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт сервер, если обработчик бросил `Error("x")` без `setErrorHandler`?

- A) 500 с сообщением ошибки
- B) 200
- C) Сервер упадёт
- D) 404

<details><summary>Ответ</summary>

**A.** Поэтому ставят свой обработчик.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что нужно вернуть из `async`-обработчика, если вызван `reply.send(...)`?

- A) `true`
- B) Сам `reply`
- C) Ничего
- D) `null`

<details><summary>Ответ</summary>

**B.** Иначе Fastify воспримет возвращённое значение как ответ.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему хук, добавленный внутри плагина, не действует на соседний маршрут?

- A) Хуки работают только на `GET`
- B) Нужен `await`
- C) Инкапсуляция: у плагина свой дочерний контекст
- D) Это баг

<details><summary>Ответ</summary>

**C.** Для обратного эффекта — `fastify-plugin`.
→ [Экспертная теория](expert.ru.md)

</details>
