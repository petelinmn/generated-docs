---
title: "Фоновые задачи: минимальное решение"
lang: ru
track: python
kind: recipe
doc: basics
slug: background-tasks
part: 2
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-24
---

# Фоновые задачи: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 19 · Веб на FastAPI](../../modules/19-web-fastapi/basics.ru.md), [модуль 14 · asyncio](../../modules/14-asyncio/basics.ru.md), [рецепт логирования](../logging-setup/overview.ru.md) · **Время:** ~30 мин.

## О чём этот рецепт

Веб-запрос должен отвечать быстро: пользователь не станет ждать десять секунд, пока сервис отправляет письмо, строит отчёт или вызывает медленный сторонний API. Решение — ответить сразу, а длинную работу выполнить «сбоку». Рецепт показывает три способа сделать это в Python (фоновые задачи FastAPI, задачи `asyncio`, вынос блокирующего кода в поток) и объясняет, чего ни один из них не гарантирует.

К концу рецепта читатель умеет:

- отложить работу на момент после отправки ответа;
- запускать задачи `asyncio` и не терять на них ссылки;
- не блокировать цикл событий тяжёлым кодом;
- отдавать клиенту статус фоновой работы и фиксировать её ошибки.

## Как устроены фоновые задачи

Аналогия: заказ в ресторане. Официант принимает заказ и сразу говорит «принято» (ответ клиенту), а кухня готовит блюдо уже после этого. Клиент не стоит у плиты. Но если кухня сгорит, заказ пропадёт, а официант об этом не узнает, если не договориться о способе сообщить: например, о табло с состоянием заказа.

```mermaid
sequenceDiagram
    participant C as Клиент
    participant A as Обработчик
    participant B as Фоновая задача
    C->>A: POST /orders/7/receipt
    A->>A: создать job_id, статус queued
    A-->>C: 202 + job_id
    A->>B: выполнить после ответа
    B->>B: отправить квитанцию
    B->>B: статус done или failed
    C->>A: GET /jobs/job_id
    A-->>C: статус
```

Новые термины:

- **Фоновая задача** — работа, которая выполняется после ответа клиенту или параллельно с ним.
- **Код 202 Accepted** — «запрос принят, но обработка ещё не завершена».
- **Идентификатор задачи (job id)** — ключ, по которому клиент спрашивает о результате.
- **Опрос (polling)** — периодические запросы клиента о состоянии задачи.
- **Цикл событий (event loop)** — планировщик `asyncio`; блокирующий вызов внутри него останавливает все остальные корутины.

Примеры запускались на Python 3.15.2, FastAPI 0.165, Starlette 1.10 (для `TestClient` установлен `httpx2`).

## Задача

Регистрация пользователя должна отвечать сразу, а письмо — отправляться позже и не задерживать ответ. Общая форма задачи: ответить быстро, а долгую работу сделать «в стороне».

## Фоновые задачи FastAPI

```python
from fastapi import BackgroundTasks, FastAPI
from fastapi.testclient import TestClient

log: list[str] = []
app = FastAPI()


def send_welcome_email(to: str) -> None:
    log.append(f"email to {to}")             # a slow call in real life


@app.post("/signup", status_code=201)
def signup(email: str, background: BackgroundTasks) -> dict:
    log.append("handler finished")
    background.add_task(send_welcome_email, email)   # runs AFTER the response is sent
    return {"ok": True}


with TestClient(app) as client:
    response = client.post("/signup", params={"email": "ann@example.org"})
    print(response.status_code, response.json())
print(log)
```

```text
201 {'ok': True}
['handler finished', 'email to ann@example.org']
```

- `BackgroundTasks` передаётся в обработчик как параметр; `add_task(func, *args)` откладывает вызов на **после** отправки ответа (в журнале сначала `handler finished`, потом письмо).
- Синхронная функция выполняется в пуле потоков, `async def` — в цикле событий.
- Клиент получил `201` независимо от того, что будет с задачей.

