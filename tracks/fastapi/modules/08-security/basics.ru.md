---
title: "08 · Аутентификация и авторизация: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 08-security
part: 2
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Аутентификация и авторизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [зависимости](../04-dependencies/basics.ru.md), [ошибки](../05-errors-and-middleware/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Менять каталог «Лавки чая» пока может кто угодно. К концу модуля читатель умеет:

- хранить пароли так, чтобы утечка базы их не раскрыла;
- выдавать и проверять токен;
- получать текущего пользователя одной зависимостью.

## Модель: гардероб с подписанными номерками

На входе показывают паспорт один раз и получают **номерок** с именем, сроком и печатью. Дальше предъявляют только номерок: охранник сверяет печать и срок, не заглядывая в картотеку. Прочесть номерок может любой, подделать печать — нет. Так устроен **JWT** (JSON Web Token).

```mermaid
sequenceDiagram
  participant C as client
  participant A as FastAPI
  C->>A: POST /token (name, password)
  A->>A: verify the hash
  A-->>C: signed token, 15 minutes
  C->>A: GET /me, Authorization: Bearer token
  A->>A: check the signature and exp
  A-->>C: 200
```

**Аутентификация** отвечает, кто пришёл; **авторизация** — что ему можно.

## Подготовка

```bash
python -m pip install fastapi httpx pyjwt "pwdlib[argon2]" python-multipart
```

## Пароли и токены

Файл `auth.py`:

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

- **Хеш пароля** нельзя превратить обратно. `pwdlib` использует Argon2: он намеренно медленный и требует памяти, поэтому перебор дорог. Соль внутри хеша делает одинаковые пароли разными.
- Для неизвестного имени тоже проверяется хеш. Иначе по времени ответа видно, какие имена существуют.
- `sub` — о ком токен, `exp` — до какого момента действует.

## Вход и защищённый адрес

Файл `main.py`:

```python
from typing import Annotated

from fastapi import Depends, FastAPI, HTTPException
from fastapi.security import OAuth2PasswordRequestForm

from auth import User, check_password, make_token

app = FastAPI()


@app.post("/token")
def login(form: Annotated[OAuth2PasswordRequestForm, Depends()]):
    if not check_password(form.username, form.password):
        raise HTTPException(401, "wrong name or password", {"WWW-Authenticate": "Bearer"})
    return {"access_token": make_token(form.username), "token_type": "bearer"}


@app.get("/me")
def me(user: User):
    return {"user": user}
```

Файл `calls.py`:

```python
from datetime import timedelta

import jwt
from fastapi.testclient import TestClient

from auth import USERS, make_token
from main import app

client = TestClient(app)
print(USERS["anna"]["hash"][:40], "...")

print(client.get("/me").status_code, client.get("/me").json())
print(client.post("/token", data={"username": "anna", "password": "black-tea"}).status_code)
token = client.post("/token", data={"username": "anna", "password": "green-tea"}).json()["access_token"]


def ask(title, token):
    response = client.get("/me", headers={"Authorization": f"Bearer {token}"})
    print(f"{title}: {response.status_code} {response.json()}")


ask("our token", token)
ask("expired", make_token("anna", timedelta(seconds=-1)))
ask("another key", jwt.encode({"sub": "anna", "exp": 9999999999}, "x" * 32, algorithm="HS256"))
ask("no signature", jwt.encode({"sub": "anna", "exp": 9999999999}, None, algorithm="none"))
print("anyone can read it:", list(jwt.decode(token, options={"verify_signature": False})))
```

```bash
python calls.py
```

```text
$argon2id$v=19$m=65536,t=3,p=4$ztRA2q4w3 ...
401 {'detail': 'Not authenticated'}
401
our token: 200 {'user': 'anna'}
expired: 401 {'detail': 'ExpiredSignatureError'}
another key: 401 {'detail': 'InvalidSignatureError'}
no signature: 401 {'detail': 'InvalidAlgorithmError'}
anyone can read it: ['sub', 'exp']
```

Разбор:

- Без токена — `401`: его вернула сама схема `OAuth2PasswordBearer`. Она же добавляет кнопку Authorize в `/docs`.
- Просроченный, подписанный чужим ключом и неподписанный токены отвергнуты. Последнее работает благодаря списку `algorithms=[...]`.
- Содержимое токена читается **без ключа**. Паролей и личных данных в нём быть не должно.

## Когда использовать

| Критерий | JWT | Сессия в cookie | API-ключ |
|---|---|---|---|
| проверка без базы | да | нет | нет |
| отзыв сразу | трудно | легко | легко |
| угроза CSRF | нет в заголовке | есть | нет |

## Попробуйте сами

<details>
<summary>Измените один символ в середине токена. Что вернёт `/me`?</summary>


`401`: подпись не сойдётся с содержимым.


</details>

<details>
<summary>Удалите `anna` из `USERS` после входа. Сработает ли токен?</summary>


Нет: код сверяет имя со списком. Без этой проверки токен действовал бы до конца срока.


</details>

## Ошибки новичка

- ❌ `sha256(password)` → ✅ Argon2 через библиотеку.
- ❌ Ключ в репозитории → ✅ переменная окружения.
- ❌ Разные ответы «нет такого имени» и «неверный пароль» → ✅ один общий.

## Итоги

- Пароль проверяют один раз, дальше работает токен.
- Подпись защищает от подделки, но не от чтения.
- Проверка живёт в одной зависимости.

**Дальше:** как проверять всё это автоматически — [модуль 09](../09-testing/overview.ru.md).

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Аутентификация и права в Django](../../../django/modules/06-auth-and-permissions/overview.ru.md)
- [Безопасность API](../../../application-security/modules/11-api-security/overview.ru.md)
- [Identity и доступ](../../../identity/overview.ru.md)

## Источники

- [FastAPI: OAuth2 with JWT](https://fastapi.tiangolo.com/tutorial/security/oauth2-jwt/)
- [PyJWT: usage](https://pyjwt.readthedocs.io/en/stable/usage.html)
