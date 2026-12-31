---
title: "08 · Аутентификация и авторизация: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 08-security
part: 2
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Аутентификация и авторизация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Где хранить токен в браузере

| Место | Украдёт ли XSS | CSRF |
|---|---|---|
| `localStorage` | да | нет |
| cookie `HttpOnly; Secure; SameSite=Lax` | нет, но сценарий может слать запросы | нужна защита |
| память страницы | только пока открыта | нет |

Для своего сайта проще и надёжнее сессия в cookie. Проверку `Origin` или токен CSRF добавляют к изменяющим запросам.

## Внешний провайдер

Свой вход писать не обязательно. Провайдер (Keycloak, Entra ID, Auth0) подписывает токен закрытым ключом, а сервис проверяет открытым из JWKS:

| Проверка | Без неё |
|---|---|
| подпись, `RS256`/`ES256` | подделка |
| `iss` | токен чужого провайдера |
| `aud` | токен, выданный другому сервису |
| `exp`, `nbf` | просроченный токен |

`jwt.PyJWKClient(url)` загружает и кэширует ключи. Поток входа для браузера и телефона — authorization code с PKCE; password flow из учебника OAuth 2.1 исключает и годится только для своего простого входа.

> ⚠️ Проверить: работа с настоящим провайдером в модуле не запускалась.

## Справочник `fastapi.security`

| Класс | Откуда берёт |
|---|---|
| `OAuth2PasswordBearer` | заголовок `Authorization: Bearer` |
| `HTTPBearer`, `HTTPBasic` | то же и имя с паролем |
| `APIKeyHeader`, `APIKeyCookie`, `APIKeyQuery` | свой заголовок, cookie, параметр |
| `OpenIdConnect` | только описание в OpenAPI |

Эти классы **извлекают** данные и описывают их в документации; проверяет ваш код. `auto_error=False` возвращает `None` вместо ошибки.

## Подвохи

- `algorithms` из заголовка самого токена — классическая уязвимость: список задаёт сервер.
- Короткий ключ HS256 подбирают без обращения к серверу: нужно не меньше 32 случайных байт.
- Argon2 в `async def` останавливает цикл событий на десятки миллисекунд: вход объявляют через `def`.
- `HTTPBasic` сравнивают через `secrets.compare_digest` над байтами.
- API-ключ в адресе попадает в журналы прокси.
- Роль внутри JWT действует до его конца, даже если её отняли.
- Зависимость `dependencies=[Depends(...)]` на маршрутизаторе не действует на адреса, добавленные мимо него.

## Вопросы с собеседований

<details>
<summary>Чем `401` отличается от `403`?</summary>


Первый — личность не установлена, второй — прав недостаточно.


</details>

<details>
<summary>Зашифрован ли JWT?</summary>


Нет, только подписан; для шифрования есть JWE.


</details>

<details>
<summary>Как отозвать JWT?</summary>


Короткий срок, список отозванных `jti` или версия пользователя в базе.


</details>

<details>
<summary>Почему Argon2, а не SHA-256?</summary>


SHA-256 быстр: перебирают миллиарды в секунду.


</details>

<details>
<summary>Что такое атака `alg: none`?</summary>


Токен без подписи, который принимает сервер, доверяющий заголовку.


</details>

<details>
<summary>HS256 или RS256?</summary>


Один сервис — HS256; проверяют многие — RS256: им хватает открытого ключа.


</details>

<details>
<summary>Что такое BOLA?</summary>


Доступ к чужому объекту по номеру; лечится отбором по владельцу.


</details>

<details>
<summary>Зачем токен обновления?</summary>


Чтобы токен доступа жил минуты, а вход — недели, и его можно было отозвать.


</details>

<details>
<summary>Когда нужна защита от CSRF?</summary>


Когда браузер сам прикладывает cookie.


</details>

<details>
<summary>Как ограничить перебор?</summary>


Счётчики по имени и адресу, задержка, второй фактор.


</details>

## Чек-лист code review

- Каждый адрес либо защищён, либо явно публичен.
- Объекты выбираются по владельцу.
- Алгоритмы, `iss` и `aud` заданы сервером.
- Секреты не в коде и не в журналах.
- Ошибка входа не раскрывает, что именно неверно.

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Аутентификация и права в Django](../../../django/modules/06-auth-and-permissions/overview.ru.md)
- [Безопасность API](../../../application-security/modules/11-api-security/overview.ru.md)
- [Identity и доступ](../../../identity/overview.ru.md)

## Источники

- [FastAPI: security reference](https://fastapi.tiangolo.com/reference/security/)
- [RFC 8725: JWT best current practices](https://www.rfc-editor.org/rfc/rfc8725)
