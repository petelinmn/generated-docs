---
title: "02 · REST constraints: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 02-rest-constraints
part: 1
tags: [rest, statelessness, http-caching, hateoas, richardson-maturity-model]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 02 · REST constraints: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Cache directives

| Directive | Meaning |
|---|---|
| `max-age=N` | the response is fresh for N seconds |
| `s-maxage=N` | the same, but only for shared caches |
| `no-cache` | may be stored, must be revalidated with the server before use |
| `no-store` | do not save |
| `private` | only the cache of a particular user |
| `public` | may be stored in a shared cache even if the request carried `Authorization` |
| `must-revalidate` | a stale copy must not be served without revalidation |

Personal data is marked `private` or `no-store`: otherwise a shared cache will give one customer's order to another.

## Vary

If a representation depends on a request header, the response lists those headers in `Vary`. A cache will serve a response with `Vary: Accept-Language` only to a request with the same language. Without `Vary` a French client gets the Russian copy.

## Where to keep authentication

| Option | Where the state is | Price |
|---|---|---|
| A token with data inside (JWT) | with the client | hard to revoke before it expires |
| An opaque token | in a shared storage | a storage lookup on every request |
| A cookie with a session identifier | in a shared storage | CSRF protection needed; strictly speaking, it is a session |

A strict reading of REST allows only requests that are self-sufficient for processing. In practice a shared session storage keeps the main property — any server handles any request — but adds a dependency.

## The Richardson maturity model

| Level | Sign | Example |
|---|---|---|
| 0 | one address, one method | `POST /api` with the action in the body |
| 1 | resources | `POST /orders/7` with the action in the body |
| 2 | HTTP methods and codes | `GET /orders/7`, `409` |
| 3 | links in responses | `_links.payment` |

The model is a convenient way to describe an API, not a scale of quality. Fielding considers hypermedia a mandatory part of REST, so level 2 is not REST in the strict sense.

## Best practices

- Decide the caching question for every resource explicitly.
- Issue an `ETag` where the client re-reads often.
- Name link relations by meaning (`payment`), not by address.
- Check permissions and whether an action is allowed on the server regardless of links.

## Common mistakes

- ❌ `public` on a response with personal data → ✅ `private` or `no-store`.
- ❌ An `ETag` that differs between servers for the same data → ✅ compute it from the content or the record version.
- ❌ Links the client does not read anyway, building addresses itself → ✅ agree that addresses are taken from responses, or do not spend effort on links.

## Related materials

- [REST architecture](../../../software-design/modules/15-rest-architecture/advanced.en.md)
- [Caching in system design](../../../system-design/overview.en.md)

## Sources

- [RFC 9111: Cache-Control](https://www.rfc-editor.org/rfc/rfc9111.html#name-cache-control)
- [M. Fowler: Richardson Maturity Model](https://martinfowler.com/articles/richardsonMaturityModel.html)
