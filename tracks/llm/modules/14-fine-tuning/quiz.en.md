---
title: "Quiz: fine-tuning"
lang: en
track: llm
kind: module
doc: quiz
slug: 14-fine-tuning
part: 3
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-03
---

# Quiz: fine-tuning

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does fine-tuning teach best?

- A) Network protocols
- B) Style, format, a narrow skill
- C) Fresh facts
- D) A new vocabulary

<details><summary>Answer</summary>

**B.** Facts are better supplied through RAG.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is trained in LoRA?

- A) Only the tokenizer
- B) Nothing
- C) Two small adapter matrices
- D) All weights

<details><summary>Answer</summary>

**C.** The original weights are frozen.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What share of parameters at rank 8 for a 4096×4096 matrix in the example?

- A) 50%
- B) 100%
- C) 0.001%
- D) 0.39%

<details><summary>Answer</summary>

**D.** 65,536 against 16,777,216.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What must a chat model training example contain?

- A) Messages, the last being the assistant's answer
- B) Only a question
- C) Only a number
- D) An empty string

<details><summary>Answer</summary>

**A.** The validator catches an example without an answer.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What to do before fine-tuning?

- A) Nothing
- B) Prompt, few-shot, RAG, eval
- C) Buy a GPU
- D) Delete the dataset

<details><summary>Answer</summary>

**B.** Cheap means first.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is leakage between training and validation?

- A) A network failure
- B) Vocabulary growth
- C) An overlap of sets that inflates the score
- D) Losing a file

<details><summary>Answer</summary>

**C.** Duplicates must stay on one side.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to avoid leakage from duplicates?

- A) Shuffle randomly
- B) Remove validation
- C) Raise the rank
- D) Split by a hash of the normalized input

<details><summary>Answer</summary>

**D.** In the example `leak: set()`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What to check after fine-tuning besides the task?

- A) That general skills did not degrade
- B) Logo color
- C) Monitor size
- D) Nothing

<details><summary>Answer</summary>

**A.** Forgetting is a known risk.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 A sign of overfitting?

- A) Vocabulary growth
- B) Great on training, worse on validation
- C) The same everywhere
- D) A network error

<details><summary>Answer</summary>

**B.** Fewer epochs, more data.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why does labeling quality matter?

- A) Data is unimportant
- B) It speeds up the network
- C) The model will repeat data errors
- D) It will fix everything

<details><summary>Answer</summary>

**C.** Quality matters more than volume.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Is an adapter tied to the base model?

- A) No, works with any
- B) Only by size
- C) Only by name
- D) Yes, to the specific weights

<details><summary>Answer</summary>

**D.** Fine-tune again when the base changes.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why does fine-tuning not replace RAG for facts?

- A) Facts are learned unreliably and are not updated
- B) It always costs more in tokens
- C) RAG is forbidden
- D) It is not true

<details><summary>Answer</summary>

**A.** The model may invent more confidently.
→ [Expert theory](expert.en.md)

</details>