Что при ошибке в задаче:

```python
from fastapi import BackgroundTasks, FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


def failing_task() -> None:
    raise RuntimeError("the task failed after the response")


@app.post("/go")
def go(background: BackgroundTasks) -> dict:
    background.add_task(failing_task)
    return {"accepted": True}


with TestClient(app, raise_server_exceptions=False) as client:
    response = client.post("/go")
print(response.status_code, response.json())     # the client already got a success
```

```text
200 {'accepted': True}
```

Клиент уже получил успех; ошибка остаётся на стороне сервера (в журнале). Поэтому задача должна сама логировать неудачу и не рассчитывать на то, что кто-то увидит исключение.

## Задачи в asyncio

```python
import asyncio

background: set[asyncio.Task] = set()      # a strong reference keeps the task from being garbage collected


def spawn(coro) -> asyncio.Task:
    task = asyncio.create_task(coro)
    background.add(task)
    task.add_done_callback(background.discard)
    return task


async def main() -> None:
    results = []

    async def job(n: int) -> None:
        await asyncio.sleep(0.01)
        results.append(n)

    for n in range(3):
        spawn(job(n))
    print("tasks running:", len(background))
    await asyncio.gather(*background)
    print("results:", sorted(results), "| left:", len(background))


asyncio.run(main())
```

```text
tasks running: 3
results: [0, 1, 2] | left: 0
```

`asyncio.create_task` запускает корутину «в стороне». Цикл событий держит только слабую ссылку на задачу, поэтому сохраняйте её (множество + `add_done_callback(discard)`), иначе задачу может удалить сборщик мусора раньше срока. Это поведение описано в документации `asyncio.create_task`.

## Блокирующий код

```python
import asyncio
import time


def blocking_report(n: int) -> str:
    time.sleep(0.05)                       # blocking: would freeze the event loop if called directly
    return f"report {n}"


async def ticker(ticks: list[int]) -> None:
    for i in range(5):
        ticks.append(i)
        await asyncio.sleep(0.01)


async def main() -> None:
    ticks: list[int] = []
    tick_task = asyncio.create_task(ticker(ticks))
    report = await asyncio.to_thread(blocking_report, 1)    # runs in a worker thread
    await tick_task
    print(report, "| the loop kept ticking:", ticks)


asyncio.run(main())
```

```text
report 1 | the loop kept ticking: [0, 1, 2, 3, 4]
```

Синхронная тяжёлая функция внутри `async def` замораживает все остальные корутины. `asyncio.to_thread` отправляет её в поток, и цикл продолжает работать (тики идут, пока считается отчёт).

## Ошибки новичка

- Считать, что фоновая задача «гарантированно выполнится»: перезапуск процесса её убьёт.
- Блокировать цикл событий (`time.sleep`, `requests`, тяжёлые вычисления) в `async def`.
- Не хранить ссылку на задачу из `create_task`.
- Запускать долгую (минуты) работу как `BackgroundTasks`: нет статуса, повторов, ограничения нагрузки.
- Игнорировать ошибки фоновой задачи.

## Сценарий: квитанция по заказу со статусом

Клиент просит отправить квитанцию по заказу. Сервис отвечает `202` с идентификатором задачи; отправка выполняется после ответа и записывает результат (`done` или `failed`); клиент спрашивает статус по идентификатору. Ошибка задачи не должна пропасть: она пишется в журнал с трассировкой и отражается в статусе.

