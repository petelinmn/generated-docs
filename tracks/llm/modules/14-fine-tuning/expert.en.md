---
title: "Fine-tuning: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 14-fine-tuning
part: 3
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-03
---

# Fine-tuning: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Libraries and formats change: consult the documentation.

## Reference

| Method | What is trained | Memory | Note |
|---|---|---|---|
| Full fine-tuning | all weights | high | expensive, risk of forgetting |
| LoRA | small adapter matrices | low | the main choice |
| QLoRA | adapters over a quantized model | even lower | depends on quantization quality |
| Instruction tuning | "request — answer" pairs | as above | dialogue format |
| Preference training | "better — worse" pairs | as above | a separate dataset |

| Hyperparameter | Effect |
|---|---|
| LoRA rank | adapter capacity |
| Learning rate | stability and speed of convergence |
| Number of epochs | risk of overfitting |
| Batch size | gradient noise, memory |

## Internals

- LoRA assumes that a useful weight change is well approximated by a low-rank matrix; the number of trained parameters is `r·(d_out + d_in)`, as in the example.
- After training an adapter can be merged into the weights or kept separately and loaded per task.
- Loss is computed over the answer tokens; the request tokens are usually excluded from the loss (implementation-dependent).

## Gotchas

### 1. Data errors get locked in

The model learns from your answers as the standard.

### 2. Duplicates give an illusion of quality

Verified: the split by a hash of the normalized input kept the near-duplicate on one side; a random split could have separated them.

### 3. An adapter is tied to the base

An adapter works only with the weights it was trained for.

### 4. Knowledge is not added reliably

The model may learn the style of the examples but not memorize facts, and invent them more confidently.

## Trade-offs and alternatives

- **Fine-tuning or a prompt:** stability and short prompts against flexibility and speed of iteration.
- **Fine-tuning or RAG:** behavior against knowledge.
- **Full or LoRA:** capacity against price.
- **Your own model or a provider API:** control against simplicity (fine-tuning through an API, where supported, depends on the provider).

## Interview questions

<details><summary>1. When is fine-tuning justified?</summary>

For a stable style or format and narrow tasks when prompting and RAG are not enough.

→ [Basics](basics.en.md#when-fine-tuning-is-justified)

</details>

<details><summary>2. Why not fine-tune for knowledge?</summary>

Knowledge is more reliably and updatably supplied through context and RAG.

→ [Basics](basics.en.md#when-fine-tuning-is-justified)

</details>

<details><summary>3. What is LoRA?</summary>

Training two small matrices `B` and `A` with frozen weights: `W + B·A`.

→ [Basics](basics.en.md#lora)

</details>

<details><summary>4. How many parameters does LoRA have in the example?</summary>

65,536 against 16,777,216 at rank 8 — 0.39%.

→ [Basics](basics.en.md#lora)

</details>

<details><summary>5. What is QLoRA?</summary>

LoRA on top of a quantized base model to save memory.

→ [Basics](basics.en.md#lora)

</details>

<details><summary>6. What is leakage in data?</summary>

An overlap of training and validation sets that inflates the score.

→ [Advanced theory](advanced.en.md#splitting-and-leakage)

</details>

<details><summary>7. How to avoid leakage from duplicates?</summary>

Split by a hash of the normalized input: duplicates stay on one side.

→ [Advanced theory](advanced.en.md#splitting-and-leakage)

</details>

<details><summary>8. What to check after fine-tuning besides the task?</summary>

That general skills did not degrade.

→ [Advanced theory](advanced.en.md#evaluation)

</details>

<details><summary>9. Gotcha: errors in the data?</summary>

The model will repeat them: answers must be what you want.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What to do when the base model changes?</summary>

Fine-tune again: an adapter is tied to specific weights.

→ [Expert theory](expert.en.md#gotchas)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [15 · LLMs in production](../15-production/overview.en.md)

## Sources

- [LoRA: Low-Rank Adaptation of Large Language Models (Hu et al., 2021)](https://arxiv.org/abs/2106.09685)
- [QLoRA: Efficient Finetuning of Quantized LLMs (Dettmers et al., 2023)](https://arxiv.org/abs/2305.14314)
- [Hugging Face PEFT documentation](https://huggingface.co/docs/peft)
