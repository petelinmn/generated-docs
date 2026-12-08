---
title: "Virtual memory and I/O"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 07-virtual-memory
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Virtual memory and I/O

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Virtual memory gives every process its own address space. The MMU hardware translates virtual addresses to physical ones using page tables, and the TLB caches translations. Alongside it are the I/O mechanisms: interrupts report events, DMA moves data without the processor.

## Key ideas

- Memory is divided into pages, usually 4 KiB.
- The offset within a page is not translated.
- Page tables are multi-level to stay small.
- A TLB miss means a table walk.
- A page fault is not necessarily an error.
- Interrupts and DMA free the processor from waiting.

## Minimal example

```python
PAGE = 4096
page_table = {0: 7, 1: 3, 5: 9}                     # virtual page -> physical frame

def translate(address):
    page, offset = divmod(address, PAGE)
    if page not in page_table:
        raise LookupError(f"page fault on page {page}")
    return page_table[page] * PAGE + offset

print(hex(translate(0x1234)))
try:
    translate(0x2000)
except LookupError as e:
    print(e)
```

```text
0x3234
page fault on page 2
```

## When to use and when not

- ✅ Understanding process memory use, `mmap`, huge pages.
- ✅ Debugging segfaults and slowdowns from swapping.
- ❌ Application code rarely manages pages directly.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | pages, address translation, page faults |
| [2. Advanced](advanced.en.md) | multi-level tables, TLB, replacement |
| [3. Expert](expert.en.md) | interrupts, DMA, copy-on-write, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 07-virtual-memory level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 07-virtual-memory level 6` |

## Related materials

- Prerequisites: [05 · Caches](../05-memory-hierarchy/overview.en.md)
- Next: [08 · Multicore and memory models](../08-multicore-and-memory-models/overview.en.md)
- The OS side: [operating systems](../../../operating-systems/overview.en.md)
- OS policies: replacement, thrashing, mmap: [Virtual memory](../../../operating-systems/modules/07-virtual-memory/overview.en.md)
