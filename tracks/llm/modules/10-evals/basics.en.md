---
title: "Evals: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-03
---

# Evals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 02](../02-prompt-engineering/advanced.en.md#iteration-and-evaluation). The code was run on Python 3.15; the predictions in the examples are set by hand.

## The dataset

Each case is an input and an expected result (or a criterion). Take real queries, edge cases and previously found errors. 20–50 cases are enough to start; grow as you find more.

## Metrics

| Metric | When it fits |
|---|---|
| Exact match | short answers, classes |
| Containment | the answer may be inside a sentence |
| Format check | JSON, schema ([module 04](../04-structured-output/overview.en.md)) |
| Rules and code | numbers, links, forbidden words |
| An LLM judge | free text ([advanced theory](advanced.en.md)) |

```python
import re

def normalize(s):
    return re.sub(r"\s+", " ", s.strip().lower())

def exact(pred, gold):
    return normalize(pred) == normalize(gold)

def contains(pred, gold):
    return normalize(gold) in normalize(pred)

DATASET = [
    {"q": "capital of France", "gold": "Paris"},
    {"q": "2+2", "gold": "4"},
    {"q": "largest planet", "gold": "Jupiter"},
]
PREDS = ["paris", "The answer is 4.", "Saturn"]

for name, fn in (("exact", exact), ("contains", contains)):
    hits = [fn(p, d["gold"]) for p, d in zip(PREDS, DATASET)]
    print(name, hits, round(sum(hits) / len(hits), 2))
```

```text
exact [True, False, False] 0.33
contains [True, True, False] 0.67
```

The answer "The answer is 4." is correct in meaning, but strict matching rejected it; `Saturn` is wrong under any metric. Normalization (case, whitespace) removes false failures.

## A run

1. For each case get the system's answer.
2. Score it with the metric.
3. Reduce to a number and a list of failures.
4. Look at the failures by eye: is the error in the system or in the dataset?

## Common beginner mistakes

- ❌ One metric for everything → ✅ a metric for the task.
- ❌ Not looking at failures → ✅ review them manually.
- ❌ The same set for tuning and for final evaluation → ✅ a separate held-out set.

## Related materials

- Next: [advanced theory](advanced.en.md)
- In the Claude track: [Evals](../../../claude/modules/14-evals/overview.en.md)

## Sources

- [Create strong empirical evaluations — Anthropic](https://docs.anthropic.com/en/docs/test-and-evaluate/develop-tests)
- [re — Python documentation](https://docs.python.org/3/library/re.html)
