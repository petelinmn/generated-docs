---
title: "Quiz: local models"
lang: en
track: llm
kind: module
doc: quiz
slug: 11-local-models
part: 2
tags: [llm,local-models,ollama,llama-cpp,quantization,open-weight,gguf]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no model runtime"
status: draft
updated: 2026-12-03
---

# Quiz: local models

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The main reason to run a model locally?

- A) Fewer tokens
- B) Data privacy and control
- C) Always better quality
- D) Free hardware

<details><summary>Answer</summary>

**B.** Data does not leave the machine.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How much do the weights of a 7B model take at 16 bits in the example?

- A) 7.0 GB
- B) 1 GB
- C) 14.0 GB
- D) 3.5 GB

<details><summary>Answer</summary>

**C.** Parameters × bits / 8.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is quantization?

- A) Enlarging the vocabulary
- B) Encryption
- C) Training from scratch
- D) Storing weights in fewer bits

<details><summary>Answer</summary>

**D.** Less memory, more error.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is Ollama?

- A) A manager and server of local models
- B) A vector format
- C) A token type
- D) A cloud model

<details><summary>Answer</summary>

**A.** Check commands and ports in the documentation.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why is an estimate by weights alone insufficient?

- A) It is not true
- B) The KV cache and a margin are also needed
- C) Weights take no memory
- D) Everything compresses to zero

<details><summary>Answer</summary>

**B.** The cache grows with context.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What happened to the error going from 8 to 4 bits in the example?

- A) Did not change
- B) Became zero
- C) Grew from 0.0031 to 0.0586
- D) Decreased

<details><summary>Answer</summary>

**C.** Fewer bits — a coarser step.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to choose a model?

- A) By name
- B) By logo color
- C) Randomly
- D) By memory, task, license and your own eval

<details><summary>Answer</summary>

**D.** General leaderboards do not replace an eval.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What grows with context length?

- A) KV cache memory
- B) Vocabulary size
- C) Number of parameters
- D) Nothing

<details><summary>Answer</summary>

**A.** A long context quickly hits memory.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why keep a compatible interface?

- A) Not needed
- B) To switch between a local and a cloud model
- C) To enlarge the window
- D) To speed up the network

<details><summary>Answer</summary>

**B.** The address and model name change.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What to do after changing quantization?

- A) Change the key
- B) Delete the dataset
- C) Rerun the eval
- D) Nothing

<details><summary>Answer</summary>

**C.** Quality on the task may change.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does one outlier in weights harm quantization?

- A) Deletes the weight
- B) Speeds up the model
- C) It does not
- D) Enlarges the scale and the error of the other weights

<details><summary>Answer</summary>

**D.** The quantization step is tied to the maximum.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What usually limits generation speed?

- A) Memory bandwidth
- B) Monitor size
- C) Number of vocabulary tokens
- D) Network speed always

<details><summary>Answer</summary>

**A.** Every token reads all the weights.
→ [Expert theory](expert.en.md)

</details>
