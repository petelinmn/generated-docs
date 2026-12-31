---
title: "12 · Versioning and evolution: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 12-versioning-and-evolution
part: 3
tags: [rest, api-versioning, backward-compatibility, deprecation]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 12 · Versioning and evolution: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

`Deprecation` is a structured HTTP field (RFC 9651) of type Date, so it is written as `@` and an integer; `Sunset` appeared earlier and uses the HTTP date format. The `Sunset` date must not be earlier than the `Deprecation` date. Both speak about a particular resource; whether this extends to other addresses the API states separately.

## Reference

| What | Where defined |
|---|---|
| `Deprecation` | RFC 9745 |
| `Sunset` | RFC 8594 |
| `rel="deprecation"`, `rel="sunset"` | RFC 9745, RFC 8594 |
| `rel="successor-version"` | RFC 5829 |
| `deprecated: true` | OpenAPI: operation, parameter, schema |

## Pitfalls

### Order and format nobody promised

A client parses `id` as a number because "it was always a number", or relies on the order of a list. Moving to string identifiers breaks it even if the type was never described.

### A new enum value

The server started sending `status: "preorder"`. A client with an exhaustive `switch` crashes or, worse, silently treats the product as available.

### A default value

Changing the default page size from 100 to 20 does not change the schema and loses data for a client that does not read `next`.

### Tightening validation

Rejecting what used to be accepted is breakage, even if "that was the intent".

## Code review checklist

- [ ] The change is checked for compatibility in both directions.
- [ ] The meaning of existing fields is unchanged.
- [ ] Defaults are not changed silently.
- [ ] Clients are prepared for new enumeration values.
- [ ] What is being deprecated has a date, a replacement and a metric.

## Trade-offs and alternatives

Versions give freedom to change and the price of supporting several branches of behaviour. No versions keeps the code simple and accumulates historical fields. A public API with thousands of clients needs long periods; an internal one with three consumers is easier to update together.

## Interview questions

**1. What counts as a breaking change?**

<details><summary>Answer</summary>

Anything that makes a correct existing client stop working.

</details>

**2. Is adding a field always safe?**

<details><summary>Answer</summary>

Only if clients ignore the unknown.

</details>

**3. Where to state the version?**

<details><summary>Answer</summary>

A path is more visible, a header keeps the addresses; consistency matters.

</details>

**4. What is a tolerant reader?**

<details><summary>Answer</summary>

A client takes only what it needs and tolerates the extra.

</details>

**5. Deprecation and Sunset?**

<details><summary>Answer</summary>

"Deprecated since" and "may disappear after".

</details>

**6. How to remove a field without a version?**

<details><summary>Answer</summary>

Expand, migrate clients, measure usage, contract.

</details>

**7. What to answer after switching off?**

<details><summary>Answer</summary>

`410 Gone` with a link to the replacement.

</details>

**8. Trick question: the schema did not change, so it is compatible?**

<details><summary>Answer</summary>

No: meaning, defaults, order or validation could have changed.

</details>

**9. How to know v1 can be switched off?**

<details><summary>Answer</summary>

Call metrics per client.

</details>

**10. How many versions to support?**

<details><summary>Answer</summary>

As many as the policy states; usually no more than two or three.

</details>

## Cheat sheet

```text
safe: add optional field, endpoint, parameter
breaking: remove, rename, retype, new required input, stricter validation
retire: announce → Deprecation + Sunset + Link → measure → 410
```

## Related materials

- [Versioning and evolution](../../../microservices/modules/15-versioning-and-evolution/overview.en.md)

## Sources

- [RFC 9745](https://www.rfc-editor.org/rfc/rfc9745.html)
- [RFC 5829: successor-version](https://www.rfc-editor.org/rfc/rfc5829.html)
