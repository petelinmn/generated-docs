---
title: "Реализация на Python"
lang: ru
track: identity
kind: module
doc: overview
slug: 12-implementation-in-python
part: 3
levels: [1, 2, 3, 4]
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
versions: "Python 3.14, PyJWT 2.15, FastAPI 0.168, Authlib 1.9"
status: draft
updated: 2026-12-15
---

# Реализация на Python

🌐 **Русский** · [English](overview.en.md)

## Коротко

В Python проверку токенов делают библиотекой (PyJWT), а в веб-фреймворке выносят в зависимость, подключаемую к эндпойнтам (в FastAPI — `Depends`). Клиентскую часть OIDC (вход через провайдера, PKCE, `state`, `nonce`) берут у Authlib. Правила те же, что в любом языке: белый список алгоритмов, проверка `iss`, `aud`, `exp`, ключи из JWKS, 401 и 403 по смыслу.

## Ключевые идеи

- `jwt.decode` с `algorithms`, `audience`, `issuer`, обязательными утверждениями.
- Проверка — в зависимости, которую подключают ко всем защищённым эндпойнтам.
- Зависимость областей строится поверх зависимости аутентификации.
- 401 с `WWW-Authenticate: Bearer` — нет/неверен токен; 403 — нет прав.
- Ключи провайдера — `PyJWKClient` (JWKS, `kid`, кеш).
- Клиент OIDC — Authlib: метаданные, PKCE, `state`, `nonce`.
- `verify_signature=False` не для решений.

## Минимальный пример

```python
import jwt
try:
    jwt.decode(token, key, algorithms=["HS256"], audience="orders-api", issuer="https://id.example")
except jwt.PyJWTError as e:
    print(type(e).__name__)
```

```text
InvalidAudienceError
```

## Когда применять, а когда нет

- ✅ API на FastAPI/Starlette, защищённый токенами провайдера.
- ✅ Веб-приложение на Python с входом через OIDC-провайдера.
- ❌ Реализовывать подпись и разбор JWT вручную.
- ❌ Принимать токены без `audience` и `issuer`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | проверка JWT в PyJWT и зависимости FastAPI |
| [2. Продвинутая](advanced.ru.md) | коды 401/403, области, ключи JWKS |
| [3. Экспертная](expert.ru.md) | клиент OIDC на Authlib, ошибки, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- - Предыдущий модуль: [Реализация в .NET](../11-implementation-in-dotnet/overview.ru.md)
- - Теория: [Токены и JWT](../04-tokens-and-jwt/overview.ru.md), [OAuth 2.0](../06-oauth2/overview.ru.md), [OpenID Connect](../07-openid-connect/overview.ru.md)
- - Python: [Python](../../../python/overview.ru.md)
- - [Словарь трека](../../glossary.ru.md)
