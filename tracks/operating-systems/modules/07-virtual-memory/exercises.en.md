---
title: "Exercises: virtual memory"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: virtual memory

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Optimal policy

**Task:** count faults of the yardstick policy.

**Expected result:**

```text
7
```

<details><summary>Hint</summary>

Evict the one needed latest or never.

</details>

<details><summary>Solution</summary>

```python
def optimal_faults(refs, frames):
    memory, count = set(), 0
    for i, p in enumerate(refs):
        if p in memory:
            continue
        count += 1
        if len(memory) == frames:
            rest = refs[i + 1:]
            memory.remove(max(memory, key=lambda q: rest.index(q) if q in rest else len(rest) + q))
        memory.add(p)
    return count

print(optimal_faults([1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5], 3))
```

```text
7
```

The gap to LRU shows how much could still be gained.

</details>

## 2. 🟡 Load control

**Task:** choose processes whose working sets fit.

**Expected result:**

```text
['c', 'a']
```

<details><summary>Hint</summary>

Start with the smallest.

</details>

<details><summary>Solution</summary>

```python
def processes_that_fit(working_sets, frames):
    running, used = [], 0
    for name, need in sorted(working_sets.items(), key=lambda kv: kv[1]):
        if used + need <= frames:
            running.append(name)
            used += need
    return running

print(processes_that_fit({"a": 40, "b": 70, "c": 30}, 100))
```

```text
['c', 'a']
```

Better to suspend the rest than to thrash.

</details>

## 3. 🔴 Aging

**Task:** implement shifting counters and pick a victim.

**Expected result:**

```text
1 {1: 32, 2: 224, 3: 128}
```

<details><summary>Hint</summary>

The new reference bit goes into the top position.

</details>

<details><summary>Solution</summary>

```python
def aging(history, bits=8):
    counters = {}
    for referenced in history:                       # pages touched during each interval
        for p in set(counters) | referenced:
            counters[p] = (counters.get(p, 0) >> 1) | ((p in referenced) << (bits - 1))
    return min(counters, key=counters.get), counters

victim, counters = aging([{1, 2}, {2}, {2, 3}])
print(victim, counters)
```

```text
1 {1: 32, 2: 224, 3: 128}
```

Recent references weigh more than old ones.

</details>
