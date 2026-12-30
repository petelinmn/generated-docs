---
title: "01 · Первое API: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Первое API: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** Python: [декораторы](../../../python/modules/10-decorators-and-closures/basics.ru.md), [аннотации типов](../../../python/modules/09-type-hints/basics.ru.md); HTTP: метод, путь, код ответа · **Время:** ~1,5 ч

## О чём этот модуль

Интернет-магазину «Лавка чая» нужен API: мобильное приложение и сайт должны получать каталог и добавлять товары. Писать разбор HTTP вручную долго и легко ошибиться. **FastAPI** берёт на себя разбор запроса, проверку данных и документацию. К концу модуля читатель умеет:

- объявить маршруты для разных методов и путей;
- запустить приложение и обратиться к нему;
- задать код ответа;
- найти и использовать документацию API.

## Модель: диспетчер и сотрудники

**API** здесь — набор адресов, по которым программы обмениваются данными в формате JSON. **Маршрут** (route) — пара «метод HTTP + путь», за которой закреплена функция. Приложение FastAPI похоже на стол заказов: по виду обращения (`GET /products`, `POST /products`) оно передаёт работу нужному сотруднику-функции и возвращает его ответ.

FastAPI сам соединения не принимает. Это делает **ASGI-сервер**, обычно **Uvicorn**: он читает байты из сети и вызывает приложение. **ASGI** — договорённость между ними, какими сообщениями обмениваться.

```mermaid
flowchart LR
  C["client"] -->|"HTTP"| U["Uvicorn"]
  U -->|"ASGI"| F["FastAPI app"]
  F -->|"match method + path"| H["your function"]
  H -->|"dict / list"| F
  F -->|"JSON"| U
```

## Подготовка

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "fastapi==0.170.*" uvicorn httpx2
```

`httpx2` нужен тестовому клиенту.

## Приложение

Файл `main.py`:

```python
from fastapi import FastAPI

app = FastAPI(title="Tea Shop", version="1.0.0")

PRODUCTS = {1: "Sencha", 2: "Assam"}


@app.get("/products")
def list_products():
    return [{"id": key, "name": name} for key, name in PRODUCTS.items()]


@app.get("/products/{product_id}")
def get_product(product_id: int):
    return {"id": product_id, "name": PRODUCTS.get(product_id, "unknown")}


@app.post("/products", status_code=201)
def create_product(name: str):
    new_id = max(PRODUCTS) + 1
    PRODUCTS[new_id] = name
    return {"id": new_id, "name": name}
```

Что здесь происходит:

- `app = FastAPI(...)` создаёт приложение; название и версия попадут в документацию.
- `@app.get("/products")` — декоратор: регистрирует функцию на `GET /products`.
- `{product_id}` в пути — **параметр пути**; имя совпадает с аргументом функции.
- `product_id: int` — требование: значение должно быть целым.
- `name: str` в `create_product` не входит в путь, поэтому берётся из строки запроса (`?name=…`). Тело запроса — в [модуле 02](../02-parameters-and-bodies/basics.ru.md).
- `status_code=201` — «создано» вместо обычных 200.

## Проверка без сети

`TestClient` вызывает приложение напрямую, сервер не нужен. Файл `probe.py`:

```python
from fastapi.testclient import TestClient

from main import app

client = TestClient(app)


def show(method, url):
    response = client.request(method, url)
    print(method, url, "->", response.status_code, response.text)


show("GET", "/products")
show("GET", "/products/2")
show("GET", "/products/abc")
show("POST", "/products?name=Oolong")
show("DELETE", "/products/2")
show("GET", "/missing")
```

```text
GET /products -> 200 [{"id":1,"name":"Sencha"},{"id":2,"name":"Assam"}]
GET /products/2 -> 200 {"id":2,"name":"Assam"}
GET /products/abc -> 422 {"detail":[{"type":"int_parsing","loc":["path","product_id"],"msg":"Input should be a valid integer, unable to parse string as an integer","input":"abc"}]}
POST /products?name=Oolong -> 201 {"id":3,"name":"Oolong"}
DELETE /products/2 -> 405 {"detail":"Method Not Allowed"}
GET /missing -> 404 {"detail":"Not Found"}
```

Разбор:

- `abc` не преобразовалось в `int`: код **422** и описание, что и где не так. Функция не вызывалась.
- `DELETE` на существующий путь без такого метода — **405**.
- Неизвестный путь — **404**.

## Запуск сервера

Обычный запуск из терминала:

```bash
uvicorn main:app --reload
```

`main:app` — «объект `app` из модуля `main`»; `--reload` перезапускает сервер после изменения файлов и нужен только при разработке. Команда работает, пока не нажать `Ctrl+C`, а приложение доступно на `http://127.0.0.1:8000`.

