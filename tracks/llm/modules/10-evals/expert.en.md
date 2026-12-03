---
title: "Evals: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-03
---

# Evals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

| Type of evaluation | Pros | Cons |
|---|---|---|
| Exact match | cheap, deterministic | rigid |
| Rules and code | deterministic | not for free text |
| An LLM judge | flexible, scalable | biases, cost, nondeterminism |
| People | the gold standard | expensive, slow |
| Production metrics | real data | indirect signals |

| Practice | Why |
|---|---|
| A held-out set | honest evaluation |
| Dataset versioning | reproducibility |
| Thresholds in CI | blocking regressions |
| Reviewing failures | finding errors of the system and of the dataset |

## Internals

- An eval is a function "system × dataset → metrics"; it must itself be testable and deterministic wherever possible (rules, normalization).
- A judge is also a model with its own nondeterminism and biases; a judge's result is an estimate, not the truth.
- A metric is a proxy of the goal; optimizing the proxy may diverge from real quality.

## Gotchas

### 1. The metric changes the picture

Verified: the same answers gave 0.33 and 0.67 depending on the metric.

### 2. Positional bias

Verified on a stub: an "always first" judge returned `inconsistent` when the positions were swapped.

### 3. A missing metric

Verified: a metric missing in the candidate counts as 0 and blocks the change.

### 4. Dataset leakage

If dataset examples got into the prompt or training, the score is inflated.

## Trade-offs and alternatives

- **A judge or rules:** flexibility against determinism.
- **A large dataset or a fast run:** accuracy of the estimate against cost.
- **Offline evals or monitoring:** control before release against real data after.

## Interview questions

<details><summary>1. What is an eval?</summary>

A repeatable quality check: a set of cases, a scoring method and a metric.

→ [Overview](overview.en.md)

</details>

<details><summary>2. Why does strict matching understate the score?</summary>

A correct-in-meaning answer in another form is rejected; in the example 0.33 against 0.67 for containment.

→ [Basics](basics.en.md#metrics)

</details>

<details><summary>3. Why normalization?</summary>

It removes false failures due to case and whitespace.

→ [Basics](basics.en.md#metrics)

</details>

<details><summary>4. What is an LLM judge?</summary>

A model scoring answers by a rubric; it scales but has biases.

→ [Advanced theory](advanced.en.md#an-llm-judge)

</details>

<details><summary>5. How do you check a judge's positional bias?</summary>

Compare twice with swapped positions; disagreement is bias.

→ [Advanced theory](advanced.en.md#an-llm-judge)

</details>

<details><summary>6. What is a regression threshold?</summary>

An allowed metric drop, beyond which the change is blocked.

→ [Advanced theory](advanced.en.md#regression-thresholds)

</details>

<details><summary>7. Why a held-out set?</summary>

So the system is not tuned to the same set it is evaluated on.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>8. Gotcha: a metric missing in the candidate?</summary>

Here it counts as zero and is caught by the threshold; silently skipping it would hide a regression.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>9. How to account for nondeterminism?</summary>

Repeat runs and look at the spread.

→ [Advanced theory](advanced.en.md#statistics)

</details>

<details><summary>10. How to evaluate RAG and agents?</summary>

By component: retrieval and answer; trajectory and outcome.

→ [Advanced theory](advanced.en.md#evaluation-by-component)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [11 · Local models](../11-local-models/overview.en.md)

## Sources

- [Create strong empirical evaluations — Anthropic](https://docs.anthropic.com/en/docs/test-and-evaluate/develop-tests)
- [Judging LLM-as-a-Judge with MT-Bench and Chatbot Arena (Zheng et al., 2023)](https://arxiv.org/abs/2306.05685)
