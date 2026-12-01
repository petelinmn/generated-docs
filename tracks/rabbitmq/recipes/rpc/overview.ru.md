---
title: "RPC поверх RabbitMQ"
lang: ru
track: rabbitmq
kind: recipe
doc: overview
slug: rpc
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq,rpc,correlation-id,direct-reply-to,timeout]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# RPC поверх RabbitMQ

🌐 **Русский** · [English](overview.en.md)

> Запрос и ответ через брокер: очередь запросов, адрес ответа и идентификатор корреляции.

## Ключевые идеи

- `reply_to` говорит серверу, куда отвечать, `correlation_id` связывает ответ с запросом.
- Direct reply-to избавляет от объявления очереди ответов.
- Таймаут на клиенте обязателен.
- Ошибку возвращают явно, а не молчанием.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сервер и клиент |
| [2. Продвинутая теория](advanced.ru.md) | таймауты, ошибки, идемпотентность |
| [3. Экспертная теория](expert.ru.md) | альтернативы, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rabbitmq rpc level 5` |
| 6. Тесты | пока не созданы — `/learn rabbitmq rpc level 6` |

## Связанные материалы

- [04 · Шаблоны обмена сообщениями](../../modules/04-messaging-patterns/overview.ru.md)
- [System design: проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