Тот же сервер можно запустить из кода и сразу проверить настоящими HTTP-запросами:

```python
import threading
import time

import httpx2
import uvicorn

from main import app

server = uvicorn.Server(uvicorn.Config(app, host="127.0.0.1", port=8765, log_level="warning"))
thread = threading.Thread(target=server.run)
thread.start()
while not server.started:
    time.sleep(0.05)

response = httpx2.get("http://127.0.0.1:8765/products/1")
print(response.status_code, response.headers["content-type"], response.json())
schema = httpx2.get("http://127.0.0.1:8765/openapi.json").json()
print(schema["info"])
for path, operations in schema["paths"].items():
    print(path, sorted(operations))
print(httpx2.get("http://127.0.0.1:8765/docs").status_code)

server.should_exit = True
thread.join()
```

```text
200 application/json {'id': 1, 'name': 'Sencha'}
{'title': 'Tea Shop', 'version': '1.0.0'}
/products ['get', 'post']
/products/{product_id} ['get']
200
```

## Документация

FastAPI строит описание API в формате **OpenAPI** — стандартном JSON, по которому генерируют клиентов и документацию.

| Адрес | Что |
|---|---|
| `/openapi.json` | сама схема |
| `/docs` | интерактивная страница Swagger UI: можно отправлять запросы |
| `/redoc` | справочная страница ReDoc |

Схема выводится из кода, поэтому не расходится с ним: добавили параметр — он появился в документации.

## Когда использовать

**Подходит:** API для веб- и мобильных клиентов, внутренние сервисы, обёртка над моделью машинного обучения.

**Не подходит:** сайт с серверными страницами и админкой — берут Django.

| Критерий | FastAPI | [Django](../../../django/overview.ru.md) + DRF | Flask |
|---|---|---|---|
| Проверка входных данных | по аннотациям типов | сериализаторы | вручную или расширения |
| Схема OpenAPI | встроена | сторонним пакетом | расширения |
| `async` | основной режим | частично | частично |
| ORM и админка | нет | есть | нет |

## Попробуйте сами

<details>
<summary>Что вернёт `GET /products/99`?</summary>


200 и `{"id": 99, "name": "unknown"}`. Для отсутствующего товара правильнее 404: как это сделать — в [модуле 03](../03-pydantic-models/basics.ru.md) (`HTTPException`).


</details>

<details>
<summary>Что будет при `POST /products` без `name`?</summary>


422: параметр без значения по умолчанию обязателен.


</details>

## Ошибки новичка

- ❌ Запускать `python main.py` и ждать сервер → ✅ `uvicorn main:app`.
- ❌ `--reload` на сервере → ✅ только при разработке.
- ❌ Возвращать ошибку с кодом 200 → ✅ соответствующий код 4xx.
- ❌ Два обработчика на один метод и путь → ✅ сработает только первый.

## Итоги

- FastAPI — приложение, Uvicorn — сервер, между ними ASGI.
- Декоратор связывает метод и путь с функцией.
- Типы параметров дают проверку и ответ 422.
- Документация строится из кода.

**Дальше:** параметры пока только в пути и строке запроса. [Модуль 02](../02-parameters-and-bodies/overview.ru.md) добавляет тело, заголовки, формы и файлы.

## Связанные материалы

- [Веб-API на Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Трек Django](../../../django/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [First Steps](https://fastapi.tiangolo.com/tutorial/first-steps/)
- [Path Parameters](https://fastapi.tiangolo.com/tutorial/path-params/)
- [Uvicorn](https://www.uvicorn.org/)
