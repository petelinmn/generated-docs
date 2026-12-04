---
title: "Аутентификация в FastAPI: production"
lang: ru
track: python
kind: recipe
doc: advanced
slug: fastapi-auth
part: 2
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-04
---

# Аутентификация в FastAPI: production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md) (модуль `auth_app.py` оттуда). Примеры запускались на Python 3.15.2, FastAPI 0.165, PyJWT 2.15.1.

## Роли

`roles_app.py`:

```python
from typing import Annotated

from fastapi import Depends, HTTPException

from auth_app import USERS, app, current_user


def require_role(role: str):
    def checker(user: Annotated[str, Depends(current_user)]) -> str:
        if role not in USERS[user]["roles"]:
            raise HTTPException(403, f"role '{role}' required")       # authenticated, but not allowed
        return user
    return checker


@app.get("/admin/stats")
def stats(user: Annotated[str, Depends(require_role("admin"))]) -> dict:
    return {"viewer": user, "visits": 42}


@app.get("/reports")
def reports(user: Annotated[str, Depends(require_role("auditor"))]) -> dict:
    return {"viewer": user}
```

```python
from fastapi.testclient import TestClient

from auth_app import create_access_token
from roles_app import app

client = TestClient(app)
headers = {"Authorization": f"Bearer {create_access_token('ann')}"}
print("admin route  :", client.get("/admin/stats", headers=headers).json())
print("auditor route:", client.get("/reports", headers=headers).status_code, "(authenticated, wrong role)")
print("no token     :", client.get("/reports").status_code)
```

```text
admin route  : {'viewer': 'ann', 'visits': 42}
auditor route: 403 (authenticated, wrong role)
no token     : 401
```

Зависимость-фабрика `require_role(...)` отделяет «кто вы» от «что вам можно»: аутентифицированный пользователь без нужной роли получает **403**, а не 401. Для тонких прав используют области (`scopes`) OAuth2 или проверку владения ресурсом.

## Утверждения и срок

```python
import jwt

key = "k" * 32
token = jwt.encode({"sub": "ann", "iss": "https://auth.example.org", "aud": "orders-api"}, key, algorithm="HS256")

try:
    jwt.decode(token, key, algorithms=["HS256"])                        # forgot the audience
except jwt.InvalidTokenError as e:
    print(type(e).__name__, "-", e)

try:
    jwt.decode(token, key, algorithms=["HS256"], audience="orders-api",
               issuer="https://auth.example.org", options={"require": ["exp"]})
except jwt.InvalidTokenError as e:
    print(type(e).__name__, "-", e)

try:
    jwt.decode(token, key, algorithms=["HS512"])
except jwt.InvalidTokenError as e:
    print(type(e).__name__, "-", e)
```

```text
InvalidAudienceError - Invalid audience
MissingRequiredClaimError - Token is missing the "exp" claim
InvalidAlgorithmError - The specified alg value is not allowed
```

- `exp` — срок жизни (PyJWT проверяет сам); `iat`, `nbf` — время выпуска и начала действия.
- `iss` — издатель, `aud` — для какого сервиса токен: без `audience=` токен для другой аудитории не пройдёт.
- `options={"require": ["exp"]}` требует обязательные поля: токен без срока отвергается.
- Алгоритм задаётся списком: токен с другим `alg` отвергается.
- Срок access-токена — минуты: утечка живёт недолго.

## Refresh-токены

`tokens.py`:

```python
import datetime as dt
import secrets

import jwt

SECRET = "refresh-demo-key-0123456789-0123456789"
ACTIVE_REFRESH: dict[str, str] = {}          # jti -> username (a store: a database or Redis in real life)


def issue_pair(username: str) -> dict[str, str]:
    now = dt.datetime.now(dt.UTC)
    access = jwt.encode({"sub": username, "typ": "access", "exp": now + dt.timedelta(minutes=5)}, SECRET, algorithm="HS256")
    jti = secrets.token_urlsafe(8)
    ACTIVE_REFRESH[jti] = username
    refresh = jwt.encode({"sub": username, "typ": "refresh", "jti": jti, "exp": now + dt.timedelta(days=7)}, SECRET, algorithm="HS256")
    return {"access": access, "refresh": refresh}


def rotate(refresh_token: str) -> dict[str, str]:
    claims = jwt.decode(refresh_token, SECRET, algorithms=["HS256"])
    if claims["typ"] != "refresh":
        raise PermissionError("not a refresh token")
    username = ACTIVE_REFRESH.pop(claims["jti"], None)   # one-time use: a replayed token is rejected
    if username is None:
        raise PermissionError("refresh token already used or revoked")
    return issue_pair(username)
```

