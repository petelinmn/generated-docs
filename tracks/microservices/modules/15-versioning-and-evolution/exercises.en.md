---
title: "Exercises: Versioning and contract evolution"
lang: en
track: microservices
kind: module
doc: exercises
slug: 15-versioning-and-evolution
part: 3
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Versioning and contract evolution

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Tolerant reading

**Task:** The consumer needs only `name`. State the reading rules for two responses: `id: 1, name: "Ada", vip: true` and `id: 1, full_name: "Ada"`. What if the field is missing?

**Expected result:** `Ada` is read from the first response, the second has no value.

<details><summary>Hint</summary>

Read only your own field and decide explicitly what its absence means.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart TD
    R[provider response] --> A{field name present?}
    A -->|yes| V[take the value, ignore other fields]
    A -->|no| M[no value: the consumer decides]
```

| Response | Result |
|---|---|
| `id, name, vip` | `Ada`; `vip` ignored |
| `id, full_name` | no value |

The consumer handles the absence deliberately: a default where it makes sense, otherwise an explicit error and a metric. A silently substituted empty string would hide the rename.

</details>


## 2. 🟡 The removal decision

**Task:** Usage of a deprecated field by client over a week: `web` 0 calls, `mobile` 4, `partner` 0. Whom do you warn before removal and when may the field be removed? Is one week of observation enough?

**Expected result:** warn `mobile`; remove after everyone has had zero for an agreed period.

<details><summary>Hint</summary>

Think about clients that call rarely.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart TD
    A{any clients still calling?} -->|yes| N[warn them, set a date]
    N --> A
    A -->|no| B{observation period passed?}
    B -->|no| W[wait]
    B -->|yes| D[remove the field]
```

| Client | Calls | Action |
|---|---|---|
| `web` | 0 | nothing |
| `mobile` | 4 | warn and help to migrate |
| `partner` | 0 | check for rare jobs |

One week may not be enough: monthly reports and yearly exports call rarely. The observation period is no shorter than the longest such cycle.

</details>


## 3. 🔴 A change of units

**Task:** The `amount` field in an event stores roubles and must move to kopecks. How to carry out the change safely?

<details><summary>Hint</summary>

The schema does not know meaning: a new field is needed.

</details>

<details><summary>Solution</summary>

The type stays integer, so the schema registry will let the change pass and consumers will start computing wrongly. The safe way: add a new field `amount_minor` (kopecks) and publish both values; document `amount` as deprecated; move consumers to `amount_minor`, measuring usage; remove `amount` at zero usage. An alternative is a new event `OrderPaidV2`.

</details>
