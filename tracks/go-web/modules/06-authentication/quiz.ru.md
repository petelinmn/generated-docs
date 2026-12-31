---
title: "Квиз: 06 · Аутентификация и безопасность"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 06-authentication
part: 2
tags: [golang, authentication, sessions, jwt, cors, csrf, tls]
versions: "Go 1.27; golang-jwt 5.4; x/crypto 0.62"
status: draft
updated: 2026-12-31
---

# Квиз: 06 · Аутентификация и безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем хэшировать пароли?

- A) MD5
- B) SHA-256
- C) bcrypt или Argon2id
- D) base64

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Где лежат данные сессии?

<details>
<summary>Ответ</summary>


На сервере; в cookie только токен. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что даёт `HttpOnly`?

<details>
<summary>Ответ</summary>


Cookie не видна JavaScript. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что мешает подменить роль в JWT?

<details>
<summary>Ответ</summary>


Подпись. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Какие методы пропускает `CrossOriginProtection`?

<details>
<summary>Ответ</summary>


`GET`, `HEAD`, `OPTIONS`. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Зачем `Vary: Origin`?

<details>
<summary>Ответ</summary>


Чтобы кэш различал ответы. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Запрос без `Sec-Fetch-Site` и `Origin`:

<details>
<summary>Ответ</summary>


Проходит: это не браузер. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Зачем фиксировать алгоритм проверки?

<details>
<summary>Ответ</summary>


Против `none` и подмены алгоритма. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Почему сравнивать с фиктивным хэшем?

<details>
<summary>Ответ</summary>


Чтобы время ответа не выдавало имена. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Как отличают несколько ключей подписи?

<details>
<summary>Ответ</summary>


Заголовком `kid`. → [Экспертная теория](expert.ru.md)


</details>
