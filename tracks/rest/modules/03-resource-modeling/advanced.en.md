---
title: "03 · Resources and URIs: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 03-resource-modeling
part: 1
tags: [rest, resource-modeling, uri, api-design]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 03 · Resources and URIs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Identifiers

| Kind | Example | Pros | Cons |
|---|---|---|---|
| Sequential number | `/orders/17` | short, convenient | reveals volumes, easy to enumerate |
| Random UUID | `/orders/6f1c…` | cannot be guessed, can be created on the client | long, worse for an index |
| Time-ordered (UUIDv7, ULID) | `/orders/0192…` | cannot be enumerated in sequence, friendly to an index | the creation moment is visible |
| Human-readable (slug) | `/products/green-sencha` | readable | changes together with the name |

A hard-to-guess identifier does not replace a permission check: access to someone else's object by a substituted identifier is the most frequent API vulnerability.

If a slug changes, the old address should answer with a `308` redirect, not `404`.

## Singletons and virtual resources

A resource of which a parent has exactly one needs no identifier: `/customers/5/cart`, `/me/settings`. The address `/me` depends on who asks, so such responses must not be served from a shared cache.

## Many-to-many relationships

The relationship "a customer added a product to favourites" is also a resource:

```text
PUT    /customers/5/favorites/green-sencha    add (safe to repeat)
DELETE /customers/5/favorites/green-sencha    remove
GET    /customers/5/favorites                 list
```

`PUT` fits because the address of the relationship is known to the client in advance.

## Bulk operations

HTTP has no method "for many". Options: create a job resource `POST /price-imports` and read its status; accept a list in `POST /products/batch` and return a result for each element. In the second case it has to be decided whether the operation is atomic: partial success cannot be expressed by one code.

## Best practices

- Describe the naming rules once and check them in review.
- Do not expose the database structure in external addresses.
- Consider identifiers opaque: a client does not parse them or compute the next one.
- Return addresses in responses (`Location`, links).

## Common mistakes

- ❌ Personal data and secrets in a URI → ✅ URIs end up in logs and history; pass them in headers and the body.
- ❌ One resource under several equal addresses with no main one → ✅ choose a canonical one.
- ❌ An empty list for a non-existent parent → ✅ `404`.

## Related materials

- [API design](../../../system-design/modules/05-api-design/advanced.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [RFC 9562: UUID](https://www.rfc-editor.org/rfc/rfc9562.html)
- [OWASP API Security: Broken Object Level Authorization](https://owasp.org/API-Security/editions/2023/en/0xa1-broken-object-level-authorization/)
