---
title: "Квиз: 06 · Аутентификация и безопасность"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 06-authentication
part: 2
tags: [rust, axum, authentication, jwt, password-hashing, cors]
versions: "Rust 1.101, axum 0.8, argon2 0.6, jsonwebtoken 12"
status: draft
updated: 2026-12-31
---

# Квиз: 06 · Аутентификация и безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как хранить пароль?

- A) зашифрованным ключом сервиса
- B) хешем SHA-256
- C) хешем Argon2 с солью
- D) в base64

<details>
<summary>Ответ</summary>


**C.** Шифр обратим при утечке ключа, SHA-256 слишком быстр, base64 — не защита. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему два хеша одного пароля различаются?

<details>
<summary>Ответ</summary>


У каждого своя соль. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что даёт `HttpOnly`?

<details>
<summary>Ответ</summary>


JavaScript не может прочитать cookie. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему ответ одинаков для неверного имени и пароля?

<details>
<summary>Ответ</summary>


Чтобы не раскрывать существующие имена. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Чем удобен извлекатель `User`?

<details>
<summary>Ответ</summary>


Обработчик нельзя вызвать без проверки. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что проверяет сервис, получив JWT?

<details>
<summary>Ответ</summary>


Подпись заданным алгоритмом, срок, получателя. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Анна вошла, но удаляет товар без прав. Какой код?

<details>
<summary>Ответ</summary>


403. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Запрос с чужого сайта запрещён CORS. Выполнится ли GET на сервере?

<details>
<summary>Ответ</summary>


Да, страница лишь не прочитает ответ. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему нельзя сравнивать ключ API через `==`?

<details>
<summary>Ответ</summary>


Время сравнения выдаёт совпавшую часть. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Когда можно верить `X-Forwarded-For`?

<details>
<summary>Ответ</summary>


Когда запрос пришёл от своего прокси. → [Экспертная теория](expert.ru.md)


</details>
