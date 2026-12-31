---
title: "Упражнения: 08 · Аутентификация и авторизация"
lang: ru
track: fastapi
kind: module
doc: exercises
slug: 08-security
part: 2
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Упражнения: 08 · Аутентификация и авторизация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Только для продавцов

**Задача:** сделайте зависимость `require_role("seller")`.

<details>
<summary>Подсказка</summary>


Функция, возвращающая функцию-зависимость.


</details>

<details>
<summary>Решение</summary>


```python
def require_role(role: str):
    def check(user: User) -> str:
        if USERS[user]["role"] != role:
            raise HTTPException(403, "not allowed")
        return user

    return check


@app.post("/teas", dependencies=[Depends(require_role("seller"))])
def create(): ...
```

Роль берётся из хранилища, а не из токена: отнятая роль перестаёт действовать сразу.


</details>

## 2. Ключ для сервера

**Задача:** партнёр обращается к API с ключом в заголовке `X-Api-Key`. В базе хранится только хеш.

<details>
<summary>Решение</summary>


```python
api_key = APIKeyHeader(name="X-Api-Key")


def partner(key: Annotated[str, Depends(api_key)]) -> str:
    name = PARTNERS.get(hashlib.sha256(key.encode()).hexdigest())
    if name is None:
        raise HTTPException(401, "unknown key")
    return name
```

Ключ создают `secrets.token_urlsafe(32)` и показывают один раз.


</details>

## 3. Выход отовсюду

**Задача:** кнопка «выйти на всех устройствах» должна отменять и выданные JWT.

<details>
<summary>Решение</summary>


В таблице пользователя хранят `token_version`, в токен кладут её как `ver`. При проверке сравнивают, кнопка увеличивает число и удаляет токены обновления. Цена — чтение пользователя при каждом запросе; его можно кэшировать на несколько секунд.


</details>
