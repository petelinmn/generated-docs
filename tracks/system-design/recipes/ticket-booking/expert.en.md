---
title: "Ticket booking: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: ticket-booking
part: 3
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Ticket booking: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Payment and the hold

The dangerous moment: money taken but the hold expired. Options: a hold longer than the payment timeout; extend it when payment starts; authorize, confirm the seat, only then capture. In every case an automatic refund is needed.

## Scale

Events are independent: shard by `event_id`. One hot venue does not split that easily: a queue, splitting into sectors and a remaining counter for unseated tickets help.

## Failures

| Failure | Response |
|---|---|
| service dies after a hold | the hold expires by itself |
| payment succeeded, confirm failed | retry confirm idempotently or refund |
| stale seat map | `409` on hold, refresh the map |
| the queue is lost | ordering becomes unfair: persist the queue |

## The order of actions at payment

A reliable variant with a two-step payment ([authorisation and capture](../payment-system/expert.en.md)):

| Step | Action | If it fails |
|---|---|---|
| 1 | hold the seats | `409`, pick others |
| 2 | authorise the payment | the seats free up when the hold expires |
| 3 | confirm the seats with a conditional `UPDATE` (holder and expiry) | void the authorisation — no money was taken |
| 4 | capture | retry; on a final refusal put the seats back on sale |

The ticket is issued after step 4. A seat confirmed at step 3 must be distinguishable from a sold one (`confirming`), otherwise a refusal at step 4 leaves a ticket without payment.

## Reading the seat map

By the estimate in the basics there are about 200,000 reads per second and 50,000 seats. Sending the whole map every time is too expensive:

- the static geometry of the hall comes from a CDN and does not change;
- seat states are a bitmap: 50,000 seats at 1 bit is 6.25 KB before compression;
- the response is cached for 1–2 seconds at the edge: the origin gets one request per interval instead of all of them;
- changes can be pushed to subscribers (SSE), but a million open connections is a task of its own, see the [chat](../chat-messenger/overview.en.md).

Any map lags behind, so `409` on a hold is a normal answer, not a bug.

## Tickets without seats

A standing area has no seat rows, only a remaining count. A single `left` row becomes a point of contention: all transactions wait for each other. The count is split into parts (say 20 rows of 500), a purchase takes a random part and tries the next one if it is short. The price: "sold out" must be determined from the sum of the parts, and a large order may not fit into one.

## Alternatives for where the hold lives

| Where | Advantage | Drawback |
|---|---|---|
| a row in a relational database | one source of truth | the write load goes to the database |
| Redis with `SET NX` and TTL | fast, expiry built in | the sale still has to be recorded in the database; a hold can be lost on failover |
| one processor per event (queue, actor) | no contention inside a hall | the throughput of one thread; state recovery is needed |

## Interview questions

**1. How do you rule out double selling?**

<details><summary>Answer</summary>

An atomic conditional update or a row lock; a unique constraint.

</details>

**2. Why does a hold expire?**

<details><summary>Answer</summary>

Abandoned carts must not block seats.

</details>

**3. Optimistic or pessimistic locking for a blockbuster sale?**

<details><summary>Answer</summary>

Under heavy contention optimistic retries are costly; limiting the incoming flow helps.

</details>

**4. How do you resist bots?**

<details><summary>Answer</summary>

Per-user limits, checks when joining the queue, a cap on seats.

</details>

**5. Why not keep a transaction with `FOR UPDATE` while the buyer pays?**

<details><summary>Answer</summary>

Minutes of open transactions use up all the connections, and long transactions hinder the cleanup of old row versions. A hold is data with an expiry time, not a lock.

</details>

**6. Is a background job that releases expired holds needed?**

<details><summary>Answer</summary>

Not for correctness: the `UPDATE` condition treats an expired hold as free. It is needed so that the map and counters do not show as taken what can already be bought.

</details>

**7. How do you check there are no double sales?**

<details><summary>Answer</summary>

A load test with many buyers for few seats, then a check: no more sold than there are seats, and at most one ticket per seat. In the database there is also a unique index on tickets over `(event_id, seat_id)`.

</details>

**8. A trick: does `SERIALIZABLE` without retries save you?**

<details><summary>Answer</summary>

It prevents a double sale, but some transactions end with a serialisation error. Without a retry the buyer gets an error instead of an answer.

</details>

**9. What happens to the queue when the tickets are gone?**

<details><summary>Answer</summary>

Tell everyone waiting at once and stop admitting. Otherwise a million people keep standing and loading the system.

</details>

**10. How do you order the queue fairly for those who arrived before the opening?**

<details><summary>Answer</summary>

Everyone who arrived before the start gets a random order, later arrivals are ordered by time. Then there is no point in refreshing the page at the right millisecond.

</details>

## Code review checklist

- [ ] Checking and taking a seat is one atomic operation, not a read followed by a write.
- [ ] The number of changed rows is compared with the number of seats requested.
- [ ] No transaction stays open while a card is typed or a provider is called.
- [ ] The expiry of a hold is computed from one clock (the database's or one service's).
- [ ] Confirmation is idempotent and checks the holder and expiry; a refusal leads to a void or refund.
- [ ] The booking API checks the queue pass and the per-buyer seat limit.

## Related materials

- [Payment system](../payment-system/overview.en.md)
- [Rate limiter](../distributed-rate-limiter/overview.en.md)

## Sources

- [Throttling pattern](https://learn.microsoft.com/azure/architecture/patterns/throttling)
