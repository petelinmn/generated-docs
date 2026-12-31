---
title: "08 · Caching and concurrency: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 08-caching-and-concurrency
part: 2
tags: [rest, http-caching, etag, conditional-requests, optimistic-locking]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 08 · Caching and concurrency: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

Tags are **strong** (`"abc"`: byte-for-byte equality) or **weak** (`W/"abc"`: equivalent content). `If-None-Match` compares weakly — the `W/` prefix is disregarded; `If-Match` requires a strong match. A proxy that compresses responses on the fly may turn a strong tag into a weak one, and then `If-Match` stops matching.

`If-None-Match` accepts a list of tags and `*`. `If-Match: *` is true when the resource has a current representation.

## Reference

| Header | Method | When the condition is false |
|---|---|---|
| `If-None-Match` | `GET`, `HEAD` | `304` |
| `If-None-Match` | others | `412` |
| `If-Match` | writes | `412` |
| `If-Modified-Since` | `GET`, `HEAD` | `304` |
| `If-Unmodified-Since` | writes | `412` |
| `If-Range` | `Range` | the whole body is sent |

Evaluation order: `If-Match`, then `If-Unmodified-Since`, then `If-None-Match`, then `If-Modified-Since`, then `If-Range`.

## Pitfalls

### A weak tag is not recognised

```bash
curl -i http://127.0.0.1:8765/products/1 -H 'If-None-Match: W/"5c4e55cb"'
```

```text
HTTP/1.1 200 OK
ETag: "5c4e55cb"
```

It should be `304`: the server compares whole strings. The same happens with a list of tags and with `*`.

### If-Match: *

```bash
curl -i -X PUT http://127.0.0.1:8765/products/1 -H 'If-Match: *' -d '{}'
```

The training server answers `412`, although the product exists and by the RFC the condition is true.

### max-age and writes

After one client's `PUT` others see the old price from their caches for up to a minute. `If-Match` protects their write, not their eyes.

## Code review checklist

- [ ] Responses have a deliberate `Cache-Control`.
- [ ] Personal data does not reach a shared cache.
- [ ] `Vary` lists every header that affects the body.
- [ ] The tag depends only on state and representation.
- [ ] Tag comparison and write are indivisible.
- [ ] Parsing of `If-None-Match` handles a list, `W/` and `*`.
- [ ] The client re-reads the resource after `412`.

## Trade-offs and alternatives

A long `max-age` unloads the server and shows old data. Revalidation is exact but goes over the network every time. A version in the request body instead of `If-Match` is simpler for some clients, but intermediaries and standard libraries do not understand it. With frequent conflicts the optimistic scheme produces a chain of `412`: then the model is changed — for example, an action "decrease the stock" instead of overwriting the product.

## Interview questions

**1. How does no-cache differ from no-store?**

<details><summary>Answer</summary>

`no-cache` allows storing but requires revalidation; `no-store` forbids storing.

</details>

**2. What does 304 save?**

<details><summary>Answer</summary>

Transfer of the body; the request and server processing remain.

</details>

**3. What is a lost update?**

<details><summary>Answer</summary>

A write based on an old version erases changes made after the read.

</details>

**4. 412 and 409?**

<details><summary>Answer</summary>

`412` — a request condition failed; `409` — a conflict with the resource state.

</details>

**5. What is 428 for?**

<details><summary>Answer</summary>

So that clients cannot write blindly.

</details>

**6. Strong and weak tags?**

<details><summary>Answer</summary>

Byte equality versus semantic equivalence; `If-Match` uses only the strong one.

</details>

**7. What is Vary for?**

<details><summary>Answer</summary>

So a cache distinguishes variants that depend on request headers.

</details>

**8. Trick question: does If-Match by itself remove the race?**

<details><summary>Answer</summary>

No: the server has to check and write indivisibly.

</details>

**9. How to cache a collection?**

<details><summary>Answer</summary>

With a short period or revalidation: writing to an item does not drop the copy of the list.

</details>

**10. Can a response to POST be cached?**

<details><summary>Answer</summary>

The specification allows it with explicit freshness and `Content-Location`, but in practice caches almost never do.

</details>

## Cheat sheet

```text
read:  ETag + Cache-Control → If-None-Match → 304
write: If-Match → 200 | 412 ; no header → 428
create only: If-None-Match: *
```

## Related materials

- [Races in business logic](../../../application-security/modules/12-business-logic-and-races/overview.en.md)

## Sources

- [RFC 9110: ETag](https://www.rfc-editor.org/rfc/rfc9110.html#name-etag)
- [RFC 9110: Evaluation of Preconditions](https://www.rfc-editor.org/rfc/rfc9110.html#name-evaluation-of-preconditions)
- [RFC 9111](https://www.rfc-editor.org/rfc/rfc9111.html)
