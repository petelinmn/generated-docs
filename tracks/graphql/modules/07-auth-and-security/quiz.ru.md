---
title: "Квиз: Доступ и безопасность"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: Доступ и безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое аутентификация?

<details><summary>Ответ</summary>

Определение пользователя.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где хранить пользователя запроса?

<details><summary>Ответ</summary>

В context.

</details>

## 3. 🟢 На каком этапе отклонён глубокий запрос?

<details><summary>Ответ</summary>

Проверка.

</details>

## 4. 🟢 Что получил Боб вместо почты?

<details><summary>Ответ</summary>

`null` и ошибку.

</details>

## 5. 🟡 Какая глубина второго запроса?

<details><summary>Ответ</summary>

5.

</details>

## 6. 🟡 Почему мало проверки в `Query.user`?

<details><summary>Ответ</summary>

Есть другие пути.

</details>

## 7. 🟡 Что не ловит предел глубины?

<details><summary>Ответ</summary>

Алиасы и большие списки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: права по имени операции

<details><summary>Ответ</summary>

Имя задаёт клиент.

</details>

## 9. 🔴 Как защититься своему мобильному клиенту сильнее всего?

<details><summary>Ответ</summary>

Доверенные документы.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему «запрещено» может раскрывать данные?

<details><summary>Ответ</summary>

Подтверждает существование.

</details>
