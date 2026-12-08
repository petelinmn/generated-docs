---
title: "Deadlocks: advanced"
lang: en
track: operating-systems
kind: module
doc: advanced
slug: 05-deadlocks
part: 2
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Deadlocks: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Break hold-and-wait

If the second resource is taken, release the first and retry later.

```python
import threading

def acquire_both(a, b, attempts=3):
    for _ in range(attempts):
        with a:
            if b.acquire(blocking=False):
                b.release()
                return "got both"
        # released a: no hold-and-wait; back off before retrying
    return "gave up"

x, y = threading.Lock(), threading.Lock()
print(acquire_both(x, y))
y.acquire()
print(acquire_both(x, y))
```

```text
got both
gave up
```

## Detection

A "who waits for whom" graph; a cycle means deadlock.

```python
def find_cycle(wait_for):
    state, path = {}, []
    def visit(node):
        state[node] = "open"
        path.append(node)
        for nxt in wait_for.get(node, []):
            if state.get(nxt) == "open":
                return path[path.index(nxt):]
            if nxt not in state and (found := visit(nxt)):
                return found
        state[node] = "done"
        path.pop()
    for node in wait_for:
        if node not in state and (found := visit(node)):
            return found

print(find_cycle({"P1": ["P2"], "P2": ["P3"], "P3": ["P1"], "P4": ["P1"]}))
print(find_cycle({"P1": ["P2"], "P2": []}))
```

```text
['P1', 'P2', 'P3']
None
```

## Banker's algorithm

A resource is granted only if afterwards some order still lets everyone finish.

```python
def safe_order(available, allocation, maximum):
    free = list(available)
    need = {p: [m - a for m, a in zip(maximum[p], allocation[p])] for p in allocation}
    order, left = [], dict(allocation)
    while left:
        for p, held in left.items():
            if all(n <= f for n, f in zip(need[p], free)):     # p can finish and give everything back
                free = [f + h for f, h in zip(free, held)]
                order.append(p)
                del left[p]
                break
        else:
            return None                                         # unsafe state
    return order

allocation = {"P0": [0, 1, 0], "P1": [2, 0, 0], "P2": [3, 0, 2], "P3": [2, 1, 1], "P4": [0, 0, 2]}
maximum = {"P0": [7, 5, 3], "P1": [3, 2, 2], "P2": [9, 0, 2], "P3": [2, 2, 2], "P4": [4, 3, 3]}
print(safe_order([3, 3, 2], allocation, maximum))
print(safe_order([0, 0, 0], allocation, maximum))
```

```text
['P1', 'P3', 'P0', 'P2', 'P4']
None
```

## Dining philosophers

```python
import threading

forks = [threading.Lock() for _ in range(5)]
meals = [0] * 5

def philosopher(i):
    first, second = sorted([i, (i + 1) % 5])
    for _ in range(100):
        with forks[first], forks[second]:
            meals[i] += 1

threads = [threading.Thread(target=philosopher, args=(i,)) for i in range(5)]
for t in threads: t.start()
for t in threads: t.join()
print(meals)
```

```text
[100, 100, 100, 100, 100]
```

## Best practices

- Hold as few locks at once as possible.
- Document the lock order.
- Take a thread dump on a hang.

## Common mistakes

- ❌ Retrying immediately after rollback → ✅ random backoff, otherwise livelock.
- ❌ Thinking a timeout solves everything → ✅ the partial work must also be rolled back.

## Comparison with other tracks

Databases detect transaction deadlocks and abort one of them; the application must retry the transaction.

## Related materials

- Next: [expert theory](expert.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [PostgreSQL: Deadlocks](https://www.postgresql.org/docs/current/explicit-locking.html#LOCKING-DEADLOCKS)
- [SQL Server: Deadlocks guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-deadlocks-guide)
