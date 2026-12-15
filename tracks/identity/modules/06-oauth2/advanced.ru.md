---
title: "OAuth 2.0: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 06-oauth2
part: 2
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
versions: "RFC 6749, RFC 6750, RFC 7636, RFC 9700, .NET 11, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth 2.0: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Выбор потока

| Ситуация | Поток |
|---|---|
| веб-приложение с сервером, SPA, мобильное, десктоп (есть пользователь) | код авторизации + PKCE |
| сервис вызывает сервис (нет пользователя) | client credentials |
| устройство без браузера (ТВ, консоль) | device authorization grant (RFC 8628) |
| Implicit, пароль владельца (ROPC) | не использовать (RFC 9700) |

RFC 9700 (Best Current Practice, 2025): PKCE для всех клиентов, где возможно, и обязательно для публичных; `redirect_uri` сверяется по точному совпадению строки; implicit — не использовать; ROPC — не использовать.

## Публичные и конфиденциальные клиенты

- **Конфиденциальный** клиент способен хранить секрет (серверное приложение): аутентифицируется на токен-эндпойнте.
- **Публичный** клиент (SPA, мобильное приложение) секрет хранить не может: полагается на PKCE и точный `redirect_uri`.

Секрет клиента в мобильном приложении или JavaScript публичным и становится: его извлекут.

## `state` и подделка запроса

`state` — случайное значение, которое клиент создаёт перед отправкой, привязывает к сессии и сверяет при возврате. Без него атакующий подсовывает жертве собственный `code`, и жертва «входит» в чужую учётную запись или привязывает чужой аккаунт (CSRF на `redirect_uri`). В модели проверка — `q["state"][0] == state`.

## Обновление токенов

Refresh-токен получают при согласии пользователя; он обменивается на новый access-токен. Для публичных клиентов RFC 9700 требует либо привязки токена к отправителю, либо ротации refresh-токенов с обнаружением повторного использования ([токены](../04-tokens-and-jwt/advanced.ru.md)).

## Что проверяет сервер ресурсов

1. Токен выдан доверенным сервером (`iss`, подпись или интроспекция).
2. Токен предназначен ему (`aud`).
3. Токен не просрочен (`exp`).
4. В токене есть нужная область (`scope`) для этой операции.
5. Принадлежность объекта субъекту проверяется отдельно ([модели авторизации](../05-authorization-models/advanced.ru.md)).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Безопасность приложений · безопасность API](../../../application-security/modules/11-api-security/advanced.ru.md).

## Источники

- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
- [RFC 8628: OAuth 2.0 Device Authorization Grant](https://www.rfc-editor.org/rfc/rfc8628)
- [RFC 7009: Token Revocation](https://www.rfc-editor.org/rfc/rfc7009), [RFC 7662: Token Introspection](https://www.rfc-editor.org/rfc/rfc7662)
