---
title: "Exercises: Deploying microservices"
lang: en
track: microservices
kind: module
doc: exercises
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Deploying microservices

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A stop condition

**Task:** A release is halted if the error rate is above a 5% threshold. Decide for two observations: 6 errors out of 40 requests and 1 error out of 40. What if there have been no requests yet?

**Expected result:** halt in the first case, continue in the second.

<details><summary>Hint</summary>

Compare the ratio of errors to requests with the threshold.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart TD
    A{any requests?} -->|no| W[wait: no sample]
    A -->|yes| B{errors / requests > 5%?}
    B -->|yes| H[halt and roll back]
    B -->|no| C[next step]
```

| Observation | Error rate | Decision |
|---|---|---|
| 6 of 40 | 15% | halt |
| 1 of 40 | 2.5% | continue |
| 0 of 0 | undefined | wait for data |

On a small sample one or two random failures already exceed the threshold, so a minimum number of requests before a decision is also set.

</details>


## 2. 🟡 A percentage flag

**Task:** Design enabling a feature for 30% of users so that the same user always falls into the same group, also after a service restart and on another instance. What happens to the enabled ones when the share is raised to 50%?

**Expected result:** the group depends only on the id; users enabled at 30% stay enabled at 50%.

<details><summary>Hint</summary>

You need a value computed from the id the same way everywhere.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart LR
    U["user id<br/>+ feature name"] --> H[stable hash]
    H --> B["bucket = hash mod 100"]
    B --> D{bucket < percent?}
    D -->|yes| ON[feature on]
    D -->|no| OFF[off]
```

| User's bucket | 30% | 50% |
|---|---|---|
| 10 | on | on |
| 40 | off | on |
| 70 | off | off |

A random choice on every request would make a user flicker between variants. The hash must be stable across processes; a language's built-in hash may give different values after a restart. The feature name is added so that the same people are not first in every experiment. On a large audience the share of enabled users is close to the target but not exactly equal.

</details>


## 3. 🔴 Renaming a column

**Task:** A column `name` must be renamed to `full_name` without stopping the service during a rolling update. Describe the steps.

<details><summary>Hint</summary>

Expand, move data, contract.

</details>

<details><summary>Solution</summary>

1) **Expand**: add `full_name`, keep `name`; the new code version writes to both columns and reads from `full_name` with a fallback read from `name`. 2) Roll out the new version with a rolling update; move the old data in batches into `full_name`. 3) When all instances use `full_name` and the data is moved, **contract**: release a version with no accesses to `name` and drop the column in a separate migration. Each step is compatible with neighbouring code versions, so rollback is possible at any step ([11 · Testing](../11-testing/overview.en.md)).

</details>
