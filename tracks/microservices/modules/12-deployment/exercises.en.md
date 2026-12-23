---
title: "Exercises: Deploying microservices"
lang: en
track: microservices
kind: module
doc: exercises
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Deploying microservices

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A stop condition

**Task:** Implement `should_halt(failures, total, threshold)`: stop the release if the error share is above the threshold. Check 6 of 40 and 1 of 40 at a 5 % threshold.

**Expected result:**

True False

<details><summary>Hint</summary>

Compare failures / total with the threshold.

</details>

<details><summary>Solution</summary>

```python
def should_halt(failures, total, threshold):
    return total > 0 and failures / total > threshold

print(should_halt(6, 40, 0.05), should_halt(1, 40, 0.05))
```

```text
True False
```

6 of 40 is 15 % and stops the release, 1 of 40 is 2.5 % and does not.

</details>

## 2. 🟡 A percentage flag

**Task:** Implement enabling a feature for a share of users: stably (one user always in the same group) by an identifier hash.

**Expected result:**

enabled for 303 of 1000 users at 30%

<details><summary>Hint</summary>

Take a stable hash (md5 of the identifier) modulo 100 and compare with the percentage.

</details>

<details><summary>Solution</summary>

```python
import hashlib

def enabled(user_id, percent):
    # stable: the same user always gets the same bucket
    bucket = int(hashlib.md5(user_id.encode()).hexdigest(), 16) % 100
    return bucket < percent

users = [f"user{i}" for i in range(1000)]
n = sum(enabled(u, 30) for u in users)
print(f"enabled for {n} of {len(users)} users at 30%")
```

```text
enabled for 303 of 1000 users at 30%
```

The computation depends only on the identifier, so a user does not "flicker" between variants; the enabled share is close to 30 %.

</details>

## 3. 🔴 Renaming a column

**Task:** A column `name` must be renamed to `full_name` without stopping the service during a rolling update. Describe the steps.

<details><summary>Hint</summary>

Expand, move data, contract.

</details>

<details><summary>Solution</summary>

1) **Expand**: add `full_name`, keep `name`; the new code version writes to both columns and reads from `full_name` with a fallback read from `name`. 2) Roll out the new version with a rolling update; move the old data in batches into `full_name`. 3) When all instances use `full_name` and the data is moved, **contract**: release a version with no accesses to `name` and drop the column in a separate migration. Each step is compatible with neighbouring code versions, so rollback is possible at any step ([11 · Testing](../11-testing/overview.en.md)).

</details>
