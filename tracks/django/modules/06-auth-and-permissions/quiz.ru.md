---
title: "Квиз: 06 · Аутентификация и права"
lang: ru
track: django
kind: module
doc: quiz
slug: 06-auth-and-permissions
part: 1
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 06 · Аутентификация и права

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что хранится в поле `password`?

- A) пароль
- B) хэш с солью и параметрами
- C) пароль в base64
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `authenticate` с неверным паролем вернёт:

<details>
<summary>Ответ</summary>


`None`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что лежит в cookie `sessionid`?

<details>
<summary>Ответ</summary>


Случайный ключ сессии. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Достаточно ли `login_required`, чтобы скрыть чужие заказы?

<details>
<summary>Ответ</summary>


Нет: нужен фильтр по владельцу. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Как выдать право многим пользователям?

<details>
<summary>Ответ</summary>


Через группу. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Право добавлено, а `has_perm` даёт `False`:

<details>
<summary>Ответ</summary>


Кэш на объекте; прочитать пользователя заново. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Когда задавать `AUTH_USER_MODEL`?

<details>
<summary>Ответ</summary>


До первой миграции. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Зачем меняется ключ сессии при входе?

<details>
<summary>Ответ</summary>


Против фиксации сессии. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Значение `SESSION_COOKIE_SECURE` по умолчанию:

<details>
<summary>Ответ</summary>


`False`; в production включают. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем опасен непроверенный `next`?

<details>
<summary>Ответ</summary>


Открытое перенаправление на чужой сайт. → [Экспертная теория](expert.ru.md)


</details>
