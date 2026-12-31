---
title: "09 · Тестирование: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 09-testing
part: 2
tags: [fastapi, testing, pytest, test-client, async-testing]
versions: "FastAPI 0.170, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Проверка контракта

Обработчик можно изменить так, что тесты пройдут, а клиенты сломаются. Сравним схему OpenAPI с сохранённой при прошлом выпуске:

```python
from main import app

before = {"/orders": {"post": {"count", "tea"}}, "/reviews": {"get": set()}}  # saved at the last release

schema = app.openapi()
now = {}
for path, operations in schema["paths"].items():
    for method, operation in operations.items():
        body = operation.get("requestBody")
        fields = set()
        if body:
            name = body["content"]["application/json"]["schema"]["$ref"].split("/")[-1]
            fields = set(schema["components"]["schemas"][name].get("required", []))
        now.setdefault(path, {})[method] = fields

for path, operations in before.items():
    for method, required in operations.items():
        if method not in now.get(path, {}):
            print("removed:", method.upper(), path)
        elif new := now[path][method] - required:
            print("new required fields:", path, new)
```

```bash
python contract.py
```

```text
removed: GET /reviews
```

Скрипт нашёл удалённый адрес. Новое обязательное поле он показал бы так же. Для полной проверки есть готовый `oasdiff`, а `schemathesis` сам порождает запросы по схеме и ищет ответы `500`.

> ⚠️ Проверить: `oasdiff`, `schemathesis` и `testcontainers` в модуле не запускались.

## Что на каком уровне

| Уровень | Сколько | Пример |
|---|---|---|
| функции и правила | много | расчёт скидки |
| API с заменами | средне | статусы, права, схемы |
| API с настоящей базой | меньше | запросы, ограничения |
| запущенная система | единицы | вход и заказ после выпуска |

## Подвохи

- `dependency_overrides` принимает **сам объект функции**. Если модуль импортирован под двумя именами, замена не сработает.
- Замена не вызывает зависимости настоящей функции: проверка внутри них тоже исчезает.
- Параметры функции-замены FastAPI разбирает как параметры запроса: `lambda x: ...` потребует `?x=`. Поэтому значения передают замыканием без аргументов.
- Настройки, прочитанные при импорте, подменить поздно: читайте их через зависимость.
- Фоновые задачи выполняются до того, как `TestClient` вернёт ответ: в тесте не видно, что клиент их не ждёт.
- Общая сессия SQLAlchemy в тесте и обработчике возвращает объекты из памяти: перед проверкой вызывайте `expire_all()`.
- Cookie сохраняются в клиенте между запросами: для другого пользователя нужен новый клиент.

## Вопросы с собеседований

<details>
<summary>Нужен ли сервер для теста FastAPI?</summary>


Нет, `TestClient` вызывает ASGI-приложение напрямую.


</details>

<details>
<summary>Как подменить базу?</summary>


`dependency_overrides[get_session]` с тестовой сессией.


</details>

<details>
<summary>Зачем `with` у `TestClient`?</summary>


Чтобы выполнить `lifespan`.


</details>

<details>
<summary>Как изолировать тесты с `commit`?</summary>


Внешняя транзакция и точки сохранения, откат в конце.


</details>

<details>
<summary>Когда нужен `AsyncClient`?</summary>


Когда тест и приложение делят асинхронные ресурсы.


</details>

<details>
<summary>Как проверить код, вызывающий чужой API?</summary>


Поддельный транспорт плюс тест сбоя и превышения времени.


</details>

<details>
<summary>Почему опасна SQLite вместо PostgreSQL?</summary>


Другие типы, блокировки и диалект: тест зелёный, работа — нет.


</details>

<details>
<summary>Что проверять в отказе?</summary>


Статус, тело и отсутствие изменений.


</details>

<details>
<summary>Как поймать несовместимое изменение API?</summary>


Сравнить схему OpenAPI с предыдущей в CI.


</details>

<details>
<summary>Стоит ли проверять, что Pydantic отвергает строку вместо числа?</summary>


Нет, это чужая работа; проверяют свои правила и границы.


</details>

## Чек-лист code review

- Замены убираются после теста.
- Есть тесты прав и чужих объектов.
- Внешние сервисы проверены и в сбое.
- Тесты не зависят от порядка.
- Изменение схемы замечается в CI.

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [База данных](../07-database/overview.ru.md)
- [Продвинутое тестирование в Python](../../../python/modules/13-testing-advanced/overview.ru.md)
- [Тестирование в Django](../../../django/modules/08-testing/overview.ru.md)

## Источники

- [FastAPI: testing events](https://fastapi.tiangolo.com/advanced/testing-events/)
- [Starlette: test client](https://www.starlette.io/testclient/)
