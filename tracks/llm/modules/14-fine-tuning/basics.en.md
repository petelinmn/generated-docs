---
title: "Fine-tuning: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 14-fine-tuning
part: 3
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-03
---

# Fine-tuning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/advanced.en.md#how-a-model-is-trained). Training was not run: the examples show calculations and data preparation in Python 3.15.

## When fine-tuning is justified

| Goal | Does it fit |
|---|---|
| A uniform style, tone, answer format | yes |
| Narrow classification or extraction on a small model | yes |
| Adding knowledge of your documents | no, RAG |
| Fixing a rare error | first the prompt and examples |

Order: prompt → few-shot → RAG and structured output → fine-tuning.

## LoRA

Instead of updating a weight matrix `W` of size `d_out × d_in`, two small matrices `B` (`d_out × r`) and `A` (`r × d_in`) are trained and `W + B·A` is used. The rank `r` is small, so there are far fewer parameters:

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

QLoRA combines LoRA with a quantized base model ([module 11](../11-local-models/advanced.en.md#quantization)), lowering memory requirements. Check concrete libraries and parameters against their documentation.

## Data format

For chat models an example is a list of messages, the last one being the assistant's answer. Checking the format before training saves time:

```python
import json

def to_example(user, assistant, system=None):
    msgs = ([{"role": "system", "content": system}] if system else [])
    msgs += [{"role": "user", "content": user}, {"role": "assistant", "content": assistant}]
    return {"messages": msgs}

def validate(line):
    errors = []
    try:
        ex = json.loads(line)
    except json.JSONDecodeError:
        return ["not JSON"]
    msgs = ex.get("messages")
    if not isinstance(msgs, list) or not msgs:
        return ["messages missing"]
    if msgs[-1].get("role") != "assistant":
        errors.append("last message must be assistant")
    if any(not str(m.get("content", "")).strip() for m in msgs):
        errors.append("empty content")
    return errors

good = json.dumps(to_example("Hi", "Hello", system="Be brief."))
print(good)
for line in [good, json.dumps(to_example("Hi", " ")), "oops", json.dumps({"messages": [{"role": "user", "content": "x"}]})]:
    print(validate(line))
```

```text
{"messages": [{"role": "system", "content": "Be brief."}, {"role": "user", "content": "Hi"}, {"role": "assistant", "content": "Hello"}]}
[]
['empty content']
['not JSON']
['last message must be assistant']
```

The validator caught empty content, non-JSON and an example without an assistant answer. The exact file format depends on the provider or library.

## Common beginner mistakes

- ❌ Fine-tuning to add knowledge → ✅ RAG.
- ❌ Little variety in the data → ✅ cover real cases.
- ❌ Not evaluating before training → ✅ a baseline on the eval.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [13 · The transformer from the inside](../13-transformer-internals/overview.en.md)

## Sources

- [LoRA: Low-Rank Adaptation of Large Language Models (Hu et al., 2021)](https://arxiv.org/abs/2106.09685)
- [QLoRA: Efficient Finetuning of Quantized LLMs (Dettmers et al., 2023)](https://arxiv.org/abs/2305.14314)
