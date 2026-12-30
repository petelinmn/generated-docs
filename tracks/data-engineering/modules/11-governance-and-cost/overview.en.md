---
title: "Governance and cost"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 11-governance-and-cost
part: 3
levels: [1, 2, 3, 4]
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Governance and cost

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When there are many tables and people, one needs to know what lies where, who answers for it, who may see it, how long to keep it and what it costs.

## Key ideas

- Every dataset has an owner.
- Personal data is collected minimally and protected.
- A plain hash does not hide guessable values.
- Spending is determined by the volume read and stored.

## Minimal example

```python
hmac.new(key, email.encode(), hashlib.sha256).hexdigest()
```

## When you need it

- ✅ There is personal data, several teams or a noticeable bill.
- ❌ Heavy committees for five tables.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | owners, catalog, access, personal data, spending |
| [2. Advanced](advanced.en.md) | masking, retention, lineage |
| [3. Expert](expert.en.md) | pseudonymization, deletion, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 11-governance-and-cost level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 11-governance-and-cost level 6` |

## Related materials

- Before: [09 · Data lake and lakehouse](../09-data-lake-and-lakehouse/overview.en.md), [10 · Data quality](../10-data-quality/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md), [Application security](../../../application-security/overview.en.md)
