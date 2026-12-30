---
title: "Quiz: Inference and model serving"
lang: en
track: llm
kind: module
doc: quiz
slug: 14a-inference-serving
part: 3
tags: [llm, inference, serving, vllm, continuous-batching, kv-cache]
versions: "vLLM (stable docs, December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Quiz: Inference and model serving

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does continuous batching do?

- A) waits for a batch to fill
- B) changes the batch composition at every step
- C) glues prompts into one
- D) caches answers

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is TTFT?

<details><summary>Answer</summary>

Time to first token.

</details>

## 3. 🟢 What does the module's code print for `lengths = [10] * 8`, batch 4?

<details><summary>Answer</summary>

```text
static: 20 steps, slot usage 100%
continuous: 20 steps, slot usage 100%
```

</details>

## 4. 🟢 When is self-hosting unprofitable?

<details><summary>Answer</summary>

With rare requests: the GPU is paid for and idles.

</details>

## 5. 🟡 How much memory does the KV cache of 32 requests of 8192 tokens take at 128 KiB per token?

<details><summary>Answer</summary>

32 GiB.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) `--max-model-len` affects how many requests fit.
- [ ] B) Quantization cannot change answers.
- [ ] C) Prefix caching helps with a shared system prompt.
- [ ] D) GPU utilization is the best autoscaling signal.

<details><summary>Answer</summary>

**A, C.**

</details>

## 7. 🟡 How do you run a load test?

<details><summary>Key points of a good answer</summary>

- real lengths;
- a growing rate;
- p95 TTFT and TPOT.

</details>

## 8. 🟡 What do you do with an overflowing queue?

<details><summary>Answer</summary>

Reject (429) and scale rather than accumulate without bound.

</details>

## 9. 🔴 Latency suddenly grew at the same request rate, and lengths grew. What do you check?

<details><summary>Key points of a good answer</summary>

- KV cache fill;
- number of preemptions;
- length limits.

</details>

## 10. 🔴 What is dangerous about a shared prefix cache?

<details><summary>Answer</summary>

Response time depends on other requests and may reveal their content.
→ [Expert](expert.en.md)

</details>
