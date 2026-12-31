---
title: "06 · Аутентификация и права: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 06-auth-and-permissions
part: 2
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Аутентификация и права: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Бэкенды

`AUTHENTICATION_BACKENDS` — список классов. `authenticate` пробует их по очереди; права складываются. Свой бэкенд даёт вход по почте или права на объекты; брошенный `PermissionDenied` прекращает проверку.

## Сессии и cookie

| Настройка | По умолчанию | Смысл |
|---|---|---|
| `SESSION_ENGINE` | база данных | где хранить |
| `SESSION_COOKIE_AGE` | 2 недели | срок |
| `SESSION_COOKIE_SECURE` | `False` | только по HTTPS; в production включают |
| `SESSION_COOKIE_HTTPONLY` | `True` | не видна JavaScript |
| `SESSION_COOKIE_SAMESITE` | `Lax` | ограничение межсайтовой отправки |
| `SESSION_EXPIRE_AT_BROWSER_CLOSE` | `False` | до закрытия браузера |

- `login` меняет ключ сессии: защита от фиксации сессии.
- Смена пароля завершает другие сессии пользователя; чтобы не выйти самому, вызывают `update_session_auth_hash`.
- Просроченные записи в базе чистит `clearsessions`.

## Защита входа

Django не ограничивает число попыток входа: это делают прокси, сторонняя библиотека или свой счётчик. `python manage.py check --deploy` напоминает о настройках безопасности.

## Подвохи

- `request.user` без входа — `AnonymousUser`, а не `None`; проверяют `is_authenticated`.
- `login()` не проверяет пароль: передавать можно только результат `authenticate`.
- Параметр `next` проверяют функцией `url_has_allowed_host_and_scheme`, иначе получается открытое перенаправление.
- `SECRET_KEY` подписывает сессии и токены сброса пароля; его смену проводят через `SECRET_KEY_FALLBACKS`.
- Число итераций хэша растёт с версиями Django; при входе хэш обновляется сам.

## Вопросы с собеседований

<details>
<summary>Аутентификация и авторизация?</summary>


Кто это и что ему можно.


</details>

<details>
<summary>Как хранятся пароли?</summary>


Солёный медленный хэш, по умолчанию PBKDF2.


</details>

<details>
<summary>Что лежит в cookie сессии?</summary>


Только ключ; данные на сервере.


</details>

<details>
<summary>Что такое IDOR?</summary>


Доступ к чужому объекту по идентификатору из-за отсутствия проверки владельца.


</details>

<details>
<summary>Почему право «не появилось» сразу?</summary>


Кэш на объекте пользователя.


</details>

<details>
<summary>Что делает `login`?</summary>


Записывает пользователя в сессию и меняет её ключ.


</details>

<details>
<summary>Когда задавать свою модель пользователя?</summary>


До первой миграции.


</details>

<details>
<summary>401, 403, 404?</summary>


Не опознан; опознан, но нельзя; скрываем существование.


</details>

<details>
<summary>Как завершить все сессии пользователя?</summary>


Сменить пароль или удалить записи сессий.


</details>

<details>
<summary>Зачем `HttpOnly`?</summary>


Чтобы скрипт при XSS не прочитал ключ сессии.


</details>

## Чек-лист code review

- Каждый view с объектом проверяет владельца или право.
- Изменения — только `POST` с CSRF.
- Пароли не логируются и не присваиваются напрямую.
- `next` проверяется.
- В production включены `Secure` cookie и HTTPS.

## Связанные материалы

- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md)

## Источники

- [Session security](https://docs.djangoproject.com/en/6.1/topics/http/sessions/#session-security)
- [Security in Django](https://docs.djangoproject.com/en/6.1/topics/security/)
- [Deployment checklist](https://docs.djangoproject.com/en/6.1/howto/deployment/checklist/)
