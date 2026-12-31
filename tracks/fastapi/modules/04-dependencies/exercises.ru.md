---
title: "Упражнения: 04 · Внедрение зависимостей"
lang: ru
track: fastapi
kind: module
doc: exercises
slug: 04-dependencies
part: 1
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 04 · Внедрение зависимостей

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Фильтры каталога

**Задача:** вынесите фильтры `q` и `max_price` в зависимость.

<details>
<summary>Подсказка</summary>


Параметры зависимости читаются из строки запроса.


</details>

<details>
<summary>Решение</summary>


```python
from typing import Annotated

from fastapi import Depends, FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


def filters(q: str | None = None, max_price: int | None = None):
    return q, max_price


@app.get("/products")
def products(found: Annotated[tuple, Depends(filters)]):
    q, max_price = found
    rows = [("sencha", 450), ("assam", 300), ("puer", 900)]
    return [n for n, p in rows if (q is None or q in n) and (max_price is None or p <= max_price)]


client = TestClient(app)
print(client.get("/products?max_price=500").json())
print(client.get("/products?q=er").json())
```

```text
['sencha', 'assam']
['puer']
```


</details>

## 2. Проверка роли

**Задача:** фабрика `require(*roles)`, отвечающая 403 чужим.

<details>
<summary>Подсказка</summary>


Функция возвращает функцию-зависимость.


</details>

<details>
<summary>Решение</summary>


```python
from typing import Annotated

from fastapi import Depends, FastAPI, Header, HTTPException
from fastapi.testclient import TestClient

app = FastAPI()


def role(x_role: Annotated[str, Header()] = "guest") -> str:
    return x_role


def require(*allowed: str):
    def check(current: Annotated[str, Depends(role)]):
        if current not in allowed:
            raise HTTPException(403, f"role {current} is not allowed")

    return check


@app.delete("/products/{pk}", dependencies=[Depends(require("admin"))])
def delete(pk: int):
    return {"deleted": pk}


client = TestClient(app)
print(client.delete("/products/1").json())
print(client.delete("/products/1", headers={"X-Role": "admin"}).json())
```

```text
{'detail': 'role guest is not allowed'}
{'deleted': 1}
```

Заголовок с ролью здесь учебный: настоящую роль берут из проверенного токена или сессии.


</details>

## 3. Замер времени

**Задача:** зависимость, записывающая длительность обработки.

<details>
<summary>Подсказка</summary>


`yield` и `time.perf_counter`.


</details>

<details>
<summary>Решение</summary>


```python
def timing():
    start = time.perf_counter()
    try:
        yield
    finally:
        log.info("took %.3f s", time.perf_counter() - start)
```

Подключают через `dependencies=[Depends(timing, scope="function")]`, чтобы не учитывать отправку ответа.


</details>
