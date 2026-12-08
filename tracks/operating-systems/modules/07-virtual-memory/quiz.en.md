---
title: "Quiz: virtual memory"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: virtual memory

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which policy gives the fewest faults?

- A) FIFO
- B) LRU
- C) optimal

<details><summary>Answer</summary>

**C.** It knows the future. LRU and FIFO judge by the past.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is thrashing?

- A) frequent thread switching
- B) constant paging due to too few frames
- C) disk fragmentation

<details><summary>Answer</summary>

**B.** Working sets do not fit. A and C are different phenomena.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
print(len(set([1, 2, 1, 3][-3:])))
```

<details><summary>Answer</summary>

```text
3
```

The three-access window holds three distinct pages.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the accessed bit do in clock?

<details><summary>Answer</summary>

Gives the page a second chance.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why track dirty pages?

<details><summary>Answer</summary>

Only they must be written before the frame is reused.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the flaw: "little free memory means trouble"

<details><summary>Answer</summary>

Linux uses free memory for cache; check available memory and pressure.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What happens to a write in a private file mapping?

<details><summary>Answer</summary>

The process gets its own page copy; the file is unchanged.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does a big scan hurt an LRU cache?

<details><summary>Answer</summary>

One-off pages evict frequently used ones.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How does a minor fault differ from a major one?

<details><summary>Answer</summary>

It needs no storage read.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you process a 50 GB file on a machine with 8 GB of RAM?

<details><summary>Key points of a good answer</summary>

- Stream it in blocks.
- Or `mmap` with sequential access.
- External sorting if needed.
- Do not accumulate results in memory.
- Measure faults and RSS.

→ [Expert](expert.en.md)

</details>
