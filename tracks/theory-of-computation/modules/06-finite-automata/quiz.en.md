---
title: "Quiz: finite automata and regular languages"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 06-finite-automata
part: 2
tags: [finite-automata, dfa, nfa, regular-expressions, pumping-lemma]
status: draft
updated: 2026-12-09
---

# Quiz: finite automata and regular languages

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The marks: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many transitions does a DFA have from each state on each alphabet symbol?

- A) Exactly one
- B) Any number, including zero
- C) At most one
- D) Only on ε

<details><summary>Answer</summary>

**A.** This is the definition of a deterministic automaton; a trap state is added so a transition is always defined. Option B describes an NFA.
→ [Basic theory](basics.en.md#the-deterministic-finite-automaton-dfa)

</details>

## 2. 🟢 When does an NFA accept a string?

- A) When all paths end in an accepting state
- B) When at least one path leads to an accepting state
- C) When the path is unique
- D) When the string has no `ε`

<details><summary>Answer</summary>

**B.** It accepts if there is at least one accepting path; the other paths do not matter.
→ [Basic theory](basics.en.md#the-nondeterministic-finite-automaton-nfa)

</details>

## 3. 🟢 Which three operations define regular expressions "in theory"?

- A) Sum, difference, product
- B) Union, concatenation, Kleene star
- C) AND, OR, NOT
- D) Group, reference, lookahead

<details><summary>Answer</summary>

**B.** The rest in libraries (`+`, `?`, character classes) is shorthand.
→ [Basic theory](basics.en.md#regular-expressions)

</details>

## 4. 🟢 What does a state of the DFA for "a binary number is divisible by 3" store?

- A) The whole string read so far
- B) The remainder of the number modulo 3
- C) The length of the string
- D) The last symbol

<details><summary>Answer</summary>

**B.** The new remainder after a bit `c` is `(2r + c) mod 3`: three states are enough.
→ [Basic theory](basics.en.md#the-deterministic-finite-automaton-dfa)

</details>

## 5. 🟢 Which `re` function checks a match against the **whole** string?

- A) `re.match`
- B) `re.search`
- C) `re.fullmatch`
- D) `re.findall`

<details><summary>Answer</summary>

**C.** `match` checks only the beginning, `search` looks anywhere.
→ [Basic theory](basics.en.md#regular-expressions)

</details>

## 6. 🟡 How many DFA states are needed for "the fifth symbol from the end is one"?

- A) 6
- B) 10
- C) 32
- D) 64

<details><summary>Answer</summary>

**C.** `2⁵ = 32`: the DFA must remember the last five symbols. An NFA needs only six states.
→ [Advanced theory](advanced.en.md#subset-construction)

</details>

## 7. 🟡 How do you get a DFA for the complement of a language?

- A) Reverse all transitions
- B) Swap the accepting and non-accepting states of a complete DFA
- C) Add ε-transitions
- D) It is impossible

<details><summary>Answer</summary>

**B.** The automaton must be complete (defined on every symbol), otherwise stuck strings would not land in the complement.
→ [Advanced theory](advanced.en.md#closure-of-regular-languages)

</details>

## 8. 🟡 How many states does the product of DFAs with `n` and `m` states have?

- A) `n + m`
- B) `n·m`
- C) `2ⁿ·m`
- D) `max(n, m)`

<details><summary>Answer</summary>

**B.** The product states are pairs `(p, q)`.
→ [Advanced theory](advanced.en.md#closure-of-regular-languages)

</details>

## 9. 🟡 What does minimizing the four-state DFA for "even number of a" give?

- A) 1 state
- B) 2 states
- C) 3 states
- D) 4 states

<details><summary>Answer</summary>

**B.** Only an even and an odd number of `a` are distinguishable.
→ [Advanced theory](advanced.en.md#minimization)

</details>

## 10. 🟡 What does the pumping lemma prove?

- A) That a language is regular
- B) That a language is not regular, if no split can be pumped
- C) That a language is context-free
- D) That an automaton is minimal

<details><summary>Answer</summary>

**B.** It is a necessary condition for regularity, so it serves only to prove non-regularity.
→ [Advanced theory](advanced.en.md#the-pumping-lemma)

</details>

## 11. 🔴 What does `re.match("a|ab", "ab").group()` return?

- A) `ab`
- B) `a`
- C) `None`
- D) An error

<details><summary>Answer</summary>

**B.** Python takes the first successful branch from left to right; `re.fullmatch` for the same pair returns `ab`.
→ [Expert theory](expert.en.md#3-the-alternation-picks-the-first-matching-branch-not-the-longest)

</details>

## 12. 🔴 Why can the Python regular expression `(.+)\1` not be reduced to a finite automaton?

- A) Because of the `re.ASCII` flag
- B) It recognizes `{ww}`, a non-regular language
- C) Because `.` does not match `\n`
- D) Because there is no Kleene star

<details><summary>Answer</summary>

**B.** To check a repeat you must remember the whole string `w`, which a finite number of states cannot do. The indistinguishability classes are infinite.
→ [Expert theory](expert.en.md#4-a-backreference-goes-beyond-regular-languages)

</details>
