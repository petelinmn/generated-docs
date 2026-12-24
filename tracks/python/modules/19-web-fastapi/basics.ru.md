---
title: "Веб на FastAPI: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 19-web-fastapi
part: 3
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-24
---

# Веб на FastAPI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Аннотации типов](../09-type-hints/basics.ru.md), [06 · Исключения](../06-exceptions-and-context-managers/basics.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Магазин из сквозного примера трека — заказы — до сих пор жил внутри скриптов. Чтобы им пользовались другие программы (сайт, мобильное приложение, склад), нужен веб-сервис: процесс, который принимает запросы по сети и отвечает данными. Модуль показывает, как собрать такой сервис на FastAPI: описать маршруты, получить из запроса проверенные данные, вернуть ответ нужной формы и сообщить об ошибке понятным кодом.

Из прошлых модулей используются [аннотации типов](../09-type-hints/basics.ru.md): FastAPI читает их и сам преобразует и проверяет входные данные, — и [исключения](../06-exceptions-and-context-managers/basics.ru.md): ими сообщают об ошибках.

К концу модуля читатель умеет:

- объявлять маршруты для методов `GET` и `POST` с параметрами пути, запроса и тела;
- описывать формы входных и выходных данных моделями Pydantic;
- возвращать коды 201, 404, 409 и понимать, откуда берётся 422;
- открыть автоматическую документацию API и проверить сервис тестовым клиентом.

## Как устроен веб-сервис

Аналогия: окно выдачи заказов в отделе. Посетитель (клиент) подаёт заявку в стандартной форме. Сотрудник сверяет заполненные поля с бланком, отклоняет неправильные заявки сразу с указанием, что не так, а правильные обрабатывает и выдаёт результат на другом бланке. FastAPI играет роль сотрудника у окна: бланки — это типы и модели, проверка по ним выполняется автоматически, а вам остаётся написать только саму обработку.

```mermaid
sequenceDiagram
    participant C as Клиент
    participant S as Сервер (Uvicorn)
    participant F as FastAPI
    participant H as Ваша функция
    C->>S: POST /orders (JSON)
    S->>F: запрос ASGI
    F->>F: найти маршрут, проверить данные по типам
    alt данные неверны
        F-->>C: 422 со списком ошибок
    else данные верны
        F->>H: create_order(order)
        H-->>F: модель OrderOut
        F-->>C: 201 + JSON
    end
```

Новые термины:

- **HTTP-метод** — вид действия: `GET` читает, `POST` создаёт или запускает действие, `PUT`/`PATCH` изменяют, `DELETE` удаляет.
- **Маршрут (route)** — связка «метод + путь» с функцией-обработчиком.
- **JSON** — текстовый формат обмена данными; в Python ему соответствуют словари, списки, строки и числа ([модуль о файлах](../11-files-and-io/basics.ru.md) показывает работу с ним).
- **ASGI** — стандарт взаимодействия между сервером и асинхронным приложением; сервер (Uvicorn) принимает соединения, приложение (FastAPI) обрабатывает запросы.
- **Pydantic** — библиотека, которая по аннотациям типов проверяет и преобразует данные в объекты моделей.
- **Код состояния (status code)** — число в ответе: 2xx — успех, 4xx — ошибка клиента, 5xx — ошибка сервера.



## Первое приложение

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/hello/{name}")
def hello(name: str, excited: bool = False) -> dict[str, str]:
    return {"message": f"Hello, {name}{'!' if excited else '.'}"}


client = TestClient(app)                     # calls the app in-process, no server needed
print(client.get("/hello/Ann").json())
print(client.get("/hello/Ann?excited=true").json())
```

```text
{'message': 'Hello, Ann.'}
{'message': 'Hello, Ann!'}
```

Декоратор `@app.get(path)` регистрирует обработчик для метода и пути. Возвращаемое значение сериализуется в JSON. `TestClient` вызывает приложение напрямую — так пишут тесты. В Starlette 1.10 (с ней проверялись примеры) ему нужен пакет `httpx2`: с обычным `httpx` он работает, но выдаёт `StarletteDeprecationWarning` с советом установить `httpx2`.

## Параметры пути и запроса

```python
from typing import Annotated

