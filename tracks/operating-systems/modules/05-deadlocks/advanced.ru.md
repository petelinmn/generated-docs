---
title: "Взаимные блокировки: продвинутая теория"
lang: ru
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

# Взаимные блокировки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Не держать и ждать

Если второй ресурс занят, отпускаем первый и пробуем позже.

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

## Обнаружение

Граф «кто кого ждёт»; цикл означает блокировку.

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

## Алгоритм банкира

Ресурс выдаётся, только если после этого существует порядок, в котором все смогут завершиться.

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

## Обедающие философы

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

## Лучшие практики

- Держать как можно меньше замков одновременно.
- Документировать порядок захвата.
- Снимать дамп потоков при зависании.

## Частые ошибки

- ❌ Повторять без паузы после отката → ✅ случайная задержка, иначе livelock.
- ❌ Считать, что тайм-аут решает всё → ✅ нужно ещё корректно откатить сделанное.

## Сравнение с другими треками

СУБД обнаруживают взаимные блокировки транзакций и отменяют одну из них; приложение должно повторить транзакцию.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [PostgreSQL: Deadlocks](https://www.postgresql.org/docs/current/explicit-locking.html#LOCKING-DEADLOCKS)
- [SQL Server: Deadlocks guide](https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-deadlocks-guide)
