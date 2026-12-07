---
title: "Quiz: Ollama"
lang: en
track: llm
kind: library
doc: quiz
slug: ollama
part: 2
tags: [ollama, local-models, quantization, llm-api]
versions: "Ollama (REST API), ollama Python 0.6.5"
status: draft
updated: 2026-12-07
---

# Quiz: Ollama

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `ollama pull` do?

- A) Publishes a model
- B) Downloads a model
- C) Starts a chat
- D) Updates Ollama

<details><summary>Answer</summary>

**B.** Running is `run`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The default API port?

- A) 5432
- B) 3000
- C) 11434
- D) 8000

<details><summary>Answer</summary>

**C.** `localhost:11434`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The main advantage of running locally?

- A) Always better quality
- B) No memory needed
- C) Unlimited context
- D) Data stays on the machine

<details><summary>Answer</summary>

**D.** Quality is usually below top cloud models.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does quantisation give?

- A) Less memory at the cost of accuracy
- B) More accuracy
- C) New knowledge
- D) Encryption

<details><summary>Answer</summary>

**A.** Weights are stored with fewer bits.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The model silently "forgets" the start of a long document. Why?

- A) Wrong port
- B) The input exceeds `num_ctx`
- C) High temperature
- D) Short `keep_alive`

<details><summary>Answer</summary>

**B.** The excess is dropped.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to keep a model loaded between requests?

- A) `seed`
- B) `stream`
- C) `keep_alive`
- D) `num_predict`

<details><summary>Answer</summary>

**C.** Or the `OLLAMA_KEEP_ALIVE` variable.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which role returns a tool result?

- A) `system`
- B) `assistant`
- C) `function_result`
- D) `tool`

<details><summary>Answer</summary>

**D.** After the assistant message with the call.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A large model is suddenly several times slower. What to check?

- A) Whether layers fell back to the CPU
- B) The temperature
- C) The seed
- D) The client name

<details><summary>Answer</summary>

**A.** See `ollama ps`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Which streams by default, REST or the Python client?

- A) Neither
- B) The REST API; the client does not by default
- C) The client; REST does not
- D) Both

<details><summary>Answer</summary>

**B.** The client sends `stream: false`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Hundreds of concurrent users are needed. What is sensible?

- A) Raise `num_ctx`
- B) Disable streaming
- C) An inference server with batching, such as vLLM
- D) Ollama on a laptop

<details><summary>Answer</summary>

**C.** Ollama targets local use.
→ [Expert theory](expert.en.md)

</details>
