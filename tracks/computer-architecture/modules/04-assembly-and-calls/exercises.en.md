---
title: "Exercises: assembly and function calls"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: assembly and function calls

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Stack calculator

**Task:** evaluate an expression in reverse Polish notation.

**Expected result:**

```text
9
```

<details><summary>Hint</summary>

Pop order matters for subtraction.

</details>

<details><summary>Solution</summary>

```python
def evaluate(tokens):
    stack = []
    for t in tokens.split():
        if t.lstrip("-").isdigit():
            stack.append(int(t))
        else:
            b, a = stack.pop(), stack.pop()
            stack.append({"+": a + b, "-": a - b, "*": a * b}[t])
    return stack.pop()

print(evaluate("3 4 + 2 * 5 -"))
```

```text
9
```

Stack virtual machines work like this.

</details>

## 2. 🟡 Recursion without recursion

**Task:** compute a factorial with an explicit stack.

**Expected result:**

```text
120 1
```

<details><summary>Hint</summary>

First accumulate pending work, then do it.

</details>

<details><summary>Solution</summary>

```python
def factorial_iterative(n):
    stack, result = [], 1
    while n > 1:                 # "going down": remember the work
        stack.append(n)
        n -= 1
    while stack:                 # "coming back": finish it
        result *= stack.pop()
    return result

print(factorial_iterative(5), factorial_iterative(1))
```

```text
120 1
```

An explicit stack is limited only by memory.

</details>

## 3. 🔴 Call depth

**Task:** find the maximum depth from a `call`/`ret` log.

**Expected result:**

```text
2 unbalanced
```

<details><summary>Hint</summary>

Depth cannot go negative.

</details>

<details><summary>Solution</summary>

```python
def max_depth(trace):
    depth = best = 0
    for event in trace:
        depth += 1 if event == "call" else -1
        if depth < 0:
            return "unbalanced"
        best = max(best, depth)
    return best if depth == 0 else "unbalanced"

print(max_depth(["call", "call", "ret", "call", "ret", "ret"]), max_depth(["call", "ret", "ret"]))
```

```text
2 unbalanced
```

An unbalanced log means a bug or lost events.

</details>
