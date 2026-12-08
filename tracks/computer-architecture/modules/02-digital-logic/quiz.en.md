---
title: "Quiz: digital logic"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: digital logic

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which gate can build everything?

- A) AND
- B) NAND
- C) XOR

<details><summary>Answer</summary>

**B.** NAND is functionally complete. AND alone cannot negate, XOR cannot produce AND.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is XOR(1, 1)?

- A) 0
- B) 1
- C) 2

<details><summary>Answer</summary>

**A.** The inputs are equal. OR would give 1, and a bit cannot be 2.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
a, b, c = 1, 1, 1
print(a ^ b ^ c, (a & b) | (c & (a ^ b)))
```

<details><summary>Answer</summary>

```text
1 1
```

1+1+1 = 3: sum 1, carry 1.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does one flip-flop store?

<details><summary>Answer</summary>

One bit.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is a multiplexer for in a CPU?

<details><summary>Answer</summary>

To choose where an operand comes from or what gets written.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: signed overflow is judged by the carry flag

<details><summary>Answer</summary>

Carry concerns unsigned arithmetic; signed arithmetic has its own condition.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a 64-bit ripple adder slow?

<details><summary>Answer</summary>

The carry passes through every bit in turn.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why a clock?

<details><summary>Answer</summary>

So state updates after the computation has settled.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens if a flip-flop's setup time is violated?

<details><summary>Answer</summary>

Metastability is possible: the value is undefined for a while.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Which blocks would you use to build the simplest processor?

<details><summary>Key points of a good answer</summary>

- A program counter and instruction memory.
- Registers and an ALU.
- A decoder and control logic.
- Source selection multiplexers.
- A clock.

→ [Expert](expert.en.md)

</details>
