---
title: "Quiz: data representation"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 01-data-representation
part: 1
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: data representation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many bits does one hex digit encode?

- A) 2
- B) 4
- C) 8

<details><summary>Answer</summary>

**B.** 16 = 2⁴. 8 bits are two digits, 2 bits give only four values.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Range of int8?

- A) −127…127
- B) −128…127
- C) 0…255

<details><summary>Answer</summary>

**B.** Two's complement has one zero and one extra negative value. C is an unsigned byte.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
print(0b1100 & 0b1010, 0b1100 | 0b1010, 0b1100 ^ 0b1010)
```

<details><summary>Answer</summary>

```text
8 14 6
```

Bitwise AND, OR and XOR.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is stored first in little-endian?

<details><summary>Answer</summary>

The least significant byte.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Find the bug: prices are stored as `float` and compared with `==`

<details><summary>Answer</summary>

Error accumulates. Use integer cents or `Decimal`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How many UTF-8 bytes does a Cyrillic letter take?

<details><summary>Answer</summary>

Two.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is `nan == nan` false?

<details><summary>Answer</summary>

IEEE 754 defines it so; test with `math.isnan`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `round(2.5)` give and why?

<details><summary>Answer</summary>

2: halves round to even.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is `2.0**53 + 1 == 2.0**53`?

<details><summary>Answer</summary>

53 bits of precision cannot distinguish adjacent integers there.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you design a binary file header that survives new versions?

<details><summary>Key points of a good answer</summary>

- A magic number and a version.
- Explicit byte order.
- Lengths of fields and of the header.
- Reserved flags and a checksum.
- Validate lengths before allocating.

→ [Expert](expert.en.md)

</details>
