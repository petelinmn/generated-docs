---
title: "Exercises: 13 · Events and webhooks"
lang: en
track: rest
kind: module
doc: exercises
slug: 13-events-and-webhooks
part: 3
tags: [rest, webhooks, server-sent-events, hmac, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 13 · Events and webhooks

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve them yourself before opening the hints. The exercises build on the code from the [basics](basics.en.md).

## 1. 🟢 Choosing the way

**Task:** polling, webhook, SSE or WebSocket: an accounting system learns about payments; a page shows export progress; a support chat.

<details><summary>Hint</summary>

Who can accept a connection and which way does the data flow?

</details>

<details><summary>Solution</summary>

A webhook; SSE (or polling); WebSocket.

</details>

## 2. 🟡 Two secrets

**Task:** during secret rotation accept signatures made with both the old and the new one.

<details><summary>Hint</summary>

`any` over a list of secrets.

</details>

<details><summary>Solution</summary>

```python
import hashlib
import hmac

SECRETS = [b"whsec_new", b"whsec_demo"]


def verify(timestamp, body, signature):
    signed = f"{timestamp}.".encode() + body
    return any(hmac.compare_digest(hmac.new(s, signed, hashlib.sha256).hexdigest(), signature) for s in SECRETS)


good = hmac.new(b"whsec_demo", b"1.x", hashlib.sha256).hexdigest()
print(verify("1", b"x", good), verify("1", b"y", good))
```

It prints `True False`. The old secret is removed after the switch.

</details>

## 3. 🔴 Deduplication that survives a restart

**Task:** describe the table and the receiver's order of actions.

<details><summary>Hint</summary>

The mark and the effect are one transaction.

</details>

<details><summary>Solution</summary>

A table `processed_events(id primary key, processed_at)`. In one transaction: insert `id`; on a key conflict answer `200`; otherwise make the changes and commit. External actions (emails) are queued in the same transaction. Old rows are deleted after a period longer than the retry period.

</details>
