---
title: "04 · Внедрение зависимостей: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 04-dependencies
part: 1
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Внедрение зависимостей: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Порядок выполнения и `scope`

У зависимости с `yield` есть параметр `scope`: `"request"` (по умолчанию) — уборка после отправки ответа; `"function"` — сразу после обработчика, до отправки.

```python
from typing import Annotated

from fastapi import BackgroundTasks, Depends, FastAPI
from fastapi.responses import StreamingResponse
from fastapi.testclient import TestClient

app = FastAPI()
log: list[str] = []


def resource(name: str):
    def dependency():
        log.append(f"enter {name}")
        yield name
        log.append(f"exit {name}")

    return dependency


outer = resource("request")
inner = resource("function")


@app.get("/stream")
def stream(
    a: Annotated[str, Depends(outer)],
    b: Annotated[str, Depends(inner, scope="function")],
    tasks: BackgroundTasks,
):
    log.append("handler")

    def body():
        log.append("body")
        yield "ok"

    tasks.add_task(log.append, "background")
    return StreamingResponse(body(), background=tasks)


TestClient(app).get("/stream")
print(log)
```

```text
['enter request', 'enter function', 'handler', 'exit function', 'body', 'background', 'exit request']
```

Зависимость со `scope="function"` закрылась до формирования тела; обычная — после тела и фоновой задачи. Значит, для потокового ответа из базы нужна `request`, а чтобы клиент получил ответ только после `commit` — `function`.

## Справочник

| Параметр | Значение |
|---|---|
| `Depends(dependency)` | вызываемый объект: функция, класс, экземпляр с `__call__` |
| `use_cache` | `True`: один результат на запрос |
| `scope` | `"request"` или `"function"`, для зависимостей с `yield` |
| `Security(dependency, scopes=[...])` | как `Depends`, плюс scopes OAuth2 |

Зависимости `def` выполняются в пуле потоков, `async def` — в цикле событий ([модуль 06](../06-async-and-concurrency/overview.ru.md)).

## Подвохи

- Подмена ключуется по объекту функции: для фабрики `require("admin")` каждый вызов даёт новую функцию, поэтому заменяют внутреннюю зависимость (`role`).
- Кэш различает зависимости по функции (и scopes OAuth2), а не по аргументам запроса.
- Исключение после `yield`, не переброшенное дальше, скрывает причину и даёт ошибку сервера.
- Ошибка в уборке при `scope="request"` происходит после отправки ответа: клиент о ней не узнает.
- Фоновая задача не должна использовать ресурс из зависимости со `scope="function"`.

## Вопросы с собеседований

<details>
<summary>Что такое внедрение зависимостей?</summary>


Объект получают снаружи, а не создают внутри.


</details>

<details>
<summary>Сколько раз вызовется общая зависимость за запрос?</summary>


Один, если не задано `use_cache=False`.


</details>

<details>
<summary>Зачем `yield` в зависимости?</summary>


Уборка ресурса после использования.


</details>

<details>
<summary>Как подменить базу в тестах?</summary>


`app.dependency_overrides[get_session] = fake`.


</details>

<details>
<summary>Чем зависимость отличается от middleware?</summary>


Даёт значение конкретным маршрутам и видна в контракте.


</details>

<details>
<summary>Что будет, если зависимость бросит `HTTPException`?</summary>


Ответ с этим статусом, обработчик не вызовется.


</details>

<details>
<summary>Как проверить права для группы маршрутов?</summary>


`dependencies` у `APIRouter`.


</details>

<details>
<summary>Где создавать пул соединений?</summary>


В `lifespan`.


</details>

<details>
<summary>Что значит `scope="function"`?</summary>


Уборка до отправки ответа.


</details>

<details>
<summary>Можно ли зависимость сделать классом?</summary>


Да: вызывается конструктор.


</details>

## Чек-лист code review

- Ресурсы освобождаются в `finally`.
- Исключения после `yield` перебрасываются.
- Проверки прав висят на маршрутизаторе, а не повторяются.
- Долгоживущие объекты создаются один раз.
- Тесты очищают подмены.

## Связанные материалы

- [Модели и ответы](../03-pydantic-models/overview.ru.md)
- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)

## Источники

- [Dependencies reference](https://fastapi.tiangolo.com/reference/dependencies/)
- [Dependencies with yield: early exit and scope](https://fastapi.tiangolo.com/tutorial/dependencies/dependencies-with-yield/)
- [Advanced dependencies](https://fastapi.tiangolo.com/advanced/advanced-dependencies/)
