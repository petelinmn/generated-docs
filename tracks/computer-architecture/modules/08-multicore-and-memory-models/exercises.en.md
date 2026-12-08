---
title: "Exercises: multicore and memory models"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: multicore and memory models

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 How many interleavings

**Task:** enumerate all interleavings of two sequences.

**Expected result:**

```text
6 20
```

<details><summary>Hint</summary>

Recursion: the first step belongs to one of the threads.

</details>

<details><summary>Solution</summary>

```python
def interleavings(a, b):
    if not a or not b:
        return [a + b]
    return [a[0] + rest for rest in interleavings(a[1:], b)] + [b[0] + rest for rest in interleavings(a, b[1:])]

print(len(interleavings("aa", "bb")), len(interleavings("aaa", "bbb")))
```

```text
6 20
```

The count grows combinatorially — tests cannot exhaust a real program.

</details>

## 2. 🟡 Initialize once

**Task:** ensure the factory is called once across eight threads.

**Expected result:**

```text
config 1
```

<details><summary>Hint</summary>

Check and create under the same lock.

</details>

<details><summary>Solution</summary>

```python
import threading

class Once:
    def __init__(self, factory):
        self.factory, self.value, self.lock, self.calls = factory, None, threading.Lock(), 0

    def get(self):
        with self.lock:
            if self.value is None:
                self.calls += 1
                self.value = self.factory()
        return self.value

once = Once(lambda: "config")
threads = [threading.Thread(target=once.get) for _ in range(8)]
for t in threads: t.start()
for t in threads: t.join()
print(once.get(), once.calls)
```

```text
config 1
```

Checking outside the lock would race.

</details>

## 3. 🔴 Transfers without deadlock

**Task:** transfers in both directions between accounts with two locks.

**Expected result:**

```text
{'x': 100, 'y': 100}
```

<details><summary>Hint</summary>

Sort the keys before locking.

</details>

<details><summary>Solution</summary>

```python
import threading

def transfer(accounts, locks, a, b, amount):
    first, second = sorted((a, b))               # a fixed order prevents deadlock
    with locks[first], locks[second]:
        accounts[a] -= amount
        accounts[b] += amount

accounts = {"x": 100, "y": 100}
locks = {k: threading.Lock() for k in accounts}
threads = [threading.Thread(target=transfer, args=(accounts, locks, *pair, 1))
           for pair in [("x", "y"), ("y", "x")] * 200]
for t in threads: t.start()
for t in threads: t.join()
print(accounts)
```

```text
{'x': 100, 'y': 100}
```

A single order breaks the waiting cycle.

</details>
