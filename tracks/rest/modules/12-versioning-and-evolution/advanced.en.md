---
title: "12 · Versioning and evolution: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 12-versioning-and-evolution
part: 3
tags: [rest, api-versioning, backward-compatibility, deprecation]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 12 · Versioning and evolution: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Compatibility rules

Input and output change differently:

| Change | In a request | In a response |
|---|---|---|
| add an optional field | safe | safe for tolerant clients |
| add a required field | breaks | safe |
| remove a field | depends: ignored or rejected | breaks |
| widen an `enum` | safe | risky |
| narrow an `enum` | breaks | safe |

In short: accept no less than before, return no less than before.

## The "expand — migrate — contract" scheme

```mermaid
flowchart LR
  E["expand: add new field, keep old"] --> M["migrate clients"] --> K["contract: remove old"]
```

While both fields live, the server decides what to do when they disagree: take the new one, reject, or require only one.

## Versions in code

- One domain model, conversions at the boundary.
- The number of simultaneously supported versions is limited in advance.
- A new version only for what changed, not a copy of the whole service.

Some platforms version by date: a client pins a date, and the server brings the response to that shape through a chain of conversions.

## Retirement

1. Announce the date and the replacement.
2. Add `Deprecation`, `Sunset`, `Link`.
3. Measure calls per client and write to them.
4. Short planned outages so that people notice.
5. Answer `410 Gone` with Problem Details and a link.

## Best practices

- The compatibility policy is written down and available to clients.
- OpenAPI descriptions are compared in CI.
- A client treats new `enum` values as "unknown".
- Identifiers and error codes do not change meaning.

## Common mistakes

- ❌ The version in the path changes for the whole API because of one address → ✅ think about granularity.
- ❌ Fixing a bug clients rely on without warning → ✅ treat it as a change.
- ❌ The old version gets no security fixes → ✅ it does while it lives.

## Related materials

- [Migrating to microservices](../../../microservices/modules/13-migration/overview.en.md)

## Sources

- [RFC 9745](https://www.rfc-editor.org/rfc/rfc9745.html)
- [RFC 8594](https://www.rfc-editor.org/rfc/rfc8594.html)
- [RFC 9110: 410 Gone](https://www.rfc-editor.org/rfc/rfc9110.html#name-410-gone)
