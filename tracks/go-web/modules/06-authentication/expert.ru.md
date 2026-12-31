---
title: "06 · Аутентификация и безопасность: экспертная теория"
lang: ru
track: go-web
kind: module
doc: expert
slug: 06-authentication
part: 2
tags: [golang, authentication, sessions, jwt, cors, csrf, tls]
versions: "Go 1.27; golang-jwt 5.4; x/crypto 0.62"
status: draft
updated: 2026-12-31
---

# 06 · Аутентификация и безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Атаки на JWT

| Атака | Защита |
|---|---|
| `alg: none` | `WithValidMethods` |
| подмена RS256 на HS256 с открытым ключом вместо секрета | фиксированный алгоритм, проверка типа ключа |
| подбор слабого HMAC-секрета | случайный ключ не короче 32 байт |
| повтор украденного токена | короткий срок, TLS |
| токен для другого сервиса | проверка `aud` и `iss` |

## Ключи и отзыв

Несколько ключей различают заголовком `kid`; открытые ключи провайдера публикуются набором JWKS. Отзыв делают через короткий access-токен и отзываемый refresh-токен.

## Подвохи

- `jwt.Parse` без проверки ошибки и `Valid` — частая дыра: при ошибке claims могут быть заполнены.
- `==` для секретов даёт разное время сравнения; используют `subtle.ConstantTimeCompare` или сравнивают хэши.
- Отсутствующий пользователь отвечает быстрее, чем неверный пароль: время выдаёт имена. Сравнивают с фиктивным хэшем.
- Ограничения на число попыток входа нет нигде по умолчанию.
- Ключ `context` типа `string` может столкнуться с чужим; объявляют свой тип.

## Вопросы с собеседований

<details>
<summary>Аутентификация и авторизация?</summary>


Кто это и что ему можно.


</details>

<details>
<summary>Почему не SHA-256 для паролей?</summary>


Слишком быстрый.


</details>

<details>
<summary>Зашифрован ли JWT?</summary>


Обычно только подписан.


</details>

<details>
<summary>Как отозвать JWT?</summary>


Напрямую никак; короткий срок или список отозванных.


</details>

<details>
<summary>Что такое CSRF?</summary>


Запрос из чужой страницы с cookie пользователя.


</details>

<details>
<summary>Защищает ли CORS от CSRF?</summary>


Нет.


</details>

<details>
<summary>Зачем `HttpOnly`?</summary>


Скрипт не прочитает cookie.


</details>

<details>
<summary>Что такое фиксация сессии?</summary>


Навязывание жертве известного идентификатора; после входа выдают новый.


</details>

<details>
<summary>Зачем проверять `aud`?</summary>


Чтобы токен для другого сервиса не подошёл.


</details>

<details>
<summary>Как сравнивать секреты?</summary>


За постоянное время.


</details>

## Чек-лист code review

- Пароли хэшируются медленной функцией.
- Cookie с `HttpOnly`, `Secure`, `SameSite`.
- Алгоритм и claims JWT проверяются.
- Изменяющие запросы защищены от CSRF.
- Владение объектом проверяется.

## Связанные материалы

- [Валидация и ошибки](../05-validation-and-errors/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725.html)
- [crypto/subtle](https://pkg.go.dev/crypto/subtle)
- [OWASP: Session Management](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