from fastapi import FastAPI, Path, Query
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/items/{item_id}")
def read_item(
    item_id: Annotated[int, Path(ge=1)],
    q: Annotated[str | None, Query(max_length=20)] = None,
    tags: Annotated[list[str], Query()] = [],
) -> dict:
    return {"item_id": item_id, "q": q, "tags": tags}


client = TestClient(app)
print(client.get("/items/5?q=red&tags=a&tags=b").json())
r = client.get("/items/abc")
print(r.status_code, r.json()["detail"][0]["type"], r.json()["detail"][0]["loc"])
r = client.get("/items/0")
print(r.status_code, r.json()["detail"][0]["msg"])
```

```text
{'item_id': 5, 'q': 'red', 'tags': ['a', 'b']}
422 int_parsing ['path', 'item_id']
422 Input should be greater than or equal to 1
```

- Имя из `{item_id}` в пути — параметр пути; остальные простые параметры — параметры строки запроса.
- `Annotated[int, Path(ge=1)]`, `Query(max_length=…)` добавляют ограничения; `list[str]` в запросе — повторяющийся параметр.
- Значение без умолчания — обязательно; `= None` — необязательно.
- Ошибка преобразования или ограничения — ответ **422** со списком ошибок.

## Тело запроса

```python
from fastapi import FastAPI, status
from fastapi.testclient import TestClient
from pydantic import BaseModel, Field


class ItemIn(BaseModel):
    name: str = Field(min_length=1)
    price: float = Field(gt=0)
    tags: list[str] = []


class ItemOut(BaseModel):
    id: int
    name: str
    price: float


app = FastAPI()
DB: dict[int, ItemIn] = {}


@app.post("/items", status_code=status.HTTP_201_CREATED)
def create_item(item: ItemIn) -> ItemOut:          # the return type is the response model
    item_id = len(DB) + 1
    DB[item_id] = item
    return ItemOut(id=item_id, **item.model_dump())


client = TestClient(app)
r = client.post("/items", json={"name": "Pen", "price": 1.5, "tags": ["office"]})
print(r.status_code, r.json())
r = client.post("/items", json={"name": "", "price": -1})
print(r.status_code, [(e["loc"], e["type"]) for e in r.json()["detail"]])
```

```text
201 {'id': 1, 'name': 'Pen', 'price': 1.5}
422 [(['body', 'name'], 'string_too_short'), (['body', 'price'], 'greater_than')]
```

Параметр с типом модели Pydantic читается из JSON-тела. `status_code=201` задаёт код успешного ответа, тип возврата — модель ответа.

## Модель ответа

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel


class UserOut(BaseModel):
    id: int
    email: str


app = FastAPI()
USERS = {1: {"id": 1, "email": "ann@example.com", "password_hash": "x9f..."}}


@app.get("/users/{user_id}", response_model=UserOut)
def get_user(user_id: int) -> dict:
    return USERS[user_id]                      # extra fields are filtered out by UserOut


print(TestClient(app).get("/users/1").json())
```

```text
{'id': 1, 'email': 'ann@example.com'}
```

Модель ответа проверяет и **фильтрует** данные: `password_hash` не попал в JSON. Тип возврата функции работает так же; `response_model=` нужен, когда функция возвращает не ту модель (словарь, объект ORM).

## Ошибки

