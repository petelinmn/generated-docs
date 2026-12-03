---
title: "Exercises: evals"
lang: en
track: llm
kind: module
doc: exercises
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-03
---

# Exercises: evals

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 Normalization and comparison

**Task:** write `exact(pred, gold)` with case and whitespace normalization.

**Expected result:** `True` for `' Paris '` and `'paris'`.

<details><summary>Hint</summary>

Use `strip`, `lower` and `split`.

</details>

<details><summary>Solution</summary>

```python
def norm(s):
    return " ".join(s.lower().split())

def exact(pred, gold):
    return norm(pred) == norm(gold)

print(exact(" Paris ", "paris"), exact("a  b", "a b"), exact("x", "y"))   # True True False
```

</details>

## 2. 🟢 Hit rate

**Task:** write `accuracy(preds, golds, fn)`.

**Expected result:** `0.67` for three cases with two correct.

<details><summary>Hint</summary>

Sum the booleans.

</details>

<details><summary>Solution</summary>

```python
def accuracy(preds, golds, fn):
    return sum(fn(p, g) for p, g in zip(preds, golds)) / len(golds)

print(round(accuracy(["a", "b", "x"], ["a", "b", "c"], lambda p, g: p == g), 2))   # 0.67
```

</details>

## 3. 🟡 Regression gate

**Task:** write `gate(base, cand, tol)` returning a list of metrics that dropped more than the tolerance.

**Expected result:** `['f1']` for base `{'f1': .9}` and candidate `{'f1': .8}` at `tol=.05`.

<details><summary>Hint</summary>

Treat a missing metric as zero.

</details>

<details><summary>Solution</summary>

```python
def gate(base, cand, tol):
    return [m for m, b in base.items() if b - cand.get(m, 0.0) > tol]

print(gate({"f1": .9}, {"f1": .8}, .05))    # ['f1']
print(gate({"f1": .9}, {"f1": .88}, .05))   # []
print(gate({"f1": .9}, {}, .05))            # ['f1']
```

</details>

## 4. 🔴 Judge agreement

**Task:** write `agreement(a, b)` — the share of matches of two rating lists.

**Expected result:** `0.75` for `[1,0,1,1]` and `[1,0,0,1]`.

<details><summary>Hint</summary>

Compare pairwise.

</details>

<details><summary>Solution</summary>

```python
def agreement(a, b):
    return sum(x == y for x, y in zip(a, b)) / len(a)

print(agreement([1, 0, 1, 1], [1, 0, 0, 1]))   # 0.75
```

</details>
