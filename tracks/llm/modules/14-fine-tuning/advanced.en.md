---
title: "Fine-tuning: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 14-fine-tuning
part: 3
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-03
---

# Fine-tuning: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Data preparation

- Take real queries, not only synthetic ones.
- Answers must be exactly what you want to see: the model will repeat errors too.
- Deduplication and normalization.
- Variety: rare cases, edge cases, refusals.
- Quantity: quality matters more than volume; start with hundreds of good examples and grow.

## Splitting and leakage

The validation set must be independent of the training set. Nearly identical examples on both sides inflate the score. Splitting by a hash of the normalized input keeps duplicates on one side:

```python
import hashlib

def bucket(text):
    # hash of the input decides the split, so near-copies stay on one side
    return int(hashlib.sha256(text.encode()).hexdigest(), 16) % 10

def split(examples, val_buckets=(0,)):
    train, val = [], []
    for ex in examples:
        (val if bucket(ex["input"].strip().lower()) in val_buckets else train).append(ex)
    return train, val

data = [{"input": f"question {i}", "output": "a"} for i in range(20)]
data.append({"input": " QUESTION 3 ", "output": "a"})   # a near-duplicate of an earlier input
train, val = split(data)
print(len(train), len(val))
leak = {e["input"].strip().lower() for e in train} & {e["input"].strip().lower() for e in val}
print("leak:", leak)
```

```text
19 2
leak: set()
```

The near-duplicate `" QUESTION 3 "` went to the same side as `question 3`, so there is no overlap. The split is deterministic: a rerun gives the same result.

## Evaluation

Compare before and after on a held-out eval ([module 10](../10-evals/advanced.en.md#regression-thresholds)): the task metric, plus a check that general skills did not degrade. Look at errors by hand.

## Risks

| Risk | Sign | Measure |
|---|---|---|
| Overfitting | great on training, worse on validation | fewer epochs, more data |
| Loss of general skills | quality outside the task falls | mix in general data, a small rank |
| Locking in errors | the model repeats data errors | clean the data |
| Leakage | an inflated score | an independent split |

## Best practices

- A baseline on the eval first.
- Version the data and the configuration.
- Small experiments before big ones.
- Keep the ability to roll back to the base model.

## Common mistakes

- ❌ A random split with duplicates → ✅ a split by key.
- ❌ Evaluating only on training examples → ✅ a held-out set.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [LoRA: Low-Rank Adaptation of Large Language Models (Hu et al., 2021)](https://arxiv.org/abs/2106.09685)
- [Hugging Face PEFT documentation](https://huggingface.co/docs/peft)
