---
title: "02 · Параметры и тело запроса"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 02-parameters-and-bodies
part: 1
levels: [1, 2, 3, 4]
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Параметры и тело запроса

🌐 **Русский** · [English](overview.en.md)

> Откуда взять значение, FastAPI решает по сигнатуре: имя из пути — параметр пути, модель Pydantic — тело, остальное — строка запроса; заголовки, cookie, формы и файлы объявляют явно.

## Коротко

Модуль разбирает все источники входных данных и правила их проверки, включая загрузку файлов.

## Ключевые идеи

- Простой тип вне пути — параметр строки запроса, модель — JSON-тело.
- `Annotated[..., Query(...)]` добавляет ограничения и имя.
- Параметр без значения по умолчанию обязателен.
- Формы и файлы — другой `Content-Type`, не JSON.
- Ошибки проверки собираются все сразу в ответ 422.

## Минимальный пример

```python
from fastapi import FastAPI, Header
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Item(BaseModel):
    name: str
    price: int
    tags: list[str] = []


@app.post("/categories/{category_id}/items")
def create_item(
    category_id: int,                       # path
    item: Item,                             # JSON body
    notify: bool = False,                   # query string
    user_agent: str | None = Header(None),  # header
):
    return {"category": category_id, "item": item, "notify": notify, "agent": user_agent}


client = TestClient(app)
response = client.post("/categories/3/items?notify=yes", json={"name": "Sencha", "price": "500"},
                       headers={"User-Agent": "probe/1.0"})
print(response.status_code, response.json())
response = client.post("/categories/x/items", json={"price": "cheap"})
for error in response.json()["detail"]:
    print(error["loc"], error["msg"])
```

```text
200 {'category': 3, 'item': {'name': 'Sencha', 'price': 500, 'tags': []}, 'notify': True, 'agent': 'probe/1.0'}
['path', 'category_id'] Input should be a valid integer, unable to parse string as an integer
['body', 'name'] Field required
['body', 'price'] Input should be a valid integer, unable to parse string as an integer
```

## Когда использовать и когда нет

| Данные | Куда |
|---|---|
| идентификатор ресурса | путь |
| фильтры, сортировка, страницы | строка запроса |
| создаваемый или изменяемый объект | тело JSON |
| технические метаданные, токен | заголовки |
| файл | `multipart/form-data` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | путь, строка запроса, тело, заголовки |
| [2. Продвинутая теория](advanced.ru.md) | `Query` и `Path` с правилами, списки, формы, файлы, cookie |
| [3. Экспертная теория](expert.ru.md) | правила определения источника, модели параметров, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 02-parameters-and-bodies level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 02-parameters-and-bodies level 6` |

## Связанные материалы

- [01 · Первое API](../01-first-api/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
