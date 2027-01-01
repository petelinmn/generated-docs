---
title: "09 · Тестирование: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [fastapi, testing, pytest, test-client, async-testing]
versions: "FastAPI 0.170, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [зависимости](../04-dependencies/basics.ru.md), [pytest](../../../python/modules/12-testing-pytest/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Оформление заказа в «Лавке чая» проверяет вход, склад и отправляет письмо. Проверять это руками после каждой правки долго, а письма уходили бы настоящим людям. К концу модуля читатель умеет:

- вызывать API из теста без сервера;
- подменять пользователя и почту;
- проверять отказы.

## Модель: тренажёр пилота

В тренажёре настоящая приборная панель, но вместо неба — экран, а вместо двигателей — имитация. Пилот действует по-настоящему, никто не рискует. `TestClient` — кабина: маршруты, схемы и обработчики настоящие. Зависимости — разъёмы, к которым подключают имитацию.

```mermaid
flowchart LR
  T[test] --> C[TestClient]
  C --> A["routing → validation → handler"]
  A --> U["current_user (replaced)"]
  A --> M["mailer (replaced)"]
```

## Подготовка

```bash
python -m pip install fastapi httpx pytest
```

Приложение `main.py`:

```python
from typing import Annotated

from fastapi import Depends, FastAPI, HTTPException
from pydantic import BaseModel, Field

app = FastAPI()
STOCK = {"Sencha": 5, "Assam": 0}
LETTERS = []


def current_user() -> str:
    raise HTTPException(401, "log in first")  # the real one checks a token


def mailer():
    def send(to, text):
        raise RuntimeError("a real letter would leave here")

    return send


class OrderIn(BaseModel):
    tea: str
    count: int = Field(gt=0, le=10)


@app.post("/orders", status_code=201)
def place(order: OrderIn, user: Annotated[str, Depends(current_user)], send: Annotated[object, Depends(mailer)]):
    if STOCK.get(order.tea, 0) < order.count:
        raise HTTPException(409, "not enough in stock")
    STOCK[order.tea] -= order.count
    send(user, f"{order.tea} x {order.count}")
    return {"tea": order.tea, "count": order.count, "left": STOCK[order.tea]}
```

Настоящие `current_user` и `mailer` здесь нарочно падают: если тест забудет их подменить, это будет видно.

## Тесты

Файл `test_orders.py`:

```python
import pytest
from fastapi.testclient import TestClient

import main


@pytest.fixture
def letters():
    return []


@pytest.fixture
def client(letters, monkeypatch):
    monkeypatch.setattr(main, "STOCK", {"Sencha": 5, "Assam": 0})  # fresh data for every test
    main.app.dependency_overrides[main.current_user] = lambda: "anna@example.com"
    main.app.dependency_overrides[main.mailer] = lambda: lambda to, text: letters.append((to, text))
    with TestClient(main.app) as client:
        yield client
    main.app.dependency_overrides.clear()


def test_order_reduces_the_stock_and_sends_a_letter(client, letters):
    response = client.post("/orders", json={"tea": "Sencha", "count": 2})
    assert response.status_code == 201
    assert response.json() == {"tea": "Sencha", "count": 2, "left": 3}
    assert letters == [("anna@example.com", "Sencha x 2")]


@pytest.mark.parametrize(("tea", "count", "status"), [
    ("Assam", 1, 409),    # sold out
    ("Sencha", 6, 409),   # more than there is
    ("Sencha", 0, 422),   # breaks the schema
    ("Sencha", 11, 422),
])
def test_refusals_change_nothing(client, letters, tea, count, status):
    assert client.post("/orders", json={"tea": tea, "count": count}).status_code == status
    assert main.STOCK == {"Sencha": 5, "Assam": 0}
    assert letters == []


def test_login_is_required(client):
    del main.app.dependency_overrides[main.current_user]
    assert client.post("/orders", json={"tea": "Sencha", "count": 1}).status_code == 401
```

```bash
python -m pytest -q
```

```text
......                                                                   [100%]
6 passed in 0.73s
```

Разбор:

- **`dependency_overrides`** — словарь «настоящая зависимость → замена». Приложение не меняется и о тесте не знает.
- Фикстура готовит чистый склад и убирает замены после теста: иначе следующий тест унаследовал бы их.
- `with TestClient(...)` запускает `lifespan`. Без `with` подключения, созданные при старте, не появятся.
- Проверены **отказы**: нет товара, слишком много, неверные данные. И каждый раз — что склад и письма не тронуты. `422` вернула схема, обработчик не вызывался.
- Последний тест снимает замену и убеждается, что вход обязателен.

## Когда использовать

| Критерий | `TestClient` | `httpx.AsyncClient` | Запущенный сервер |
|---|---|---|---|
| скорость | высокая | высокая | низкая |
| асинхронные фикстуры | нет | да | — |
| проверяет настройку сервера | нет | нет | да |

## Попробуйте сами

<details>
<summary>Уберите подмену `mailer`. Что произойдёт?</summary>


`TestClient` пробросит `RuntimeError` прямо в тест: так удобнее искать причину. Чтобы получить ответ `500`, создают клиент с `raise_server_exceptions=False`.


</details>

<details>
<summary>Уберите `dependency_overrides.clear()`. Когда это сломает тесты?</summary>


Когда другой файл рассчитывает на настоящую зависимость. Ошибка появится только при определённом порядке.


</details>

## Ошибки новичка

- ❌ Проверять только `200` → ✅ тело, состояние и побочные действия.
- ❌ Подменять функции внутри обработчика → ✅ вынести в зависимость.
- ❌ Настоящая почта и сеть в тестах → ✅ замена.

## Итоги

- Весь путь запроса проверяется в памяти.
- Внешнее подключено через зависимости и поэтому заменяемо.
- Отказ проверяют вместе с отсутствием последствий.

**Дальше:** как разложить растущее приложение по файлам — [модуль 10](../10-project-structure/overview.ru.md).

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [База данных](../07-database/overview.ru.md)
- [Продвинутое тестирование в Python](../../../python/modules/13-testing-advanced/overview.ru.md)
- [Тестирование в Django](../../../django/modules/08-testing/overview.ru.md)

## Источники

- [FastAPI: testing](https://fastapi.tiangolo.com/tutorial/testing/)
- [FastAPI: testing dependencies](https://fastapi.tiangolo.com/advanced/testing-dependencies/)
