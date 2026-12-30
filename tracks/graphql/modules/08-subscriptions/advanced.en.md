---
title: "Subscriptions: advanced"
lang: en
track: graphql
kind: module
doc: advanced
slug: 08-subscriptions
part: 2
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Subscriptions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Recovery after a break

Order: subscribe, then query the current state and drop outdated events by version.

## Filtering

Subscribing to the topic `order:1` in the bus is cheaper than filtering all events in every subscriber.

## A slow consumer

The message queue grows; set a bound and disconnect or drop old ones.

## Common mistakes

- ❌ One subscription to "everything" filtered on the client.

## Related materials

- [Microservices](../../../microservices/overview.en.md)

## Sources

- [Spec: Subscription](https://spec.graphql.org/September2025/#sec-Subscription)
