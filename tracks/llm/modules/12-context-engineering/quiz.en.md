---
title: "Quiz: context engineering"
lang: en
track: llm
kind: module
doc: quiz
slug: 12-context-engineering
part: 2
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Quiz: context engineering

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is context engineering?

- A) Network setup
- B) Managing the contents of the model's window
- C) Training the model
- D) Choosing a font

<details><summary>Answer</summary>

**B.** What, in what order and volume.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why a reserve for the answer?

- A) For the key
- B) It is not needed
- C) The answer also takes the window
- D) For the cache

<details><summary>Answer</summary>

**C.** Otherwise the answer is cut off.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What grows with each dialogue turn?

- A) System instructions
- B) The vocabulary
- C) Nothing
- D) The history

<details><summary>Answer</summary>

**D.** It must be trimmed or compressed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What remains at a window of 1000 and a reserve of 500 in the example?

- A) System and question
- B) All parts
- C) Only documents
- D) Nothing

<details><summary>Answer</summary>

**A.** The rest did not fit.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 How to count part sizes?

- A) In pages
- B) In tokens
- C) In words
- D) In bytes

<details><summary>Answer</summary>

**B.** Limits and price are in tokens.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is cached in prompt caching?

- A) The API key
- B) The vocabulary
- C) The common request prefix
- D) The model's answer

<details><summary>Answer</summary>

**C.** Only when the beginning matches verbatim.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to arrange parts for the cache?

- A) The other way round
- B) Randomly
- C) It does not matter
- D) Stable first, changing last

<details><summary>Answer</summary>

**D.** Prefix 3 against 0 in the example.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does message deduplication do?

- A) Removes repeats by normalized text
- B) Encrypts
- C) Deletes all
- D) Translates

<details><summary>Answer</summary>

**A.** Of 4 messages 2 remained.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What is dangerous about a history summary?

- A) Nothing
- B) It loses detail
- C) Enlarges the window
- D) Breaks the tokenizer

<details><summary>Answer</summary>

**B.** Store key facts separately.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What is worth logging?

- A) API keys
- B) Nothing
- C) Tokens, cache hits, window share by part
- D) Only the time of day

<details><summary>Answer</summary>

**C.** That shows what eats the budget.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why is a timestamp at the start of the prompt bad for the cache?

- A) Raises the temperature
- B) Deletes history
- C) It is not
- D) It changes the prefix on every request

<details><summary>Answer</summary>

**D.** Move it to the end.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does priority greedy filling show?

- A) A less important but small part may survive when a larger more important one did not fit
- B) The important is always kept
- C) Order is unimportant
- D) The window is infinite

<details><summary>Answer</summary>

**A.** In the example the examples (300) took the remainder.
→ [Expert theory](expert.en.md)

</details>
