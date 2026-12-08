---
title: "Quiz: assembly and function calls"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: assembly and function calls

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a `while` become?

- A) always a special loop instruction
- B) a test and jumps
- C) a function call

<details><summary>Answer</summary>

**B.** A loop is a conditional jump. Special instructions are neither universal nor required, and no call is needed.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 First arguments in System V x86-64?

- A) `rcx, rdx`
- B) `rdi, rsi`
- C) `rax, rbx`

<details><summary>Answer</summary>

**B.** A is Windows x64. `rax` is for the result, `rbx` is callee-saved.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
s = []
for x in "abc":
    s.append(x)
print(s.pop(), s.pop())
```

<details><summary>Answer</summary>

```text
c b
```

A stack returns in reverse order.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is the return address for?

<details><summary>Answer</summary>

Where to continue after the function finishes.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 When must a function save `ra`?

<details><summary>Answer</summary>

When it calls other functions itself.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: a C function returns the address of a local array

<details><summary>Answer</summary>

The frame is released and the memory will be reused.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is a stack buffer overflow?

<details><summary>Answer</summary>

Writing past a local array, corrupting adjacent data and the return address.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How does ASLR help?

<details><summary>Answer</summary>

It places code and stack at random addresses, so an attacker cannot easily guess targets.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why are functions missing from a release trace?

<details><summary>Answer</summary>

They were inlined or turned into a tail jump.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A process crashes in a native library after an upgrade. Where do you start?

<details><summary>Key points of a good answer</summary>

- Get a dump and symbols.
- Inspect the stack and call signatures.
- Check ABI and version compatibility.
- Reproduce with sanitizers.
- Roll back if needed and isolate the change.

→ [Expert](expert.en.md)

</details>
