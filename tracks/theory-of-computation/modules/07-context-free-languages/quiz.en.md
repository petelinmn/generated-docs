---
title: "Quiz: context-free languages"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 07-context-free-languages
part: 2
tags: [context-free-grammar, pushdown-automaton, ambiguity, cyk-algorithm, pumping-lemma]
status: draft
updated: 2026-12-09
---

# Quiz: context-free languages

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The marks: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which language does the grammar `S → aSb | ε` generate?

- A) All strings of `a` and `b`
- B) `{aⁿbⁿ : n ≥ 0}`
- C) `{aⁿbᵐ}`
- D) Palindromes

<details><summary>Answer</summary>

**B.** Each application of the first rule adds one `a` on the left and one `b` on the right; `ε` ends the derivation.
→ [Basic theory](basics.en.md#grammars)

</details>

## 2. 🟢 What does "context-free" mean?

- A) The rules use no terminals
- B) The nonterminal on the left is replaced independently of its surroundings
- C) The grammar has no recursion
- D) The language does not depend on the alphabet

<details><summary>Answer</summary>

**B.** Each rule has a single nonterminal on the left, so substitution does not depend on context.
→ [Basic theory](basics.en.md#grammars)

</details>

## 3. 🟢 What does a pushdown automaton add to a finite automaton?

- A) More states
- B) A stack of unbounded depth
- C) Nondeterminism
- D) A second alphabet

<details><summary>Answer</summary>

**B.** The stack is memory that lets you match parentheses and count `aⁿbⁿ`. Nondeterminism exists in NFAs too.
→ [Basic theory](basics.en.md#the-pushdown-automaton)

</details>

## 4. 🟢 What does a parse tree show?

- A) Only the list of terminals
- B) The structure of the derivation of a string: which rules were applied and how they nest
- C) The running time of an algorithm
- D) The size of the stack

<details><summary>Answer</summary>

**B.** It is the structure of the string; the order of substitutions does not matter for it.
→ [Basic theory](basics.en.md#the-parse-tree)

</details>

## 5. 🟢 Is it true that regular expressions can recognize balanced parentheses?

- A) Yes, via `*`
- B) No, memory (a stack) is needed
- C) Yes, but only up to depth 10
- D) Yes, via backreferences without limits

<details><summary>Answer</summary>

**B.** A finite automaton does not remember unbounded depth. Option C is true only for a fixed depth, not for the language as a whole.
→ [Basic theory](basics.en.md#why-this-matters)

</details>

## 6. 🟡 What does "the grammar is ambiguous" mean?

- A) It has several start symbols
- B) Some string has more than one parse tree
- C) It generates an infinite language
- D) It has ε-rules

<details><summary>Answer</summary>

**B.** For example, `E → E+E | E*E | n` and the string `n+n*n`.
→ [Advanced theory](advanced.en.md#ambiguity)

</details>

## 7. 🟡 How many parse trees does `n+n*n+n` have in the ambiguous grammar `E → E+E | E*E | n`?

- A) 1
- B) 2
- C) 5
- D) 14

<details><summary>Answer</summary>

**C.** Three operators — the Catalan number `C₃ = 5`. For `n+n*n+n*n` it would be 14.
→ [Advanced theory](advanced.en.md#ambiguity)

</details>

## 8. 🟡 How do you encode the precedence of `*` over `+` in a grammar?

- A) Precedence cannot be expressed in a grammar
- B) Introduce levels: `E → E + T | T`, `T → T * F | F`, `F → n`
- C) Write `*` before `+` in the rule
- D) Add an ε-rule

<details><summary>Answer</summary>

**B.** Multiplication ends up deeper in the tree and is applied first; left recursion gives left associativity.
→ [Advanced theory](advanced.en.md#ambiguity)

</details>

## 9. 🟡 What form do the rules of Chomsky normal form have?

- A) `A → aB` and `A → a`
- B) `A → BC` and `A → a`
- C) `A → BCD`
- D) Any

<details><summary>Answer</summary>

**B.** Option A is the rules of a regular (right-linear) grammar.
→ [Advanced theory](advanced.en.md#chomsky-normal-form)

</details>

## 10. 🟡 What is the running time of CYK for a string of length `n`?

- A) `O(n)`
- B) `O(n log n)`
- C) `O(n²)`
- D) `O(n³)` (times a constant depending on the grammar size)

<details><summary>Answer</summary>

**D.** Three nested loops: substring length, start, split point.
→ [Advanced theory](advanced.en.md#the-cyk-algorithm)

</details>

## 11. 🔴 Why are context-free languages not closed under intersection?

- A) They are closed
- B) `{aⁱbⁱcᵏ} ∩ {aⁱbʲcʲ} = {aⁿbⁿcⁿ}`, and it is not context-free
- C) Because there is one stack
- D) Because of ε-rules

<details><summary>Answer</summary>

**B.** Both source languages are context-free, while their intersection is not. Option C is an intuition, not a proof.
→ [Expert theory](expert.en.md#internals)

</details>

## 12. 🔴 Why does naive recursive descent loop forever on `E → E + n | n`?

- A) Because of the empty string
- B) Left recursion: the function calls itself without consuming input
- C) Because of a lack of tokens
- D) The grammar is ambiguous

<details><summary>Answer</summary>

**B.** The result is a `RecursionError`. Recursion is replaced by a loop: `E → n (+ n)*`.
→ [Expert theory](expert.en.md#1-left-recursion-hangs-recursive-descent)

</details>
