---
title: "Упражнения: взаимные блокировки"
lang: ru
track: operating-systems
kind: module
doc: exercises
slug: 05-deadlocks
part: 2
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: взаимные блокировки

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Граф ожидания

**Задача:** по тому, кто что держит и ждёт, определи блокировку.

**Ожидаемый результат:**

```text
True
False
```

<details><summary>Подсказка</summary>

Ребро от ждущего к владельцу ресурса.

</details>

<details><summary>Решение</summary>

```python
def has_deadlock(holds, waits):
    owner = {r: p for p, resources in holds.items() for r in resources}
    graph = {p: owner.get(r) for p, r in waits.items()}
    for start in graph:
        seen, node = set(), start
        while node in graph:
            if node in seen:
                return True
            seen.add(node)
            node = graph[node]
    return False

print(has_deadlock({"A": ["r1"], "B": ["r2"]}, {"A": "r2", "B": "r1"}))
print(has_deadlock({"A": ["r1"], "B": ["r2"]}, {"A": "r2"}))
```

```text
True
False
```

Здесь каждый ждёт не больше одного ресурса, поэтому хватает прохода по цепочке.

</details>

## 2. 🟡 Запрос по банкиру

**Задача:** реши, можно ли выдать ресурсы.

**Ожидаемый результат:**

```text
granted
wait: unsafe
```

<details><summary>Подсказка</summary>

Сначала проверь заявленный максимум и наличие.

</details>

<details><summary>Решение</summary>

```python
def request(available, allocation, maximum, process, ask):
    need = [m - a for m, a in zip(maximum[process], allocation[process])]
    if any(x > n for x, n in zip(ask, need)):
        return "exceeds claim"
    if any(x > f for x, f in zip(ask, available)):
        return "wait: not available"
    free = [f - x for f, x in zip(available, ask)]
    alloc = dict(allocation)
    alloc[process] = [a + x for a, x in zip(allocation[process], ask)]
    pending = dict(alloc)
    while pending:
        for p, held in pending.items():
            if all(maximum[p][i] - held[i] <= free[i] for i in range(len(free))):
                free = [f + h for f, h in zip(free, held)]
                del pending[p]
                break
        else:
            return "wait: unsafe"
    return "granted"

allocation, maximum = {"A": [1], "B": [4], "C": [2]}, {"A": [6], "B": [5], "C": [7]}
print(request([3], allocation, maximum, "B", [1]))
print(request([3], allocation, maximum, "A", [3]))
```

```text
granted
wait: unsafe
```

Второй запрос выполним по наличию, но ведёт в небезопасное состояние.

</details>

## 3. 🔴 Проверка порядка

**Задача:** замок с уровнем, бросающий ошибку при нарушении порядка.

**Ожидаемый результат:**

```text
ok
lock order violation: 1 after 2
```

<details><summary>Подсказка</summary>

Помни уровень последнего захваченного.

</details>

<details><summary>Решение</summary>

```python
class OrderedLock:
    held: list[int] = []

    def __init__(self, level):
        self.level = level

    def __enter__(self):
        if self.held and self.level <= self.held[-1]:
            raise RuntimeError(f"lock order violation: {self.level} after {self.held[-1]}")
        self.held.append(self.level)

    def __exit__(self, *exc):
        self.held.pop()

db, cache = OrderedLock(1), OrderedLock(2)
with db, cache:
    print("ok")
try:
    with cache, db:
        pass
except RuntimeError as e:
    print(e)
```

```text
ok
lock order violation: 1 after 2
```

Модель однопоточная; в настоящей нужно потоко-локальное хранилище и сами замки.

</details>
