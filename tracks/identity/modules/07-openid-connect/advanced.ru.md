---
title: "OpenID Connect: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
versions: "OpenID Connect Core 1.0, .NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14"
status: draft
updated: 2026-12-15
---

# OpenID Connect: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Идентификатор пользователя

Пара (`iss`, `sub`) уникальна и стабильна. Не используйте email, имя или телефон как ключ: они меняются, а у разных провайдеров совпадают у разных людей. При привязке внешней учётной записи к локальной храните именно (`iss`, `sub`).

## `nonce`: привязка токена к попытке

Приложение создаёт случайный `nonce`, сохраняет в сессии и отправляет в запросе входа; в ID-токене провайдер возвращает его, а приложение сверяет. Это не даёт использовать перехваченный токен из другого входа. Отличие от `state`: `state` связывает ответ с запросом (защита от CSRF), `nonce` связывает ID-токен с сессией клиента (защита от повтора).

## Что значат `acr`, `amr`, `auth_time`

Приложение, которому нужна сильная аутентификация, запрашивает `acr_values` или `max_age` и проверяет возвращённое: `amr` показывает способы (пароль, код, ключ), `auth_time` — когда пользователь входил. Проверено на модели: `max_age=300` отвергает токен с `auth_time` старше пяти минут.

## UserInfo и размер токена

Профильные данные можно получить на `userinfo`-эндпойнте с access-токеном вместо того, чтобы класть их в ID-токен. Так токен меньше, а данные свежее. Ответ `userinfo` должен содержать тот же `sub`, что и ID-токен: приложение сверяет.

## Выход

OIDC определяет выход по инициативе клиента (RP-Initiated Logout): приложение перенаправляет пользователя на `end_session_endpoint` провайдера. Локальную сессию приложения завершают отдельно: выход из провайдера не удаляет серверную сессию приложения автоматически ([сессии](../03-sessions-and-cookies/advanced.ru.md)).

## Что делать с ID-токеном дальше

ID-токен — одноразовое доказательство входа. После проверки приложение создаёт **свою** сессию (cookie) и не отправляет ID-токен в API как bearer-токен: у него другой получатель (`aud` = клиент).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [ASP.NET Core · аутентификация](../../../aspnet-core/modules/09-authentication/basics.ru.md).

## Источники

- [OpenID Connect Core 1.0, раздел 3.1.3.7 (проверка ID-токена)](https://openid.net/specs/openid-connect-core-1_0.html#IDTokenValidation)
- [OpenID Connect RP-Initiated Logout 1.0](https://openid.net/specs/openid-connect-rpinitiated-1_0.html)