```python
import logging
import sys
import uuid

from fastapi import BackgroundTasks, FastAPI, HTTPException
from fastapi.testclient import TestClient

logging.basicConfig(level=logging.INFO, format="%(levelname)s %(message)s", stream=sys.stdout)
logging.getLogger("httpx").setLevel(logging.WARNING)   # silence the test client's own request log
log = logging.getLogger("shop")
app = FastAPI()
JOBS: dict[str, str] = {}                     # job id -> queued | done | failed


def send_receipt(job_id: str, order_id: int) -> None:
    """Slow work. It records its own outcome: nobody else will see the exception."""
    try:
        if order_id < 0:
            raise ValueError("unknown order")
        JOBS[job_id] = "done"
        log.info("receipt for order %d sent", order_id)
    except Exception:
        JOBS[job_id] = "failed"
        log.exception("receipt for order %d failed", order_id)


@app.post("/orders/{order_id}/receipt", status_code=202)
def request_receipt(order_id: int, background: BackgroundTasks) -> dict:
    job_id = uuid.uuid4().hex[:8]
    JOBS[job_id] = "queued"
    background.add_task(send_receipt, job_id, order_id)
    return {"job_id": job_id}


@app.get("/jobs/{job_id}")
def job_status(job_id: str) -> dict:
    if job_id not in JOBS:
        raise HTTPException(404, "unknown job")
    return {"job_id": job_id, "status": JOBS[job_id]}


with TestClient(app) as client:
    ok = client.post("/orders/7/receipt")
    bad = client.post("/orders/-1/receipt")
    print(ok.status_code, bad.status_code)
    print(client.get(f"/jobs/{ok.json()['job_id']}").json()["status"])
    print(client.get(f"/jobs/{bad.json()['job_id']}").json()["status"])
    print(client.get("/jobs/nope").status_code)
```

Вывод (путь в трассировке сокращён до `a.py`):

```text
INFO receipt for order 7 sent
ERROR receipt for order -1 failed
Traceback (most recent call last):
  File "a.py", line 19, in send_receipt
    raise ValueError("unknown order")
ValueError: unknown order
202 202
done
failed
404
```

### Разбор

- Обработчик возвращает `202` сразу после постановки задачи: `BackgroundTasks.add_task` откладывает вызов `send_receipt` до отправки ответа. Статус сначала `queued`.
- К моменту запроса статуса (в тесте `TestClient` дожидается завершения фоновой работы) задача заказа `7` дала `done`, а задача заказа `-1` — `failed`. В журнале видна запись `receipt for order 7 sent` и ошибка с трассировкой для `-1`.
- Задача сама перехватывает исключения (`try/except Exception`) и записывает исход. Это ключевое правило: фоновая функция вызывается фреймворком, и вызывающей стороны, которая увидела бы ошибку, нет.
- Без перехвата поведение хуже. Проверка: если убрать `try/except`, на сервере клиент всё равно получает `202`, а статус остаётся `queued` навсегда; в тесте `TestClient` с настройками по умолчанию исключение к тому же всплывает в самом тесте (`raise_server_exceptions=True`), чего в реальном сервере не бывает.
- `GET /jobs/nope` даёт `404`: неизвестный идентификатор — штатная ошибка клиента, а не сбой сервера.
- Состояние хранится в словаре `JOBS` в памяти процесса: при перезапуске или нескольких воркерах оно теряется или расходится. Это допустимо для примера, но не для продакшена (см. ниже).

## Где заканчиваются возможности встроенных средств

`BackgroundTasks` и `asyncio.create_task` выполняют работу внутри того же процесса, что и веб-сервер. Отсюда три ограничения. Первое: **нет гарантии выполнения**. Если процесс перезапустили (развёртывание, нехватка памяти), задачи, которые в нём шли, пропадают без следа, и клиент никогда не получит квитанцию. Второе: **нет повторов и учёта**: упавшая задача не запустится снова сама, а число одновременно выполняемых задач ничем не ограничено, поэтому всплеск запросов может перегрузить сервис. Третье: **задача делит ресурсы с обработчиками** — тяжёлая работа замедляет ответы на новые запросы.

Поэтому встроенные средства подходят для коротких и не критичных действий: отправить уведомление, записать событие в аналитику, сбросить кеш. Если работу нельзя терять, она длится минуты или её нужно повторять при сбоях, применяют очередь задач с отдельными рабочими процессами (Celery, RQ, Arq) или брокер сообщений ([RabbitMQ](../../../rabbitmq/overview.ru.md), [Kafka](../../../kafka/overview.ru.md)): задание сначала надёжно записывается в очередь, а рабочий процесс забирает его, выполняет и подтверждает. Состояние задач при этом хранят в базе или Redis ([модуль 20](../../modules/20-databases/basics.ru.md)), а не в словаре процесса.