```python
from tokens import ACTIVE_REFRESH, issue_pair, rotate

pair = issue_pair("ann")
new_pair = rotate(pair["refresh"])
print("rotated:", new_pair["refresh"] != pair["refresh"], "| active refresh tokens:", len(ACTIVE_REFRESH))
try:
    rotate(pair["refresh"])                        # the old token is replayed
except PermissionError as e:
    print("replay rejected:", e)
try:
    rotate(new_pair["access"])                     # an access token must not work as a refresh token
except PermissionError as e:
    print("wrong type rejected:", e)
```

```text
rotated: True | active refresh tokens: 1
replay rejected: refresh token already used or revoked
wrong type rejected: not a refresh token
```

Access-токен короткий, refresh — долгий и **одноразовый**: при обмене старый становится недействителен (ротация), повторное использование означает кражу. Тип (`typ`) различает токены: access нельзя подать как refresh. Хранилище `jti` в реальном сервисе — база или Redis, не словарь процесса.

## Защита от перебора

```python
from pwdlib import PasswordHash

password_hash = PasswordHash.recommended()
USERS = {"ann": password_hash.hash("s3cret")}
DUMMY = password_hash.hash("dummy-password")      # computed once at startup


def check(username: str, password: str) -> bool:
    stored = USERS.get(username, DUMMY)           # hash a dummy for unknown users: similar timing
    ok = password_hash.verify(password, stored)
    return ok and username in USERS


print(check("ann", "s3cret"), check("ann", "bad"), check("nobody", "dummy-password"))
```

```text
True False False
```

- Для неизвестного пользователя считайте хэш «пустышки», чтобы время ответа не выдавало, существует ли логин; ответ — один и тот же («неверный логин или пароль»).
- Ограничьте число попыток входа по IP и логину (rate limiting), задержка или блокировка после серии неудач.
- Параметры argon2 подбирают по времени проверки ~100–500 мс на вашем железе.

## Тесты

`test_auth.py`:

```python
import pytest
from fastapi.testclient import TestClient

from auth_app import create_access_token
from roles_app import app

client = TestClient(app)


def bearer(token: str) -> dict:
    return {"Authorization": f"Bearer {token}"}


def test_login_returns_a_token():
    response = client.post("/token", data={"username": "ann", "password": "s3cret"})
    assert response.status_code == 200
    assert client.get("/me", headers=bearer(response.json()["access_token"])).json() == {"user": "ann"}


@pytest.mark.parametrize("password", ["wrong", "S3CRET", "s3cre"])
def test_wrong_password_is_rejected(password):
    assert client.post("/token", data={"username": "ann", "password": password}).status_code == 401


def test_expired_token_is_rejected():
    assert client.get("/me", headers=bearer(create_access_token("ann", minutes=-1))).status_code == 401


def test_missing_role_gives_403_not_401():
    assert client.get("/reports", headers=bearer(create_access_token("ann"))).status_code == 403
```

```console
$ pytest -q
......                                                                   [100%]
6 passed
```

Тесты покрывают вход, неверные пароли (параметризация), просроченный токен и разницу между 401 и 403. Токены для тестов создают той же функцией, что и сервис (`create_access_token`), включая просроченные (`minutes=-1`).

## Лучшие практики

- Ключ — из окружения, не из кода; ротация ключей (`kid`).
- Короткий access, одноразовый refresh, HTTPS везде.
- Явные `algorithms`, `iss`, `aud`, обязательный `exp`.
- Один ответ на неверный логин и пароль; ограничение попыток.
- Журналируйте события входа (без паролей и токенов) — [логирование](../logging-setup/overview.ru.md).
- Не изобретайте протокол: для входа через внешних провайдеров используйте OAuth2/OIDC.

## Связанные материалы

- [Основы](basics.ru.md) · [Масштаб и грани](expert.ru.md)
- [Рецепт: управление конфигурацией](../config-management/overview.ru.md)
- [19 · Веб на FastAPI](../../modules/19-web-fastapi/overview.ru.md)

## Источники

- [FastAPI: OAuth2 scopes](https://fastapi.tiangolo.com/advanced/security/oauth2-scopes/)
- [PyJWT: Usage — registered claims, audience, issuer](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [RFC 6749: OAuth 2.0](https://www.rfc-editor.org/rfc/rfc6749)
- [RFC 9700: OAuth 2.0 Security Best Current Practice](https://www.rfc-editor.org/rfc/rfc9700)
- [OWASP: Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
- [OWASP: JSON Web Token Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/JSON_Web_Token_for_Java_Cheat_Sheet.html)
