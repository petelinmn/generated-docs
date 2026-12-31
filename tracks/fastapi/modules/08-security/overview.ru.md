---
title: "08 · Аутентификация и авторизация"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 08-security
part: 2
levels: [1, 2, 3, 4]
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Аутентификация и авторизация

🌐 **Русский** · [English](overview.en.md)

> Вход проверяет пароль и выдаёт подписанный токен. Зависимость проверяет токен при каждом запросе и возвращает пользователя, а право на конкретный объект проверяет ваш код.

## Коротко

Модуль строит вход с хешированием паролей и JWT, показывает, как отвергаются поддельные токены, разделяет права на scopes и защищает чужие заказы.

## Ключевые идеи

- Пароли хранят только медленным хешем с солью.
- JWT подписан, но не зашифрован: прочитает любой.
- Допустимые алгоритмы перечисляют явно.
- `401` — неизвестно, кто вы; `403` — известно, но нельзя.
- Короткий токен доступа плюс отзываемый токен обновления.

## Минимальный пример

```python
from datetime import UTC, datetime, timedelta
from typing import Annotated

import jwt
from fastapi import Depends, HTTPException
from fastapi.security import OAuth2PasswordBearer
from pwdlib import PasswordHash

SECRET = "only-for-experiments-0123456789abcdef"  # in a project: an environment variable
ALGORITHM = "HS256"

passwords = PasswordHash.recommended()
USERS = {"anna": {"hash": passwords.hash("green-tea"), "role": "seller"}}
DUMMY = passwords.hash("nobody has this password")

oauth2 = OAuth2PasswordBearer(tokenUrl="token")


def check_password(name: str, password: str) -> bool:
    user = USERS.get(name)
    # verify something even for an unknown name, so that the time is the same
    return passwords.verify(password, user["hash"] if user else DUMMY) and user is not None


def make_token(name: str, lives: timedelta = timedelta(minutes=15)) -> str:
    return jwt.encode({"sub": name, "exp": datetime.now(UTC) + lives}, SECRET, algorithm=ALGORITHM)


def current_user(token: Annotated[str, Depends(oauth2)]) -> str:
    try:
        claims = jwt.decode(token, SECRET, algorithms=[ALGORITHM], options={"require": ["exp", "sub"]})
    except jwt.InvalidTokenError as error:
        raise HTTPException(401, type(error).__name__, {"WWW-Authenticate": "Bearer"})
    if claims["sub"] not in USERS:
        raise HTTPException(401, "UnknownUser", {"WWW-Authenticate": "Bearer"})
    return claims["sub"]


User = Annotated[str, Depends(current_user)]
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| свой сайт в браузере | сессия в cookie `HttpOnly` |
| мобильное приложение, несколько сервисов | JWT |
| вход через компанию или соцсеть | внешний провайдер (OpenID Connect) |
| сервер обращается к серверу | API-ключ или OAuth2 client credentials |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пароли, вход, JWT, текущий пользователь |
| [2. Продвинутая теория](advanced.ru.md) | scopes, доступ к чужим объектам, обновление и отзыв токенов |
| [3. Экспертная теория](expert.ru.md) | cookie или заголовок, внешний провайдер, проверка подписи, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 08-security level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 08-security level 6` |

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Аутентификация и права в Django](../../../django/modules/06-auth-and-permissions/overview.ru.md)
- [Безопасность API](../../../application-security/modules/11-api-security/overview.ru.md)
- [Identity и доступ](../../../identity/overview.ru.md)
