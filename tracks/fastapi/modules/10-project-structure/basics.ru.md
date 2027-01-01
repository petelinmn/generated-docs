---
title: "10 · Структура приложения: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 10-project-structure
part: 2
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Структура приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [зависимости](../04-dependencies/basics.ru.md), [ошибки](../05-errors-and-middleware/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

`main.py` «Лавки чая» разросся: адреса, правила склада, ключ платёжной системы — всё вместе. К концу модуля читатель умеет:

- делить приложение на части;
- читать настройки из окружения с проверкой;
- открывать и закрывать общие ресурсы.

## Модель: ресторан

Официант принимает заказ на языке гостя и приносит ответ, но не готовит. Повар знает рецепты и не знает, за каким столиком гость. Управляющий утром открывает зал, вечером закрывает. **Маршруты** — официанты, **правила предметной области** — кухня, **`lifespan`** — управляющий.

```mermaid
flowchart TB
  H[HTTP] --> R["routes.py: schemas, statuses"]
  R --> S["service.py: rules"]
  C["config.py: settings"] --> R
  A["app.py: create_app, lifespan, errors"] --> R
  A --> S
```

Стрелки идут в одну сторону: `service.py` ничего не импортирует из `routes.py`.

## Подготовка

```bash
python -m pip install fastapi httpx pydantic-settings
```

Все файлы лежат в папке `shop` с пустым `__init__.py`.

## Настройки

`shop/config.py`:

```python
from functools import lru_cache

from pydantic import Field, SecretStr
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="SHOP_", env_file=".env")

    payment_key: SecretStr  # no default: the application must not start without it
    max_items: int = Field(default=10, gt=0)
    debug: bool = False


@lru_cache
def get_settings() -> Settings:
    return Settings()
```

Класс читает `SHOP_PAYMENT_KEY`, `SHOP_MAX_ITEMS` и превращает строки в нужные типы. `SecretStr` не покажет значение в журнале. `lru_cache` создаёт настройки один раз.

## Правила

`shop/service.py`:

```python
from dataclasses import dataclass, field


class OutOfStock(Exception):
    pass


class UnknownTea(Exception):
    pass


@dataclass
class Shop:
    """The rules of the shop. Knows nothing about HTTP."""

    stock: dict[str, int] = field(default_factory=lambda: {"Sencha": 5, "Assam": 0})

    def order(self, tea: str, count: int) -> int:
        if tea not in self.stock:
            raise UnknownTea(tea)
        if self.stock[tea] < count:
            raise OutOfStock(tea)
        self.stock[tea] -= count
        return self.stock[tea]
```

## Маршруты

`shop/routes.py`:

```python
from typing import Annotated

from fastapi import APIRouter, Depends, HTTPException, Request
from pydantic import BaseModel, Field

from shop.config import Settings, get_settings
from shop.service import Shop

router = APIRouter(prefix="/orders", tags=["orders"])


def get_shop(request: Request) -> Shop:
    return request.state.shop


class OrderIn(BaseModel):
    tea: str
    count: int = Field(gt=0)


@router.post("", status_code=201)
def place(
    order: OrderIn,
    shop: Annotated[Shop, Depends(get_shop)],
    settings: Annotated[Settings, Depends(get_settings)],
) -> dict[str, int]:
    if order.count > settings.max_items:
        raise HTTPException(422, f"at most {settings.max_items} packs")
    return {"left": shop.order(order.tea, order.count)}
```

## Сборка

`shop/app.py`:

```python
from contextlib import asynccontextmanager

from fastapi import FastAPI, Request
from fastapi.responses import JSONResponse

from shop import routes
from shop.config import get_settings
from shop.service import OutOfStock, Shop, UnknownTea


@asynccontextmanager
async def lifespan(app: FastAPI):
    get_settings()  # fail at the start, not at the first request
    print("open connections")
    yield {"shop": Shop()}
    print("close connections")


def create_app() -> FastAPI:
    app = FastAPI(title="Tea Stall", lifespan=lifespan)
    app.include_router(routes.router, prefix="/api")
    for error, status in ((OutOfStock, 409), (UnknownTea, 404)):
        app.add_exception_handler(error, answer_with(status))
    return app


def answer_with(status: int):
    def handler(request: Request, error: Exception):
        return JSONResponse({"error": type(error).__name__, "about": str(error)}, status)

    return handler
```

`calls.py`:

```python
from fastapi.testclient import TestClient

from shop.app import create_app
from shop.config import get_settings

with TestClient(create_app()) as client:
    for tea, count in (("Sencha", 2), ("Assam", 1), ("Cola", 1), ("Sencha", 4)):
        response = client.post("/api/orders", json={"tea": tea, "count": count})
        print(tea, count, "→", response.status_code, response.json())
print(get_settings())
```

```bash
SHOP_PAYMENT_KEY=secret-42 SHOP_MAX_ITEMS=3 python calls.py
```

```text
open connections
Sencha 2 → 201 {'left': 3}
Assam 1 → 409 {'error': 'OutOfStock', 'about': 'Assam'}
Cola 1 → 404 {'error': 'UnknownTea', 'about': 'Cola'}
Sencha 4 → 422 {'detail': 'at most 3 packs'}
close connections
payment_key=SecretStr('**********') max_items=3 debug=False
```

Без ключа приложение не запустится:

```bash
python calls.py 2>&1 | grep -A 3 "ValidationError:" | head -n 4
```

```text
pydantic_core._pydantic_core.ValidationError: 1 validation error for Settings
payment_key
  Field required [type=missing, input_value={}, input_type=dict]
    For further information visit https://errors.pydantic.dev/2.14/v/missing
```

Разбор:

- `include_router` соединил префиксы: `/api` + `/orders`.
- `lifespan` открыл ресурсы до первого запроса и закрыл после последнего. То, что он отдал через `yield`, доступно как `request.state`.
- `Shop` бросает `OutOfStock`, а в `409` её превращает одно место. Обработчику не нужны `try`.
- Предел `3` пришёл из окружения, код не менялся.
- В печати настроек вместо ключа — звёздочки.

Запуск сервера для фабрики: `uvicorn shop.app:create_app --factory`.

## Когда использовать

| Критерий | Один файл | По слоям (`routes/`, `services/`) | По возможностям (`orders/`, `teas/`) |
|---|---|---|---|
| начать | быстро | средне | средне |
| найти всё о заказах | легко, пока мало | в трёх папках | в одной |
| разделить между командами | нет | трудно | легко |

## Попробуйте сами

<details>
<summary>Перенесите `Shop()` в `shop/service.py` на уровень модуля. Чем это хуже?</summary>


Объект создастся при импорте, один на все тесты и приложения: остатки одного теста увидит другой.


</details>

<details>
<summary>Передайте `SHOP_MAX_ITEMS=many`. Когда появится ошибка?</summary>


При запуске, с именем поля, — а не при первом заказе.


</details>

## Ошибки новичка

- ❌ `os.getenv` по всему коду → ✅ один класс настроек.
- ❌ `HTTPException` в правилах → ✅ свои исключения.
- ❌ Подключение к базе при импорте → ✅ `lifespan`.

## Итоги

- Каждый файл отвечает за одно.
- Правила проверяются без HTTP.
- Ошибка настройки видна сразу.

**Дальше:** ответы, которые приходят частями, — [модуль 11](../11-websockets-and-streaming/overview.ru.md).

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)

## Источники

- [FastAPI: bigger applications](https://fastapi.tiangolo.com/tutorial/bigger-applications/)
- [FastAPI: settings](https://fastapi.tiangolo.com/advanced/settings/)
- [FastAPI: lifespan events](https://fastapi.tiangolo.com/advanced/events/)
