---
title: "Квиз: аутентификация и авторизация"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: аутентификация и авторизация

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Как показать разметку только администратору?

<details><summary>Ответ</summary>

`<AuthorizeView Roles="admin">`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое `context` внутри `Authorized`?

<details><summary>Ответ</summary>

`AuthenticationState`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Имя пользователя не обновляется после входа. Почему?

<details><summary>Ответ</summary>

Читается в `OnInitializedAsync`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что ответит сервер анониму на страницу с `[Authorize]` при cookie-аутентификации?

<details><summary>Ответ</summary>

302 на страницу входа. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что вызывает поставщик после входа?

<details><summary>Ответ</summary>

`NotifyAuthenticationStateChanged`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему пользователь остаётся анонимом при claims с именем?

<details><summary>Ответ</summary>

Не задан `authenticationType`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Достаточно ли скрыть кнопку удаления?

<details><summary>Ответ</summary>

Нет: права проверяются в момент действия и на сервере. → [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Роль отозвана, вкладка открыта. Что будет?

<details><summary>Ответ</summary>

Без перепроверки circuit считает роль действующей. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как проверить право на конкретный документ?

<details><summary>Ответ</summary>

`AuthorizeAsync(user, document, "Owner")`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: где хранить access token стороннего API?

<details><summary>Ключевые пункты ответа</summary>

- На сервере (BFF), не в `localStorage`.
- Браузер держит только защищённый cookie.

</details>
