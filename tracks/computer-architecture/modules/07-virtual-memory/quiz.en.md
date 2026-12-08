---
title: "Quiz: virtual memory and I/O"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 07-virtual-memory
part: 2
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: virtual memory and I/O

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What gets translated?

- A) the whole address arbitrarily
- B) the page number, the offset is kept
- C) only the offset

<details><summary>Answer</summary>

**B.** A page moves as a whole. Otherwise a translation per byte would be needed.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is the TLB?

- A) a data cache
- B) a translation cache
- C) the interrupt table

<details><summary>Answer</summary>

**B.** It holds recent page table entries, not data or handlers.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
print(divmod(8195, 4096))
```

<details><summary>Answer</summary>

```text
(2, 3)
```

Page 2, offset 3.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Is a page fault always an error?

<details><summary>Answer</summary>

No: demand paging works this way.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why interrupts rather than polling?

<details><summary>Answer</summary>

The processor does other work while the device is busy.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the flaw: "the process allocated 8 GB, so it uses 8 GB of RAM"

<details><summary>Answer</summary>

Physical pages are provided as they are touched.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why do huge pages speed up scanning a large array?

<details><summary>Answer</summary>

One TLB entry covers more memory.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens on a write after `fork`?

<details><summary>Answer</summary>

The page is copied for the writer only.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is Belady's anomaly?

<details><summary>Answer</summary>

With FIFO more frames can produce more faults.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A service periodically freezes for seconds. How do you check memory?

<details><summary>Key points of a good answer</summary>

- Swapping: `vmstat`, major faults.
- Container limits and OOM.
- Garbage collector pauses.
- RSS growth and leaks.
- Memory pressure in OS metrics.

→ [Expert](expert.en.md)

</details>
