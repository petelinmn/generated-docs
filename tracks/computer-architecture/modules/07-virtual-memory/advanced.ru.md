---
title: "Виртуальная память и ввод-вывод: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 07-virtual-memory
part: 2
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуальная память и ввод-вывод: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Многоуровневые таблицы

В x86-64 с 4 уровнями 48-битный адрес делится на четыре индекса по 9 бит и 12 бит смещения.

```python
def indices(va):
    offset = va & 0xFFF
    return [(va >> shift) & 0x1FF for shift in (39, 30, 21, 12)], offset

print(indices(0x00007F1234567ABC))
```

```text
([254, 72, 418, 359], 2748)
```

```python
def make_table():
    return {}

def map_page(root, va, frame):
    node = root
    for shift in (39, 30, 21):
        node = node.setdefault(va >> shift & 0x1FF, make_table())
    node[va >> 12 & 0x1FF] = frame

def walk(root, va):
    node, reads = root, 0
    for shift in (39, 30, 21, 12):
        node = node[va >> shift & 0x1FF]
        reads += 1
    return node * 4096 + (va & 0xFFF), reads

root = make_table()
map_page(root, 0x400000, 42)
print(walk(root, 0x400123))
```

```text
(172323, 4)
```

## TLB

Без кеша переводов каждое обращение стоило бы ещё четырёх. Большие страницы покрывают той же таблицей TLB гораздо больше памяти.

```python
from collections import OrderedDict

def tlb_hit_rate(addresses, entries=64, page=4096):
    tlb, hits = OrderedDict(), 0
    for a in addresses:
        n = a // page
        if n in tlb:
            hits += 1
            tlb.move_to_end(n)
        else:
            tlb[n] = True
            if len(tlb) > entries:
                tlb.popitem(last=False)
    return round(hits / len(addresses), 3)

scan = [i * 4096 for i in range(256)] * 4                 # touch 256 pages repeatedly (1 MiB)
print(tlb_hit_rate(scan), tlb_hit_rate(scan, page=2 * 1024 * 1024))
```

```text
0.0 0.999
```

## Замещение страниц

Когда фреймов не хватает, какую-то страницу вытесняют. У FIFO есть аномалия Белади: больше памяти — больше промахов.

```python
def run(references, frames):
    memory, faults = [], 0
    for page in references:
        if page not in memory:
            faults += 1
            if len(memory) == frames:
                memory.pop(0)                  # FIFO replacement
            memory.append(page)
    return faults

refs = [1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5]
print(run(refs, 3), run(refs, 4))
```

```text
9 10
```

## Лучшие практики

- Следить за резидентной памятью (RSS), а не за виртуальной.
- Использовать большие страницы только после измерений.
- Не допускать подкачки на серверах с жёсткими задержками.

## Частые ошибки

- ❌ Случайный доступ по огромной таблице без учёта TLB → ✅ локальность важна и здесь.
- ❌ Считать `mmap` всегда быстрее чтения → ✅ page faults тоже стоят.

## Сравнение с другими треками

Лимиты памяти контейнеров считают резидентные страницы; см. [Docker](../../../docker/overview.ru.md) и [Kubernetes](../../../kubernetes/overview.ru.md).

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Иерархия памяти](../05-memory-hierarchy/overview.ru.md)

## Источники

- [Linux kernel: x86-64 memory map](https://docs.kernel.org/arch/x86/x86_64/mm.html)
- [Linux kernel: HugeTLB pages](https://docs.kernel.org/admin-guide/mm/hugetlbpage.html)
