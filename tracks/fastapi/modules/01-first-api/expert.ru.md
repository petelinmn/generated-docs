---
title: "01 · Первое API: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Первое API: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Что делает декоратор

`app.get(...)` не меняет функцию: он создаёт объект маршрута (`APIRoute`), добавляет его в список `app.router.routes` и возвращает ту же функцию. При создании маршрута FastAPI один раз разбирает сигнатуру: для каждого аргумента решает, откуда его брать, и строит модели проверки. На запросе остаётся только выполнить этот план.

```mermaid
flowchart TB
  A["import: decorator"] --> B["read signature, build models"]
  C["request"] --> D["match route"] --> E["collect and validate"] --> F["call function"] --> G["serialize result"]
```

Схема OpenAPI строится при первом обращении и кешируется в `app.openapi_schema`.

## Справочник: параметры декоратора

| Параметр | Назначение |
|---|---|
| `status_code` | код успешного ответа |
| `response_model` | модель ответа ([модуль 03](../03-pydantic-models/basics.ru.md)) |
| `response_class` | класс ответа: JSON, HTML, поток |
| `tags`, `summary`, `description`, `response_description` | документация |
| `responses` | описания дополнительных кодов |
| `deprecated` | пометить устаревшим |
| `operation_id` | имя операции в схеме |
| `include_in_schema` | показывать ли в схеме |
| `dependencies` | зависимости без значения ([модуль 04 в дорожной карте](../../overview.ru.md)) |
| `name` | имя для `url_path_for` |

## Что преобразуется в JSON

Возвращаемое значение проходит сериализацию, которая понимает не только типы JSON.

```python
from datetime import date
from decimal import Decimal

from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/values")
def values():
    return {"price": Decimal("9.90"), "day": date(2026, 12, 30), "tags": {"tea"}, "pair": (1, 2), "none": None}


print(TestClient(app).get("/values").text)
```

```text
{"price":9.9,"day":"2026-12-30","tags":["tea"],"pair":[1,2],"none":null}
```

`Decimal` превратился в число, дата — в строку ISO 8601, множество и кортеж — в массивы. Точные деньги передают строкой или целым числом копеек: число в JSON клиент прочитает как `float`.

## Подвох: повтор маршрута

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/price")
def price():
    return 500


@app.get("/price")
def price_again():
    return 999


print(TestClient(app).get("/price").json())
```

```text
500
```

Ошибки нет: второй обработчик просто никогда не вызывается. Предупреждение о повторном `operationId` появляется при построении схемы, только если совпадают и имена функций.

## Подвох: def и async def

Обычную функцию FastAPI выполняет в пуле потоков, `async def` — прямо в цикле событий. Блокирующий вызов (`time.sleep`, синхронный драйвер) внутри `async def` останавливает все запросы процесса. Правило: есть `await` внутри — `async def`, нет — `def`. Подробно — модуль 06 в [дорожной карте](../../overview.ru.md).

## Вопросы с собеседований

<details>
<summary>Что такое ASGI?</summary>


Интерфейс между асинхронным сервером и приложением: приложение — `async`-вызываемый объект с аргументами `scope`, `receive`, `send`.


</details>

<details>
<summary>Чем FastAPI отличается от Uvicorn?</summary>


FastAPI — фреймворк приложения, Uvicorn — сервер, который принимает соединения и вызывает приложение.


</details>

<details>
<summary>Откуда берётся документация?</summary>


Из маршрутов, аннотаций и моделей Pydantic, по стандарту OpenAPI.


</details>

<details>
<summary>Почему ошибка проверки — 422, а не 400?</summary>


Запрос синтаксически разобран, но его значения не проходят правила. Код можно изменить своим обработчиком исключения.


</details>

<details>
<summary>Что будет при двух маршрутах `GET /a`?</summary>


Выполняется объявленный первым.


</details>

<details>
<summary>Кто отвечает на `HEAD`, если объявлен только `GET`?</summary>


Обработчик `GET`. Явный `app.head` имеет приоритет.


</details>

<details>
<summary>Что делает запрос со слешем на конце?</summary>


307 на путь без слеша (или наоборот), если так подходит другой маршрут.


</details>

<details>
<summary>Где хранить состояние приложения при нескольких воркерах?</summary>


Вне процесса: база, кэш. Память процессов раздельна.


</details>

<details>
<summary>Когда выбирать `def`, а когда `async def`?</summary>


`async def` — для неблокирующего ввода-вывода с `await`; `def` — для синхронных библиотек.


</details>

<details>
<summary>Как изменить код успешного ответа динамически?</summary>


Объявить параметр типа `Response` и задать `response.status_code`.


</details>

## Чек-лист code review

- Пути называют ресурсы, метод выражает действие.
- Постоянные пути объявлены раньше параметризованных.
- Коды ответов соответствуют результату.
- Нет блокирующих вызовов в `async def`.
- Служебные маршруты и документация закрыты там, где это нужно.

## Связанные материалы

- [Веб-API на Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Трек Django](../../../django/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [FastAPI class reference](https://fastapi.tiangolo.com/reference/fastapi/)
- [Concurrency and async / await](https://fastapi.tiangolo.com/async/)
- [JSON Compatible Encoder](https://fastapi.tiangolo.com/tutorial/encoder/)
