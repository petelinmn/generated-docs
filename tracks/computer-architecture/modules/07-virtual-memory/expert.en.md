---
title: "Virtual memory and I/O: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 07-virtual-memory
part: 2
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Virtual memory and I/O: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Interrupts.** A device signals, the processor saves state between instructions and calls a handler from the vector table. The timer interrupt lets the OS preempt.

```python
pending, log = [], []

def device_finishes(name):
    pending.append(name)                    # raises an interrupt line

def cpu_step(instruction):
    log.append(instruction)
    while pending:                          # checked between instructions
        log.append(f"irq:{pending.pop(0)}")

cpu_step("a")
device_finishes("disk")
cpu_step("b")
cpu_step("c")
print(log)
```

```text
['a', 'b', 'irq:disk', 'c']
```

**DMA.** A controller moves blocks between a device and memory itself; the IOMMU translates device addresses and restricts their access.

**Copy-on-write.** On `fork` only the tables are copied; physical pages are shared until the first write.

```python
class Space:
    def __init__(self, pages):
        self.pages = pages                       # page -> [content, reference count]

    def fork(self):
        for frame in self.pages.values():
            frame[1] += 1
        return Space(dict(self.pages))            # share frames, copy only the table

    def write(self, n, value):
        frame = self.pages[n]
        if frame[1] > 1:                          # copy on first write
            frame[1] -= 1
            frame = self.pages[n] = [frame[0], 1]
        frame[0] = value

parent = Space({0: ["A", 1], 1: ["B", 1]})
child = parent.fork()
child.write(0, "Z")
print(parent.pages[0][0], child.pages[0][0], parent.pages[1] is child.pages[1])
```

```text
A Z True
```

## Reference

| Page table entry bit | Meaning |
|---|---|
| present | page is in memory |
| writable | writes allowed |
| user | reachable from user mode |
| accessed | page was touched |
| dirty | page was modified |
| no-execute | execution forbidden |

| I/O method | Who moves data | How completion is known |
|---|---|---|
| polling | processor | checks in a loop |
| interrupts | processor | device signals |
| DMA | controller | interrupt at the end |

x86-64 pages: 4 KiB, 2 MiB, 1 GiB. Five-level tables extend virtual addresses to 57 bits. Some ARM64 systems use 16 or 64 KiB base pages.

## Gotchas

### A stale TLB entry

```python
page_table, tlb = {1: 10}, {}

def lookup(page):
    if page not in tlb:
        tlb[page] = page_table[page]
    return tlb[page]

print(lookup(1))
page_table[1] = 99
print(lookup(1))                 # still the old frame
tlb.pop(1)                        # TLB invalidation
print(lookup(1))
```

```text
10
10
99
```

The OS must invalidate the TLB, including on other cores (TLB shootdown), and that is expensive.

### Reserved is not resident

```python
import mmap

big = mmap.mmap(-1, 64 * 1024 * 1024)      # reserve 64 MiB of anonymous memory
big[0] = 1                                 # only touched pages need physical frames
print(len(big), big[0], big[10_000_000])
big.close()
```

```text
67108864 1 0
```

### Polling is not always bad

```python
def polling(ready_after):
    checks = 0
    while checks < ready_after:          # the CPU does nothing else meanwhile
        checks += 1
    return checks

print(polling(1_000_000))
```

```text
1000000
```

For very fast devices polling is cheaper than interrupts — high-performance network stacks do this.

### `fork` and garbage collection

Any write to object headers (reference counts, GC marks) copies the page, so "shared" memory quickly stops being shared.

## Trade-offs and alternatives

- **Page size:** large pages cut TLB misses but waste more and take longer to zero.
- **Interrupts or polling:** the former save CPU, the latter latency.
- **Swap:** rescues from memory shortage at the cost of unpredictable latency.

## Interview questions

**1. What does the MMU do?**

<details><summary>Answer</summary>

Translates virtual addresses and checks permissions.

</details>

**2. Why multi-level tables?**

<details><summary>Answer</summary>

A flat table for the whole space would be enormous.

</details>

**3. What is the TLB?**

<details><summary>Answer</summary>

A cache of address translations.

</details>

**4. Kinds of page fault?**

<details><summary>Answer</summary>

Minor (already in memory or new), major (needs disk read), invalid access.

</details>

**5. What is a segmentation fault?**

<details><summary>Answer</summary>

Access to an unmapped address or violating permissions.

</details>

**6. How does copy-on-write work?**

<details><summary>Answer</summary>

Pages are shared and write-protected; a write triggers a copy.

</details>

**7. Why DMA?**

<details><summary>Answer</summary>

To free the processor from copying.

</details>

**8. What is thrashing?**

<details><summary>Answer</summary>

The system spends its time paging instead of working.

</details>

**9. What does the timer interrupt do?**

<details><summary>Answer</summary>

Returns control to the OS for scheduling.

</details>

**10. Why is switching processes costlier than threads?**

<details><summary>Answer</summary>

The address space changes, hurting the TLB and caches.

</details>

## Cheat sheet

| Concept | In short |
|---|---|
| page / frame | virtual / physical |
| PTE | page table entry |
| TLB | cache of PTEs |
| IRQ | interrupt request |
| DMA | transfer without the CPU |

## Related materials

- [Asynchronous I/O in Python](../../../python/modules/14-asyncio/overview.en.md)
- [Pipelining](../06-pipelining/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux kernel: Memory management concepts](https://docs.kernel.org/admin-guide/mm/concepts.html)
- [Linux kernel: Dynamic DMA mapping Guide](https://docs.kernel.org/core-api/dma-api-howto.html)
- [Linux man-pages: fork(2)](https://man7.org/linux/man-pages/man2/fork.2.html)
