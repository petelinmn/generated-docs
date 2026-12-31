---
title: "08 · Caching and concurrency: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 08-caching-and-concurrency
part: 2
tags: [rest, http-caching, etag, conditional-requests, optimistic-locking]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 08 · Caching and concurrency: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Cache-Control directives

| Response directive | Meaning |
|---|---|
| `max-age=N` | fresh for N seconds |
| `s-maxage=N` | the same for shared caches, overrides `max-age` |
| `no-cache` | may be stored, used only after revalidation |
| `no-store` | do not store |
| `private` | only a single user's cache |
| `public` | shared caches allowed |
| `must-revalidate` | never serve a stale copy without revalidation |
| `stale-while-revalidate=N` | serve stale and refresh in the background (RFC 5861) |

`no-cache` and `no-store` are confused most often.

## Vary

A cache keys a response by method and address. When the body depends on a request header, the server names it:

```text
Vary: Accept, Accept-Language
```

Without it a Russian-speaking buyer gets the English copy. Different representations must have different `ETag`s.

## Invalidation

A successful unsafe request (`PUT`, `POST`, `DELETE`) makes a cache it passed through drop the copy of that address. Other caches and related addresses (the `/products` list) do not learn about it. Hence the choice: a short `max-age`, revalidation on every request (`no-cache`) or an explicit CDN purge.

## Last-Modified

A modification date with `If-Modified-Since` / `If-Unmodified-Since` is a fallback with one-second precision. `ETag` is more precise; when `If-None-Match` is present the date condition is ignored.

## Conditional creation

`PUT /products/green-7` with `If-None-Match: *` means "create only if it does not exist yet". Otherwise `412`.

## Which code for a conflict

| Code | When |
|---|---|
| `412` | a condition from a header failed |
| `428` | a condition is required but was not sent |
| `409` | a conflict with the state without a conditional header, for example a version in the body |

## Best practices

- A cache policy is defined for every resource.
- A version column is a convenient source of the tag, so the whole object is not read.
- `304` repeats `ETag`, `Cache-Control` and `Vary`.
- Fields that change at different rates are moved to separate resources: `/products/1` and `/products/1/stock`.

## Common mistakes

- ❌ A tag made from the response generation time → ✅ from the resource state.
- ❌ Different servers compute different tags → ✅ a shared algorithm.
- ❌ A response to a request with `Authorization` marked `public` without a reason → ✅ do not share by default.

## Related materials

- [Caching in ASP.NET Core](../../../aspnet-core/modules/12-caching/overview.en.md)

## Sources

- [RFC 9111](https://www.rfc-editor.org/rfc/rfc9111.html)
- [RFC 5861: stale-while-revalidate](https://www.rfc-editor.org/rfc/rfc5861.html)
- [RFC 9110: If-Match](https://www.rfc-editor.org/rfc/rfc9110.html#name-if-match)
