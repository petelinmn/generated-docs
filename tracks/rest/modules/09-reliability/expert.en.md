---
title: "09 · Reliability: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 09-reliability
part: 2
tags: [rest, idempotency, retries, rate-limiting, long-running-operations]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 09 · Reliability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

The server keeps a "body, result" pair in `seen`; `None` instead of a result means "running". There are three states: no key, claimed, done. Everything that moves a key from "claimed" to "none" or "done" has to happen on failure too — otherwise the key gets stuck.

The `Idempotency-Key` header is not a standard yet: it is a draft of the HTTPAPI working group, and APIs that support it differ in details. The draft suggests `400` for a missing required key, `409` while the first request is unfinished and `422` for reuse with another body.

## Reference

| Code | Meaning here |
|---|---|
| `202` | accepted for processing |
| `303` | the result is ready, see another address |
| `409` | the operation with this key is still running |
| `422` | the key was used with another request |
| `429` | the limit is exceeded |
| `503` | the service temporarily cannot |

`Retry-After` is seconds or an HTTP date.

## Pitfalls

### A key gets stuck after a failure

```bash
curl -i -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-3' -d 'oops'
curl -i -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-3' -d 'oops'
```

The first request ends without a response (`curl: (52)`): `json.loads` raised. The second:

```text
HTTP/1.1 409 Conflict

{"title": "The first request is still running", "status": 409}
```

Nothing is running, yet the key is claimed forever.

### Comparing bodies as strings

`{"order":17,"amount":1400}` and the same object with spaces are different strings, and the retry gets `422`. Either the client repeats byte for byte or the server compares the parsed value.

### Time comes from a monotonic clock

The limit measures pauses with `time.monotonic()`: changing the system clock neither grants nor takes away quota.

## Code review checklist

- [ ] The key is claimed atomically before side effects.
- [ ] A failure releases the key or leaves it in a resolvable state.
- [ ] Keys are separated by client and expire.
- [ ] Retries are bounded, with a pause and jitter.
- [ ] `429` and `503` carry `Retry-After`.
- [ ] A long operation has final states.

## Trade-offs and alternatives

"Exactly once" over a network is not guaranteed; one gets at-least-once delivery and a single effect through deduplication. A key requires storage and rules for cleaning it. `PUT /payments/{uuid}` solves the same without a separate header when the client may choose the identifier. Polling is simple and wasteful; [webhooks](../13-events-and-webhooks/basics.en.md) are faster but need an address on the client side.

## Interview questions

**1. A request timed out. Was it performed?**

<details><summary>Answer</summary>

Unknown.

</details>

**2. Who creates the idempotency key?**

<details><summary>Answer</summary>

The client, once per intent.

</details>

**3. How to protect against simultaneous retries?**

<details><summary>Answer</summary>

Claim the key atomically: a unique index or a lock.

</details>

**4. Why jitter in pauses?**

<details><summary>Answer</summary>

So that clients do not come back in a wave.

</details>

**5. 429 or 503?**

<details><summary>Answer</summary>

`429` — this client's limit, `503` — a service problem.

</details>

**6. How does a token bucket work?**

<details><summary>Answer</summary>

Tokens are refilled at a constant rate up to the capacity; a request spends a token.

</details>

**7. What to answer to a GET of a failed operation?**

<details><summary>Answer</summary>

`200` with status `failed` and a description of the error.

</details>

**8. Trick question: does a key give exactly-once delivery?**

<details><summary>Answer</summary>

No: there can be many requests, the effect is single — and only where deduplication reaches.

</details>

**9. What about an external payment gateway?**

<details><summary>Answer</summary>

Pass it an idempotency key and reconcile unfinished operations.

</details>

**10. Why are retries at all layers dangerous?**

<details><summary>Answer</summary>

The number of requests multiplies and worsens the overload.

</details>

## Cheat sheet

```text
Idempotency-Key: <uuid>
429 + Retry-After: <seconds>
202 + Location: /operations/{id} → running | succeeded | failed
```

## Related materials

- [Messaging](../../../system-design/modules/08-messaging-and-events/overview.en.md)

## Sources

- [IETF draft: Idempotency-Key](https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/)
- [RFC 9110: Idempotent Methods](https://www.rfc-editor.org/rfc/rfc9110.html#name-idempotent-methods)
