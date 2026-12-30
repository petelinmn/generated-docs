---
title: "Квиз: 03 · Middleware"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 03-middleware
part: 1
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Квиз: 03 · Middleware

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сигнатура middleware:

- A) `func(http.ResponseWriter) error`
- B) `func(http.Handler) http.Handler`
- C) `func(*http.Request)`
- D) `func() http.Server`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `Chain(h, A, B)`: порядок входа?

<details>
<summary>Ответ</summary>


A, B, обработчик. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Токен неверен. Что делает middleware?

- A) вызывает `next` и пишет 401
- B) пишет 401 и возвращается
- C) паникует
- D) закрывает сервер

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему нужна обёртка для статуса?

<details>
<summary>Ответ</summary>


`ResponseWriter` не даёт прочитать записанный код. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Какой ключ контекста правильный?

- A) `"user"`
- B) значение неэкспортируемого типа
- C) `1`
- D) `nil`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 `CrossOriginProtection` и `POST` с `Sec-Fetch-Site: cross-site`:

<details>
<summary>Ответ</summary>


403. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что делает `StripPrefix`?

<details>
<summary>Ответ</summary>


Убирает префикс из пути перед вложенным обработчиком. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Приведение обёртки к `http.Flusher`:

<details>
<summary>Ответ</summary>


Не удастся, если обёртка не реализует `Flush`; помогают `Unwrap` и `ResponseController`. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Паника после отправки части тела: что надёжнее?

<details>
<summary>Ответ</summary>


`panic(http.ErrAbortHandler)`, чтобы соединение оборвалось. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему CORS стоит раньше аутентификации?

<details>
<summary>Ответ</summary>


Предварительный `OPTIONS` не несёт учётных данных. → [Экспертная теория](expert.ru.md)


</details>
