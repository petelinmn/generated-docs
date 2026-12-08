---
title: "Многоядерность и модели памяти: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Многоядерность и модели памяти: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Когерентность: MESI

Каждая копия линии находится в состоянии Modified, Exclusive, Shared или Invalid. Запись инвалидирует чужие копии.

```python
class Line:
    def __init__(self, cores):
        self.state = ["I"] * cores

    def read(self, core):
        if self.state[core] == "I":
            others = [i for i, s in enumerate(self.state) if s != "I"]
            for i in others:
                self.state[i] = "S"                      # a modified copy is written back
            self.state[core] = "S" if others else "E"
        return self.state[:]

    def write(self, core):
        self.state = ["I"] * len(self.state)             # invalidate all other copies
        self.state[core] = "M"
        return self.state[:]

line = Line(3)
print(line.read(0))
print(line.read(1))
print(line.write(1))
print(line.read(2))
```

```text
['E', 'I', 'I']
['S', 'S', 'I']
['I', 'M', 'I']
['I', 'S', 'S']
```

## Переупорядочивание

Классический тест: каждый поток пишет свою переменную и читает чужую. При последовательной согласованности оба нуля невозможны; на реальном железе, где чтение может обогнать запись, — возможны.

```python
from itertools import permutations

T1 = [("store", "x"), ("load", "y", "r1")]
T2 = [("store", "y"), ("load", "x", "r2")]

def run(order):
    memory, regs = {"x": 0, "y": 0}, {}
    for op in order:
        if op[0] == "store":
            memory[op[1]] = 1
        else:
            regs[op[2]] = memory[op[1]]
    return regs["r1"], regs["r2"]

def outcomes(t1_orders, t2_orders):
    seen = set()
    for a in t1_orders:
        for b in t2_orders:
            for mix in set(permutations([0, 0, 1, 1])):
                queues = [list(a), list(b)]
                seen.add(run([queues[i].pop(0) for i in mix]))
    return sorted(seen)

print(outcomes([T1], [T2]))                                  # sequential consistency
print(outcomes([T1, T1[::-1]], [T2, T2[::-1]]))              # a load may pass an earlier store
```

```text
[(0, 1), (1, 0), (1, 1)]
[(0, 0), (0, 1), (1, 0), (1, 1)]
```

## Сравнить и заменить

Атомарная инструкция CAS записывает новое значение, только если старое не изменилось. На ней строят lock-free алгоритмы.

```python
import threading

class Atomic:
    def __init__(self, value=0):
        self.value, self._guard = value, threading.Lock()   # stands in for one hardware instruction

    def compare_and_swap(self, expected, new):
        with self._guard:
            if self.value != expected:
                return False
            self.value = new
            return True

def increment(atom):
    while True:
        old = atom.value
        if atom.compare_and_swap(old, old + 1):             # retry if someone was faster
            return

a = Atomic()
threads = [threading.Thread(target=lambda: [increment(a) for _ in range(5000)]) for _ in range(4)]
for t in threads: t.start()
for t in threads: t.join()
print(a.value)
```

```text
20000
```

## Лучшие практики

- Меньше разделять: локальные накопители и обмен сообщениями.
- Пользоваться готовыми примитивами и конкурентными коллекциями.
- Брать несколько блокировок всегда в одном порядке.

## Частые ошибки

- ❌ Считать `volatile` блокировкой → ✅ он не делает `x++` атомарным.
- ❌ Самодельная двойная проверка без гарантий памяти → ✅ `Lazy<T>` или блокировка.

## Сравнение с другими треками

В C# для атомарных операций служит класс `Interlocked`, в C++ — `std::atomic` с явным порядком памяти.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Виртуальная память и TLB](../07-virtual-memory/overview.ru.md)

## Источники

- [.NET: Interlocked](https://learn.microsoft.com/en-us/dotnet/api/system.threading.interlocked)
- [Linux kernel: Memory barriers](https://www.kernel.org/doc/Documentation/memory-barriers.txt)
