---
title: "Потребитель с повторами и dead-letter-темой"
lang: ru
track: kafka
kind: recipe
doc: overview
slug: consumer-with-retries
part: 2
levels: [1, 2, 3, 4]
tags: [kafka, retry, dead-letter-queue, error-handling, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Потребитель с повторами и dead-letter-темой

🌐 **Русский** · [English](overview.en.md)

> Как обработать сбой, не останавливая партицию и не теряя сообщения: повторы, отложенные темы и dead-letter-тема.

## Коротко

Ошибки делятся на временные (повторить) и постоянные (убрать в сторону). Повторы на месте сохраняют порядок, но задерживают партицию; темы повторов освобождают её ценой порядка. Всё, что не удалось, уходит в dead-letter-тему с причиной и координатами источника, и только потом фиксируется смещение. Примеры выполнены на Kafka 4.3.1.

## Ключевые идеи

- Сначала запишите в DLT, потом фиксируйте смещение.
- Постоянные ошибки не повторяют.
- Повторы с растущей задержкой и пределом.
- Возможны повторные доставки — обработчик должен быть идемпотентным.
- DLT без наблюдения и процедуры разбора — это корзина.

## Минимальный пример

```python
outcome, attempt = process(msg)
if outcome != "ok":
    send("orders.dlt", msg.value(), headers={"error": outcome})
consumer.commit(message=msg, asynchronous=False)
```

## Когда использовать и когда нет

| Требование | Стратегия |
|---|---|
| Строгий порядок по ключу | повторы на месте; при постоянной ошибке — остановить и разобрать |
| Порядок не важен, сбои временные | темы повторов с задержками |
| Сообщение очередь-подобное, нужны повторы из коробки | брокер очередей или share groups |
| Сбой всей зависимости | приостановить чтение (pause), а не складывать всё в DLT |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | классификация ошибок, повторы на месте и DLT |
| [2. Продвинутая теория](advanced.ru.md) | темы повторов с задержкой, заголовки, идемпотентность и возврат из DLT |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka consumer-with-retries level 5` |
| 6. Тесты | пока не создан — `/learn kafka consumer-with-retries level 6` |

## Связанные материалы

- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)
- [RabbitMQ: очередь задач с повторами](../../../rabbitmq/recipes/task-queue-with-retries/overview.ru.md)
- [System design: ретраи и таймауты](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
