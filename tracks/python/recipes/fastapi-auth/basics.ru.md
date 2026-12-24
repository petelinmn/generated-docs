---
title: "Аутентификация в FastAPI: минимальное решение"
lang: ru
track: python
kind: recipe
doc: basics
slug: fastapi-auth
part: 2
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-24
---

# Аутентификация в FastAPI: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 19 · Веб на FastAPI](../../modules/19-web-fastapi/basics.ru.md), [библиотека pydantic](../../libraries/pydantic/overview.ru.md), [рецепт конфигурации](../config-management/overview.ru.md) · **Время:** ~40 мин.

## О чём этот рецепт

Открытый API доступен любому. Как только в нём появляются личные данные и административные действия, сервис должен знать, кто его вызывает (аутентификация) и что этому человеку разрешено (авторизация). Рецепт собирает минимальную защиту для FastAPI: пароли хранятся в виде хэшей, вход выдаёт подписанный токен JWT, защищённые маршруты проверяют токен, а доступ к административным маршрутам ограничен ролью.

К концу рецепта читатель умеет:

- безопасно хранить пароли и проверять их;
- выдавать и проверять токен JWT с ограниченным сроком жизни;
- защищать маршруты зависимостью FastAPI;
- различать ответы `401` (не аутентифицирован) и `403` (нет прав) и добавлять проверку ролей.

## Как устроена аутентификация по токену

Аналогия: пропуск на проходной. Охранник у входа сверяет паспорт и пароль один раз и выдаёт пропуск с подписью и сроком действия. Дальше в здании все предъявляют пропуск, а не паспорт: вахтёр проверяет подпись и срок, не обращаясь в отдел кадров. Подделать подпись нельзя, а когда срок истёк, пропуск недействителен.

```mermaid
sequenceDiagram
    participant C as Клиент
    participant S as Сервис
    C->>S: POST /token (логин, пароль)
    S->>S: проверить хэш пароля
    S-->>C: JWT (подпись + срок)
    C->>S: GET /me, Authorization: Bearer JWT
    S->>S: проверить подпись и срок
    S-->>C: 200 данные
    C->>S: GET /admin/reports (токен customer)
    S-->>C: 403 нет роли admin
```

Новые термины:

- **Аутентификация** — установление личности: «кто вы?».
- **Авторизация** — проверка прав: «что вам можно?».
- **Хэш пароля** — необратимый «отпечаток» пароля; сам пароль не хранится, а при входе сравнивают отпечатки.
- **JWT (JSON Web Token)** — токен из заголовка, содержимого и подписи; сервер проверяет подпись ключом и не обращается к базе.
- **Bearer-токен** — токен, передаваемый в заголовке `Authorization: Bearer <токен>`; кто предъявил, тот и владелец.
- **Роль** — именованный набор прав («admin», «customer»).

Примеры запускались на Python 3.15.2, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2 (argon2-cffi 25.1), python-multipart 0.0.34.

```console
uv add fastapi pyjwt "pwdlib[argon2]" python-multipart
```

## Задача

API должно знать, кто его вызывает, и закрывать часть эндпоинтов. Клиент входит по логину и паролю, получает **JWT** (JSON Web Token) и присылает его в заголовке `Authorization: Bearer <токен>`. Сервер проверяет подпись и срок, не обращаясь в базу.

## Хэш пароля

```python
from pwdlib import PasswordHash

password_hash = PasswordHash.recommended()
hashed = password_hash.hash("s3cret")
print(hashed.split("$")[1], "| length:", len(hashed) > 50)
print(password_hash.verify("s3cret", hashed), password_hash.verify("wrong", hashed))
print(password_hash.hash("s3cret") != hashed)         # a random salt: the same password hashes differently
```

```text
argon2id | length: True
True False
True
```

`PasswordHash.recommended()` — argon2id: намеренно медленный алгоритм со случайной солью (один и тот же пароль даёт разные хэши). Проверка — `verify(пароль, хэш)`. Хэш хранят в базе; пароль в открытом виде — никогда.

## Что такое JWT

