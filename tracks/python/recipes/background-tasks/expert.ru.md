---
title: "Фоновые задачи: масштаб и грани"
lang: ru
track: python
kind: recipe
doc: expert
slug: background-tasks
part: 2
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-04
---

# Фоновые задачи: масштаб и грани

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md) и [production](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Гарантии доставки

- **At-most-once**: сообщение доставляется не более одного раза и может потеряться (отправили и забыли).
- **At-least-once**: доставка подтверждается; при сбое сообщение придёт снова — возможны повторы. Это обычный режим брокеров.
- **Exactly-once** «по-настоящему» недостижим в общем случае; на практике получают «at-least-once + идемпотентный обработчик» (эффективно однократно).

Следствие: обработчик задачи проектируют идемпотентным (ключ идемпотентности, уникальные ограничения в базе, «upsert»), а не надеются на однократность.

## Outbox

Типичная ошибка: записать в базу и отправить сообщение брокеру двумя отдельными действиями — между ними сбой даёт потерю сообщения или сообщение об откатившейся операции. Outbox записывает сообщение в таблицу той же транзакцией, а отдельный процесс (relay) доставляет его брокеру:

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE outbox (id INTEGER PRIMARY KEY, payload TEXT, sent INTEGER DEFAULT 0)")
with db:                                                   # the business change and the message commit together
    db.execute("INSERT INTO outbox (payload) VALUES ('order-1'), ('order-2')")

delivered: list[str] = []


def relay(crash_after_send: bool = False) -> None:
    for row_id, payload in db.execute("SELECT id, payload FROM outbox WHERE sent = 0 ORDER BY id").fetchall():
        delivered.append(payload)                          # 1. send to the broker
        if crash_after_send:
            raise SystemExit("crashed before marking as sent")
        with db:
            db.execute("UPDATE outbox SET sent = 1 WHERE id = ?", (row_id,))   # 2. remember it


try:
    relay(crash_after_send=True)
except SystemExit as e:
    print("relay:", e)
relay()                                                    # a restart sends the unsent rows again
print("delivered:", delivered)                              # order-1 twice: at-least-once


processed: set[str] = set()
for message in delivered:                                  # the consumer must be idempotent
    if message in processed:
        continue
    processed.add(message)
print("processed once each:", sorted(processed))
```

```text
relay: crashed before marking as sent
delivered: ['order-1', 'order-1', 'order-2']
processed once each: ['order-1', 'order-2']
```

Сбой после отправки, но до отметки даёт повтор (`order-1` дважды): at-least-once. Потребитель защищается идемпотентностью.

## Готовые очереди

| Инструмент | Брокер | Особенности |
|---|---|---|
| Celery | Redis, RabbitMQ и др. | зрелый, расписание, цепочки, много возможностей и настроек |
| RQ | Redis | простой, синхронные задачи, воркеры-процессы |
| arq | Redis | асинхронные задачи на asyncio |
| Dramatiq | Redis, RabbitMQ | простой API, надёжные значения по умолчанию |
| Своя очередь в процессе | нет | просто, но без устойчивости к перезапуску |

Что они дают сверх своей очереди: устойчивость к перезапуску (задача лежит в брокере), несколько машин-воркеров, расписание (cron), повторы с паузами, приоритеты, мониторинг, подтверждения (ack) и тайм-ауты видимости (visibility timeout).

> ⚠️ Проверить: версии и точные параметры Celery/RQ/arq/Dramatiq в этом материале не запускались; перед использованием сверьтесь с их документацией.

## Грани и подвохи

- **Потеря при перезапуске.** `BackgroundTasks` и очередь в памяти умирают с процессом; для критичных задач — внешний брокер.
- **Несколько процессов.** Очередь и словарь статусов в памяти не общие: `uvicorn --workers 4` даёт четыре независимые очереди.
- **Отравленное сообщение (poison message).** Задача, которая всегда падает, бесконечно повторяется; лимит попыток и мёртвая очередь обязательны.
- **Долгие задачи и тайм-аут подтверждения.** Если брокер решит, что воркер умер, он отдаст задачу другому — работа выполнится дважды.
- **Порядок.** Параллельные воркеры не гарантируют порядок выполнения; если он важен — партиции/ключи.
- **Нагрузка.** Фоновая работа делит CPU и память с обработкой запросов; тяжёлое выносят в отдельные процессы.
- **Корректная остановка.** SIGTERM должен дать воркерам закончить текущую задачу, а не оборвать её.
- **Секреты и персональные данные в аргументах задач** сохраняются в брокере и логах.

## Альтернативы

- **Cron/планировщик** (systemd timers, Kubernetes CronJob): регулярная работа без очереди.
- **Потоковые системы** (Kafka, RabbitMQ): когда сообщения — основной способ связи сервисов.
- **Workflow-движки** (Temporal, Airflow, Prefect): многошаговые, долгие, восстанавливаемые процессы.
- **Функции по событиям** (облачные serverless): вызов по событию без своих воркеров.

## Вопросы с собеседований

<details><summary>1. Что такое фоновая задача и чем она опасна?</summary>

Работа, которая выполняется после ответа клиенту. Она живёт в процессе приложения: при перезапуске теряется, ошибки клиент не видит, нагрузка делит ресурсы с запросами.

→ [basics](basics.ru.md#фоновые-задачи-fastapi)

</details>

<details><summary>2. Когда достаточно `BackgroundTasks`?</summary>

Для короткой некритичной работы: письмо, обновление кэша, запись в журнал. Если потеря задачи при перезапуске недопустима — нужна очередь.

→ [basics](basics.ru.md#фоновые-задачи-fastapi)

</details>

<details><summary>3. Почему нужно хранить ссылку на задачу из `create_task`?</summary>

Цикл событий держит на задачи только слабые ссылки: без сильной ссылки сборщик мусора может удалить задачу, не дожидаясь результата.

→ [basics](basics.ru.md#asyncio-create-task)

</details>

<details><summary>4. Как запустить блокирующую функцию из async-кода?</summary>

`await asyncio.to_thread(func, ...)` (или `run_in_executor`); иначе она заморозит цикл событий.

→ [basics](basics.ru.md#блокирующий-код)

</details>

<details><summary>5. Как устроен ответ 202 и опрос статуса?</summary>

Сервер ставит работу в очередь и сразу отвечает `202 Accepted` с идентификатором; клиент опрашивает `GET /jobs/{id}` до `done`/`failed` или получает уведомление.

→ [advanced](advanced.ru.md#очередь-и-статус-задачи)

</details>

<details><summary>6. Зачем ограничивать размер очереди?</summary>

Неограниченная очередь копит память при перегрузке; ограниченная даёт обратное давление: при переполнении возвращают 503 (`Retry-After`) вместо падения.

→ [advanced](advanced.ru.md#переполнение-очереди)

</details>

<details><summary>7. Что должен делать воркер при ошибке задачи?</summary>

Перехватить, записать причину в статус и продолжить: исключение не должно убивать воркер; для временных ошибок — повторить с паузой, потом отправить в «мёртвую очередь».

→ [advanced](advanced.ru.md#очередь-и-статус-задачи)

</details>

<details><summary>8. Что такое at-least-once и почему нужна идемпотентность?</summary>

Сообщение гарантированно доставляется, но возможно повторно (сбой между обработкой и подтверждением). Обработчик должен давать тот же результат при повторе — по ключу идемпотентности.

→ [expert](expert.ru.md#гарантии-доставки)

</details>

<details><summary>9. Что решает паттерн outbox?</summary>

Сообщение и бизнес-изменение записываются одной транзакцией, а отдельный процесс доставляет сообщения брокеру: нельзя потерять сообщение или отправить сообщение об откатившейся операции.

→ [expert](expert.ru.md#outbox)

</details>

<details><summary>10. Когда нужны Celery, RQ или arq вместо своей очереди?</summary>

Когда задачи должны переживать перезапуск, масштабироваться на несколько машин, иметь расписание, повторы и мониторинг: нужен внешний брокер (Redis, RabbitMQ) и отдельные рабочие процессы.

→ [expert](expert.ru.md#готовые-очереди)

</details>


## Связанные материалы

- [Production](advanced.ru.md)
- [15 · Конкурентность](../../modules/15-concurrency/overview.ru.md)
- [20 · Базы данных](../../modules/20-databases/overview.ru.md)

## Источники

- [Celery: First Steps](https://docs.celeryq.dev/en/stable/getting-started/first-steps-with-celery.html)
- [RQ: documentation](https://python-rq.org/docs/)
- [arq: documentation](https://arq-docs.helpmanual.io/)
- [Dramatiq: documentation](https://dramatiq.io/)
- [microservices.io: Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- [asyncio: create_task (reference to tasks)](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
