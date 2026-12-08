---
title: "Quiz: CPU and instruction sets"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 03-cpu-and-instructions
part: 1
tags: [computer-science, computer-architecture, cpu, instruction-set, risc-v, x86-64, arm64]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: CPU and instruction sets

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a branch do?

- A) changes the program counter
- B) clears registers
- C) copies memory

<details><summary>Answer</summary>

**A.** Control moves to a new address. A branch touches neither registers nor memory.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which architecture has variable-length instructions?

- A) ARM64
- B) x86-64
- C) RV32I

<details><summary>Answer</summary>

**B.** From 1 to 15 bytes. ARM64 and base RISC-V use 4 bytes.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
word = 0x007302B3
print(word >> 7 & 0x1F)
```

<details><summary>Answer</summary>

```text
5
```

This is the destination register field.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which is faster: a register or main memory?

<details><summary>Answer</summary>

A register, by orders of magnitude.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How is CPU time computed?

<details><summary>Answer</summary>

Instructions × CPI / frequency.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the flaw: "3.5 GHz is always faster than 3 GHz"

<details><summary>Answer</summary>

Another processor may do more per cycle and execute fewer instructions.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does a stack machine differ from a register machine?

<details><summary>Answer</summary>

Operands come from a stack rather than being named in the instruction.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 50% of the time is sped up 10×. Overall gain?

<details><summary>Answer</summary>

About 1.82×: `1 / (0.5 + 0.05)`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why can CPI be 0.5 today?

<details><summary>Answer</summary>

Several instructions execute in parallel in one cycle.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

What should you consider when moving a service from x86-64 to ARM64?

<details><summary>Key points of a good answer</summary>

- Builds and container images for both architectures.
- Native dependencies.
- Memory model differences for concurrent code.
- SIMD code.
- Load tests for cost and latency.

→ [Expert](expert.en.md)

</details>
