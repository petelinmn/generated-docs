---
title: "Exercises: Hugging Face Transformers"
lang: en
track: llm
kind: library
doc: exercises
slug: hf-transformers
part: 2
tags: [transformers, tokenizer, generation, open-weight-models]
versions: "transformers 5.26.0, torch 2.15.0, SmolLM2-135M-Instruct"
status: draft
updated: 2026-12-07
---

# Exercises: Hugging Face Transformers

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Top-k selection

**Task:** keep the two best probabilities and renormalise.

**Expected result:** `a` 0.625, `b` 0.375.

<details><summary>Hint</summary>

sort descending.

</details>

<details><summary>Solution</summary>

```python
probs = {"a": 0.5, "b": 0.3, "c": 0.2}
top = sorted(probs.items(), key=lambda p: -p[1])[:2]
total = sum(p for _, p in top)
print({k: round(p / total, 3) for k, p in top})
```

```text
{'a': 0.625, 'b': 0.375}
```

</details>

## 2. Left padding

**Task:** pad id lists on the left and build the mask.

**Expected result:** zeros before the short row.

<details><summary>Hint</summary>

the longest length.

</details>

<details><summary>Solution</summary>

```python
rows, pad = [[5], [7, 8, 9]], 0
width = max(map(len, rows))
print([[pad] * (width - len(r)) + r for r in rows])
print([[0] * (width - len(r)) + [1] * len(r) for r in rows])
```

```text
[[0, 0, 5], [7, 8, 9]]
[[0, 0, 1], [1, 1, 1]]
```

</details>

## 3. Softmax with temperature

**Task:** compute probabilities for logits `[2, 1]` at T=1 and T=0.5.

**Expected result:** the leader grows at lower T.

<details><summary>Hint</summary>

`math.exp`.

</details>

<details><summary>Solution</summary>

```python
import math

for t in (1, 0.5):
    e = [math.exp(x / t) for x in (2, 1)]
    print(t, [round(v / sum(e), 3) for v in e])
```

```text
1 [0.731, 0.269]
0.5 [0.881, 0.119]
```

</details>
