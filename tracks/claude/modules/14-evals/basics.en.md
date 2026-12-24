---
title: "Batch, evals and reliability: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 14-evals
part: 3
tags: [claude, evals, batch-api, retries, reliability]
versions: "Claude 5.5 family; anthropic 2.14.0; Message Batches API"
status: draft
updated: 2026-12-24
---

# Batch, evals and reliability: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Messages API](../02-messages-api/overview.en.md), [03 · Prompt engineering](../03-prompt-engineering/overview.en.md)

## What this module is about

A change of a prompt or a model either improves the result or not and without measurement it stays a guess. An evaluation (eval) sets example inputs, a way to check an answer and a threshold. The module explains how to phrase a measurable criterion, write a minimal eval, choose a way of grading and not fool oneself; the through scenario in Python compares two prompt variants and shows the spread of answers between runs. It builds on [module 03](../03-prompt-engineering/basics.en.md) (what exactly is changed in a prompt) and [module 04](../04-structured-output/basics.en.md): a structured answer is the easiest to check with code.

By the end of the module the reader can:

- phrase a success criterion as a number;
- write a minimal eval with a set of cases and a grader;
- choose between grading by code, by a model and by a human;
- compare two prompts and account for the spread between runs.

## How this was checked

There is no API key. The code ran with the `anthropic` 2.14.0 SDK against a local server imitating API replies and errors. Retries, exception classes and batch result handling were checked with the real SDK; service behaviour, prices and limits come from the documentation.

## Why evals

You changed a prompt or a model: is it better? Without checks that is guesswork. An **eval** is example inputs, a way to score the answer and a threshold.

Make the success criterion specific and measurable: not "classifies well" but "at least 90% correct labels on a held-out set".

## A minimal eval

```python
# evals.py
CASES = [
    {"id": "refund", "input": "I want my money back", "expected": "refund"},
    {"id": "delivery", "input": "Where is my parcel?", "expected": "delivery"},
    {"id": "other", "input": "Do you sell gift cards?", "expected": "other"},
]


def grade(output, expected):
    return output.strip().lower() == expected


def run_eval(classify, cases=CASES):
    """classify(text) -> label. Returns (accuracy, failed case ids)."""
    failed = [c["id"] for c in cases if not grade(classify(c["input"]), c["expected"])]
    return (len(cases) - len(failed)) / len(cases), failed
```

```python
from evals import run_eval


def keyword_baseline(text):            # a stand-in for a model call
    if "money" in text:
        return "refund"
    if "parcel" in text:
        return "Delivery"
    return "unknown"


print(run_eval(keyword_baseline))
```

```text
(0.6666666666666666, ['other'])
```

`grade` lowercases the answer, so `Delivery` passes; the `unknown` label fails. The list of failed cases matters more than the average: it shows what to fix.

## Three ways to grade

| Method | When |
|---|---|
| code | exact match, format, presence of facts: fast and cheap |
| a model | tone, completeness, rubric fit: validate the judge first |
| a human | the gold standard and disputes: slow and costly |

Many automatically graded examples beat a few hand-graded ones.

## Common beginner mistakes

- Testing on the examples the prompt was tuned on.
- Happy-path inputs only: add empty, long, hostile and ambiguous ones.
- One run as proof: model answers vary between runs.

## An analogy: an exam with an answer key

To understand whether a group learns better after a new method an exam with an answer key and a passing score is needed. Tickets must not be handed out in advance or memorizing is tested. One exam of one student proves nothing if they answer differently on different days.

```mermaid
flowchart TD
  C[cases: input and expected] --> R[run the model or prompt]
  R --> G[grader: code, model or human]
  G --> S[accuracy and the list of failed cases]
  S --> T{above the threshold?}
  T -->|yes| SHIP[keep the change]
  T -->|no| FIX[fix the prompt using the failed list]
  FIX --> R
```

## A scenario: comparing two prompts and the spread of runs

`CASES` are four user messages with expected labels. `grade` compares the answer with the expected one ignoring case, `run_eval` returns the share of correct answers and the list of failures. `variant_a` and `variant_b` are functions in place of a model call: two prompt variants. `flaky` is wrong in 30% of cases and shows that one run proves nothing. The script `evals.py` uses only the standard library (Python 3.13):