```python
import jwt

key = "k" * 32
token = jwt.encode({"sub": "ann"}, key, algorithm="HS256")
header, payload, signature = token.split(".")
print(len(token.split(".")), "parts")
print(jwt.get_unverified_header(token))
print(jwt.decode(token, options={"verify_signature": False}))       # readable by anyone!
tampered = ".".join([header, jwt.utils.base64url_encode(b'{"sub":"admin"}').decode(), signature])
try:
    jwt.decode(tampered, key, algorithms=["HS256"])
except jwt.InvalidSignatureError as e:
    print("tampered:", type(e).__name__, "-", e)
```

```text
3 parts
{'alg': 'HS256', 'typ': 'JWT'}
{'sub': 'ann'}
tampered: InvalidSignatureError - Signature verification failed
```

JWT — три части (заголовок, нагрузка, подпись) через точку. Нагрузка лишь закодирована: **её читает любой**, поэтому пароли и персональные данные в токен не кладут. Подпись защищает от подделки: изменённая нагрузка не проходит проверку.

## Минимальное решение

`auth_app.py`:

```python
import datetime as dt
from typing import Annotated

import jwt
from fastapi import Depends, FastAPI, HTTPException
from fastapi.security import OAuth2PasswordBearer, OAuth2PasswordRequestForm
from pwdlib import PasswordHash

SECRET_KEY = "change-me-and-load-from-the-environment-0123456789"   # at least 32 bytes for HS256
ALGORITHM = "HS256"
ACCESS_MINUTES = 5

password_hash = PasswordHash.recommended()          # argon2id
USERS = {"ann": {"hash": password_hash.hash("s3cret"), "roles": ["admin"]}}

app = FastAPI()
oauth2_scheme = OAuth2PasswordBearer(tokenUrl="token")
UNAUTHORIZED = {"WWW-Authenticate": "Bearer"}


def create_access_token(username: str, minutes: int = ACCESS_MINUTES) -> str:
    claims = {"sub": username, "exp": dt.datetime.now(dt.UTC) + dt.timedelta(minutes=minutes)}
    return jwt.encode(claims, SECRET_KEY, algorithm=ALGORITHM)


@app.post("/token")
def login(form: Annotated[OAuth2PasswordRequestForm, Depends()]) -> dict:
    user = USERS.get(form.username)
    if user is None or not password_hash.verify(form.password, user["hash"]):
        raise HTTPException(401, "incorrect username or password", headers=UNAUTHORIZED)
    return {"access_token": create_access_token(form.username), "token_type": "bearer"}


def current_user(token: Annotated[str, Depends(oauth2_scheme)]) -> str:
    try:
        payload = jwt.decode(token, SECRET_KEY, algorithms=[ALGORITHM])   # always pin the algorithms
    except jwt.ExpiredSignatureError:
        raise HTTPException(401, "token expired", headers=UNAUTHORIZED)
    except jwt.InvalidTokenError:
        raise HTTPException(401, "invalid token", headers=UNAUTHORIZED)
    return payload["sub"]


@app.get("/me")
def me(user: Annotated[str, Depends(current_user)]) -> dict:
    return {"user": user}
```

- `OAuth2PasswordBearer(tokenUrl="token")` достаёт токен из заголовка; без него FastAPI сам отвечает 401.
- `/token` принимает форму (`username`, `password`), сверяет хэш и выдаёт токен с сроком `exp`.
- `current_user` — зависимость: проверяет подпись и срок (`algorithms=[...]` задан явно) и возвращает пользователя.
- На неверный пароль и плохой токен — 401 и заголовок `WWW-Authenticate: Bearer`.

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

```python
from fastapi.testclient import TestClient

from auth_app import app, create_access_token

client = TestClient(app)
expired = create_access_token("ann", minutes=-1)           # already expired
print(client.get("/me", headers={"Authorization": f"Bearer {expired}"}).json())
```

```text
{'detail': 'token expired'}
```

Документация `/docs` получает кнопку Authorize — схема безопасности попадает в OpenAPI:

```python
from auth_app import app

print(app.openapi()["components"]["securitySchemes"])
```

```text
{'OAuth2PasswordBearer': {'type': 'oauth2', 'flows': {'password': {'scopes': {}, 'tokenUrl': 'token'}}}}
```

