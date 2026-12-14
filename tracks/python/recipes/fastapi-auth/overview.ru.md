---
title: "Аутентификация в FastAPI"
lang: ru
track: python
kind: recipe
doc: overview
slug: fastapi-auth
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-11
---

# Аутентификация в FastAPI

🌐 **Русский** · [English](overview.en.md)

> Рецепт: как добавить в FastAPI вход по логину и паролю и защищённые эндпоинты на JWT — с хэшем пароля, ролями, сроком жизни и refresh-токенами.

## Коротко

Клиент отправляет логин и пароль на `/token`, сервер проверяет хэш пароля (argon2), выдаёт подписанный JWT, а защищённые эндпоинты через зависимость проверяют подпись и срок токена из заголовка `Authorization: Bearer …`. [FastAPI](../../modules/19-web-fastapi/overview.ru.md) даёт готовые `OAuth2PasswordBearer` и форму входа, а в документации `/docs` появляется кнопка авторизации.

## Ключевые идеи

- Пароль хранится только как хэш (argon2id), никогда не в открытом виде.
- JWT подписан, но не зашифрован: секретов в нём нет.
- Проверка токена — зависимость FastAPI: `Depends(current_user)`.
- `algorithms=[...]` задаётся явно; проверяются `exp`, `iss`, `aud`.
- 401 — не аутентифицирован, 403 — нет прав.
- Access-токен короткий, refresh — одноразовый, с хранилищем.
- Секретный ключ — из окружения ([конфигурация](../config-management/overview.ru.md)).

## Минимальный пример

```python
from fastapi.testclient import TestClient

from auth_app import app

client = TestClient(app)

print("no token      :", client.get("/me").status_code, client.get("/me").headers["www-authenticate"])
print("wrong password:", client.post("/token", data={"username": "ann", "password": "nope"}).status_code)

response = client.post("/token", data={"username": "ann", "password": "s3cret"})
print("login         :", response.status_code, sorted(response.json()))
token = response.json()["access_token"]

print("with token    :", client.get("/me", headers={"Authorization": f"Bearer {token}"}).json())
print("garbage token :", client.get("/me", headers={"Authorization": "Bearer junk"}).json())
```

```text
no token      : 401 Bearer
wrong password: 401
login         : 200 ['access_token', 'token_type']
with token    : {'user': 'ann'}
garbage token : {'detail': 'invalid token'}
```

## Когда применять и когда нет

| Ситуация | Выбор |
|---|---|
| Собственное API с входом по паролю | этот рецепт |
| Вход через Google/GitHub/корпоративный IdP | OAuth2/OIDC (Authlib), проверка токенов провайдера |
| Браузерное приложение на одном домене | сессионные cookie |
| Сервис-сервис | mTLS или токены клиента (client credentials) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вход по паролю, хэш `argon2`, выдача JWT, защищённый эндпоинт, коды ответов |
| [2. Продвинутая теория](advanced.ru.md) | роли, срок и проверка утверждений (`iss`, `aud`, `exp`), refresh-токены, защита от перебора, тесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [19 · Веб на FastAPI](../../modules/19-web-fastapi/overview.ru.md) · [Pydantic](../../libraries/pydantic/overview.ru.md)
- [Рецепт: управление конфигурацией](../config-management/overview.ru.md)
- [Рецепт: фоновые задачи](../background-tasks/overview.ru.md)
- Аналоги: [C#: JWT-аутентификация](../../../csharp/recipes/jwt-auth/overview.ru.md)
- Безопасность приложений: [Контроль доступа](../../../application-security/modules/05-access-control/overview.ru.md)
