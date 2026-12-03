---
title: "Exercises: fine-tuning"
lang: en
track: llm
kind: module
doc: exercises
slug: 14-fine-tuning
part: 3
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-03
---

# Exercises: fine-tuning

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 LoRA parameters

**Task:** write `lora_params(d_out, d_in, r)` and the share of the full update.

**Expected result:** `65536` and `0.39%` for `4096, 4096, 8`.

<details><summary>Hint</summary>

`r * (d_out + d_in)`.

</details>

<details><summary>Solution</summary>

```python
def lora_params(d_out, d_in, r):
    return r * (d_out + d_in)

p = lora_params(4096, 4096, 8)
print(p, f"{p / (4096 * 4096):.2%}")   # 65536 0.39%
```

</details>

## 2. 🟢 A dialogue example

**Task:** write `to_example(user, assistant)` with two messages.

**Expected result:** the length of `messages` is 2, the last role is `assistant`.

<details><summary>Hint</summary>

Return a dict with the `messages` key.

</details>

<details><summary>Solution</summary>

```python
def to_example(user, assistant):
    return {"messages": [{"role": "user", "content": user},
                         {"role": "assistant", "content": assistant}]}

ex = to_example("Hi", "Hello")
print(len(ex["messages"]), ex["messages"][-1]["role"])   # 2 assistant
```

</details>

## 3. 🟡 Duplicates

**Task:** find duplicate inputs after normalization.

**Expected result:** `['a b']` for `['a b', ' A  B ', 'c']`.

<details><summary>Hint</summary>

Normalize with `split` and `lower`.

</details>

<details><summary>Solution</summary>

```python
def dupes(inputs):
    seen, out = set(), []
    for s in inputs:
        k = " ".join(s.lower().split())
        if k in seen and k not in out:
            out.append(k)
        seen.add(k)
    return out

print(dupes(["a b", " A  B ", "c"]))   # ['a b']
```

</details>

## 4. 🔴 Deterministic split

**Task:** make a split that is the same on a rerun.

**Expected result:** the results of two calls are equal.

<details><summary>Hint</summary>

Use `hashlib`, not `hash()` (it depends on the run).

</details>

<details><summary>Solution</summary>

```python
import hashlib

def is_val(text, pct=20):
    h = int(hashlib.sha256(text.strip().lower().encode()).hexdigest(), 16)
    return h % 100 < pct

items = [f"q{i}" for i in range(10)]
print([is_val(x) for x in items] == [is_val(x) for x in items])   # True
```

</details>
