---
title: "02 · Параметры и тело запроса: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 02-parameters-and-bodies
part: 1
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Параметры и тело запроса: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-first-api/basics.ru.md); [Pydantic](../../../python/libraries/pydantic/overview.ru.md) полезен, но не обязателен · **Время:** ~1,5 ч

## О чём этот модуль

В [модуле 01](../01-first-api/basics.ru.md) товар создавался по имени в строке запроса. У настоящего товара есть цена и метки, а клиент присылает ещё заголовки и фотографии. К концу модуля читатель умеет:

- принимать JSON-тело с проверкой полей;
- различать путь, строку запроса, тело и заголовки;
- читать отчёт об ошибках 422.

## Модель: бланк заказа

HTTP-запрос — это конверт: на нём написан адрес (**путь**), после `?` приписаны уточнения (**строка запроса**), есть служебные пометки (**заголовки**), а внутри лежит содержимое (**тело**). FastAPI раскладывает конверт по аргументам функции.

```mermaid
flowchart LR
  R["request"] --> P["path: /categories/3/items"] --> A["category_id"]
  R --> Q["query: notify=yes"] --> B["notify"]
  R --> J["JSON body"] --> C["item: Item"]
  R --> H["User-Agent header"] --> D["user_agent"]
```

**Модель** — класс, унаследованный от `pydantic.BaseModel`: поля с типами описывают, каким должно быть тело.

## Четыре источника в одной функции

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

Разбор первого ответа:

- `category_id` взят из пути и стал числом;
- тело разобрано в объект `Item`; строка `"500"` преобразована в `500`, `tags` получил значение по умолчанию;
- `notify=yes` превратилось в `True`;
- имя аргумента `user_agent` соответствует заголовку `User-Agent`: подчёркивания заменяются на дефисы, регистр не важен.

Во втором запросе три ошибки, и FastAPI сообщил обо всех сразу. `loc` указывает место: сначала источник (`path`, `body`), затем имя поля.

## Правила определения источника

| Объявление | Источник |
|---|---|
| имя есть в пути | путь |
| простой тип (`int`, `str`, `bool`) | строка запроса |
| модель Pydantic | тело JSON |
| `Header()`, `Cookie()` | заголовок, cookie |
| `Form()`, `File()` | тело формы |

Значение по умолчанию делает параметр необязательным. `str | None = None` — «можно не передавать».

## Когда использовать

**Тело** — для того, что создаётся или изменяется: объект, список объектов. **Строка запроса** — для того, что влияет на выборку и может быть в закладке: поиск, фильтры, номер страницы.

**Не стоит:** класть пароли и токены в строку запроса — адреса попадают в журналы серверов и историю браузера.

| Способ передать | Плюс | Минус |
|---|---|---|
| строка запроса | виден, кешируется | ограничен по длине, без вложенности |
| JSON-тело | вложенные структуры | не виден в адресе |
| форма | понимают HTML-формы и файлы | плоская структура |

## Попробуйте сами

<details>
<summary>Что изменится, если у поля `price` задать `price: int = 0`?</summary>


Поле станет необязательным: тело без цены пройдёт, цена будет 0. Для цены это опасное значение по умолчанию.


</details>

<details>
<summary>Что ответит сервер на тело, которое не является JSON?</summary>


422 с ошибкой разбора JSON в `detail`; функция не вызывается.


</details>

## Ошибки новичка

- ❌ Принимать `dict` вместо модели → ✅ модель даёт проверку и документацию.
- ❌ Секрет в строке запроса → ✅ заголовок.
- ❌ Ждать тело у `GET` → ✅ параметры `GET` — в строке запроса.
- ❌ Считать `str | None` необязательным → ✅ нужен ещё и `= None`.

## Итоги

- Источник определяется по имени и типу аргумента.
- Тело описывается моделью Pydantic.
- Значение по умолчанию делает параметр необязательным.
- Ошибки проверки возвращаются списком с местом и причиной.

**Дальше:** мы проверяем вход, но отдаём всё, что вернула функция. [Модуль 03](../03-pydantic-models/overview.ru.md) управляет ответом.

## Связанные материалы

- [01 · Первое API](../01-first-api/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Request Body](https://fastapi.tiangolo.com/tutorial/body/)
- [Query Parameters](https://fastapi.tiangolo.com/tutorial/query-params/)
- [Header Parameters](https://fastapi.tiangolo.com/tutorial/header-params/)
