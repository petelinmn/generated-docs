---
title: "Взаимодействие сервисов"
lang: ru
track: microservices
kind: module
doc: overview
slug: 03-communication
part: 1
levels: [1, 2, 3, 4]
tags: [communication, synchronous, asynchronous, idempotency, delivery-guarantees, events]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Взаимодействие сервисов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Сервисы общаются синхронно (запрос и ответ: REST, gRPC) или асинхронно (сообщения и события через брокер). Синхронный вызов прост, но связывает сервисы во времени: недоступность зависимости ломает запрос. Асинхронный обмен развязывает сервисы, но приносит дубликаты, задержку и итоговую согласованность. Выбор стиля — главное решение при проектировании границы.

## Ключевые идеи

- Синхронный вызов: просто, но связь во времени; доступность и задержки перемножаются.
- Асинхронное сообщение: отправитель не ждёт получателя, сообщение переживает его простой.
- Команда адресована одному получателю, событие сообщает факт неизвестному числу подписчиков.
- Гарантия доставки: «не более раза» теряет, «не менее раза» дублирует; «ровно один раз» на практике — «не менее раза» плюс идемпотентность.
- Идемпотентный потребитель делает дубликаты безвредными.
- Событие-уведомление заставляет потребителя звонить обратно; событие с состоянием переносит нужные данные.
- Для запросов пользователя синхронно, для фоновой работы и интеграции — асинхронно.

## Минимальный пример

```python
from collections import deque

class Mailer:
    def __init__(self): self.up = True; self.sent = []
    def send(self, to):
        if not self.up: raise ConnectionError("mailer is down")
        self.sent.append(to)

def place_order_sync(order_id, mailer):
    # the confirmation e-mail is part of the request
    mailer.send(f"customer-of-{order_id}")
    return f"order {order_id} placed"

class Broker:
    def __init__(self): self.queue = deque()
    def publish(self, msg): self.queue.append(msg)

def place_order_async(order_id, broker):
    broker.publish({"type": "OrderPlaced", "order_id": order_id})
    return f"order {order_id} placed"

def deliver(broker, mailer):
    while broker.queue:
        msg = broker.queue[0]
        try:
            mailer.send(f"customer-of-{msg['order_id']}")
        except ConnectionError:
            return                      # keep the message, try again later
        broker.queue.popleft()

mailer, broker = Mailer(), Broker()
mailer.up = False
try:
    print(place_order_sync(1, mailer))
except ConnectionError as e:
    print("sync:  order failed:", e)
print("async:", place_order_async(2, broker), "| queued:", len(broker.queue))
deliver(broker, mailer)
print("while mailer is down: queued", len(broker.queue), "sent", len(mailer.sent))
mailer.up = True
deliver(broker, mailer)
print("after recovery:       queued", len(broker.queue), "sent", len(mailer.sent))
```

Вывод:

```text
sync:  order failed: mailer is down
async: order 2 placed | queued: 1
while mailer is down: queued 1 sent 0
after recovery:       queued 0 sent 1
```

## Когда применять, а когда нет

- ✅ Синхронно: пользователь ждёт ответ, нужны данные сейчас (цена, остаток).
- ✅ Асинхронно: уведомления, интеграции, пересчёты, всё, что может подождать.
- ❌ Асинхронность ради моды: сложнее отладка и согласованность.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | синхронный и асинхронный обмен на моделях, доставка, идемпотентность |
| [2. Продвинутая](advanced.ru.md) | команды, события и запросы; брокеры, RPC, версии протоколов |
| [3. Экспертная](expert.ru.md) | семантика доставки, порядок, подвохи, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: декомпозиция](../02-decomposition/overview.ru.md)
- Следующий модуль: [04 · Данные в микросервисах](../04-data-management/overview.ru.md)
- [Коммуникация в распределённых системах](../../../distributed-systems/modules/03-communication/overview.ru.md)
- [Обмен сообщениями и события](../../../system-design/modules/08-messaging-and-events/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md), [RabbitMQ](../../../rabbitmq/overview.ru.md), [gRPC](../../../grpc-and-protobuf/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
