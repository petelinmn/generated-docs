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
updated: 2026-12-24
---

# Fine-tuning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/advanced.en.md#how-a-model-is-trained). Training was not run: the examples show calculations and data preparation in Python 3.15.

## What this module is about

A prompt and the examples in it do not always give the needed format and tone and long instructions spend tokens in every request. Fine-tuning continues the training of a ready model on your examples so that the behavior becomes part of the weights. But the most common mistake of fine-tuning is made before the launch: bad data, leakage of evaluation examples into training, no baseline. The module shows when fine-tuning is justified, how LoRA works, how to prepare and clean a set of examples and how not to fool yourself with the evaluation. The running example is the help desk ticket classifier. It builds on [module 10](../10-evals/basics.en.md) (a baseline and a held-out set), [module 13](../13-transformer-internals/basics.en.md) (what weight matrices a model has), [module 07](../07-rag/basics.en.md) (knowledge is added by search) and [module 04](../04-structured-output/basics.en.md) (the answer format).

By the end of the module the reader can:

- decide whether fine-tuning is needed by the order "prompt → examples → RAG → fine-tuning";
- explain LoRA and count the trainable parameters;
- clean a set: empty rows, duplicates, conflicting labels;
- split data without leakage and measure a baseline;
- write examples in the message format.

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

## An analogy: an intern and instructions

A smart intern can be given long instructions each time (a prompt), a folder of reference books (RAG) or be sent to a course after which the manner of work becomes habit (fine-tuning). A course is expensive and fixes only what it taught: if the examples at the course contradicted each other or repeated, the intern will learn confusion. And if the intern is tested with the same tasks that were analyzed at the course, the exam shows nothing. LoRA is a short course "on one topic" that does not retrain the person entirely.

```mermaid
flowchart LR
    R[raw examples] --> C[clean: empty, duplicates, conflicts]
    C --> SP[split train / held-out]
    SP --> B[baseline on held-out]
    B -->|baseline is enough| X[stop: no training]
    B -->|room to improve| T[train with LoRA]
    T --> E[evaluate on held-out]
```

## A scenario: preparing data for the classifier

`RAW` has twelve labeled tickets with garbage in them on purpose: a duplicate in another case, one input with two different labels and an empty string. `clean` drops them stating the reason, `to_example` writes each example as a list of messages, `split` divides the set without overlap, `baseline` is a simple rule to compare against. At the end the number of LoRA parameters is counted for a hypothetical model of 8 billion parameters (32 layers with 4 matrices of 4096×4096 — an assumption for the calculation). Training was not run. The script `ft.py` uses only the standard library (Python 3.13):

```python
import json
from collections import defaultdict

RAW = [
    ("Where is my parcel?", "delivery"),
    ("where is my parcel?", "delivery"),        # duplicate after normalization
    ("I want my money back", "refund"),
    ("Cannot log in", "account"),
    ("Cannot log in", "refund"),                # same input, conflicting label
    ("Reset my password", "account"),
    ("When will it arrive?", "delivery"),
    ("Refund for a broken item", "refund"),
    ("   ", "account"),                          # empty input
    ("Parcel is late", "delivery"),
    ("Charge twice on my card", "refund"),
    ("Change my email", "account"),
]
SYSTEM = "Classify the ticket: delivery, refund or account. Answer with one word."

def norm(s):
    return " ".join(s.lower().split())

def clean(raw):
    seen, labels, dropped = {}, defaultdict(set), []
    for text, label in raw:
        labels[norm(text)].add(label)
    out = []
    for text, label in raw:
        key = norm(text)
        if not key:
            dropped.append((text, "empty")); continue
        if len(labels[key]) > 1:
            dropped.append((text, "conflicting labels")); continue
        if key in seen:
            dropped.append((text, "duplicate")); continue
        seen[key] = label
        out.append((text.strip(), label))
    return out, dropped

def to_example(text, label):
    return {"messages": [{"role": "system", "content": SYSTEM},
                         {"role": "user", "content": text},
                         {"role": "assistant", "content": label}]}

def split(examples, eval_every=4):
    train = [e for i, e in enumerate(examples) if i % eval_every]
    held = [e for i, e in enumerate(examples) if not i % eval_every]
    return train, held

clean_rows, dropped = clean(RAW)
print("kept", len(clean_rows), "of", len(RAW))
for text, why in dropped:
    print("  dropped:", repr(text), "-", why)

examples = [to_example(t, l) for t, l in clean_rows]
train, held = split(examples)
overlap = {e["messages"][1]["content"] for e in train} & {e["messages"][1]["content"] for e in held}
print("train", len(train), "held-out", len(held), "overlap", len(overlap))
print("first jsonl line:", json.dumps(train[0])[:70], "...")

# a baseline to beat before training anything
def baseline(text):
    t = text.lower()
    return "delivery" if "parcel" in t or "arrive" in t else "refund" if "refund" in t or "money" in t else "account"
acc = sum(baseline(e["messages"][1]["content"]) == e["messages"][2]["content"] for e in held) / len(held)
print("baseline accuracy on held-out:", acc)

# how many parameters LoRA trains for one 4096x4096 matrix, and for a whole model
def lora_params(d_out, d_in, r):
    return r * (d_out + d_in)
layers, mats = 32, 4
for r in (8, 16):
    total = layers * mats * lora_params(4096, 4096, r)
    print(f"rank {r}: {total:,} trainable parameters ({total / 8e9:.3%} of 8B)")
```