```python
"""A minimal eval: cases, a grader, two prompt variants compared, repeated runs."""
import random

CASES = [
    {"id": "refund", "input": "I want my money back", "expected": "refund"},
    {"id": "delivery", "input": "Where is my parcel?", "expected": "delivery"},
    {"id": "other", "input": "Do you sell gift cards?", "expected": "other"},
    {"id": "refund2", "input": "Please refund my order", "expected": "refund"},
]

def grade(output, expected):
    return output.strip().lower() == expected

def run_eval(classify, cases=CASES):
    failed = [c["id"] for c in cases if not grade(classify(c["input"]), c["expected"])]
    return (len(cases) - len(failed)) / len(cases), failed

def variant_a(text):                      # stand-in for prompt A
    if "money" in text:
        return "refund"
    if "parcel" in text:
        return "Delivery"
    return "unknown"

def variant_b(text):                      # stand-in for prompt B
    if "money" in text or "refund" in text:
        return "refund"
    if "parcel" in text:
        return "delivery"
    return "other"

def flaky(text, rng):
    """A model that answers like variant_b but slips 30% of the time."""
    return variant_b(text) if rng.random() > 0.3 else "other"

for name, fn in [("A", variant_a), ("B", variant_b)]:
    print(name, run_eval(fn))

rng = random.Random(7)
scores = [run_eval(lambda t: flaky(t, rng))[0] for _ in range(5)]
print("flaky runs:", scores)
print("worst:", min(scores), "mean:", sum(scores) / len(scores))
print("passes threshold 0.9 on every run:", all(s >= 0.9 for s in scores))
```

```text
A (0.5, ['other', 'refund2'])
B (1.0, [])
flaky runs: [0.5, 1.0, 0.5, 0.75, 1.0]
worst: 0.5 mean: 0.75
passes threshold 0.9 on every run: False
```

### Walkthrough

- Variant A scored 0.5 and failed `other` and `refund2`: it does not know the word "refund" and answers `unknown` instead of `other`. `Delivery` with a capital letter passed thanks to `lower()` in `grade`. The list of failures at once shows what to fix; variant B scored 1.0.
- Five runs of an unstable model gave `[0.5, 1.0, 0.5, 0.75, 1.0]`: mean 0.75, worst 0.5. The threshold 0.9 is violated on every run with a failure so for a real model the set is run several times and both the mean and the worst case are looked at.

## When to use what

| Grader | Suits | Does not suit, better |
|---|---|---|
| code (exact match, format) | labels, JSON, presence of facts | tone and completeness: a model grader |
| model grader | tone, completeness, fit to a rubric | without validating the grader: compare with humans first |
| human | the gold standard and disputed cases | thousands of examples: too expensive |

Comparison: a unit test checks deterministic code while an eval checks a probabilistic answer so it has a threshold and repeated runs. The idea is close to tests in [pytest](../../../python/modules/12-testing-pytest/basics.en.md) but the result is a share and not "green/red".

## Try it yourself

1. Add a case `{"id": "empty", "input": "", "expected": "other"}`. What does variant B give?
2. Remove `lower()` from `grade`. What happens to variant A?
3. Change the seed `random.Random(7)` to 8. Does the output change?

<details>
<summary>Answers</summary>

1. `(1.0, [])`: the empty string has no keywords, B answers `other` as expected.
2. The result falls to 0.25 with failures `delivery`, `other`, `refund2`: the answer `Delivery` with a capital letter no longer matches. The grader defines what counts as an error and must be chosen deliberately.
3. Yes: with seed 8 the result is `[0.75, 0.25, 1.0, 0.5, 0.5]`. The spread between runs is a property of an unstable model and one run proves nothing.

</details>

## Summary

- An eval is example inputs, a way of grading and a threshold; the criterion is set as a number.
- The list of failures is more useful than the mean: it shows what to fix.
- Grading is done by code, a model or a human; a model grader is validated first.
- One must not test on the examples the prompt was tuned on; one run is not proof.

**Next:** how to see what happens with requests in a running application — in the module [Observability](../15-observability/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Structured outputs](../04-structured-output/overview.en.md)

## Sources

- [Define success criteria and build evaluations](https://platform.claude.com/docs/en/test-and-evaluate/develop-tests)
