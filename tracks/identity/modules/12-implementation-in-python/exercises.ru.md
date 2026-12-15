---
title: "Упражнения: реализация на Python"
lang: ru
track: identity
kind: module
doc: exercises
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
status: draft
updated: 2026-12-15
---

# Упражнения: реализация на Python

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Проверка токена

Дополните `jwt.decode` так, чтобы токен без `sub` отвергался.

<details><summary>Подсказка</summary>

`options={"require"...}`.

</details>

<details><summary>Решение</summary>

Добавить `"sub"` в список `require`; отсутствие утверждения даст `MissingRequiredClaimError` → 401.

</details>

## 2. 401 или 403

Поставьте коды: нет заголовка; токен просрочен на 120 с; верный токен без `orders:write`.

<details><summary>Подсказка</summary>

Аутентификация или права?

</details>

<details><summary>Решение</summary>

401, 401, 403 — как в таблице результатов.

</details>

## 3. Обход маршрутов

Опишите тест, который находит незащищённые маршруты.

<details><summary>Подсказка</summary>

`app.routes`.

</details>

<details><summary>Решение</summary>

Обойти `app.routes`, для каждого маршрута вне списка открытых сделать запрос без токена и убедиться, что ответ 401.

</details>

## 4. Безопасная ошибка

Измените `current_claims` так, чтобы клиент получал единый ответ, а причина попадала в журнал.

<details><summary>Подсказка</summary>

`logging`.

</details>

<details><summary>Решение</summary>

В `except jwt.PyJWTError as e` вызвать `logger.warning(type(e).__name__)` и бросить `HTTPException(401, "invalid token")`.

</details>
