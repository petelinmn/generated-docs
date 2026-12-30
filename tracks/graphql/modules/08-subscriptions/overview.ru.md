---
title: "Подписки"
lang: ru
track: graphql
kind: module
doc: overview
slug: 08-subscriptions
part: 2
levels: [1, 2, 3, 4]
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Подписки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Подписка — долгоживущая операция: клиент один раз описывает поля, а сервер присылает ответ на каждое событие.

## Ключевые идеи

- Источник событий — асинхронный поток.
- Каждое сообщение имеет форму обычного ответа.
- Транспорт выбирают отдельно: WebSocket или SSE.
- Подписчика надо уметь отключать.

## Минимальный пример

```graphql
subscription {
  orderChanged(id: "1") { status }
}
```

## Когда это нужно

- ✅ Статус заказа, чат, уведомления.
- ❌ Данные, которые меняются раз в сутки: достаточно опроса.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | операция subscription, поток событий, фильтрация, отписка |
| [2. Продвинутая теория](advanced.ru.md) | транспорты, масштабирование |
| [3. Экспертная теория](expert.ru.md) | потери и порядок, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 08-subscriptions level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 08-subscriptions level 6` |

## Связанные материалы

- Раньше: [03](../03-queries-and-mutations/overview.ru.md)
- Дальше: [09 · Кеширование](../09-caching-and-performance/overview.ru.md)
- [Веб-платформа](../../../web-platform/overview.ru.md), [Redis](../../../redis/overview.ru.md), [Kafka](../../../kafka/overview.ru.md)
