---
title: "04 · Внедрение зависимостей: продвинутая теория"
lang: ru
track: fastapi
kind: module
doc: advanced
slug: 04-dependencies
part: 1
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Внедрение зависимостей: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Цепочки, кэш, классы и маршрутизатор

Зависимость может зависеть от других: получается дерево. Одинаковая зависимость в дереве вычисляется **один раз за запрос**.

```python
from typing import Annotated

from fastapi import APIRouter, Depends, FastAPI, Header, HTTPException
from fastapi.testclient import TestClient

app = FastAPI()
log: list[str] = []


def settings():
    log.append("settings")
    return {"currency": "RUB"}


def prices(config: Annotated[dict, Depends(settings)]):
    log.append("prices")
    return f"500 {config['currency']}"


def fresh(config: Annotated[dict, Depends(settings, use_cache=False)]):
    return config


class Limits:
    def __init__(self, limit: int = 3):
        self.limit = limit


def require_admin(x_token: Annotated[str, Header()] = ""):
    if x_token != "t-root":
        raise HTTPException(403, "admins only")


@app.get("/cached")
def cached(a: Annotated[str, Depends(prices)], b: Annotated[dict, Depends(settings)]):
    return a


@app.get("/uncached")
def uncached(a: Annotated[str, Depends(prices)], b: Annotated[dict, Depends(fresh)]):
    return a


@app.get("/limits")
def limits(value: Annotated[Limits, Depends()]):
    return value.limit


admin = APIRouter(prefix="/admin", dependencies=[Depends(require_admin)])


@admin.get("/stats")
def stats():
    return {"orders": 42}


app.include_router(admin)
client = TestClient(app)

for url in ("/cached", "/cached", "/uncached"):
    log.clear()
    client.get(url)
    print(url, log)
print(client.get("/limits?limit=9").json())
print(client.get("/admin/stats").status_code, client.get("/admin/stats", headers={"X-Token": "t-root"}).json())
```

```text
/cached ['settings', 'prices']
/cached ['settings', 'prices']
/uncached ['settings', 'prices', 'settings']
9
403 {'orders': 42}
```

- В `/cached` функция `settings` нужна дважды, но вызвана один раз; в следующем запросе — снова: кэш живёт один запрос.
- `use_cache=False` заставляет вычислить заново.
- `Depends()` без аргумента у параметра с типом-классом создаёт объект класса; параметры `__init__` берутся из запроса.
- `dependencies=[...]` у `APIRouter`, маршрута или всего `FastAPI` выполняет зависимости, результат которых не нужен: проверки прав.

## Фабрика зависимостей

Зависимость с настройкой — функция, возвращающая функцию: `Depends(require("admin"))`. Пример — в [упражнении 2](exercises.ru.md).

## Где держать долгоживущие объекты

Пул соединений или HTTP-клиент создают один раз на приложение в `lifespan`, а зависимость только выдаёт из него соединение на запрос.

## Связанные материалы

- [Модели и ответы](../03-pydantic-models/overview.ru.md)
- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)

## Источники

- [Classes as dependencies](https://fastapi.tiangolo.com/tutorial/dependencies/classes-as-dependencies/)
- [Sub-dependencies](https://fastapi.tiangolo.com/tutorial/dependencies/sub-dependencies/)
- [Lifespan events](https://fastapi.tiangolo.com/advanced/events/)
