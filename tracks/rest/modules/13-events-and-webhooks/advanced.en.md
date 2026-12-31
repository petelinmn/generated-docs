---
title: "13 · Events and webhooks: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 13-events-and-webhooks
part: 3
tags: [rest, webhooks, server-sent-events, hmac, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 13 · Events and webhooks: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Sender retries

- Any response other than `2xx`, and a timeout, is a reason to retry.
- Pauses grow: minutes, then hours; after a day or two the event is set aside.
- A delivery log and manual redelivery are needed.
- A subscription that fails for long is disabled and its owner is told.

So that an event is not lost between writing to the database and sending, it is written in the same transaction (**transactional outbox**) and sent by a separate process.

## Ordering

Retries and parallel sending reorder events: `shipped` may arrive before `paid`. Options: a version number of the object in the event and discarding old ones; a "thin" event with only an identifier, after which the receiver asks for the current state.

## Event content

```json
{"id": "evt_1", "type": "order.paid", "createdAt": "2026-12-31T10:00:00Z", "data": {"orderId": 17}}
```

The format can follow CloudEvents. The set of events is as much a [contract](../12-versioning-and-evolution/basics.en.md) as API responses.

## Subscriptions

A subscription is a resource: `POST /webhook-endpoints` with an address and a list of types. The secret is issued at creation and rotated with an overlap: both are accepted for a while.

## Sender security

The client sets the address and your server makes the request — that is a ready-made [SSRF](../../../application-security/modules/06-ssrf/overview.en.md). Needed: HTTPS only, internal and special addresses forbidden after name resolution, no following of redirects, a short timeout.

## Running SSE

- Proxies may buffer the response: buffering is turned off.
- Comments (a line with `:`) every few seconds keep intermediaries from closing the connection.
- Over HTTP/1.1 a browser limits the number of connections to one host; HTTP/2 multiplexes them.
- `EventSource` cannot set `Authorization`: cookies or `fetch` with stream reading are used.

## Best practices

- A fast `2xx`, the work in a queue.
- A table of processed `id`s with a retention period.
- Periodic reconciliation through the API in case of losses.
- Event types, retries and the signature are documented.

## Common mistakes

- ❌ A signature over parsed JSON → ✅ over the original bytes.
- ❌ `id` recorded before processing, which then failed → ✅ in one transaction with the result.
- ❌ Secret data in an event → ✅ an identifier and an API request.

## Related materials

- [Event-driven architecture](../../../microservices/modules/08-event-driven/overview.en.md)

## Sources

- [CloudEvents](https://cloudevents.io/)
- [OWASP: SSRF Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html)
