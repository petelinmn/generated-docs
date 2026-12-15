---
title: "Упражнения: аутентификация и авторизация"
lang: ru
track: identity
kind: module
doc: exercises
slug: 01-authn-vs-authz
part: 1
tags: [authentication, authorization, identity, factors, session, token, http-401-403]
status: draft
updated: 2026-12-15
---

# Упражнения: аутентификация и авторизация

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Коды ответов

Запустите демонстрацию на Python из базового уровня и объясните, чем отличаются коды для `/me` без токена и `/admin` с токеном Ada.

<details><summary>Подсказка</summary>

Первый случай — личность неизвестна, второй — известна.

</details>

<details><summary>Решение</summary>

`/me` без токена — `401` (нужен `WWW-Authenticate`), `/admin` с токеном Ada — `403`: Ada аутентифицирована, но не администратор.

</details>

## 2. Добавьте роль

В Python-сервере добавьте пользователя `eve` с ролью `auditor` и разрешите ему `/audit`, но не `/admin`. Какие коды вы ожидаете?

<details><summary>Подсказка</summary>

Условие 403 зависит от пути и роли.

</details>

<details><summary>Решение</summary>

```python
if self.path == "/audit" and user[1] not in ("auditor", "admin"):
    return self.reply(403, "not allowed")
```

`/audit` для `eve` — `200`, `/admin` для `eve` — `403`, без токена обе — `401`.

</details>

## 3. MFA или нет

Система просит пароль и код из SMS. Другая — пароль и ответ на секретный вопрос. Какая из них MFA и почему?

<details><summary>Подсказка</summary>

Определите категорию каждого фактора.

</details>

<details><summary>Решение</summary>

Первая: пароль — знание, SMS-код — владение телефоном, два разных фактора. Вторая: оба — знание, это один фактор. (SMS ограничен в NIST SP 800-63B-4: использование телефонной сети для внеполосной проверки ограничено.)

</details>

## 4. Анонимный принципал

Почему проверка `if (User != null)` в ASP.NET Core пропускает анонимов, и как её исправить?

<details><summary>Подсказка</summary>

Посмотрите вывод `/public` из продвинутого уровня.

</details>

<details><summary>Решение</summary>

У анонима есть пустой `ClaimsPrincipal`, `IsAuthenticated` ложно (`authenticated=False`). Проверяйте `User.Identity?.IsAuthenticated == true` или используйте `RequireAuthorization()`.

</details>