## Ошибки новичка

- Хранить пароль открытым текстом или быстрым хэшем (MD5, SHA-256).
- Класть в токен секреты и персональные данные.
- Не задавать `algorithms=[...]` при `jwt.decode`.
- Ключ-секрет в коде и репозитории.
- Токены без срока жизни.
- Различать «нет такого пользователя» и «неверный пароль» в тексте ошибки: это помогает перебору логинов.

## Сценарий: административный отчёт только для роли admin

К приложению из раздела «Минимальное решение» добавляется второй пользователь с ролью `customer` и маршрут `/admin/reports`, доступный только роли `admin`. Проверка роли оформлена фабрикой зависимостей `require_role`: она возвращает зависимость, которая сначала берёт пользователя из токена (`current_user`), затем сверяет роли. Файл `shop_api.py` расширяет `auth_app.py`:

```python
from typing import Annotated

from fastapi import Depends, HTTPException

from auth_app import USERS, app, current_user, password_hash

USERS["bob"] = {"hash": password_hash.hash("pa55"), "roles": ["customer"]}


def require_role(role: str):
    """A dependency factory: the endpoint is open only to users with the given role."""
    def checker(username: Annotated[str, Depends(current_user)]) -> str:
        if role not in USERS[username]["roles"]:
            raise HTTPException(403, f"role '{role}' required")   # 403: known user, not allowed
        return username
    return checker


@app.get("/admin/reports")
def reports(user: Annotated[str, Depends(require_role("admin"))]) -> dict:
    return {"report": "revenue", "requested_by": user}
```

Проверка через `TestClient` (`run.py`):

```python
import warnings; warnings.simplefilter("ignore")
from fastapi.testclient import TestClient
from shop_api import app

client = TestClient(app)


def login(user: str, password: str) -> dict:
    token = client.post("/token", data={"username": user, "password": password}).json()["access_token"]
    return {"Authorization": f"Bearer {token}"}


print("anonymous:", client.get("/admin/reports").status_code)
print("customer :", client.get("/admin/reports", headers=login("bob", "pa55")).status_code,
      client.get("/admin/reports", headers=login("bob", "pa55")).json())
print("admin    :", client.get("/admin/reports", headers=login("ann", "s3cret")).json())
```

```text
anonymous: 401
customer : 403 {'detail': "role 'admin' required"}
admin    : {'report': 'revenue', 'requested_by': 'ann'}
```

### Разбор

- Аноним получил `401`: токена нет, зависимость `current_user` отказала раньше, чем началась проверка роли.
- Покупатель `bob` вошёл успешно, его токен верен, но роль `admin` отсутствует: ответ `403` с пояснением. Различие кодов существенно: `401` означает «не знаю, кто вы» (клиенту нужно войти), `403` — «знаю, но нельзя» (повторный вход не поможет).
- Администратор `ann` получила отчёт; имя пользователя пришло из токена, а не из параметров запроса, и подделать его нельзя без ключа.
- `require_role("admin")` — фабрика: один раз написанная проверка применяется к любому маршруту с любой ролью, а зависимость `checker` вложена в `current_user`, так что аутентификация всегда предшествует авторизации.
- Роли хранятся на сервере (`USERS[...]["roles"]`), а не в токене: изменение прав вступает в силу сразу, без перевыпуска токена. Положить роли в токен можно, но тогда они действуют до его истечения.

## Что остаётся за пределами минимального решения

Минимальное решение содержит ловушки, которые важно знать. Проверка показала: если пользователя удалили из базы, а его токен ещё действителен, `require_role` падает с `KeyError`, и клиент получает `500` вместо `401`. Зависимость `current_user` в реальном сервисе должна загружать пользователя из хранилища и отвечать `401`, если его нет. Другой частый вопрос — подделка алгоритма: токен с алгоритмом `none` (без подписи) отклонён с `401 invalid token`, потому что при декодировании явно задан `algorithms=[ALGORITHM]`. Этот параметр нельзя опускать: иначе библиотека доверится алгоритму из самого токена.

