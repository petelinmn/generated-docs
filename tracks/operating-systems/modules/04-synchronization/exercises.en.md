---
title: "Exercises: synchronization"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: synchronization

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Ping-pong

**Task:** two threads must strictly alternate.

**Expected result:**

```text
['ping', 'pong', 'ping', 'pong', 'ping', 'pong']
```

<details><summary>Hint</summary>

Two semaphores, one starting at zero.

</details>

<details><summary>Solution</summary>

```python
import threading

def alternate(n):
    out = []
    ping, pong = threading.Semaphore(1), threading.Semaphore(0)
    def run(word, mine, other):
        for _ in range(n):
            mine.acquire()
            out.append(word)
            other.release()
    a = threading.Thread(target=run, args=("ping", ping, pong))
    b = threading.Thread(target=run, args=("pong", pong, ping))
    b.start(); a.start(); a.join(); b.join()
    return out

print(alternate(3))
```

```text
['ping', 'pong', 'ping', 'pong', 'ping', 'pong']
```

Start order does not matter: the semaphores set the order.

</details>

## 2. 🟡 Countdown latch

**Task:** wait until three threads have checked in.

**Expected result:**

```text
3
```

<details><summary>Hint</summary>

`Condition.wait_for`.

</details>

<details><summary>Solution</summary>

```python
import threading

class Latch:
    def __init__(self, count):
        self.count, self.cond = count, threading.Condition()

    def count_down(self):
        with self.cond:
            self.count -= 1
            if self.count == 0:
                self.cond.notify_all()

    def wait(self):
        with self.cond:
            self.cond.wait_for(lambda: self.count == 0)

latch, ready = Latch(3), []
threads = [threading.Thread(target=lambda: (ready.append(1), latch.count_down())) for _ in range(3)]
for t in threads: t.start()
latch.wait()
print(len(ready))
```

```text
3
```

`wait_for` checks the predicate in a loop for you.

</details>

## 3. 🔴 Cache without duplicate work

**Task:** each key is computed once, different keys independently.

**Expected result:**

```text
A B 2
```

<details><summary>Hint</summary>

A lock per key and a guard for the lock dictionary.

</details>

<details><summary>Solution</summary>

```python
import threading

class Cache:
    def __init__(self, compute):
        self.compute, self.values, self.locks = compute, {}, {}
        self.guard, self.calls = threading.Lock(), 0

    def get(self, key):
        with self.guard:
            lock = self.locks.setdefault(key, threading.Lock())    # one lock per key
        with lock:
            if key not in self.values:
                self.calls += 1
                self.values[key] = self.compute(key)
            return self.values[key]

cache = Cache(str.upper)
threads = [threading.Thread(target=cache.get, args=(k,)) for k in "ab" * 10]
for t in threads: t.start()
for t in threads: t.join()
print(cache.get("a"), cache.get("b"), cache.calls)
```

```text
A B 2
```

This protects against a stampede on one missing key.

</details>
