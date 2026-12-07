---
title: "Quiz: Hugging Face Transformers"
lang: en
track: llm
kind: library
doc: quiz
slug: hf-transformers
part: 2
tags: [transformers, tokenizer, generation, open-weight-models]
versions: "transformers 5.26.0, torch 2.15.0, SmolLM2-135M-Instruct"
status: draft
updated: 2026-12-07
---

# Quiz: Hugging Face Transformers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a tokenizer do?

- A) Translates languages
- B) Turns text into token ids and back
- C) Trains the model
- D) Stores weights

<details><summary>Answer</summary>

**B.** The model works with numbers.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is `pipeline`?

- A) A weight format
- B) A GPU type
- C) A ready wrapper for a task
- D) A CI pipeline

<details><summary>Answer</summary>

**C.** It hides tokenisation and decoding.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `max_new_tokens` limit?

- A) The prompt length
- B) The vocabulary size
- C) The number of layers
- D) The number of generated tokens

<details><summary>Answer</summary>

**D.** The prompt is not counted.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `do_sample=False` mean?

- A) The most probable token is always taken
- B) Generation is off
- C) A random choice
- D) No training data

<details><summary>Answer</summary>

**A.** Greedy mode.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `decode(out[0])` shows the question too. Why?

- A) Because of padding
- B) `generate` returns input plus continuation
- C) The model repeats the question by template
- D) A tokenizer bug

<details><summary>Answer</summary>

**B.** Slice by input length.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A batch yields garbage for short strings. What to check first?

- A) The Python version
- B) The number of epochs
- C) The padding side
- D) The temperature

<details><summary>Answer</summary>

**C.** It must be left.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A chat model oddly continues the question. A likely cause?

- A) Not enough memory
- B) `max_new_tokens` too large
- C) Wrong dtype
- D) The chat template was not applied

<details><summary>Answer</summary>

**D.** The assistant turn markers are missing.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How large are the weights of a 7-billion model at 16 bit?

- A) About 14 GB
- B) 7 GB
- C) 28 GB
- D) 1.4 GB

<details><summary>Answer</summary>

**A.** 2 bytes per parameter.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What grows with context length during generation?

- A) The layer count
- B) The KV cache
- C) The weights
- D) The vocabulary

<details><summary>Answer</summary>

**B.** Attention keys and values are stored.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A repository asks for `trust_remote_code=True`. What to do?

- A) Run as administrator
- B) Disable the network forever
- C) Read the code and pin `revision`
- D) Enable it blindly

<details><summary>Answer</summary>

**C.** It runs someone else's code.
→ [Expert theory](expert.en.md)

</details>
