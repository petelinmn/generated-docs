---
title: "Очередь задач с повторами"
lang: ru
track: rabbitmq
kind: recipe
doc: overview
slug: task-queue-with-retries
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq,work-queue,retry,dead-letter-exchange,quorum-queue,backoff]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Очередь задач с повторами

🌐 **Русский** · [English](overview.en.md)

> Задача, которая не удалась, повторяется с задержкой ограниченное число раз, а затем откладывается для разбора.

## Ключевые идеи

- Очередь без потребителей с TTL и dead-letter возвращает сообщение позже.
- Номер попытки передаётся в заголовке.
- Сначала подтверждённая публикация копии, потом ack оригинала.
- Исчерпавшие попытки уходят в «парковочную» очередь.
- С 4.3 у quorum-очередей есть встроенный отложенный повтор.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальное решение |
| [2. Продвинутая теория](advanced.ru.md) | надёжность и встроенный повтор |
| [3. Экспертная теория](expert.ru.md) | альтернативы, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rabbitmq task-queue-with-retries level 5` |
| 6. Тесты | пока не созданы — `/learn rabbitmq task-queue-with-retries level 6` |

## Связанные материалы

- [06 · Dead-lettering и повторы](../../modules/06-dead-lettering-and-retries/overview.ru.md), [05 · Надёжность](../../modules/05-reliability/overview.ru.md)
- [Очередь заданий в SQL Server](../../../mssql/recipes/job-queue/overview.ru.md)
- [Фоновые задачи в C#](../../../csharp/recipes/background-jobs/overview.ru.md)
