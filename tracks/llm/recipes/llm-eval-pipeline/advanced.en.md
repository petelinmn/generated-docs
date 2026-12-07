---
title: "A prompt evaluation pipeline: advanced"
lang: en
track: llm
kind: recipe
doc: advanced
slug: llm-eval-pipeline
part: 2
tags: [evals, regression-testing, llm-as-judge, metrics, ci]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# A prompt evaluation pipeline: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Analysing results and instability.

## Slices

```python
from data import CASES
from evals import accuracy, run
from models import v1, v2

for tag in sorted({t for c in CASES for t in c["tags"]}):
    cases = [c for c in CASES if tag in c["tags"]]
    print(f"{tag:8} v1 {accuracy(run(v1, cases)):.2f}  v2 {accuracy(run(v2, cases)):.2f}")
```

```text
account  v1 1.00  v2 0.50
billing  v1 0.50  v2 1.00
bug      v1 1.00  v2 1.00
other    v1 1.00  v2 1.00
```

## Unstable answers

```python
import random

rng = random.Random(7)


def flaky(text):                      # stands for a sampled model
    return "billing" if rng.random() < 0.7 else "other"


def pass_rate(n):
    return sum(flaky("I want my money back") == "billing" for _ in range(n)) / n


print([pass_rate(5) for _ in range(6)])
print(round(pass_rate(2000), 2))
```

```text
[1.0, 1.0, 0.8, 0.8, 0.6, 0.8]
0.7
```

Five runs of one case give very different rates. With a sampling model repeat runs and compare with the spread in mind.

## How many cases are enough

```python
def wilson(passed, total, z=1.96):
    """95% confidence interval for a pass rate."""
    p = passed / total
    d = 1 + z * z / total
    centre = (p + z * z / (2 * total)) / d
    half = z * ((p * (1 - p) / total + z * z / (4 * total * total)) ** 0.5) / d
    return round(centre - half, 2), round(centre + half, 2)


for passed, total in ((5, 6), (42, 50), (420, 500)):
    print(f"{passed}/{total}", wilson(passed, total))
```

```text
5/6 (0.44, 0.97)
42/50 (0.71, 0.92)
420/500 (0.81, 0.87)
```

With six cases the confidence interval is huge: it cannot resolve a few percent. The Wilson interval assumes independent cases.

## Related materials

- [Expert theory](expert.en.md)
- [10 · Evals](../../modules/10-evals/overview.en.md)
- [02 · Prompt engineering](../../modules/02-prompt-engineering/overview.en.md)
- [15 · LLMs in production](../../modules/15-production/overview.en.md)
- [14 · Evals for Claude](../../../claude/modules/14-evals/overview.en.md)

## Sources

- [Anthropic: define success and build evaluations](https://platform.claude.com/docs/en/test-and-evaluate/develop-tests)
- [OpenAI evals guide](https://platform.openai.com/docs/guides/evals)
- [Judging LLM-as-a-Judge paper](https://arxiv.org/abs/2306.05685)
- [Binomial proportion confidence interval](https://www.itl.nist.gov/div898/handbook/prc/section2/prc241.htm)
