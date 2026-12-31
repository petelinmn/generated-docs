---
title: "02 · REST constraints: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 02-rest-constraints
part: 1
tags: [rest, statelessness, http-caching, hateoas, richardson-maturity-model]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 02 · REST constraints: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

A cache looks up a stored response by method and URI, then takes `Vary` into account. A fresh response is served at once. A stale one is checked with a **conditional request**: the cache adds `If-None-Match` or `If-Modified-Since`. On `304` it updates the headers of the copy and serves the old body. A successful unsafe request (`POST`, `PUT`, `DELETE`) makes a cache on the path discard the copy of the same URI. Other caches do not learn of it, and copies of related URIs, such as the list of orders, remain.

## Reference

| Header | Purpose |
|---|---|
| `ETag: "v"` | a strong mark: the bytes are identical |
| `ETag: W/"v"` | a weak mark: the representations are equivalent in meaning |
| `If-None-Match` | perform if no mark matched; for reading gives `304` |
| `If-Match` | perform only if it matched; protection against a lost update, otherwise `412` |
| `Last-Modified`, `If-Modified-Since` | the same by time, with one-second precision |
| `Age` | how many seconds the response has spent in the cache |
| `Link: </orders/7/payment>; rel="payment"` | a link in a header (RFC 8288) |

`If-None-Match` compares marks with **weak** comparison and may contain a list. `If-Match` requires **strong** comparison.

Hypermedia formats: HAL (`application/hal+json`, `_links`), JSON:API, Siren. None is part of HTTP.

## Gotchas

### String comparison instead of parsing If-None-Match

The learning server compares the header value with the mark as strings. A list of two marks, one of which is right, does not give `304`:

```bash
curl -i http://127.0.0.1:8765/orders/7 -H 'If-None-Match: "x", "6ec760f60a5c"'
```

```text
HTTP/1.1 200 OK
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:58:18 GMT
Cache-Control: private, no-cache
ETag: "6ec760f60a5c"
Content-Type: application/json
Content-Length: 84

{"id": 7, "status": "paid", "total": 900, "_links": {"self": {"href": "/orders/7"}}}
```

The same happens with `W/"6ec760f60a5c"`, and a proxy compressing the response may make the mark weak. The response stays correct, but the cache stops saving traffic. Working code parses the header: splits by commas, drops `W/`, handles `*`.

### no-cache does not forbid storing

`Cache-Control: no-cache` allows saving a response and requires revalidation before every use. Secrets need `no-store`.

### No Cache-Control does not mean no cache

For a `200` response without an explicit lifetime a cache may assign freshness itself, for example from `Last-Modified`. The client then sees old data although the server "allowed nothing".

## Code review checklist

- [ ] The server does not keep in memory the step of a conversation with a client.
- [ ] Every read response has a meaningful `Cache-Control`.
- [ ] Personal responses do not get into a shared cache.
- [ ] Responses depending on headers declare `Vary`.
- [ ] `ETag` is the same on all instances.
- [ ] Whether an action is allowed is checked on the server even if no link was issued.

## Trade-offs and alternatives

Having no session enlarges requests: each carries credentials. Links enlarge responses and require the client to read them. A cache speeds things up and complicates debugging: a change is not visible at once. If there is one client updated together with the server, hypermedia often does not pay off.

## Interview questions

**1. What is REST?**

<details><summary>Answer</summary>

An architectural style for distributed hypermedia systems defined by a set of constraints. Not a protocol and not a standard.

</details>

**2. Does stateless mean without a database?**

<details><summary>Answer</summary>

No. Session state between requests is forbidden, resource state is stored.

</details>

**3. How does no-cache differ from no-store?**

<details><summary>Answer</summary>

`no-cache` — store and revalidate, `no-store` — do not store.

</details>

**4. What is Vary for?**

<details><summary>Answer</summary>

So that a cache distinguishes representations depending on request headers.

</details>

**5. What is HATEOAS?**

<details><summary>Answer</summary>

The client moves between states by links from responses, not by addresses known in advance.

</details>

**6. Must REST use JSON?**

<details><summary>Answer</summary>

No. A representation can be anything: HTML, XML, an image.

</details>

**7. Trick question: can REST be done without HTTP?**

<details><summary>Answer</summary>

The style is not tied to a protocol. In practice HTTP is almost always used because its semantics match the constraints.

</details>

**8. Do cookies violate statelessness?**

<details><summary>Answer</summary>

A cookie carrying a token with data does not. A cookie as a key to a session on the server does, strictly speaking. Fielding criticized exactly this use.

</details>

**9. When is 304 returned?**

<details><summary>Answer</summary>

For a conditional `GET` or `HEAD` when the representation has not changed. There is no body.

</details>

**10. What does the layering constraint give?**

<details><summary>Answer</summary>

Caches, gateways and balancers are added without changing the client.

</details>

## Cheat sheet

```text
personal data        Cache-Control: private, no-cache
secrets              Cache-Control: no-store
public catalogue     Cache-Control: public, max-age=60
revalidation         ETag + If-None-Match -> 304
safe update          ETag + If-Match      -> 412
```

## Related materials

- [REST architecture](../../../software-design/modules/15-rest-architecture/expert.en.md)

## Sources

- [RFC 9110: conditional requests](https://www.rfc-editor.org/rfc/rfc9110.html#name-conditional-requests)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111.html)
- [RFC 8288: Web Linking](https://www.rfc-editor.org/rfc/rfc8288.html)
