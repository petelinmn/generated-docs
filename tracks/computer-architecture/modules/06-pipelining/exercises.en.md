---
title: "Exercises: pipelining and branch prediction"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 06-pipelining
part: 2
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: pipelining and branch prediction

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Pipeline speedup

**Task:** compute the speedup over unpipelined execution.

**Expected result:**

```text
3.57 4.98
```

<details><summary>Hint</summary>

The first instruction fills the pipeline.

</details>

<details><summary>Solution</summary>

```python
def total_cycles(n, stages, stalls=0):
    return stages + n - 1 + stalls

def speedup(n, stages):
    return round(n * stages / total_cycles(n, stages), 2)

print(speedup(10, 5), speedup(1000, 5))
```

```text
3.57 4.98
```

Speedup approaches the stage count without reaching it.

</details>

## 2. 🟡 History-based predictor

**Task:** predict an alternating branch using recent outcomes.

**Expected result:**

```text
1.0
```

<details><summary>Hint</summary>

A separate counter per history.

</details>

<details><summary>Solution</summary>

```python
def local_history(outcomes, depth=2):
    table, history, correct = {}, (), 0
    for taken in outcomes:
        counter = table.get(history, 1)
        correct += (counter >= 2) == taken
        table[history] = min(3, counter + 1) if taken else max(0, counter - 1)
        history = (history + (taken,))[-depth:]
    return round(correct / len(outcomes), 2)

print(local_history([True, False] * 500))
```

```text
1.0
```

A plain two-bit counter fails on alternation; history solves it.

</details>

## 3. 🔴 Find dependencies

**Task:** list RAW, WAR and WAW in a program.

**Expected result:**

```text
[('RAW', 0, 1), ('WAR', 0, 1), ('WAW', 0, 2), ('WAR', 1, 2)]
```

<details><summary>Hint</summary>

Compare every pair of instructions.

</details>

<details><summary>Solution</summary>

```python
def dependencies(program):
    found = []
    for j, (dest_j, src_j) in enumerate(program):
        for i, (dest_i, src_i) in enumerate(program[:j]):
            if dest_i in src_j:
                found.append(("RAW", i, j))
            if dest_j in src_i:
                found.append(("WAR", i, j))
            if dest_j == dest_i:
                found.append(("WAW", i, j))
    return found

print(dependencies([("r1", ["r2"]), ("r2", ["r1"]), ("r1", [])]))
```

```text
[('RAW', 0, 1), ('WAR', 0, 1), ('WAW', 0, 2), ('WAR', 1, 2)]
```

Only RAW is a true data dependency.

</details>
