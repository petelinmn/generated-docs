---
title: "Упражнения: модели авторизации"
lang: ru
track: identity
kind: module
doc: exercises
slug: 05-authorization-models
part: 1
tags: [authorization, acl, rbac, abac, rebac, policy, least-privilege, deny-by-default, idor]
status: draft
updated: 2026-12-15
---

# Упражнения: модели авторизации

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Выбор модели

Для каждой задачи назовите модель: (а) «менеджер видит документы своего отдела», (б) «пользователь делится папкой с командой», (в) «бухгалтер может утверждать платежи».

<details><summary>Подсказка</summary>

Атрибут, отношение, роль.

</details>

<details><summary>Решение</summary>

(а) ABAC (отдел — атрибут), (б) ReBAC (общий доступ через отношения), (в) RBAC (права из должности).

</details>

## 2. Иерархия ролей

Добавьте роль `auditor`, наследующую `viewer`, с правом `log:read`. Есть ли у `ada` (admin) право `log:read`?

<details><summary>Подсказка</summary>

Наследование идёт вверх по цепочке.

</details>

<details><summary>Решение</summary>

Нет: `admin` наследует `editor → viewer`, но не `auditor`. Чтобы дать право, назначьте `ada` роль `auditor` или включите её в иерархию.

</details>

## 3. Запрет сильнее

Что вернёт `Decide` для редактора из своего отдела, пишущего в документ с `legal-hold`?

<details><summary>Подсказка</summary>

Есть и разрешающее, и запрещающее правила.

</details>

<details><summary>Решение</summary>

`Deny  (deny-legal-hold)`: запрет побеждает разрешение (проверено запуском).

</details>

## 4. Проверка кода

Эндпойнт `GET /orders/{id}` проверяет только роль `customer`. Что не так и как исправить?

<details><summary>Подсказка</summary>

Чьи это заказы?

</details>

<details><summary>Решение</summary>

Нет проверки принадлежности: любой клиент читает чужие заказы (IDOR). Фильтровать запрос по текущему пользователю (`WHERE id = @id AND customer_id = @me`) и при отсутствии строки отвечать 404/403.

</details>
