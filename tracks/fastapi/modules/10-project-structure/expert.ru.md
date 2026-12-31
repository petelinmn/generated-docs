---
title: "10 · Структура приложения: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 10-project-structure
part: 2
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Структура приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## `include_router` и `mount`

`mount` подключает **отдельное** приложение. Проверим, действует ли на него защита основного:

```python
from fastapi import Depends, FastAPI, HTTPException
from fastapi.testclient import TestClient


def closed():
    raise HTTPException(401, "log in")


app = FastAPI(dependencies=[Depends(closed)])
partners = FastAPI(title="For partners")


@app.get("/orders")
def orders(): ...


@partners.get("/stock")
def stock():
    return {"Sencha": 5}


app.mount("/partners", partners)
client = TestClient(app)
print("main:", client.get("/orders").status_code)
print("mounted:", client.get("/partners/stock").status_code, client.get("/partners/stock").json())
print("in the main schema:", list(app.openapi()["paths"]))
print("own schema:", list(client.get("/partners/openapi.json").json()["paths"]))
```

```text
main: 401
mounted: 200 {'Sencha': 5}
in the main schema: ['/orders']
own schema: ['/stock']
```

Зависимости основного приложения на вложенное **не действуют**: адрес остался открытым. У вложенного своя схема, свои обработчики ошибок, и его `lifespan` не запускается. Middleware основного приложения работает: она снаружи.

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)

## Источники настроек

По убыванию важности: аргументы конструктора, переменные окружения, `.env`, папка секретов (`secrets_dir`), значения по умолчанию. Вложенные настройки читаются через разделитель: `env_nested_delimiter="__"` превращает `DB__HOST` в `settings.db.host`. Список передают в JSON: `SHOP_HOSTS='["a","b"]'`.

## Порядок и границы

- Маршруты сопоставляются по порядку подключения: `/teas/new` должен стоять раньше `/teas/{id}`.
- Циклический импорт между возможностями означает неверную границу: общее выносят или связывают события.
- Проверку направлений импорта автоматизирует `import-linter`.

## Подвохи

- `lru_cache` на `get_settings` мешает тестам: `get_settings.cache_clear()` или `dependency_overrides`.
- `.env` ищется в **текущей** папке, а не рядом с кодом.
- `lifespan` выполняется в каждом рабочем процессе: миграции и расписание там запускать нельзя.
- `@app.on_event` устарел и не вызывается, если задан `lifespan`.
- Одинаковые имена функций в разных маршрутизаторах дают разные `operationId`, но в создаваемых клиентах имена будут длинными: задайте `generate_unique_id_function`.
- `redirect_slashes` перенаправляет `/orders/` на `/orders` ответом `307`: за прокси без нужных заголовков адрес может оказаться с `http`.

## Вопросы с собеседований

<details>
<summary>Зачем `create_app`?</summary>


Свои экземпляры для тестов и настроек, ничего не происходит при импорте.


</details>

<details>
<summary>Чем `APIRouter` отличается от `mount`?</summary>


Первый — часть того же приложения, второй — самостоятельное ASGI-приложение.


</details>

<details>
<summary>Где открывать пул соединений?</summary>


В `lifespan`.


</details>

<details>
<summary>Почему правила не бросают `HTTPException`?</summary>


Их вызывают и из задач, и из команд, где HTTP нет.


</details>

<details>
<summary>По слоям или по возможностям?</summary>


По возможностям при росте: изменения одной темы лежат рядом.


</details>

<details>
<summary>Как хранить секреты?</summary>


В окружении или хранилище секретов, в коде — `SecretStr`.


</details>

<details>
<summary>Когда нужна новая версия API?</summary>


При несовместимом изменении.


</details>

<details>
<summary>Что не место в `lifespan`?</summary>


То, что должно выполниться один раз на всю систему.


</details>

<details>
<summary>Нужен ли контейнер внедрения зависимостей?</summary>


Обычно хватает `Depends`; контейнер полезен, когда те же объекты нужны вне HTTP.


</details>

<details>
<summary>Когда делить на сервисы?</summary>


Когда нужны разные выпуски, нагрузка или команды, а границы уже ясны.


</details>

## Чек-лист code review

- Правила не импортируют FastAPI.
- Новые настройки имеют тип и проверку.
- Ресурсы закрываются в `lifespan`.
- Защита стоит на группе адресов, у `mount` — своя.
- Нет слоёв без решений.

## Источники

- [FastAPI: sub applications](https://fastapi.tiangolo.com/advanced/sub-applications/)
- [Starlette: lifespan](https://www.starlette.io/lifespan/)
