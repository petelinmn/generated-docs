---
title: "Subscriptions: basics"
lang: en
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

# Subscriptions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-resolvers/overview.en.md), async iterators · **Time:** ~3 h

## What this module is about

A Tea Shop buyer watches the order page waiting for "delivered". Polling every two seconds is thousands of empty requests.

By the end you can implement a subscription and understand what production needs for it.

## The model

A newspaper subscription against daily trips to a kiosk: say once what you need and receive it as issued.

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

## Key concepts

**A subscription** is the third kind of operation.

**An async generator** is a function yielding values as they appear.

**An event bus** is where changes are published.

**WebSocket** is a two-way connection; **SSE** (Server-Sent Events) is a server stream over HTTP.

## Setup

Node.js and the `graphql` package are needed:

```bash
npm init -y
npm install graphql@17
```

## A subscription without a network

Transport is separate from execution, so the essence is visible without a server: `subscribe` returns an asynchronous stream of responses.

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

Reading it:

- The client got two messages out of three events: the resolver filtered the event of order 2.
- Each message is an ordinary response with `data` of only the asked fields.
- After `DELIVERED` the generator returned and the `for await` loop ended.
- `listeners left: 0` — the bus subscription is removed. Without that every departed client would leave a handler and memory would grow.

## What the network adds

A transport is needed: the `graphql-ws` library (WebSocket) or `graphql-sse`. The server must authenticate the connection, limit the number of subscriptions and unsubscribe clients on disconnect.

> ⚠️ Check: network transports were not run here.

With several server instances an event may happen elsewhere than where the subscriber hangs, so the bus must be shared: Redis, Kafka and the like.

## When to use it

| Way | When |
|---|---|
| polling | rare changes, simplicity |
| subscription over SSE | a server-only stream, plain HTTP |
| subscription over WebSocket | frequent messages both ways |
| push notifications | the app is closed |

## Try it yourself

<details>
<summary>Subscribe to order <code>"2"</code>.</summary>

One message arrives and the stream stays open: there is no DELIVERED event for it.

</details>

<details>
<summary>Emit an event before calling <code>subscribe</code>.</summary>

It is lost: a subscription keeps no history.

</details>

<details>
<summary>Add the field <code>id</code> to the subscription query.</summary>

It appears in every message.

</details>

## Beginner mistakes

- ❌ Treating a subscription as guaranteed delivery.
- ❌ An in-memory bus with several instances.
- ❌ Not unsubscribing on disconnect.
- ❌ Checking rights only on connect, not on each event.

## Summary

- A subscription is a stream of responses.
- Transport and bus are separate decisions.
- Missed data is recovered with a query.

**Next:** how not to execute the same thing again — [module 09](../09-caching-and-performance/overview.en.md).

## Related materials

- [Redis](../../../redis/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md)

## Sources

- [Learn: Subscriptions](https://graphql.org/learn/subscriptions/)
- [graphql-ws](https://the-guild.dev/graphql/ws)
- [graphql-sse](https://the-guild.dev/graphql/sse)
