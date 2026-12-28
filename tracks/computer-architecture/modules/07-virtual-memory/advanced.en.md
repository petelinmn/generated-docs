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
updated: 2026-12-28
---

# Virtual memory and I/O: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Multi-level page tables

In x86-64 with 4 levels a 48-bit address splits into four 9-bit indices and a 12-bit offset.

The address `0x00007F1234567ABC` split into parts:

| Level 1 (bits 47–39) | Level 2 (bits 38–30) | Level 3 (bits 29–21) | Level 4 (bits 20–12) | Offset (bits 11–0) |
|---|---|---|---|---|
| 254 | 72 | 418 | 359 | 2748 |

```mermaid
flowchart LR
    r["level 1 table"] -->|"read 1"| t2["level 2 table"]
    t2 -->|"read 2"| t3["level 3 table"]
    t3 -->|"read 3"| t4["level 4 table"]
    t4 -->|"read 4"| f["frame 42"]
```

If virtual address `0x400000` is mapped to frame 42, then address `0x400123` translates to 42 × 4096 + `0x123` = 172,323, and the translation costs four memory reads. Lower-level tables exist only for the ranges that have mappings.

## TLB

Without a translation cache every access would cost four more. Huge pages cover far more memory with the same number of TLB entries.

A 64-entry TLB with LRU, the program walks 256 pages of 4 KiB (1 MiB) four times:

| Page size | TLB entries needed | Hit rate |
|---|---|---|
| 4 KiB | 256, more than the capacity: an entry is evicted before it is used again | 0% |
| 2 MiB | 1 | 99.9% |

## Page replacement

When frames run out, some page is evicted. FIFO exhibits Belady's anomaly: more memory, more faults.

FIFO, page references 1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5. A cell shows the frames after the reference, from the oldest page to the newest; `*` marks a fault.

| Reference | 3 frames | 4 frames |
|---|---|---|
| 1 | 1 `*` | 1 `*` |
| 2 | 1 2 `*` | 1 2 `*` |
| 3 | 1 2 3 `*` | 1 2 3 `*` |
| 4 | 2 3 4 `*` | 1 2 3 4 `*` |
| 1 | 3 4 1 `*` | 1 2 3 4 |
| 2 | 4 1 2 `*` | 1 2 3 4 |
| 5 | 1 2 5 `*` | 2 3 4 5 `*` |
| 1 | 1 2 5 | 3 4 5 1 `*` |
| 2 | 1 2 5 | 4 5 1 2 `*` |
| 3 | 2 5 3 `*` | 5 1 2 3 `*` |
| 4 | 5 3 4 `*` | 1 2 3 4 `*` |
| 5 | 5 3 4 | 2 3 4 5 `*` |
| total faults | 9 | 10 |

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
