---
title: "Quiz: Turing machines and computability"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 08-turing-machines
part: 3
tags: [turing-machine, halting-problem, decidability, rice-theorem, church-turing-thesis]
status: draft
updated: 2026-12-09
---

# Quiz: Turing machines and computability

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The marks: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a Turing machine consist of?

- A) A stack and a finite number of states
- B) An infinite tape, a head, a finite set of states and a transition table
- C) Only a finite number of states
- D) Registers and a program counter

<details><summary>Answer</summary>

**B.** Option A is a pushdown automaton, C is a finite automaton.
→ [Basic theory](basics.en.md#the-machine)

</details>

## 2. 🟢 What does the machine do in one step?

- A) Reads a symbol, writes a symbol, moves the head and changes state according to the table
- B) Only moves the head
- C) Only reads
- D) Executes arbitrary code

<details><summary>Answer</summary>

**A.** A step is determined by the pair "state, symbol under the head".
→ [Basic theory](basics.en.md#the-machine)

</details>

## 3. 🟢 How does a decidable language differ from a semi-decidable one?

- A) It does not
- B) For a decidable one the TM halts on all inputs; for a semi-decidable one it may fail to halt on strings outside the language
- C) Decidable languages are finite
- D) Semi-decidable languages are regular

<details><summary>Answer</summary>

**B.** Every decidable language is semi-decidable, not the other way around.
→ [Basic theory](basics.en.md#decidability-and-semi-decidability)

</details>

## 4. 🟢 What does the Church–Turing thesis claim?

- A) That a TM is faster than a computer
- B) That everything intuitively computable is computable on a Turing machine
- C) That P ≠ NP
- D) That the halting problem is decidable

<details><summary>Answer</summary>

**B.** It is a thesis, not a theorem: "intuitively computable" is not defined mathematically.
→ [Basic theory](basics.en.md#the-churchturing-thesis)

</details>

## 5. 🟢 Why does the `run_tm` simulator have a `max_steps` parameter?

- A) To speed up the machine
- B) Because you cannot know in advance whether the machine will halt
- C) To enlarge the tape
- D) For debugging

<details><summary>Answer</summary>

**B.** If that could be known, the halting problem would be decidable.
→ [Basic theory](basics.en.md#the-machine)

</details>

## 6. 🟡 How many steps does the given TM for `aⁿbⁿ` take?

- A) `O(n)`
- B) `O(n log n)`
- C) `O(n²)`
- D) `O(2ⁿ)`

<details><summary>Answer</summary>

**C.** For each pair `a`, `b` the head walks the tape there and back: 5, 13, 25 steps for `n = 1, 2, 3`.
→ [Advanced theory](advanced.en.md#the-aⁿbⁿ-recognizer)

</details>

## 7. 🟡 What does adding a second tape to a TM change?

- A) The set of computable functions
- B) Only speed (a quadratic slowdown when simulated on one tape)
- C) The decidability of the halting problem
- D) Nothing, not even speed

<details><summary>Answer</summary>

**B.** The computable functions are the same.
→ [Advanced theory](advanced.en.md#variants-of-turing-machines)

</details>

## 8. 🟡 What does a universal TM do?

- A) Solves the halting problem
- B) Takes the description of a machine and an input and simulates it
- C) Recognizes all languages
- D) Works without a tape

<details><summary>Answer</summary>

**B.** Our `run_tm` is an example: the transition table is passed as data.
→ [Advanced theory](advanced.en.md#the-universal-machine)

</details>

## 9. 🟡 Which argument proves the undecidability of the halting problem?

- A) The pigeonhole principle
- B) The diagonal one: the program "if `halts` says 'halts' — loop, otherwise halt"
- C) Induction on the program length
- D) Enumerating all machines

<details><summary>Answer</summary>

**B.** Any answer of the solver on this program is wrong.
→ [Advanced theory](advanced.en.md#the-halting-problem)

</details>

## 10. 🟡 Which problem is decidable?

- A) Will a program halt on an input
- B) Will a program halt on an input in at most 1000 steps
- C) Does a TM accept at least one string
- D) Are two programs equivalent

<details><summary>Answer</summary>

**B.** It is enough to run it for 1000 steps. The other options are undecidable.
→ [Advanced theory](advanced.en.md#the-halting-problem)

</details>

## 11. 🔴 What does Rice's theorem say?

- A) Any property of a program's text is undecidable
- B) Any nontrivial property of behavior (of the computed function) is undecidable
- C) Any program analysis problem is decidable
- D) The halting problem is decidable for finite programs

<details><summary>Answer</summary>

**B.** Properties of the text (for example, "is there a `while`") are decidable.
→ [Advanced theory](advanced.en.md#rices-theorem)

</details>

## 12. 🔴 Why is the complement of the halting problem not semi-decidable?

- A) It is finite
- B) If both the language and its complement were semi-decidable, the language would be decidable
- C) Because of nondeterminism
- D) It is decidable

<details><summary>Answer</summary>

**B.** Run the two recognizers in parallel: one of them halts. But `HALT` is undecidable.
→ [Expert theory](expert.en.md#reference)

</details>
