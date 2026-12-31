---
title: "Quiz: 13 · Events and webhooks"
lang: en
track: rest
kind: module
doc: quiz
slug: 13-events-and-webhooks
part: 3
tags: [rest, webhooks, server-sent-events, hmac, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 13 · Events and webhooks

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who makes the request with a webhook?

- A) the client to the server on a schedule
- B) the server to the client's address
- C) the browser
- D) a proxy

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What does send.py print on the second line?

<details><summary>Answer</summary>

`repeat     (200, 'duplicate')` → [Basics](basics.en.md)

</details>

## 3. 🟢 The `Content-Type` of an SSE stream?

<details><summary>Answer</summary>

`text/event-stream`. → [Basics](basics.en.md)

</details>

## 4. 🟢 How does the server know what to resend after a break?

<details><summary>Answer</summary>

From `Last-Event-ID`. → [Basics](basics.en.md)

</details>

## 5. 🟡 Events arrived out of order. What helps?

- [ ] A) an object version in the event
- [ ] B) requesting the current state
- [ ] C) a longer timeout
- [ ] D) removing the signature

<details><summary>Answer</summary>

**A, B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is a transactional outbox?

<details><summary>Answer</summary>

Writing the event in the same transaction as the data change. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What risk does a webhook address from a client carry?

<details><summary>Answer</summary>

SSRF. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake

```python
if signature == expected:
    handle(json.loads(body))
    return 200
```

<details><summary>Answer</summary>

A comparison that is not constant-time, no time check or deduplication, long work before answering. → [Basics](basics.en.md)

</details>

## 9. 🔴 The receiver recorded `id` and crashed before processing. What happens to the retry?

<details><summary>Answer</summary>

It is taken for a duplicate and the event is lost. → [Expert](expert.en.md)

</details>

## 10. 🔴 What does `EventSource` do on receiving `204`?

- A) reconnects at once
- B) stops reconnecting
- C) waits for `retry`
- D) fires `message`

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: how not to lose events if the receiver was unavailable for a day?

<details><summary>Key points of the answer</summary>

- Long retries and a delivery log.
- Manual redelivery.
- An API address listing events with a cursor for reconciliation.

</details>