```text
kept 8 of 12
  dropped: 'where is my parcel?' - duplicate
  dropped: 'Cannot log in' - conflicting labels
  dropped: 'Cannot log in' - conflicting labels
  dropped: '   ' - empty
train 6 held-out 2 overlap 0
first jsonl line: {"messages": [{"role": "system", "content": "Classify the ticket: deli ...
baseline accuracy on held-out: 1.0
rank 8: 8,388,608 trainable parameters (0.105% of 8B)
rank 16: 16,777,216 trainable parameters (0.210% of 8B)
```

### Walkthrough

- Of twelve rows eight remained. "where is my parcel?" was dropped as a duplicate of the first (after bringing to one form). Both "Cannot log in" rows were dropped entirely: one input has two different labels and a model cannot learn both answers. It is better to sort such cases out by hand than to train on a contradiction. The empty string was dropped as meaningless.
- `split` gives every fourth example to the held-out set: 6 for training, 2 for checking, the overlap is zero (`overlap 0`). This is more important than volume: if a held-out example got into training the evaluation will be overstated. In practice duplicates are removed before the split (as here) — otherwise a copy of one example lands on both sides. Two held-out rows are too few for conclusions; a real task needs tens and hundreds.
- The simple rule-baseline already gives `1.0` on these two examples: there is nothing to improve. If a rule or a good prompt ([module 02](../02-prompt-engineering/basics.en.md)) solves the task, fine-tuning is not needed. That is why a baseline is measured before training: otherwise it is unclear what was achieved. A real conclusion requires a larger set but the order of actions is the same.
- Instead of updating a matrix `W` of 4096×4096 (16.8 million numbers) LoRA trains two small matrices of rank `r`. For rank 8 over all 128 matrices this gives 8,388,608 parameters, about 0.1% of 8 billion; for rank 16 twice that. The base weights do not change so an adapter takes megabytes and can be attached and detached. Memory is still needed for the model itself and gradients ([module 11](../11-local-models/basics.en.md)).

## When to use what

| Goal | What to choose |
|---|---|
| a uniform format, tone, style | fine-tuning |
| narrow classification on a small model | fine-tuning |
| knowledge from documents | RAG ([module 07](../07-rag/basics.en.md)) |
| a rare error | a prompt and examples ([module 02](../02-prompt-engineering/basics.en.md)) |
| new information changes often | RAG, not fine-tuning |
| a simple rule solves it | the rule |

Comparison: a prompt is "passing instructions orally", RAG is "giving a reference book", fine-tuning is "skill training". Training is more expensive and longer but saves tokens with a large number of requests and does not inflate a prompt. It is chosen when other ways were measured and were not enough.

## Try it yourself

1. Call `split(list(range(8)))`. What lands in the held-out set?
2. Call `clean([("A","x"),("a ","x")])`. What remains and what is dropped?
3. Compute `split(list(range(8)), 2)`. How many examples go to the check?

<details>
<summary>Answers</summary>

1. `([1, 2, 3, 5, 6, 7], [0, 4])`: every fourth starting from the zeroth. A deterministic split is reproducible.
2. `[('A', 'x')]` remains and `('a ', ...)` is dropped as `duplicate`: the comparison key brings case and spaces to one form.
3. Four of eight: the smaller `eval_every`, the larger the held-out set and the less data remains for training. The balance is chosen by the size of the set.

</details>

## Summary

- The order: a prompt, examples, RAG, structured output and only then fine-tuning.
- Fine-tuning fixes format and style but does not add changing knowledge.
- LoRA trains small matrices over frozen weights: fractions of a percent of the parameters.
- Data is cleaned (empty, duplicates, contradictions) and split without overlap.
- A baseline is measured before training.

**Next:** a fine-tuned or ready model must work in production: with latency, limits, cost and failures. That is the topic of the module [LLMs in production](../15-production/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [13 · The transformer from the inside](../13-transformer-internals/overview.en.md)

## Sources

- [LoRA: Low-Rank Adaptation of Large Language Models (Hu et al., 2021)](https://arxiv.org/abs/2106.09685)
- [QLoRA: Efficient Finetuning of Quantized LLMs (Dettmers et al., 2023)](https://arxiv.org/abs/2305.14314)
