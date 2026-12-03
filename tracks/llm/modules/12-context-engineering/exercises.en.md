---
title: "Exercises: context engineering"
lang: en
track: llm
kind: module
doc: exercises
slug: 12-context-engineering
part: 2
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Exercises: context engineering

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 Common prefix

**Task:** write `common_prefix_len(a, b)`.

**Expected result:** `2` for `['a','b','c']` and `['a','b','x']`.

<details><summary>Hint</summary>

Walk the pairs while the items are equal.

</details>

<details><summary>Solution</summary>

```python
def common_prefix_len(a, b):
    n = 0
    for x, y in zip(a, b):
        if x != y:
            break
        n += 1
    return n

print(common_prefix_len(["a", "b", "c"], ["a", "b", "x"]))   # 2
```

</details>

## 2. 🟢 Answer reserve

**Task:** write `fits(parts_tokens, window, reserve)`.

**Expected result:** `True` for `[300, 400]`, window 1000 and reserve 200; `False` at reserve 400.

<details><summary>Hint</summary>

Compare the sum with `window - reserve`.

</details>

<details><summary>Solution</summary>

```python
def fits(parts_tokens, window, reserve):
    return sum(parts_tokens) <= window - reserve

print(fits([300, 400], 1000, 200), fits([300, 400], 1000, 400))   # True False
```

</details>

## 3. 🟡 Trimming history

**Task:** keep as many latest messages as fit in the token budget.

**Expected result:** for costs `[5, 5, 5, 5]` and budget 12 — the last two.

<details><summary>Hint</summary>

Walk from the end and stop on overflow.

</details>

<details><summary>Solution</summary>

```python
def trim(costs, budget):
    kept, used = [], 0
    for i in range(len(costs) - 1, -1, -1):
        if used + costs[i] > budget:
            break
        kept.insert(0, i)
        used += costs[i]
    return kept

print(trim([5, 5, 5, 5], 12))   # [2, 3]
```

</details>

## 4. 🔴 Role-aware dedupe

**Task:** remove repeats using the pair (role, normalized text) as a key.

**Expected result:** `2` for `[('user','Hi'),('user',' hi '),('assistant','hi')]`.

<details><summary>Hint</summary>

Use a set of keys.

</details>

<details><summary>Solution</summary>

```python
def dedupe(msgs):
    seen, out = set(), []
    for role, text in msgs:
        key = (role, text.strip().lower())
        if key not in seen:
            seen.add(key)
            out.append((role, text))
    return out

print(len(dedupe([("user", "Hi"), ("user", " hi "), ("assistant", "hi")])))   # 2
```

</details>
