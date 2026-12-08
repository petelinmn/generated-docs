---
title: "Virtual memory: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Virtual memory: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Linux** keeps anonymous and file-backed pages and evicts them with LRU approximations (newer kernels offer multi-generational LRU). Clean file pages can simply be dropped, anonymous ones only go to swap.

**`mmap`** maps a file or anonymous memory: shared mappings are visible to all, private ones are copied on write.

```python
import mmap, os, tempfile

fd, path = tempfile.mkstemp()
os.write(fd, b"abcdef")
shared = mmap.mmap(fd, 0, access=mmap.ACCESS_WRITE)
private = mmap.mmap(fd, 0, access=mmap.ACCESS_COPY)      # copy-on-write view
private[0:1] = b"Z"
shared[1:2] = b"Y"
shared.flush()
print(private[:2], shared[:2])
shared.close(); private.close(); os.close(fd)
with open(path, "rb") as f:
    print(f.read())
os.remove(path)
```

```text
b'Zb' b'aY'
b'aYcdef'
```

The **OOM killer** picks a victim by a score that accounts for memory used and the `oom_score_adj` setting.

## Reference

| Policy | Idea | Note |
|---|---|---|
| optimal | furthest in the future | unattainable yardstick |
| FIFO | oldest | Belady's anomaly |
| LRU | least recently used | exact version is costly |
| clock | accessed bit | LRU approximation |
| aging | shift counters | approximation with history |
| LFU | least frequently | old popular pages stick |

| Fault kind | Requires |
|---|---|
| minor | only a mapping update |
| major | a storage read |
| invalid | a signal to the process |

## Gotchas

### A scan flushes the cache

```python
def hits(refs, frames):
    memory, count = [], 0
    for p in refs:
        if p in memory:
            count += 1
            memory.remove(p)
        elif len(memory) == frames:
            memory.pop(0)
        memory.append(p)
    return count

hot = [1, 2, 3] * 5
scan = list(range(100, 110))
print(hits(hot + hot, 4), hits(hot + scan + hot, 4))
```

```text
27 24
```

One large pass evicts hot pages — which is why real systems distinguish one-off accesses from repeated ones.

### First touch costs a fault

```python
def first_touch_faults(size_pages, stride):
    return len({i for i in range(0, size_pages, stride)})

print(first_touch_faults(1000, 1), first_touch_faults(1000, 10))
```

```text
1000 100
```

Latency-sensitive programs pre-fault memory.

### I/O errors through `mmap`

A read error on a mapped file arrives not as an error from `read` but as a signal (SIGBUS) at the moment of memory access.

### cgroup limits and the page cache

A container's file cache counts toward its memory; "used" metrics can look alarming although part is easily reclaimed.

## Trade-offs and alternatives

- **Swap on or off:** headroom versus unpredictable latency.
- **`mmap` or `read`:** fewer copies versus less explicit errors and faults.
- **Overcommit:** saves memory but postpones failure to a bad moment.

## Interview questions

**1. What is demand paging?**

<details><summary>Answer</summary>

Loading a page on first access.

</details>

**2. Why is the optimal policy unattainable?**

<details><summary>Answer</summary>

It needs the future.

</details>

**3. How does clock work?**

<details><summary>Answer</summary>

The hand clears accessed bits and picks a page with zero.

</details>

**4. What is a working set?**

<details><summary>Answer</summary>

Pages used within a recent window.

</details>

**5. How do you cure thrashing?**

<details><summary>Answer</summary>

Fewer concurrent processes or more memory.

</details>

**6. What is Belady's anomaly?**

<details><summary>Answer</summary>

More faults with more memory under FIFO.

</details>

**7. Which pages can be dropped without writing?**

<details><summary>Answer</summary>

Clean ones that have a copy in a file.

</details>

**8. What does copy-on-write give?**

<details><summary>Answer</summary>

A fast `fork` and memory savings.

</details>

**9. What is the OOM killer?**

<details><summary>Answer</summary>

Forced termination of a process when memory runs out.

</details>

**10. How do you see memory pressure on Linux?**

<details><summary>Answer</summary>

PSI in `/proc/pressure/memory`, `vmstat`.

</details>

## Cheat sheet

| Sign | Conclusion |
|---|---|
| major faults rising | not enough memory |
| heavy swap in/out | thrashing is near |
| process vanished | check OOM in `dmesg` |

## Related materials

- [Memory limits in Kubernetes](../../../kubernetes/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux man-pages: mmap(2)](https://man7.org/linux/man-pages/man2/mmap.2.html)
- [Linux man-pages: proc_pid_oom_score_adj(5)](https://man7.org/linux/man-pages/man5/proc_pid_oom_score_adj.5.html)
- [Python: mmap](https://docs.python.org/3/library/mmap.html)
