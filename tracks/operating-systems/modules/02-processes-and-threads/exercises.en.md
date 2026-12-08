---
title: "Exercises: processes and threads"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: processes and threads

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Round-robin execution

**Task:** print the order of time slices for tasks of different lengths.

**Expected result:**

```text
abcaca
```

<details><summary>Hint</summary>

An unfinished task goes to the back of the queue.

</details>

<details><summary>Solution</summary>

```python
def round_robin(tasks):
    order = []
    queue = list(tasks.items())
    while queue:
        name, left = queue.pop(0)
        order.append(name)
        if left > 1:
            queue.append((name, left - 1))
    return "".join(order)

print(round_robin({"a": 3, "b": 1, "c": 2}))
```

```text
abcaca
```

This underlies the algorithms of the next module.

</details>

## 2. 🟡 Worker pool

**Task:** hand jobs to three threads and stop them cleanly.

**Expected result:**

```text
[0, 1, 4, 9, 16, 25]
```

<details><summary>Hint</summary>

One stop marker per thread.

</details>

<details><summary>Solution</summary>

```python
import queue, threading

def pool(jobs, workers=3):
    q, results = queue.Queue(), []
    def run():
        while (item := q.get()) is not None:
            results.append(item * item)
    threads = [threading.Thread(target=run) for _ in range(workers)]
    for t in threads: t.start()
    for j in jobs: q.put(j)
    for _ in threads: q.put(None)          # one stop signal per worker
    for t in threads: t.join()
    return sorted(results)

print(pool(range(6)))
```

```text
[0, 1, 4, 9, 16, 25]
```

`ThreadPoolExecutor` does this for you.

</details>

## 3. 🔴 Zombies and orphans

**Task:** find them in a process table.

**Expected result:**

```text
[2] [3]
```

<details><summary>Hint</summary>

An orphan's parent is missing from the table.

</details>

<details><summary>Solution</summary>

```python
def zombies(table):
    return sorted(pid for pid, (parent, state) in table.items() if state == "zombie" and parent in table)

def orphans(table):
    return sorted(pid for pid, (parent, state) in table.items() if parent is not None and parent not in table)

table = {1: (None, "running"), 2: (1, "zombie"), 3: (9, "running"), 4: (1, "running")}
print(zombies(table), orphans(table))
```

```text
[2] [3]
```

A real system immediately reparents orphans to init or a designated subreaper.

</details>
