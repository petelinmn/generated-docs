---
title: "Exercises: performance measurement and hardware vulnerabilities"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: performance measurement and hardware vulnerabilities

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Honest speedup

**Task:** compute speedup from the medians of two series.

**Expected result:**

```text
2.02
```

<details><summary>Hint</summary>

The median resists outliers.

</details>

<details><summary>Solution</summary>

```python
from statistics import median

def speedup(before, after):
    return round(median(before) / median(after), 2)

print(speedup([100, 102, 98, 300, 101], [50, 51, 49, 52, 50]))
```

```text
2.02
```

The mean, skewed by the 300 outlier, would overstate the speedup.

</details>

## 2. 🟡 Reading samples

**Task:** find the function with the most self and total time.

**Expected result:**

```text
(('parse', 2), ('main', 4))
```

<details><summary>Hint</summary>

Self time is the top of the stack.

</details>

<details><summary>Solution</summary>

```python
def hottest(samples):
    from collections import Counter
    self_time = Counter(stack[-1] for stack in samples)
    total_time = Counter(f for stack in samples for f in set(stack))
    return self_time.most_common(1)[0], total_time.most_common(1)[0]

samples = [("main", "load"), ("main", "load", "parse"), ("main", "load", "parse"), ("main", "save")]
print(hottest(samples))
```

```text
(('parse', 2), ('main', 4))
```

`main` leads in total, but `parse` is what to optimize.

</details>

## 3. 🔴 Tag verification

**Task:** verify an HMAC without leaking timing.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

`hmac.compare_digest`.

</details>

<details><summary>Solution</summary>

```python
import hmac, hashlib

def verify(key, message, tag):
    expected = hmac.new(key, message, hashlib.sha256).digest()
    return hmac.compare_digest(expected, tag)          # time does not depend on the first mismatch

key = b"k" * 32
good = hmac.new(key, b"hi", hashlib.sha256).digest()
print(verify(key, b"hi", good), verify(key, b"hi", bytes(32)))
```

```text
True False
```

The computed value is compared with the received one in content-independent time.

</details>
