---
title: "OAuth 2.0"
lang: ru
track: identity
kind: module
doc: overview
slug: 06-oauth2
part: 2
levels: [1, 2, 3, 4]
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
versions: "RFC 6749, RFC 6750, RFC 7636, RFC 9700, .NET 11, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth 2.0

🌐 **Русский** · [English](overview.en.md)

## Коротко

OAuth 2.0 (RFC 6749) — протокол **делегирования доступа**: приложение получает у сервера авторизации токен с ограниченными правами и вызывает API от имени пользователя, не зная его пароля. Основной поток для пользовательских приложений — код авторизации с PKCE; для межсервисных вызовов — client credentials. OAuth отвечает на вопрос «что разрешено приложению», а не «кто пользователь» (для этого — OpenID Connect).

## Ключевые идеи

- Четыре роли: владелец ресурса (пользователь), клиент (приложение), сервер авторизации (выдаёт токены), сервер ресурсов (API).
- Основной поток — код авторизации: браузер уходит на сервер авторизации, возвращается с одноразовым кодом, клиент обменивает код на токен.
- PKCE (RFC 7636) привязывает обмен кода к тому, кто начал поток: украденный код без `code_verifier` бесполезен.
- Client credentials — токен для самого приложения (без пользователя): межсервисные вызовы.
- Область (`scope`) ограничивает права токена; токен для API проверяют по `aud` и `scope`.
- `redirect_uri` сверяется с зарегистрированным строго по строке; `state` защищает от подделки запроса.
- Implicit и пароль владельца (ROPC) не используют: RFC 9700.

## Минимальный пример

```python
import base64, hashlib
v = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk"
print(base64.urlsafe_b64encode(hashlib.sha256(v.encode()).digest()).rstrip(b"=").decode())
```

```text
E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
```

## Когда применять, а когда нет

- ✅ Стороннее приложение вызывает API от имени пользователя.
- ✅ Один сервис вызывает другой от своего имени (client credentials).
- ✅ Единый вход через провайдера: поверх OAuth — [OpenID Connect](../07-openid-connect/overview.ru.md) (модуль 07).
- ❌ Использовать OAuth-токен доступа как доказательство личности пользователя.
- ❌ Передавать пароль пользователя клиенту (ROPC).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | роли, потоки, код авторизации с PKCE |
| [2. Продвинутая](advanced.ru.md) | client credentials, scope, обновление токенов |
| [3. Экспертная](expert.ru.md) | проверка `redirect_uri` и `state`, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- - Предыдущий модуль: [Авторизация: модели](../05-authorization-models/overview.ru.md)
- - Токены: [Токены и JWT](../04-tokens-and-jwt/overview.ru.md)
- - Следующий модуль: [OpenID Connect](../07-openid-connect/overview.ru.md)
- - Атаки: [Безопасность приложений · API](../../../application-security/modules/11-api-security/overview.ru.md)
- - Хэши: [Криптография · хэши](../../../cryptography/modules/02-hashes-and-mac/overview.ru.md)
- - [Словарь трека](../../glossary.ru.md)
