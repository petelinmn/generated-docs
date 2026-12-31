---
title: "13 · Events and webhooks"
lang: en
track: rest
kind: module
doc: overview
slug: 13-events-and-webhooks
part: 3
levels: [1, 2, 3, 4]
tags: [rest, webhooks, server-sent-events, hmac, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 13 · Events and webhooks

🌐 [Русский](overview.ru.md) · **English**

## In short

When a client needs to learn about an event, polling the server is wasteful. A **webhook** — the server itself sends a `POST` to the client's address. **SSE** (Server-Sent Events) — the client opens a connection and the server writes events into it. A webhook receiver checks the **signature** and the time and discards duplicates.

## Key ideas

- A webhook is for server-to-server, SSE for a client that connects by itself.
- Delivery is "at least once": retries and duplicates are normal.
- An HMAC signature confirms the sender and body integrity.
- The receiver answers fast and processes later.
- An SSE stream is resumed with `Last-Event-ID`.

## Minimal example

```text
POST /webhooks
Webhook-Timestamp: 1798761600
Webhook-Signature: <hex HMAC-SHA256>
```

## When to use it and when not

- ✅ Rare events that must be learned about quickly.
- ❌ A webhook does not fit a receiver without an address reachable from the network.

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | signature, duplicates, SSE |
| [2. Advanced](advanced.en.md) | retries, ordering, subscriptions, SSRF |
| [3. Expert](expert.en.md) | pitfalls, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [09 · Reliability](../09-reliability/overview.en.md), [10 · Security](../10-security/overview.en.md)
- In networking: [Real-time exchange and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md)
