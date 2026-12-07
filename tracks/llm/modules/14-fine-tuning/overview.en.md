---
title: "Fine-tuning"
lang: en
track: llm
kind: module
doc: overview
slug: 14-fine-tuning
part: 3
levels: [1, 2, 3, 4]
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-04
---

# Fine-tuning

🌐 [Русский](overview.ru.md) · **English**

> Fine-tuning changes the model's weights on your examples: it teaches style, format and a narrow skill, but does not replace access to fresh facts.

## In short

**Fine-tuning** continues training a ready model on a small set of "input — desired output" examples. Updating all weights is expensive, so **parameter-efficient** methods such as **LoRA** are often used: small additional matrices are trained while the original weights are frozen. Before fine-tuning, exhaust the cheap means: [prompting](../02-prompt-engineering/overview.en.md), [structured output](../04-structured-output/overview.en.md), [RAG](../07-rag/overview.en.md).

## Key ideas

- **Fine-tuning teaches behavior**, not facts: facts are more reliably supplied through the context.
- **Data matters more than the algorithm:** the quality and variety of examples decide.
- **LoRA** trains a small share of parameters.
- **The validation set** is separate, with no leakage from the training set.
- **Evaluate before and after** on your own eval ([module 10](../10-evals/overview.en.md)).
- **Risks:** overfitting, loss of general skills, locking in errors from the data.
- **Cost and maintenance:** a new base model must be fine-tuned again.

## Minimal example

```python
def full_params(d_out, d_in):
    return d_out * d_in

def lora_params(d_out, d_in, rank):
    # W + B @ A, with B: d_out x rank and A: rank x d_in; only A and B are trained
    return rank * (d_out + d_in)

d = 4096
for r in (8, 16):
    full, lora = full_params(d, d), lora_params(d, d, r)
    print(f"rank {r}: {lora:,} vs {full:,} ({lora / full:.2%})")
```

```text
rank 8: 65,536 vs 16,777,216 (0.39%)
rank 16: 131,072 vs 16,777,216 (0.78%)
```

For a 4096×4096 matrix at rank 8, 65,536 parameters are trained against 16,777,216 for a full update: 0.39%. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| A stable style or format is needed | fine-tuning is possible |
| Fresh or private facts are needed | RAG |
| Prompt quality is not enough | first improve the prompt and the eval |
| A narrow task on a small model is needed | fine-tuning often pays off |

- ❌ Do not fine-tune to "put" a knowledge base into the model.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | when needed, data, LoRA |
| [2. Advanced theory](advanced.en.md) | preparing and splitting data, evaluation, risks |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 14-fine-tuning level 5` |
| 6. Tests | not created yet — `/learn llm 14-fine-tuning level 6` |

## Related materials

- Before: [01 · How LLMs work](../01-how-llms-work/overview.en.md), [07 · RAG](../07-rag/overview.en.md), [10 · Evals](../10-evals/overview.en.md), [11 · Local models](../11-local-models/overview.en.md), [13 · The transformer from the inside](../13-transformer-internals/overview.en.md)
- In the Claude track: [The Claude family and model selection](../../../claude/modules/01-models/overview.en.md)
- [Hugging Face Transformers](../../libraries/hf-transformers/overview.en.md)
