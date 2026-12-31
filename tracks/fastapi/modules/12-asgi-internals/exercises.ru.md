---
title: "Упражнения: 12 · ASGI и устройство FastAPI"
lang: ru
track: fastapi
kind: module
doc: exercises
slug: 12-asgi-internals
part: 3
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Упражнения: 12 · ASGI и устройство FastAPI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Тело по частям

**Задача:** исправьте `raw.py`, чтобы он принимал тело из нескольких частей.

<details>
<summary>Решение</summary>


```python
body = b""
while True:
    message = await receive()
    body += message.get("body", b"")
    if not message.get("more_body", False):
        break
```

В настоящем коде ограничьте размер, иначе клиент заполнит память.


</details>

## 2. Middleware с временем ответа

**Задача:** добавьте заголовок `x-duration-ms`, не ломая WebSocket и потоки.

<details>
<summary>Подсказка</summary>


Оберните `send` и измените только `http.response.start`.


</details>

<details>
<summary>Решение</summary>


```python
class Timing:
    def __init__(self, app):
        self.app = app

    async def __call__(self, scope, receive, send):
        if scope["type"] != "http":
            return await self.app(scope, receive, send)
        started = time.perf_counter()

        async def send_with_time(message):
            if message["type"] == "http.response.start":
                spent = f"{(time.perf_counter() - started) * 1000:.0f}".encode()
                message = {**message, "headers": [*message["headers"], (b"x-duration-ms", spent)]}
            await send(message)

        await self.app(scope, receive, send_with_time)
```

Это время до начала ответа: на момент отправки заголовков больше ничего не известно.


</details>

## 3. Зависимости в мини-фреймворке

**Задача:** добавьте в `Mini` поддержку `Annotated[T, Depends(f)]` без вложенности.

<details>
<summary>Решение</summary>


В `register` проверьте метаданные аннотации:

```python
meta = getattr(kind, "__metadata__", ())
depends = next((m for m in meta if isinstance(m, Depends)), None)
if depends:
    plan.append((name, "depends", make_plan(depends.function, path), depends.function))
    continue
```

Построение плана вынесите в `make_plan(function, path)`. При запросе выполните план зависимости тем же `run`, а результат положите в `values`. Вложенность получится сама: `make_plan` вызывает себя. Для повторного использования результата в запросе храните словарь `function → значение`.


</details>
