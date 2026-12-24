---
title: "Exercises: Service communication"
lang: en
track: microservices
kind: module
doc: exercises
slug: 03-communication
part: 1
tags: [communication, synchronous, asynchronous, idempotency, delivery-guarantees, events]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Service communication

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An idempotent consumer

**Task:** Complete a handler that does not repeat the effect when the same message id is delivered again.

**Expected result:**

3 effects from 5 deliveries

<details><summary>Hint</summary>

Keep a set of already processed ids.

</details>

<details><summary>Solution</summary>

```python
processed, effects = set(), 0

def handle(message_id: str) -> None:
    global effects
    if message_id in processed:
        return
    processed.add(message_id)
    effects += 1

for mid in ["a", "b", "a", "c", "b"]:
    handle(mid)
print(effects, "effects from 5 deliveries")
```

```text
3 effects from 5 deliveries
```

In a real system the set is stored in the database and updated in the same transaction as the result.

</details>

## 2. 🟡 Choosing a style

**Task:** For five shop operations choose a style (synchronous query, command in a queue or event) and explain: price check, stock reservation, confirmation e-mail, recommendation recalculation, card payment.

<details><summary>Hint</summary>

Ask: is the result needed at once, is there one executor, do many care.

</details>

<details><summary>Solution</summary>

- Price check: a **synchronous query**, the user waits, the data is needed now.
- Stock reservation: a **synchronous call or a command**, the result is needed to continue checkout; with an asynchronous variant a saga is needed ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)).
- Confirmation e-mail: an **event** `OrderPlaced`, checkout must not depend on mail.
- Recommendation recalculation: an **event**, many are interested, no urgency.
- Card payment: a **synchronous query**, the result is needed at once; retries are made with an idempotency key.

</details>

## 3. 🔴 Order within partitions

**Task:** Describe what happens if the events `OrderCreated` and `OrderCancelled` of one order land in different partitions, and how to fix it.

<details><summary>Hint</summary>

Order is guaranteed only within a partition.

</details>

<details><summary>Solution</summary>

Consumers of different partitions work independently, so `OrderCancelled` may be processed before `OrderCreated`: the cancellation will not find the order or will be lost, and then the creation "revives" it. The fix: the partition key is the order identifier, so all events of an order go to one partition and are processed in order; additionally the consumer checks the entity version and discards stale events.

</details>
