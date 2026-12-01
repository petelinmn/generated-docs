---
title: "Transactional outbox"
lang: ru
track: rabbitmq
kind: recipe
doc: overview
slug: outbox
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq,outbox,publisher-confirms,idempotent-consumer,transactions]
versions: "RabbitMQ 4.4.1; pika 1.5.0; SQLite"
status: draft
updated: 2026-12-01
---

# Transactional outbox

🌐 **Русский** · [English](overview.en.md)

> Событие записывается в базу той же транзакцией, что и данные, а отдельный процесс публикует его в брокер.

## Ключевые идеи

- Нельзя атомарно записать в базу и опубликовать в брокер: нужен посредник — таблица outbox.
- Запись помечается отправленной только после подтверждения брокера.
- Доставка получается «минимум один раз».
- Получатель отсеивает повторы по `message_id`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | схема, relay, получатель |
| [2. Продвинутая теория](advanced.ru.md) | параллельные relay, порядок, очистка |
| [3. Экспертная теория](expert.ru.md) | альтернативы, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rabbitmq outbox level 5` |
| 6. Тесты | пока не созданы — `/learn rabbitmq outbox level 6` |

## Связанные материалы

- [05 · Надёжность](../../modules/05-reliability/overview.ru.md)
- [Outbox в PostgreSQL](../../../postgresql/recipes/outbox/overview.ru.md)
- [System design: распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
