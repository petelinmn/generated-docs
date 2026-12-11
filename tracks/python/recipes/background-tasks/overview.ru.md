---
title: "Фоновые задачи"
lang: ru
track: python
kind: recipe
doc: overview
slug: background-tasks
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-11
---

# Фоновые задачи

🌐 **Русский** · [English](overview.en.md)

> Рецепт: как выполнять работу «не в запросе» — от `BackgroundTasks` в FastAPI до очереди с воркерами и статусом задачи, и когда этого уже мало.

## Коротко

Отправка письма, создание отчёта, вызов медленного API не должны держать ответ клиенту. Есть три уровня решения: фоновая задача внутри процесса ([FastAPI](../../modules/19-web-fastapi/overview.ru.md) `BackgroundTasks`, `asyncio.create_task`), собственная очередь с воркерами в том же приложении и внешняя очередь задач (Celery, RQ, arq) с брокером. Чем важнее не потерять задачу, тем выше уровень.

## Ключевые идеи

- Фоновая задача выполняется после ответа и теряется при перезапуске процесса.
- Блокирующий код — в поток (`asyncio.to_thread`), иначе стоит весь цикл событий.
- Ответ `202 Accepted` + идентификатор + опрос статуса.
- Очередь ограничена; при переполнении — 503 и `Retry-After`.
- Воркер не должен умирать от ошибки задачи; повторы и «мёртвая очередь».
- Доставка «минимум один раз» требует идемпотентных обработчиков; outbox спасает от потери сообщений.

## Минимальный пример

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

## Когда применять и когда нет

| Ситуация | Выбор |
|---|---|
| Короткая некритичная работа после ответа | `BackgroundTasks` |
| Работа длиннее, нужен статус, потеря недопустима, один сервис | очередь с воркерами и хранилищем статуса |
| Несколько машин, расписание, повторы, мониторинг | Celery, RQ, arq, Dramatiq с брокером |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `BackgroundTasks` в FastAPI, `asyncio.create_task`, блокирующий код в потоке, когда фоновая задача — не выход |
| [2. Продвинутая теория](advanced.ru.md) | очередь с воркерами в lifespan, статус задачи (202 + опрос), повторы, переполнение очереди, корректная остановка, тесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [19 · Веб на FastAPI](../../modules/19-web-fastapi/overview.ru.md) · [14 · Asyncio](../../modules/14-asyncio/overview.ru.md) · [15 · Конкурентность](../../modules/15-concurrency/overview.ru.md)
- [Рецепт: асинхронный скрейпер](../async-scraper/overview.ru.md)
- Аналоги: [C#: фоновые задачи](../../../csharp/recipes/background-jobs/overview.ru.md)