```python
from fastapi import FastAPI, HTTPException, Request
from fastapi.responses import JSONResponse
from fastapi.testclient import TestClient

app = FastAPI()


class OutOfStock(Exception):
    def __init__(self, sku: str) -> None:
        self.sku = sku


@app.exception_handler(OutOfStock)
async def out_of_stock_handler(request: Request, exc: OutOfStock) -> JSONResponse:
    return JSONResponse(status_code=409, content={"error": "out_of_stock", "sku": exc.sku})


@app.get("/orders/{order_id}")
def get_order(order_id: int) -> dict:
    if order_id != 1:
        raise HTTPException(status_code=404, detail="Order not found")
    return {"id": 1}


@app.post("/buy/{sku}")
def buy(sku: str) -> dict:
    raise OutOfStock(sku)


client = TestClient(app)
r = client.get("/orders/7")
print(r.status_code, r.json())
r = client.post("/buy/pen-1")
print(r.status_code, r.json())
```

```text
404 {'detail': 'Order not found'}
409 {'error': 'out_of_stock', 'sku': 'pen-1'}
```

`HTTPException` — ответ с нужным кодом и `detail`. Свои исключения предметной области превращают в ответы обработчиками `@app.exception_handler`.

## OpenAPI и документация

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel


class Item(BaseModel):
    name: str
    price: float


app = FastAPI(title="Shop API", version="1.0.0")


@app.post("/items", tags=["items"], summary="Create an item")
def create_item(item: Item) -> Item:
    return item


spec = TestClient(app).get("/openapi.json").json()
print(spec["openapi"], spec["info"])
print(list(spec["paths"]), list(spec["paths"]["/items"]))
print(sorted(spec["components"]["schemas"]))
```

```text
3.1.0 {'title': 'Shop API', 'version': '1.0.0'}
['/items'] ['post']
['HTTPValidationError', 'Item', 'ValidationError']
```

Схема строится из типов автоматически. `/docs` — Swagger UI, `/redoc` — ReDoc: в них можно отправлять запросы из браузера.

## Запуск

```console
$ uv add "fastapi[standard]"
$ uv run fastapi dev main.py        # development: auto-reload, http://127.0.0.1:8000/docs
$ uv run fastapi run main.py        # production mode: no reload, listens on 0.0.0.0
$ uv run uvicorn main:app --workers 4
```

`fastapi dev` и `fastapi run` входят в `fastapi[standard]` и запускают ASGI-сервер Uvicorn. Команды запуска сервера в этом материале не выполнялись — приложения проверялись через `TestClient`.

## Сценарий: API заказов

Минимальный сервис заказов: создать заказ, получить его, отфильтровать список и оплатить. Состояние хранится в словаре в памяти — для демонстрации; в реальном сервисе здесь база данных ([модуль 20](../20-databases/basics.ru.md)).

```python
from typing import Annotated

from fastapi import FastAPI, HTTPException, Query, status
from fastapi.testclient import TestClient
from pydantic import BaseModel, Field


class OrderIn(BaseModel):
    customer: str = Field(min_length=1)
    items: list[str] = Field(min_length=1)
    total: float = Field(gt=0)


class OrderOut(OrderIn):
    id: int
    status: str = "new"


app = FastAPI(title="Orders API")
ORDERS: dict[int, OrderOut] = {}


@app.post("/orders", status_code=status.HTTP_201_CREATED)
def create_order(order: OrderIn) -> OrderOut:
    new = OrderOut(id=len(ORDERS) + 1, **order.model_dump())
    ORDERS[new.id] = new
    return new


@app.get("/orders")
def list_orders(
    customer: Annotated[str | None, Query()] = None,
    limit: Annotated[int, Query(ge=1, le=100)] = 10,
) -> list[OrderOut]:
    found = [o for o in ORDERS.values() if customer is None or o.customer == customer]
    return found[:limit]


@app.get("/orders/{order_id}")
def get_order(order_id: int) -> OrderOut:
    if order_id not in ORDERS:
        raise HTTPException(status_code=404, detail="Order not found")
    return ORDERS[order_id]


@app.post("/orders/{order_id}/pay")
def pay(order_id: int) -> OrderOut:
    order = get_order(order_id)
    if order.status != "new":
        raise HTTPException(status_code=409, detail=f"Order is already {order.status}")
    order.status = "paid"
    return order


