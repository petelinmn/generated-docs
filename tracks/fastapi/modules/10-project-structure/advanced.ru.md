---
title: "10 · Структура приложения: продвинутая теория"
lang: ru
track: fastapi
kind: module
doc: advanced
slug: 10-project-structure
part: 2
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Структура приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Что дают слои

Правила склада проверяются без клиента, приложения и подмен:

```python
import pytest

from shop.service import OutOfStock, Shop


def test_order_needs_enough_stock():
    shop = Shop(stock={"Sencha": 1})
    assert shop.order("Sencha", 1) == 0
    with pytest.raises(OutOfStock):
        shop.order("Sencha", 1)
```

```bash
python -m pytest -q
```

```text
.                                                                        [100%]
1 passed in 0.11s
```

| Слой | Знает | Не знает |
|---|---|---|
| маршруты | схемы, статусы, права | SQL |
| правила | предметную область | HTTP, FastAPI |
| хранение | SQL, таблицы | правила |

Слой оправдан, если в нём есть решения. Функция `get_tea(id)`, которая лишь вызывает `session.get`, — лишний переход.

## Папка на возможность

```text
shop/
├── app.py            create_app, lifespan, error handlers
├── config.py
├── orders/
│   ├── routes.py     router
│   ├── schemas.py    OrderIn, OrderOut
│   ├── service.py    rules
│   └── models.py     tables
└── catalog/
    └── ...
```

Соседняя возможность обращается к `orders.service`, а не к таблицам `orders.models`. Тогда хранение можно менять, не ломая соседей.

## Общий ресурс как зависимость

Вместо `request.state` общий ресурс можно объявить зависимостью с `scope="lifespan"`:

```python
from collections.abc import Iterator
from typing import Annotated

from fastapi import Depends, FastAPI
from fastapi.testclient import TestClient


def open_pool() -> Iterator[dict]:
    print("open the pool")
    yield {"queries": 0}
    print("close the pool")


Pool = Annotated[dict, Depends(open_pool, scope="lifespan")]
app = FastAPI()


@app.get("/teas")
def teas(pool: Pool):
    pool["queries"] += 1
    return pool["queries"]


with TestClient(app) as client:
    print([client.get("/teas").json() for _ in range(3)])
```

```text
open the pool
[1, 2, 3]
close the pool
```

Она выполняется один раз при запуске, а код после `yield` — при остановке. Преимущество: в тестах такой ресурс подменяется через `dependency_overrides`, как любой другой.

## Версии и общие правила

Маршрутизаторы вкладываются друг в друга, а один и тот же подключается несколько раз:

```python
from fastapi import APIRouter, Depends, FastAPI, Header, HTTPException
from fastapi.testclient import TestClient


def staff_only(x_role: str = Header("guest")):
    if x_role != "staff":
        raise HTTPException(403, "for staff")


teas = APIRouter(prefix="/teas", tags=["teas"])


@teas.get("")
def list_teas():
    return ["Sencha"]


v1, v2 = APIRouter(prefix="/v1", deprecated=True), APIRouter(prefix="/v2")


@v1.get("/price")
def old_price():
    return {"price": 450}


@v2.get("/price")
def new_price():
    return {"price": {"amount": 450, "currency": "RUB"}}


v1.include_router(teas)
v2.include_router(teas)
v2.include_router(teas, prefix="/admin", dependencies=[Depends(staff_only)])

app = FastAPI()
app.include_router(v1)
app.include_router(v2)

for path, operations in app.openapi()["paths"].items():
    print(path, "(deprecated)" if operations["get"].get("deprecated") else "")
client = TestClient(app)
print(client.get("/v2/admin/teas").status_code, client.get("/v2/admin/teas", headers={"x-role": "staff"}).json())
```

```text
/v1/price (deprecated)
/v1/teas (deprecated)
/v2/price 
/v2/teas 
/v2/admin/teas 
403 ['Sencha']
```

- Старая версия помечена устаревшей, это видно в `/docs`.
- Проверка роли стоит на всей группе `/admin`: новый адрес в ней защищён сразу.
- Новую версию заводят только для несовместимых изменений: добавить необязательное поле можно и в старой.

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)

## Источники

- [FastAPI: APIRouter reference](https://fastapi.tiangolo.com/reference/apirouter/)
- [Pydantic Settings](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
