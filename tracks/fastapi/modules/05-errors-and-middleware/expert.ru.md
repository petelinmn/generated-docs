---
title: "05 · Ошибки и middleware: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 05-errors-and-middleware
part: 1
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Ошибки и middleware: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Чистая ASGI middleware

`@app.middleware("http")` построена на `BaseHTTPMiddleware`: удобно, но изменения `contextvars` в обработчике не видны выше по цепочке. Без этого слоя middleware — объект с вызовом `(scope, receive, send)`:

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


class SecurityHeaders:
    def __init__(self, app, frame: str = "DENY"):
        self.app, self.frame = app, frame.encode()

    async def __call__(self, scope, receive, send):
        if scope["type"] != "http":
            await self.app(scope, receive, send)
            return

        async def send_with_headers(message):
            if message["type"] == "http.response.start":
                message["headers"] = [*message["headers"], (b"x-frame-options", self.frame)]
            await send(message)

        await self.app(scope, receive, send_with_headers)


app.add_middleware(SecurityHeaders)


@app.get("/")
def root():
    return "ok"


print(TestClient(app).get("/").headers["x-frame-options"])
```

```text
DENY
```

Такой слой работает и с потоковыми ответами без промежуточных объектов.

## Готовые middleware

| Класс | Что делает |
|---|---|
| `CORSMiddleware` | CORS и preflight |
| `GZipMiddleware` | сжатие ответов |
| `TrustedHostMiddleware` | проверка заголовка `Host` |
| `HTTPSRedirectMiddleware` | перенаправление на HTTPS |

## Подвохи

- `allow_origins=["*"]` вместе с `allow_credentials=True` открывает API с cookie любому сайту: указывают конкретные адреса.
- Чтение тела запроса в middleware требует аккуратности: поток читается один раз.
- `Content-Length` может отсутствовать (chunked): ограничивать размер тела надёжнее на прокси.
- Исключение `HTTPException`, брошенное **в middleware**, обработчики не ловят: возвращают ответ напрямую.
- `BackgroundTasks` выполняются внутри цепочки и удлиняют время, измеренное слоем после отправки тела.

## Вопросы с собеседований

<details>
<summary>Что такое middleware?</summary>


Слой вокруг приложения для каждого запроса.


</details>

<details>
<summary>В каком порядке они выполняются?</summary>


Добавленная последней — первой на входе и последней на выходе.


</details>

<details>
<summary>Зачем свои исключения вместо `HTTPException`?</summary>


Бизнес-код не зависит от HTTP.


</details>

<details>
<summary>400, 422, 409?</summary>


Непонятный запрос; не прошли проверку; конфликт с состоянием.


</details>

<details>
<summary>Что такое preflight?</summary>


`OPTIONS`, которым браузер спрашивает разрешение.


</details>

<details>
<summary>Защищает ли CORS API?</summary>


Нет.


</details>

<details>
<summary>Как изменить формат ошибок проверки?</summary>


Обработчик `RequestValidationError`.


</details>

<details>
<summary>Почему ловить `HTTPException` из Starlette?</summary>


FastAPI-класс — его наследник; 404 маршрута бросает Starlette.


</details>

<details>
<summary>Что отдавать при непредвиденной ошибке?</summary>


500 без деталей и запись в лог.


</details>

<details>
<summary>Чем чистая ASGI middleware лучше?</summary>


Нет ограничений `BaseHTTPMiddleware` и меньше накладных расходов.


</details>

## Чек-лист code review

- Статусы соответствуют смыслу.
- Наружу не попадают тексты внутренних ошибок.
- Бизнес-слой не импортирует FastAPI.
- CORS перечисляет адреса.
- Middleware не читает тело без необходимости.

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Модели и ответы](../03-pydantic-models/overview.ru.md)
- [Middleware в Go](../../../go-web/modules/03-middleware/overview.ru.md)

## Источники

- [Starlette: middleware](https://starlette.dev/middleware/)
- [Advanced middleware](https://fastapi.tiangolo.com/advanced/middleware/)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
