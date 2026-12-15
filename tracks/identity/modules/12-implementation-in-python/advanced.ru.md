---
title: "Реализация на Python: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
versions: "Python 3.14, PyJWT 2.15, FastAPI 0.168, Authlib 1.9"
status: draft
updated: 2026-12-15
---

# Реализация на Python: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Структура защиты

Чтобы не забыть защиту, подключайте зависимость на уровне роутера, а не отдельных функций:

```python
from fastapi import APIRouter
orders = APIRouter(prefix="/orders", dependencies=[Depends(current_claims)])
```

Открытые маршруты выносят в отдельный роутер. Добавьте тест, который обходит все маршруты приложения и проверяет, что без токена защищённые отвечают 401.

## Проверка принадлежности

Область и роль — это «может ли вообще». Принадлежность объекта проверяют в запросе к данным (`WHERE id = :id AND owner = :sub`), а `sub` берут из проверенных утверждений ([модели авторизации](../05-authorization-models/advanced.ru.md)).

## Асинхронность и блокировки

`PyJWKClient` делает синхронные сетевые запросы: в асинхронном приложении кешируйте набор ключей и обновляйте его вне горячего пути (при старте и по расписанию), либо выносите вызов в пул потоков.

## Сообщения об ошибках

Тип ошибки в ответе в примере — для обучения. В production клиенту отдают общий ответ 401, а причину (`ExpiredSignatureError` и др.) пишут в журнал: так вы не помогаете подбору.

## Тестирование

Токены для тестов выпускают тестовым ключом и проверяют сценарии: нет токена, истёк, чужой `aud`, неверная подпись, `alg=none`, нехватка области, граница `leeway`. Так в примере выше.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Провайдеры идентификации](../08-identity-providers/advanced.ru.md).

## Источники

- [PyJWT: Usage examples](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [FastAPI: Security](https://fastapi.tiangolo.com/tutorial/security/)
- [Authlib: OAuth clients](https://docs.authlib.org/en/latest/client/index.html)
- [RFC 7636: PKCE](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