client = TestClient(app)
r = client.post("/orders", json={"customer": "ann", "items": ["pen", "book"], "total": 12.5})
print(r.status_code, r.json())
client.post("/orders", json={"customer": "bob", "items": ["ink"], "total": 3})
print(client.get("/orders").json()[1]["customer"], len(client.get("/orders?customer=ann").json()))
print(client.get("/orders/1").json()["status"])
print(client.post("/orders/1/pay").json()["status"])
r = client.post("/orders/1/pay")
print(r.status_code, r.json())
r = client.get("/orders/99")
print(r.status_code, r.json())
r = client.post("/orders", json={"customer": "", "items": [], "total": 0})
print(r.status_code, [(e["loc"][1], e["type"]) for e in r.json()["detail"]])
print(client.get("/orders?limit=0").status_code)
```

Вызовы идут через `TestClient`, поэтому сервер не нужен. Вывод (предупреждение Starlette про `httpx` опущено):

```text
201 {'customer': 'ann', 'items': ['pen', 'book'], 'total': 12.5, 'id': 1, 'status': 'new'}
bob 1
new
paid
409 {'detail': 'Order is already paid'}
404 {'detail': 'Order not found'}
422 [('customer', 'string_too_short'), ('items', 'too_short'), ('total', 'greater_than')]
422
```

### Разбор

- `OrderIn` описывает то, что клиент **присылает**, `OrderOut` — то, что сервис **возвращает**: к входным полям добавлены `id` и `status`. Разные модели для входа и выхода не дают клиенту задать служебные поля самому.
- Первая строка вывода: код `201` и JSON, где есть сгенерированные `id: 1` и `status: 'new'`.
- `GET /orders?customer=ann` вернул одну запись из двух: параметр `customer` необязателен (`= None`), и фильтр применяется только при его наличии. `limit` по умолчанию 10, допустимо от 1 до 100.
- Повторная оплата — `409 Conflict`: заказ уже в состоянии `paid`, а конфликт с текущим состоянием ресурса передаётся именно этим кодом. Несуществующий заказ — `404`.
- Пустые поля дают **одну** ответную `422` со всеми тремя нарушениями сразу (`string_too_short`, `too_short`, `greater_than`): клиент исправляет всё за один раз, а не по одной ошибке.
- Последняя строка: `limit=0` нарушает `ge=1`, и обработчик даже не вызывается.
- Обработчик `pay` вызывает `get_order` как обычную функцию: обработчики — обычные функции Python, и их можно переиспользовать и тестировать напрямую.

## Что FastAPI делает за вас

Код сценария почти не содержит служебных действий, потому что FastAPI берёт их на себя. Для каждой функции он читает сигнатуру и по аннотациям определяет, откуда брать значение: имя из пути (`{order_id}`) — параметр пути, параметр с типом модели Pydantic — тело запроса в JSON, остальные простые типы — строка запроса. Затем значение преобразуется к нужному типу и проверяется по ограничениям. Если проверка не пройдена, обработчик не вызывается, а клиент получает `422` с описанием: где (`loc`), что не так (`type`, `msg`).

То же самое происходит с ответом. Тип возврата (`-> OrderOut`) служит моделью ответа: возвращаемый объект проверяется, лишние поля отбрасываются, результат сериализуется в JSON. Поэтому модель ответа — способ гарантировать, что наружу не уйдут секретные поля.

Третья выгода — документация. Из тех же аннотаций строится схема OpenAPI (`/openapi.json`), по которой Swagger UI на `/docs` показывает все маршруты и позволяет отправлять запросы из браузера. Код и описание API не расходятся, потому что описание порождается кодом.

Обработчик может быть как `def`, так и `async def`. Обычная `def` выполняется в пуле потоков и не блокирует приложение; `async def` выполняется в цикле событий и подходит, когда внутри вызываются `await`-совместимые библиотеки. Блокирующий вызов внутри `async def` остановит обработку всех запросов, поэтому по умолчанию безопаснее писать `def`, пока нет асинхронного драйвера ([подробнее в продвинутой теории](advanced.ru.md#async-def-и-def)).

## Когда что использовать

| Задача | Подход | Почему |
|---|---|---|
| сервис с JSON API и автодокументацией | FastAPI | типы дают проверку и OpenAPI |
| простой прототип без валидации | Flask | меньше концепций, но проверка вручную |
| сайт с шаблонами, админкой, ORM «из коробки» | Django | всё включено |
| внутренняя вызываемая функция, сеть не нужна | обычный модуль | веб-слой избыточен |
| потоковые уведомления клиенту | WebSocket или SSE | запрос-ответ не подходит |
| нагрузка — тысячи запросов, много ожидания БД | `async def` + асинхронный драйвер | см. [модуль 14](../14-asyncio/basics.ru.md) |

Сравнение с другими стеками: ASP.NET Core Minimal API ([C#](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)) использует тот же принцип «маршрут + типизированные параметры + модели»; в обоих случаях схема OpenAPI строится из кода. Отличие FastAPI — проверка данных выполняется Pydantic по аннотациям Python, без отдельных атрибутов.

## Попробуйте сами

1. Отправьте в `POST /orders` значение `"total": "abc"` и значение `"total": "2.5"`. Что вернёт сервис?
2. Запросите `GET /orders?limit=101`. Какой код и какой тип ошибки?
3. Отправьте на `POST /orders` тело, которое не является JSON. Что ответит сервис?
4. Вызовите `DELETE /orders/1`. Почему не `404`?

<details>
<summary>Ответы</summary>

1. `"abc"` — `422`, тип ошибки `float_parsing`. `"2.5"` — `201`: Pydantic в обычном режиме преобразует числовую строку в `float`, и в ответе `total` равен `2.5`.
2. `422`, тип `less_than_equal`: нарушено ограничение `le=100`.
3. `422`, тип ошибки `json_invalid`: тело не разобрано, обработчик не вызван.
4. `405 Method Not Allowed`: путь `/orders/1` существует, но для метода `DELETE` маршрута нет. `404` возвращается только если нет подходящего пути.

</details>

## Частые ошибки

- Обязательный параметр забыли передать → 422, а не 500: читайте `detail`.
- Возвращать объект с секретными полями без модели ответа.
- Изменяемое состояние в глобальных переменных вместо БД — теряется при нескольких воркерах.
- `async def` с блокирующими вызовами (см. [продвинутую теорию](advanced.ru.md#async-def-и-def)).

## Итоги

- Маршрут — это функция с декоратором `@app.get/post(путь)`; откуда брать параметры, FastAPI определяет по аннотациям.
- Модели Pydantic описывают тело запроса и ответа; ошибки данных автоматически превращаются в `422` со списком нарушений.
- Коды состояния передают смысл: `201` создано, `404` не найдено, `409` конфликт состояния, `422` неверные данные.
- Модель ответа фильтрует поля и защищает от утечки служебных данных.
- Документация OpenAPI строится из кода, а `TestClient` позволяет проверять сервис без запуска сервера.

**Дальше:** пока заказы живут в словаре и теряются при перезапуске. [Следующий модуль](../20-databases/basics.ru.md) подключает базу данных, чтобы сервис хранил данные постоянно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): зависимости, lifespan, тесты
- [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [FastAPI: First Steps](https://fastapi.tiangolo.com/tutorial/first-steps/)
- [FastAPI: Query Parameters and String Validations](https://fastapi.tiangolo.com/tutorial/query-params-str-validations/)
- [FastAPI: Request Body](https://fastapi.tiangolo.com/tutorial/body/)
- [FastAPI: Response Model](https://fastapi.tiangolo.com/tutorial/response-model/)
- [FastAPI: Handling Errors](https://fastapi.tiangolo.com/tutorial/handling-errors/)
- [FastAPI CLI](https://fastapi.tiangolo.com/fastapi-cli/)
