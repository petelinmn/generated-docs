---
title: "Виртуальная память: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуальная память: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [управление памятью](../06-memory-management/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Программы занимают больше виртуальной памяти, чем реально используют, а суммарно часто больше, чем есть ОЗУ.

## По требованию

```python
class Space:
    def __init__(self, size):
        self.size, self.resident, self.faults = size, {}, 0

    def read(self, page):
        if page >= self.size:
            raise MemoryError("segfault")
        if page not in self.resident:
            self.faults += 1
            self.resident[page] = 0           # zero-filled on first touch
        return self.resident[page]

s = Space(1_000_000)
for p in (0, 1, 1, 500):
    s.read(p)
print(s.size, len(s.resident), s.faults)
```

```text
1000000 3 3
```

## Политики замещения

FIFO выбрасывает самую старую, LRU — давно не используемую, оптимальная — нужную позже всех (она требует знать будущее и служит эталоном).

```python
def faults(refs, frames, policy):
    memory, count = [], 0
    for i, page in enumerate(refs):
        if page in memory:
            if policy == "lru":
                memory.remove(page)
                memory.append(page)
            continue
        count += 1
        if len(memory) == frames:
            if policy == "optimal":          # evict the page needed furthest in the future
                future = refs[i + 1:]
                victim = max(memory, key=lambda p: future.index(p) if p in future else len(future))
                memory.remove(victim)
            else:
                memory.pop(0)
        memory.append(page)
    return count

refs = [7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1]
for policy in ("fifo", "lru", "optimal"):
    print(policy, faults(refs, 3, policy))
```

```text
fifo 15
lru 12
optimal 9
```

## Цена промаха

Даже редкие промахи с чтением диска доминируют в среднем времени (числа условны).

```python
def effective_ns(fault_rate, memory_ns=100, fault_ns=8_000_000):
    return (1 - fault_rate) * memory_ns + fault_rate * fault_ns

for p in (0, 0.000001, 0.001):
    print(p, round(effective_ns(p)))
```

```text
0 100
1e-06 108
0.001 8100
```

## Ошибки новичка

- ❌ Считать swap бесплатным расширением памяти → ✅ он на порядки медленнее.
- ❌ Путать виртуальный размер с занятой памятью → ✅ смотреть резидентный.
- ❌ Думать, что LRU оптимален → ✅ это лишь хорошее приближение.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [LRU на списке и словаре](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md)

## Источники

- [OSTEP: Beyond Physical Memory — Mechanisms](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-beyondphys.pdf)
- [OSTEP: Beyond Physical Memory — Policies](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-beyondphys-policy.pdf)
