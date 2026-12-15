---
title: "Упражнения: реализация в .NET"
lang: ru
track: identity
kind: module
doc: exercises
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
status: draft
updated: 2026-12-15
---

# Упражнения: реализация в .NET

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. 401 или 403

Определите код: (а) нет заголовка; (б) токен с `aud=other`; (в) верный токен без `scope=orders:write` на `POST /orders`.

<details><summary>Подсказка</summary>

Аутентификация или авторизация?

</details>

<details><summary>Решение</summary>

(а) 401, (б) 401, (в) 403 — как в прогоне.

</details>

## 2. Закрыть по умолчанию

Как сделать так, чтобы забытый эндпойнт не был публичным?

<details><summary>Подсказка</summary>

`FallbackPolicy`.

</details>

<details><summary>Решение</summary>

Задать `FallbackPolicy` с `RequireAuthenticatedUser`; открытые эндпойнты пометить `AllowAnonymous`.

</details>

## 3. Роль не срабатывает

`/admin` отвечает 403 для токена с `role: admin`. Назовите причины и как проверить.

<details><summary>Подсказка</summary>

Имена утверждений.

</details>

<details><summary>Решение</summary>

Утверждения переименованы (`MapInboundClaims`) или `RoleClaimType` неверен. Проверка: вывести `User.Claims` и сверить типы; задать `MapInboundClaims = false`, `RoleClaimType = "role"`.

</details>

## 4. Принадлежность

Опишите, как защитить `GET /orders/{id}` от чтения чужих заказов.

<details><summary>Подсказка</summary>

Фильтр по владельцу.

</details>

<details><summary>Решение</summary>

Запрос `WHERE id = @id AND customer_id = @me`; при отсутствии строки — 404. Политика роли этого не заменяет.

</details>
