---
title: "Assembly and function calls: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Assembly and function calls: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## Why it matters

A stack trace, a "stack overflow", a crash in a native library — all concern how functions call each other at machine level.

## A loop in C and assembly

```c
int sum(const int *a, long n) {
    int total = 0;
    for (long i = 0; i < n; i++)
        total += a[i];
    return total;
}
```

```asm
; x86-64, System V, Intel syntax (hand-written illustration)
sum:
    xor   eax, eax          ; total = 0
    xor   ecx, ecx          ; i = 0
    jmp   .check
.body:
    add   eax, [rdi+rcx*4]  ; total += a[i]
    inc   rcx
.check:
    cmp   rcx, rsi
    jl    .body             ; while i < n
    ret
```

The same order of actions in Python, with labels in place of jumps:

```python
def sum_like_asm(a):
    eax, rcx, label = 0, 0, "check"
    while True:
        if label == "check":
            label = "body" if rcx < len(a) else "ret"
        elif label == "body":
            eax += a[rcx]
            rcx += 1
            label = "check"
        else:
            return eax

print(sum_like_asm([1, 2, 3, 4]))
```

```text
10
```

## The call stack

Each call pushes a frame, each return pops it. The last called returns first.

```python
stack = []

def factorial(n, depth=0):
    stack.append(f"factorial(n={n})")           # a new frame is pushed
    if n == 1:
        print(*stack, sep=" -> ")
        result = 1
    else:
        result = n * factorial(n - 1, depth + 1)
    stack.pop()                                  # the frame is popped on return
    return result

print(factorial(3))
```

```text
factorial(n=3) -> factorial(n=2) -> factorial(n=1)
6
```

## Stack trace

```python
import traceback

def inner():
    return [f.name for f in traceback.extract_stack()[-3:]]

def middle():
    return inner()

def outer():
    return middle()

print(outer())
```

```text
['outer', 'middle', 'inner']
```

```python
def down(n):
    return down(n + 1)

try:
    down(0)
except RecursionError:
    print("RecursionError: the interpreter stops before the real stack overflows")
```

```text
RecursionError: the interpreter stops before the real stack overflows
```

## Beginner mistakes

- ❌ Recursion with no base case → ✅ always a stop condition.
- ❌ Reading a trace top-down as "where it failed" → ✅ in Python the failing line is at the bottom.
- ❌ Returning a pointer to a local in C → ✅ the frame is invalid after return.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [The stack data structure](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md)

## Sources

- [Python: traceback](https://docs.python.org/3/library/traceback.html)
- [Python: sys.setrecursionlimit](https://docs.python.org/3/library/sys.html#sys.setrecursionlimit)
