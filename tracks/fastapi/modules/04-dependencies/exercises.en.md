---
title: "Exercises: 04 · Dependency injection"
lang: en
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

# Exercises: 04 · Dependency injection

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Catalogue filters

**Task:** move the `q` and `max_price` filters into a dependency.

<details>
<summary>Hint</summary>


A dependency's parameters are read from the query string.


</details>

<details>
<summary>Solution</summary>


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

## 2. A role check

**Task:** a `require(*roles)` factory answering 403 to others.

<details>
<summary>Hint</summary>


A function returns a dependency function.


</details>

<details>
<summary>Solution</summary>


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

The role header here is for teaching: a real role is taken from a verified token or a session.


</details>

## 3. Timing

**Task:** a dependency recording how long processing took.

<details>
<summary>Hint</summary>


`yield` and `time.perf_counter`.


</details>

<details>
<summary>Solution</summary>


```python
def timing():
    start = time.perf_counter()
    try:
        yield
    finally:
        log.info("took %.3f s", time.perf_counter() - start)
```

It is attached with `dependencies=[Depends(timing, scope="function")]` so that sending the response is not counted.


</details>
