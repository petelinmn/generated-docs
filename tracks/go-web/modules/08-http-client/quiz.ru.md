---
title: "Квиз: 08 · HTTP-клиент"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 08-http-client
part: 2
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · HTTP-клиент

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Поставщик ответил кодом 500. Что вернёт `client.Do`?

- A) `nil` и ошибку
- B) ответ и `err == nil`
- C) ответ и ошибку
- D) панику

<details>
<summary>Ответ</summary>


**B.** Ответ получен, статус проверяет ваш код. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Сколько ждёт `http.Get`, если сервер молчит?

<details>
<summary>Ответ</summary>


Сколько угодно: таймаута нет. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем закрывать тело ответа?

<details>
<summary>Ответ</summary>


Освободить соединение; прочитанное до конца — вернуть в пул. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему `Close` нельзя откладывать до проверки `err`?

<details>
<summary>Ответ</summary>


При ошибке ответ равен `nil`, и вызов упадёт. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Где создавать `http.Client`?

<details>
<summary>Ответ</summary>


Один раз при запуске. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему `POST` без ключа не повторён?

<details>
<summary>Ответ</summary>


Первый запрос мог выполниться: повтор создаст второй заказ. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Сотня параллельных вызовов одного API, соединения постоянно открываются. Что изменить?

<details>
<summary>Ответ</summary>


`MaxIdleConnsPerHost`: по умолчанию 2. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Три сервиса подряд повторяют по 4 раза. Сколько запросов придёт последнему?

<details>
<summary>Ответ</summary>


До 64. Повторяйте на одном уровне. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему проверки имени в адресе мало против SSRF?

<details>
<summary>Ответ</summary>


DNS может вернуть внутренний IP, а сервер — перенаправить внутрь. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 `POST` получил 302. Каким методом придёт следующий запрос?

<details>
<summary>Ответ</summary>


`GET` без тела; метод сохраняют 307 и 308. → [Экспертная теория](expert.ru.md)


</details>
