---
title: "A prompt evaluation pipeline"
lang: en
track: llm
kind: recipe
doc: overview
slug: llm-eval-pipeline
part: 2
levels: [1, 2, 3, 4]
tags: [evals, regression-testing, llm-as-judge, metrics, ci]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# A prompt evaluation pipeline

🌐 [Русский](overview.ru.md) · **English**

> Recipe: check changes to a prompt or model against a dataset and keep regressions out.

## In short

An evaluation is a test for a probabilistic system: a set of inputs with expectations, a run, a metric and a comparison with a baseline. More important than the overall number is the list of what broke. Two functions stand for the model here ("version 1" and "version 2"), so the whole pipeline is reproducible.

## Key ideas

- Build the set from real cases, not invented ones.
- Code checks first, a judge only where unavoidable.
- Compare case by case, not only the average.
- A small sample means a wide spread.
- The judge must be checked too.

## Minimal example

```text
dataset -> run version -> checks -> metric -> diff with baseline -> pass or block
```

## When to use and when not

| What is checked | With |
|---|---|
| A class, a number, JSON | an exact code check |
| Required or forbidden facts | rules and regular expressions |
| Tone, completeness, usefulness | an LLM judge with a rubric |
| Disputed and important cases | a person |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a dataset, a run, checks, comparing versions |
| [2. Advanced theory](advanced.en.md) | an LLM judge, instability, statistics, a CI gate |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm llm-eval-pipeline level 5` |
| 6. Tests | not created yet — `/learn llm llm-eval-pipeline level 6` |

## Related materials

- [10 · Evals](../../modules/10-evals/overview.en.md)
- [02 · Prompt engineering](../../modules/02-prompt-engineering/overview.en.md)
- [15 · LLMs in production](../../modules/15-production/overview.en.md)
- [14 · Evals for Claude](../../../claude/modules/14-evals/overview.en.md)
