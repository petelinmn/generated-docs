---
title: "OpenID Connect"
lang: ru
track: identity
kind: module
doc: overview
slug: 07-openid-connect
part: 2
levels: [1, 2, 3, 4]
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
versions: "OpenID Connect Core 1.0, .NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14"
status: draft
updated: 2026-12-15
---

# OpenID Connect

🌐 **Русский** · [English](overview.en.md)

## Коротко

OpenID Connect (OIDC) — слой идентификации поверх OAuth 2.0: приложение узнаёт, **кто** вошёл. Результат входа — подписанный ID-токен (JWT) с утверждениями о пользователе и о самом входе; дополнительные данные — на `userinfo`-эндпойнте. Провайдер описывает себя документом обнаружения `/.well-known/openid-configuration`. Приложение обязано проверить ID-токен: подпись, `iss`, `aud`, `exp` и `nonce`.

## Ключевые идеи

- OIDC = OAuth 2.0 + ID-токен: в запросе есть область `openid`, в ответе — `id_token`.
- ID-токен адресован **клиенту** (`aud` = его `client_id`) и говорит, кто и как вошёл; access-токен адресован API.
- Стабильный идентификатор пользователя — пара (`iss`, `sub`); email меняется и не является идентификатором.
- `nonce` привязывает токен к конкретной попытке входа и защищает от повторного предъявления.
- Документ обнаружения (`/.well-known/openid-configuration`) содержит адреса эндпойнтов и `jwks_uri`.
- Области `profile`, `email`, `address`, `phone` запрашивают группы стандартных утверждений.
- Прочитать утверждения ≠ проверить токен: валидация — обязанность приложения.

## Минимальный пример

```python
import hashlib, base64
d = hashlib.sha256(b"jHkWEdUXMU1BwAsC4vtUsZwnNvTIxEl0z9K3vx5KF0Y").digest()
print(base64.urlsafe_b64encode(d[:16]).rstrip(b"=").decode())
```

```text
77QmUPtjPfzWtF2AnpK9RQ
```

## Когда применять, а когда нет

- ✅ Вход через внешнего провайдера (корпоративный, социальный).
- ✅ Единый вход (SSO) между приложениями.
- ❌ Использовать access-токен как доказательство входа: для этого ID-токен.
- ❌ Идентифицировать пользователя по email, а не по (`iss`, `sub`).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | ID-токен, области и утверждения, `userinfo` |
| [2. Продвинутая](advanced.ru.md) | документ обнаружения и JWKS |
| [3. Экспертная](expert.ru.md) | проверка ID-токена, `nonce`, `at_hash`, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- - Предыдущий модуль: [OAuth 2.0](../06-oauth2/overview.ru.md)
- - Токены: [Токены и JWT](../04-tokens-and-jwt/overview.ru.md)
- - Сессии: [Сессии и cookie](../03-sessions-and-cookies/overview.ru.md)
- - В ASP.NET Core: [Аутентификация](../../../aspnet-core/modules/09-authentication/overview.ru.md)
- - [Словарь трека](../../glossary.ru.md)