Сообщение о неверном входе одинаково для несуществующего пользователя и неверного пароля: `incorrect username or password` (проверено для обоих случаев). Разные тексты помогли бы перебирать имена пользователей. По той же причине вход нужно защищать от подбора паролей ограничением числа попыток: рецепт этого не делает, и для реального сервиса это обязательная часть.

Токен — это ключ к двери: кто его украл, тот и войдёт. Поэтому срок жизни токена делают коротким (минуты), токены передают только по HTTPS, секретный ключ подписи хранят в окружении ([рецепт конфигурации](../config-management/overview.ru.md)), а не в коде. Для долгих сессий применяют пару «короткий токен доступа + долгий токен обновления» и возможность отзыва — это уровень «Производство» рецепта. Для входа через внешних провайдеров (Google, корпоративный каталог) используют протоколы OAuth 2.0 и OpenID Connect ([трек identity](../../../identity/overview.ru.md)), а не собственную проверку паролей.

## Когда что использовать

| Ситуация | Решение | Почему |
|---|---|---|
| собственное API, один сервис, простые роли | JWT + пароли (этот рецепт) | без внешних зависимостей |
| вход через Google, корпоративный каталог | OAuth 2.0 / OpenID Connect ([identity](../../../identity/overview.ru.md)) | пароли хранит провайдер |
| много сервисов, единый вход | отдельный сервер идентификации (Keycloak) | одна точка управления |
| сессия в браузере с cookie | серверные сессии | отзыв сразу, проще для веба |
| межсервисные вызовы | токены сервисов, mTLS | нет пользователя с паролем |
| нужна мгновенная блокировка | сессии или список отзыва токенов | JWT действует до истечения |

Сравнение: в ASP.NET Core ту же роль играют `[Authorize(Roles = "admin")]` и JWT Bearer ([трек](../../../aspnet-core/overview.ru.md)); в FastAPI вместо атрибутов используются зависимости.

## Попробуйте сами

1. Удалите пользователя `bob` из `USERS`, но используйте его ещё действующий токен для `/admin/reports`. Какой код вернёт сервер?
2. Отправьте токен с алгоритмом `none`. Что произойдёт и почему?
3. Сравните тексты ответов на вход с несуществующим пользователем и с неверным паролем.
4. Какой код правильнее вернуть покупателю на `/admin/reports`: `401` или `403`?

<details>
<summary>Ответы</summary>

1. `500`: `USERS[username]` бросает `KeyError`, ошибка не обработана. Правильно — загружать пользователя в `current_user` и при отсутствии отвечать `401`.
2. `401 invalid token`: при `jwt.decode` явно задан список допустимых алгоритмов, токен с `none` отклоняется как недействительный.
3. Тексты одинаковы (`incorrect username or password`, код `401`): нельзя понять, существует ли пользователь.
4. `403`: пользователь известен и аутентифицирован, но прав у него нет. `401` означал бы, что ему надо войти.

</details>

## Итоги

- Пароли хранят как хэши argon2id; вход проверяет хэш, а токен выдаётся после проверки.
- JWT подписан, но не зашифрован: содержимое читается всеми, секретов в нём нет; срок `exp` обязателен.
- Защита маршрутов — зависимость FastAPI; при декодировании всегда задают список `algorithms`.
- `401` — не аутентифицирован, `403` — нет прав; роли проверяет фабрика зависимостей после аутентификации.
- Реальный сервис дополняют загрузкой пользователя из базы, ограничением попыток входа, HTTPS, коротким сроком токена и отзывом.

**Дальше:** [производственный уровень](advanced.ru.md) разбирает токены обновления, отзыв и хранение секретов.

## Связанные материалы

- [Production](advanced.ru.md)
- [Рецепт: управление конфигурацией](../config-management/overview.ru.md)

## Источники

- [FastAPI: Security — First Steps](https://fastapi.tiangolo.com/tutorial/security/first-steps/)
- [FastAPI: OAuth2 with Password (and hashing), Bearer with JWT tokens](https://fastapi.tiangolo.com/tutorial/security/oauth2-jwt/)
- [PyJWT: Usage Examples](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [RFC 7519: JSON Web Token](https://www.rfc-editor.org/rfc/rfc7519)
- [OWASP: Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