Для повторов при временных сбоях внутри задачи подходит [tenacity](../../libraries/tenacity/overview.ru.md). Повторять можно только идемпотентные действия: квитанция, отправленная дважды, — неприятность, а списание денег дважды — авария.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| письмо или уведомление после ответа, потеря не страшна | `BackgroundTasks` | просто, без инфраструктуры |
| несколько параллельных вызовов внутри обработчика | `asyncio.gather` / `TaskGroup` ([модуль 14](../../modules/14-asyncio/basics.ru.md)) | ответ ждёт результата |
| тяжёлая синхронная функция в `async def` | `asyncio.to_thread` | не блокирует цикл событий |
| вычисления на процессоре | процессы ([модуль 15](../../modules/15-concurrency/basics.ru.md)) | потоки ограничены GIL |
| задачу нельзя потерять, нужны повторы | очередь задач или брокер | надёжность и учёт |
| периодическое расписание | планировщик (cron, Celery beat) | задача по времени, а не по запросу |

Сравнение: в .NET аналоги — `IHostedService`/`BackgroundService` и `Channel<T>` внутри процесса, а для надёжных заданий — Hangfire или брокер сообщений ([ASP.NET Core](../../../aspnet-core/overview.ru.md)). Разделение то же: лёгкие действия в процессе, критичные — через очередь.

## Попробуйте сами

1. Уберите `try/except` из `send_receipt`. Что получит клиент и какой статус останется у задачи на реальном сервере?
2. Что случится с `JOBS`, если запустить два воркера сервера?
3. Почему ответ называется `202`, а не `200` или `201`?
4. Как отправить тяжёлый синхронный отчёт из `async def`-обработчика, не блокируя сервер?

<details>
<summary>Ответы</summary>

1. Клиент всё равно получит `202`, потому что ответ уже отправлен, а статус останется `queued` навсегда (проверено запуском: успешный код ответа и `queued`). В тесте с `TestClient` по умолчанию исключение дополнительно всплывёт в самом тесте.
2. У каждого воркера свой процесс и свой словарь: запрос статуса, попавший на другого воркера, не найдёт задачу и вернёт `404`. Состояние нужно держать во внешнем хранилище.
3. `202 Accepted` означает «принято, обработка не завершена», `200` — «выполнено», `201` — «ресурс создан». Квитанция ещё не отправлена, поэтому подходит именно `202`.
4. Вызвать через `await asyncio.to_thread(report, ...)` — функция выполнится в потоке, и цикл событий продолжит обслуживать другие запросы.

</details>

## Итоги

- Быстрый ответ и длинная работа разделяются: клиент получает `202` и идентификатор, работа выполняется после ответа.
- `BackgroundTasks` и `asyncio.create_task` работают внутри процесса: без гарантий, повторов и лимитов.
- Фоновая функция сама ловит и записывает свои ошибки: вызывающего, который их увидит, нет.
- Блокирующий код в `async def` выносят в `asyncio.to_thread`, ссылку на задачу `create_task` сохраняют.
- Для важной работы нужны очередь или брокер и внешнее хранилище состояния.

**Дальше:** [производственный уровень](advanced.ru.md) показывает очереди, повторы и ограничение параллелизма.

## Связанные материалы

- [Production](advanced.ru.md)
- [19 · Веб на FastAPI](../../modules/19-web-fastapi/overview.ru.md)

## Источники

- [FastAPI: Background Tasks](https://fastapi.tiangolo.com/tutorial/background-tasks/)
- [asyncio: create_task](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
- [asyncio: to_thread](https://docs.python.org/3/library/asyncio-task.html#asyncio.to_thread)
