---
title: "04 · Внедрение зависимостей: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 04-dependencies
part: 1
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Внедрение зависимостей: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-pydantic-models/basics.ru.md), [параметры запроса](../02-parameters-and-bodies/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

В API «Лавки чая» у многих маршрутов повторяется одно и то же: постраничный вывод, определение пользователя по токену, открытие и закрытие сессии базы. Копии такого кода расходятся: в одном маршруте забыли проверку, в другом не закрыли соединение. К концу модуля читатель умеет:

- вынести общий код в зависимость;
- выдавать ресурс и гарантированно освобождать его;
- подменить зависимость в тесте.

## Модель: заказ у поставщика

**Внедрение зависимостей** (dependency injection) — приём, при котором функция не создаёт нужный объект сама, а объявляет его в параметрах, и его передают снаружи. Повар не ходит за продуктами: продукты лежат на столе, когда он приходит.

В FastAPI поставщиком служит фреймворк. **Зависимость** — обычная функция; запись `Depends(функция)` просит вызвать её перед обработчиком и передать результат.

```mermaid
flowchart LR
  R["GET /orders?limit=10<br/>X-Token: t-anna"] --> P["paging(offset, limit)"]
  R --> U["current_user(x_token)"]
  P --> H["orders(user, page)"]
  U --> H
  U -. "401" .-> E["response, handler not called"]
```

## Общие параметры и пользователь

Файл `main.py`:

```python
from typing import Annotated

from fastapi import Depends, FastAPI, Header, HTTPException, Query

app = FastAPI()

PRODUCTS = [f"tea-{n}" for n in range(1, 8)]


def paging(offset: Annotated[int, Query(ge=0)] = 0, limit: Annotated[int, Query(ge=1, le=100)] = 3):
    return {"offset": offset, "limit": limit}


Paging = Annotated[dict, Depends(paging)]


def current_user(x_token: Annotated[str | None, Header()] = None) -> str:
    users = {"t-anna": "anna", "t-root": "root"}
    if x_token not in users:
        raise HTTPException(401, "unknown token")
    return users[x_token]


User = Annotated[str, Depends(current_user)]


@app.get("/products")
def products(page: Paging):
    return PRODUCTS[page["offset"]:page["offset"] + page["limit"]]


@app.get("/orders")
def orders(user: User, page: Paging):
    return {"user": user, **page}
```

Запросы, файл `calls.py`:

```python
from fastapi.testclient import TestClient

from main import app

client = TestClient(app)
print(client.get("/products").json())
print(client.get("/products?offset=5").json())
print(client.get("/products?limit=500").json()["detail"][0]["loc"])
response = client.get("/orders")
print(response.status_code, response.json())
print(client.get("/orders?limit=10", headers={"X-Token": "t-anna"}).json())
params = client.get("/openapi.json").json()["paths"]["/orders"]["get"]["parameters"]
print([p["name"] for p in params])
```

```bash
python calls.py
```

```text
['tea-1', 'tea-2', 'tea-3']
['tea-6', 'tea-7']
['query', 'limit']
401 {'detail': 'unknown token'}
{'user': 'anna', 'offset': 0, 'limit': 10}
['offset', 'limit', 'x-token']
```

Разбор:

- Параметры `paging` читаются из строки запроса так же, как параметры обработчика: с теми же проверками. `limit=500` дал ошибку в `query`.
- `Paging` и `User` — псевдонимы типа с зависимостью внутри. Их пишут один раз и используют в любом маршруте.
- Без токена `current_user` бросил `HTTPException`: обработчик `orders` не запускался.
- Параметры всех зависимостей видны в OpenAPI: `x-token`, `offset`, `limit`. Документация и клиенты узнают о них без дополнительных действий.

## Ресурсы: `yield`

Соединение с базой нужно не только выдать, но и вернуть. Зависимость с `yield` делится на две части: до `yield` — подготовка, после — уборка.

```python
from typing import Annotated

from fastapi import Depends, FastAPI, HTTPException
from fastapi.testclient import TestClient

app = FastAPI()
log: list[str] = []


class Session:
    def commit(self):
        log.append("commit")

    def rollback(self):
        log.append("rollback")

    def close(self):
        log.append("close")


def get_session():
    log.append("open")
    session = Session()
    try:
        yield session
        session.commit()
    except Exception:
        session.rollback()
        raise
    finally:
        session.close()


Db = Annotated[Session, Depends(get_session)]


@app.post("/orders/{quantity}")
def create(quantity: int, db: Db):
    log.append("handler")
    if quantity > 10:
        raise HTTPException(409, "not enough tea")
    return {"quantity": quantity}


client = TestClient(app)
for quantity in (2, 50):
    log.clear()
    print(client.post(f"/orders/{quantity}").status_code, log)
```

```text
200 ['open', 'handler', 'commit', 'close']
409 ['open', 'handler', 'rollback', 'close']
```

- При успехе прошло: `open`, обработчик, `commit`, `close`.
- При ошибке исключение из обработчика «всплыло» в точке `yield`: выполнились `rollback` и `close`.
- `raise` внутри `except` обязателен: проглоченное исключение приведёт к ошибке сервера вместо ожидаемого ответа.

Класс `Session` здесь учебный; с настоящей библиотекой форма зависимости та же.

## Подмена в тестах

Тесту не нужен настоящий токен или настоящая база:

```python
from fastapi.testclient import TestClient

from main import app, current_user

client = TestClient(app)
app.dependency_overrides[current_user] = lambda: "tester"
print(client.get("/orders").json())
app.dependency_overrides.clear()
print(client.get("/orders").status_code)
```

```text
{'user': 'tester', 'offset': 0, 'limit': 3}
401
```

Словарь `dependency_overrides` сопоставляет исходную функцию и замену. Маршруты не меняются. После теста словарь очищают, иначе подмена останется для следующих тестов.

## Когда использовать

**Зависимость подходит**, когда нескольким маршрутам нужны одни и те же данные запроса, проверка или ресурс, особенно если это придётся заменять в тестах.

**Не подходит:** для обычных вычислений (достаточно функции) и для действий над каждым запросом без результата для обработчика (это middleware из [модуля 05](../05-errors-and-middleware/overview.ru.md)).

| Способ переиспользования | Видит параметры запроса | Виден в OpenAPI | Подменяется в тестах |
|---|---|---|---|
| зависимость | да | да | `dependency_overrides` |
| вызов функции в обработчике | только переданные | нет | подменой имени |
| middleware | весь запрос | нет | пересборкой приложения |
| декоратор | сложно | нет | сложно |

## Попробуйте сами

<details>
<summary>Запросите `/orders` с неверным токеном и `limit=500`. Что вернётся?</summary>


401 `unknown token`, без упоминания `limit`. FastAPI разрешает зависимости по порядку параметров: `current_user` объявлена первой и бросает исключение, поэтому до ответа 422 дело не доходит.


</details>

<details>
<summary>Что выведет `yielddep`, если убрать `try` и оставить `yield session`, `session.close()`?</summary>


При ошибке `close` не выполнится: исключение прервёт функцию в точке `yield`. Уборку пишут в `finally`.


</details>

## Ошибки новичка

- ❌ `Depends(paging())` → ✅ `Depends(paging)`: передают саму функцию.
- ❌ Уборка без `finally` → ✅ `try` и `finally`.
- ❌ Глобальная сессия базы на всё приложение → ✅ сессия на запрос.
- ❌ Оставленная подмена после теста → ✅ `dependency_overrides.clear()`.

## Итоги

- `Depends` подставляет результат функции в обработчик.
- Параметры зависимости — часть контракта маршрута.
- `yield` даёт подготовку и уборку вокруг обработчика.
- Зависимости подменяются в тестах без изменения кода.

**Дальше:** зависимости бросают `HTTPException`, но у приложения есть и свои исключения, а клиенту нужен единый формат ошибок. Об этом [модуль 05](../05-errors-and-middleware/overview.ru.md).

## Связанные материалы

- [Модели и ответы](../03-pydantic-models/overview.ru.md)
- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)

## Источники

- [Dependencies](https://fastapi.tiangolo.com/tutorial/dependencies/)
- [Dependencies with yield](https://fastapi.tiangolo.com/tutorial/dependencies/dependencies-with-yield/)
- [Testing dependencies with overrides](https://fastapi.tiangolo.com/advanced/testing-dependencies/)
