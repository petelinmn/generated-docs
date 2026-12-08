---
title: "Virtual memory and I/O: advanced"
lang: en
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

# Virtual memory and I/O: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Multi-level page tables

In x86-64 with 4 levels a 48-bit address splits into four 9-bit indices and a 12-bit offset.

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

Without a translation cache every access would cost four more. Huge pages cover far more memory with the same number of TLB entries.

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

## Page replacement

When frames run out, some page is evicted. FIFO exhibits Belady's anomaly: more memory, more faults.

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

## Best practices

- Watch resident memory (RSS) rather than virtual.
- Use huge pages only after measuring.
- Avoid swapping on latency-sensitive servers.

## Common mistakes

- ❌ Random access over a huge table ignoring the TLB → ✅ locality matters here too.
- ❌ Assuming `mmap` always beats reading → ✅ page faults cost too.

## Comparison with other tracks

Container memory limits count resident pages; see [Docker](../../../docker/overview.en.md) and [Kubernetes](../../../kubernetes/overview.en.md).

## Related materials

- Next: [expert theory](expert.en.md)
- [Memory hierarchy](../05-memory-hierarchy/overview.en.md)

## Sources

- [Linux kernel: x86-64 memory map](https://docs.kernel.org/arch/x86/x86_64/mm.html)
- [Linux kernel: HugeTLB pages](https://docs.kernel.org/admin-guide/mm/hugetlbpage.html)
