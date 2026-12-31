---
title: "13 · Events and webhooks: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 13-events-and-webhooks
part: 3
tags: [rest, webhooks, server-sent-events, hmac, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 13 · Events and webhooks: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

The string `timestamp.body` is signed: if the time were not part of the signature, it could be replaced and an old message replayed. A 300-second window is a compromise between clock skew and the time available for replay; inside the window only deduplication by `id` catches a repeat.

An SSE stream is always UTF-8. Several `data:` lines are joined with a newline. The `id` field is remembered by the client and sent in `Last-Event-ID`. A `204` response asks `EventSource` to stop reconnecting.

## SSE reference

| Field | Meaning |
|---|---|
| `data` | the event content |
| `event` | the type name, `message` by default |
| `id` | the position in the stream |
| `retry` | reconnect pause, ms |
| `:` at the start | a comment |

## Pitfalls

### The memory of duplicates does not survive a restart

After restarting the training server the same event gets `204` again. The same happens with several receiver instances without shared storage.

### id recorded before processing

If the receiver added `id` to the list and crashed, the retry is taken for a duplicate and the event is lost. The mark and the effect have to be committed together.

### An event without data is not delivered

A block with only `event:` and `id:` does not call a handler in the browser, although `id` is remembered.

### A newline in the data

A value with a newline tears the event apart: each line starts with `data:`, or the value is serialised into single-line JSON.

## Code review checklist

- [ ] The signature is checked over raw bytes with a constant-time comparison.
- [ ] The time is part of the signature and is checked.
- [ ] Deduplication is durable and shared between instances.
- [ ] The response is sent before long work.
- [ ] The subscriber address is checked against SSRF.
- [ ] Events can be queried and redelivered.

## Trade-offs and alternatives

A "fat" event saves a request and carries data that goes stale; a "thin" one always leads to the current state at the cost of an API call. A webhook is simple to integrate and hard to send reliably. A broker gives ordering and storage inside a system, but it is usually not exposed outside.

## Interview questions

**1. Webhook or polling?**

<details><summary>Answer</summary>

A webhook for rare events and a reachable receiver; polling is simpler and needs no incoming connections.

</details>

**2. How to verify that a webhook is genuine?**

<details><summary>Answer</summary>

HMAC over body and time with a shared secret, or an asymmetric signature.

</details>

**3. Why is the time in the signature?**

<details><summary>Answer</summary>

Against replaying an intercepted message.

</details>

**4. Is exactly-once delivery guaranteed?**

<details><summary>Answer</summary>

No; a single effect is achieved by deduplication.

</details>

**5. What to answer to a duplicate?**

<details><summary>Answer</summary>

`2xx`.

</details>

**6. SSE or WebSocket?**

<details><summary>Answer</summary>

SSE is server-only over plain HTTP; WebSocket goes both ways.

</details>

**7. How to recover after an SSE break?**

<details><summary>Answer</summary>

`Last-Event-ID` and stored history.

</details>

**8. Trick question: does HTTPS make the signature unnecessary?**

<details><summary>Answer</summary>

No: TLS protects the channel but does not tell the receiver who sent the request.

</details>

**9. What is an outbox?**

<details><summary>Answer</summary>

The event is written in the transaction with the data and sent later.

</details>

**10. Why is a subscriber address dangerous?**

<details><summary>Answer</summary>

The server can be made to call into the internal network.

</details>

## Cheat sheet

```text
webhook: raw body + timestamp → HMAC → compare_digest → dedupe by id → 2xx → process
SSE: id / event / data / retry ; reconnect with Last-Event-ID
```

## Related materials

- [Messaging](../../../system-design/modules/08-messaging-and-events/overview.en.md)

## Sources

- [HTML Standard: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [Python: hmac.compare_digest](https://docs.python.org/3/library/hmac.html#hmac.compare_digest)
