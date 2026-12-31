---
title: "12 · Асинхронность и фоновые задачи: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 12-async-and-tasks
part: 3
tags: [django, asgi, async-await, background-tasks, message-queue]
versions: "Django 6.1, django-tasks-db 0.13; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Асинхронность и фоновые задачи: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Кто где выполняется

| Сервер | Представление | Как |
|---|---|---|
| WSGI | `def` | поток сервера |
| WSGI | `async def` | свой цикл событий на запрос: внутри запроса `gather` работает, но поток занят |
| ASGI | `async def` | общий цикл событий |
| ASGI | `def` | через `sync_to_async`, в потоке |

Синхронная middleware между ASGI-сервером и асинхронным представлением добавляет переключения и отнимает выигрыш. Свою делают двуцветной: `sync_and_async_middleware`.

## Выбор очереди

| Средство | Плюсы | Минусы |
|---|---|---|
| `django.tasks` + база | нет новой инфраструктуры, ставится в одной транзакции с данными | нагрузка на базу |
| Celery (Redis, RabbitMQ) | повторы, расписание, цепочки, зрелость | настройка и сопровождение |
| cron и команда управления | просто | только по времени |

В `django.tasks` нет автоматических повторов и расписания: это дело бэкенда. Возможности проверяют атрибутами `supports_defer`, `supports_priority`, `supports_get_result`.

> ⚠️ Проверить: Celery и работа под настоящим ASGI-сервером с тысячами соединений в модуле не запускались.

## Настройки задачи

`@task(priority=10, queue_name="mail")` задаёт значения по умолчанию, `send_receipt.using(run_after=timezone.now() + timedelta(hours=1)).enqueue(…)` — для одного вызова. Приоритет — от −100 до 100.

## Подвохи

- Аргументы и результат проходят через JSON: кортеж вернётся списком, даты передают строкой.
- Задача с изменённой сигнатурой упадёт на старых записях очереди: новый параметр получает значение по умолчанию.
- Обработчик держит старый код: при выпуске его перезапускают вместе с сайтом.
- Записи о выполненных задачах копятся: `prune_db_task_results`.
- `sync_to_async` по умолчанию использует один общий поток на запрос: медленные вызовы внутри него выстраиваются в очередь.
- Отключившийся покупатель отменяет асинхронное представление: приходит `CancelledError`, его нельзя глотать.
- `CONN_MAX_AGE` под ASGI отключают: соединения закрепляются за потоками.

## Вопросы с собеседований

<details>
<summary>Чем ASGI отличается от WSGI?</summary>


ASGI — асинхронный протокол с долгими соединениями, WSGI — один вызов на один ответ.


</details>

<details>
<summary>Когда асинхронное представление не поможет?</summary>


При вычислениях и при одном запросе к базе.


</details>

<details>
<summary>Что такое `SynchronousOnlyOperation`?</summary>


Защита: синхронный ORM вызван в цикле событий.


</details>

<details>
<summary>Зачем фоновые задачи?</summary>


Ответить сразу, повторить при сбое, ограничить нагрузку.


</details>

<details>
<summary>Почему задачу ставят в `on_commit`?</summary>


Иначе обработчик может не увидеть данные или обработать отменённые.


</details>

<details>
<summary>Что такое идемпотентная задача?</summary>


Повторный запуск не меняет итог.


</details>

<details>
<summary>«Ровно один раз» возможно?</summary>


В доставке — нет; берут «хотя бы раз» и идемпотентность.


</details>

<details>
<summary>Почему в задачу передают номер?</summary>


Объект устареет и не сериализуется; номер всегда даёт свежие данные.


</details>

<details>
<summary>Как повторять при сбое внешнего сервиса?</summary>


С растущей паузой, случайной добавкой и пределом числа попыток.


</details>

<details>
<summary>Можно ли `atomic` в `async def`?</summary>


Нет; транзакцию выносят в функцию под `sync_to_async`.


</details>

## Чек-лист code review

- В `async def` нет блокирующих вызовов.
- Задачи ставятся после фиксации.
- Повторный запуск безопасен.
- У внешних вызовов есть предел времени.
- Неудачные задачи видны в мониторинге.

## Связанные материалы

- [Middleware, сигналы, кэш](../09-middleware-signals-cache/overview.ru.md)
- [Asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- [Асинхронность в FastAPI](../../../fastapi/modules/06-async-and-concurrency/overview.ru.md)
- [RabbitMQ](../../../rabbitmq/overview.ru.md)

## Источники

- [Django: ASGI deployment](https://docs.djangoproject.com/en/6.1/howto/deployment/asgi/)
- [Django: tasks reference](https://docs.djangoproject.com/en/6.1/ref/tasks/)
