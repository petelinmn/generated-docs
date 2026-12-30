---
title: "Подписки: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 08-subscriptions
part: 2
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Подписки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-resolvers/overview.ru.md), асинхронные итераторы · **Время:** ~3 ч

## О чём этот модуль

Покупатель «Лавки чая» смотрит на страницу заказа и ждёт «доставлен». Опрашивать сервер каждые две секунды — тысячи пустых запросов.

К концу модуля читатель реализует подписку и понимает, что нужно для неё в продакшене.

## Модель

Подписка на газету против ежедневных походов к киоску: один раз сказать, что нужно, и получать по мере выхода.

```mermaid
sequenceDiagram
  participant C as client
  participant S as server
  participant B as event bus
  C->>S: subscription orderChanged(id: 1)
  B->>S: order 1 PAID
  S-->>C: data
  B->>S: order 2 PAID
  Note over S: filtered out
  B->>S: order 1 DELIVERED
  S-->>C: data, then complete
```

## Основные понятия

**Подписка** — третий вид операции.

**Асинхронный генератор** — функция, выдающая значения по мере появления (`yield`).

**Шина событий** — место, куда публикуют изменения.

**WebSocket** — двунаправленное соединение; **SSE** (Server-Sent Events) — поток от сервера по HTTP.

## Подготовка

Нужны Node.js и пакет `graphql`:

```bash
npm init -y
npm install graphql@17
```

## Подписка без сети

Транспорт отделён от выполнения, поэтому суть видно и без сервера: `subscribe` возвращает асинхронный поток ответов.

```js
import { buildSchema, parse, subscribe } from 'graphql';
import { on, EventEmitter } from 'node:events';

const schema = buildSchema(`
  type Order { id: ID! status: String! }
  type Query { ping: String }
  type Subscription { orderChanged(id: ID!): Order! }
`);

const bus = new EventEmitter();

const rootValue = {
  orderChanged: async function* ({ id }) {
    for await (const [order] of on(bus, 'order')) {
      if (order.id !== id) continue;
      yield { orderChanged: order };
      if (order.status === 'DELIVERED') return;
    }
  },
};

const stream = await subscribe({
  schema,
  rootValue,
  document: parse('subscription { orderChanged(id: "1") { status } }'),
});

setImmediate(() => {
  bus.emit('order', { id: '1', status: 'PAID' });
  bus.emit('order', { id: '2', status: 'PAID' });
  bus.emit('order', { id: '1', status: 'DELIVERED' });
});

for await (const message of stream) console.log(JSON.stringify(message));
console.log('listeners left:', bus.listenerCount('order'));
```

```text
{"data":{"orderChanged":{"status":"PAID"}}}
{"data":{"orderChanged":{"status":"DELIVERED"}}}
listeners left: 0
```

Разбор:

- Клиент получил два сообщения из трёх событий: событие заказа 2 отфильтровал резолвер.
- Каждое сообщение — обычный ответ с `data` только из запрошенных полей.
- После `DELIVERED` генератор вышел, цикл `for await` закончился.
- `listeners left: 0` — подписка на шину снята. Без этого каждый ушедший клиент оставлял бы обработчик, и память росла бы.

## Что добавляет сеть

Нужен транспорт: библиотека `graphql-ws` (WebSocket) или `graphql-sse`. Сервер должен аутентифицировать соединение, ограничивать число подписок и отписывать клиентов при разрыве.

> ⚠️ Проверить: сетевые транспорты здесь не запускались.

При нескольких экземплярах сервера событие может произойти не там, где висит подписчик, поэтому шина должна быть общей: Redis, Kafka и тому подобное.

## Когда использовать

| Способ | Когда |
|---|---|
| опрос (polling) | редкие изменения, простота |
| подписка по SSE | поток только от сервера, обычный HTTP |
| подписка по WebSocket | частые сообщения в обе стороны |
| push-уведомления | приложение закрыто |

## Попробуйте сами

<details>
<summary>Подпишитесь на заказ <code>"2"</code>.</summary>

Придёт одно сообщение, и поток останется открытым: события DELIVERED для него нет.

</details>

<details>
<summary>Отправьте событие до вызова <code>subscribe</code>.</summary>

Оно потеряется: подписка не хранит прошлое.

</details>

<details>
<summary>Добавьте в схему поле <code>id</code> в запрос подписки.</summary>

Оно появится в каждом сообщении.

</details>

## Ошибки новичка

- ❌ Считать подписку гарантированной доставкой.
- ❌ Шина в памяти при нескольких экземплярах.
- ❌ Не отписываться при разрыве.
- ❌ Проверять права только при подключении, а не при каждом событии.

## Итоги

- Подписка — поток ответов.
- Транспорт и шина — отдельные решения.
- Пропущенное восстанавливают запросом.

**Дальше:** как не выполнять одно и то же повторно — [модуль 09](../09-caching-and-performance/overview.ru.md).

## Связанные материалы

- [Redis](../../../redis/overview.ru.md), [RabbitMQ](../../../rabbitmq/overview.ru.md)

## Источники

- [Learn: Subscriptions](https://graphql.org/learn/subscriptions/)
- [graphql-ws](https://the-guild.dev/graphql/ws)
- [graphql-sse](https://the-guild.dev/graphql/sse)
