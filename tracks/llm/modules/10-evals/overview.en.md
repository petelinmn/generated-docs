---
title: "Evals"
lang: en
track: llm
kind: module
doc: overview
slug: 10-evals
part: 2
levels: [1, 2, 3, 4]
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-07
---

# Evals

🌐 [Русский](overview.ru.md) · **English**

> An eval turns "it seems better" into a number: a set of cases, a metric and a threshold on which decisions can be made.

## In short

An **eval** is a repeatable quality check of an LLM-based system: a set of cases with expected results, a scoring method (strict comparison, rules, an **LLM judge**) and a summary metric. Evals let you compare prompt and model versions and catch regressions before release.

## Key ideas

- **The dataset** consists of representative and hard cases, including found errors.
- **The metric is chosen for the task:** exact match, containment, format, a judge's score.
- **An LLM judge** scales but has biases and itself needs checking.
- **A regression threshold** blocks deteriorations.
- **Nondeterminism:** repeat runs and look at the spread.
- **Evaluation by component:** retrieval, answer, tools — separately.
- **Live data** replenishes the dataset.

## Minimal example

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

Strict matching gives 0.33, a containment check gives 0.67: the choice of metric changes the picture. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| You change a prompt or model | run the eval |
| A one-evening prototype | a few manual checks are enough |
| A system in production | regression evals and monitoring |

- ❌ Do not evaluate a system "by eye" on a couple of examples.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | dataset, metrics, a run |
| [2. Advanced theory](advanced.en.md) | LLM judge, regressions, statistics |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 10-evals level 5` |
| 6. Tests | not created yet — `/learn llm 10-evals level 6` |

## Related materials

- Before: [02 · Prompt engineering](../02-prompt-engineering/overview.en.md), [07 · RAG](../07-rag/overview.en.md), [08 · Agents](../08-agents/overview.en.md)
- In the Claude track: [Evals](../../../claude/modules/14-evals/overview.en.md)
- [Recipe: an evaluation pipeline](../../recipes/llm-eval-pipeline/overview.en.md)
- [Recipe: data extraction](../../recipes/data-extraction/overview.en.md)
- [10 · Evaluation and testing (.NET AI)](../../../dotnet-ai/modules/10-evaluation-and-testing/overview.en.md)
