---
title: "14 · Design review and alternatives: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 14-design-review
part: 3
tags: [rest, api-design, code-review, grpc, graphql]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 14 · Design review and alternatives: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

Deletion through `GET` is dangerous not because of style: HTTP declares `GET` **safe**, and browsers, prefetchers, crawlers, caches and clients with automatic retries rely on it. A broken promise of a method breaks other people's infrastructure that the author of the address knows nothing about.

## The full checklist

| Area | Check | Module |
|---|---|---|
| resources | nouns, a clear hierarchy | [03](../03-resource-modeling/basics.en.md) |
| methods and codes | semantics, idempotency | [04](../04-methods-and-status-codes/basics.en.md) |
| data | types, dates, money, `null` | [05](../05-representations/basics.en.md) |
| errors | one format, stable types | [06](../06-errors/basics.en.md) |
| lists | a limit, order, cursor | [07](../07-collections/basics.en.md) |
| cache and writes | `Cache-Control`, `ETag` | [08](../08-caching-and-concurrency/basics.en.md) |
| reliability | keys, limits, long operations | [09](../09-reliability/basics.en.md) |
| security | owner, fields, CORS | [10](../10-security/basics.en.md) |
| contract | OpenAPI, tests | [11](../11-openapi-and-contracts/basics.en.md) |
| evolution | compatibility, dates | [12](../12-versioning-and-evolution/basics.en.md) |
| events | signature, duplicates | [13](../13-events-and-webhooks/basics.en.md) |

## Pitfalls

### Suspicious but correct

- `404` for another's object instead of `403` — deliberate hiding.
- `POST /orders/17/cancellation` — an action shaped as a resource.
- `200` on `GET` of a failed operation — the status request succeeded.
- A `DELETE` answering `404` on a repeat stays idempotent.

A reviewer who "fixes" these introduces a bug.

### Looks right but is dangerous

- A `PUT` replacing an object without `If-Match`.
- An owner filter taken from a query parameter.
- Pagination without a unique sort key.

## Code review checklist

- [ ] Every address requires authentication or is deliberately open.
- [ ] The owner comes from a verified identity.
- [ ] `GET` changes nothing.
- [ ] Status codes reflect the outcome.
- [ ] List responses are bounded.
- [ ] Changes are compatible.

## Trade-offs and alternatives

Strict adherence to the style and client convenience sometimes diverge: a composite address for one screen (backend for frontend) does not look like a resource and saves five requests. The decision is made knowingly and is not passed off as a general API.

## Interview questions

**1. Where to start an API review?**

<details><summary>Answer</summary>

With access to data and irreversible actions.

</details>

**2. Why not delete through GET?**

<details><summary>Answer</summary>

`GET` is considered safe and is called without the user's intent.

</details>

**3. REST or gRPC for internal services?**

<details><summary>Answer</summary>

gRPC gives a strict contract and streams; REST is easier to debug and cache. It depends on the team and infrastructure.

</details>

**4. When is GraphQL appropriate?**

<details><summary>Answer</summary>

Many different clients with different needs for related data.

</details>

**5. What to automate?**

<details><summary>Answer</summary>

Naming rules, error descriptions, detection of breaking changes.

</details>

**6. How to phrase a remark?**

<details><summary>Answer</summary>

Place, consequence, suggestion, importance.

</details>

**7. Is 404 for another's object a mistake?**

<details><summary>Answer</summary>

No, it is acceptable hiding.

</details>

**8. Trick question: if an API uses only POST and JSON, is it a bad API?**

<details><summary>Answer</summary>

It is not REST, but it can be a good RPC if semantics, errors and permissions are thought through.

</details>

**9. What to do with debt found in an old API?**

<details><summary>Answer</summary>

Assess the risk; fix the dangerous, handle the rest by the rules of [evolution](../12-versioning-and-evolution/basics.en.md).

</details>

**10. Is HATEOAS required to pass a review?**

<details><summary>Answer</summary>

Usually not; it is a choice, not a precondition of a useful API.

</details>

## Cheat sheet

```text
who can? → what changes? → what if repeated? → what if huge? → what if it changes later?
```

## Related materials

- [C# code review](../../../csharp/code-review/overview.en.md)

## Sources

- [RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html)
- [OpenAPI Specification](https://spec.openapis.org/oas/latest.html)
