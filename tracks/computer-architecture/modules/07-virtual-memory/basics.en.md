---
title: "Virtual memory and I/O: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 07-virtual-memory
part: 2
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Virtual memory and I/O: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [memory hierarchy](../05-memory-hierarchy/basics.en.md) · **Time:** ~1 h

## Why it matters

Without virtual memory programs would interfere and have to know where they are loaded. Virtual addresses give isolation, protection and flexible placement.

## Address translation

The page number is replaced with a physical frame number, the offset stays.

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

## Page fault

If a page is not present, the processor transfers control to the OS, which loads the page and retries the instruction — or kills the process if the access is invalid.

## A file as memory

```python
import mmap, os, tempfile

fd, path = tempfile.mkstemp()
os.write(fd, b"hello virtual memory")
with mmap.mmap(fd, 0) as view:               # the file appears as memory
    print(view[:5])
    view[0:5] = b"HELLO"
os.close(fd)
print(open(path, "rb").read())
os.remove(path)
print(mmap.PAGESIZE in (4096, 16384, 65536))
```

```text
b'hello'
b'HELLO virtual memory'
True
```

## Beginner mistakes

- ❌ Taking a pointer value for a physical address → ✅ it is virtual.
- ❌ Confusing reserved with resident memory → ✅ pages are provided on first touch.
- ❌ Treating every page fault as an error → ✅ it is a normal mechanism.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [CPU and modes](../03-cpu-and-instructions/overview.en.md)

## Sources

- [Linux kernel: Memory management concepts](https://docs.kernel.org/admin-guide/mm/concepts.html)
- [Python: mmap](https://docs.python.org/3/library/mmap.html)
