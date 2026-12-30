---
title: "Exercises: ML in production"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 12-ml-in-production
part: 3
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# Exercises: ML in production

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 The card

**Task:** add the training date and number of rows to the card.

**Expected result:** two new fields.

<details><summary>Hint</summary>

Pass the date as a parameter so the result is reproducible.

</details>

<details><summary>Solution</summary>

```python
card |= {"trained_on": "2026-03-01", "rows": len(X)}
(folder / "card.json").write_text(json.dumps(card))
```

</details>

## 2. 🟡 Input validation

**Task:** a function rejecting negative days and gaps.

**Expected result:** a list of errors.

<details><summary>Hint</summary>

`math.isnan`.

</details>

<details><summary>Solution</summary>

```python
import math

def validate(row):
    errors = []
    for name in ("orders", "days"):
        value = row.get(name)
        if value is None or math.isnan(value):
            errors.append(f"{name}: missing")
        elif value < 0:
            errors.append(f"{name}: negative")
    return errors

print(validate({"orders": 2, "days": -1}))
```

</details>

## 3. 🔴 A drift signal

**Task:** a function returning `ok`, `watch` or `alert` for each column.

**Expected result:** `alert` for the one that changed twofold.

<details><summary>Hint</summary>

Thresholds 0.1 and 0.25.

</details>

<details><summary>Solution</summary>

```python
def report(train, new):
    levels = {}
    for i in range(train.shape[1]):
        value = psi(train[:, i], new[:, i])
        levels[i] = "ok" if value < 0.1 else "watch" if value < 0.25 else "alert"
    return levels

a = rng.exponential(30, (5000, 2))
b = np.column_stack([rng.exponential(30, 5000), rng.exponential(60, 5000)])
print(report(a, b))
```

</details>
