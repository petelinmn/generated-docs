---
title: "ML in production: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 12-ml-in-production
part: 3
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# ML in production: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Causes of divergence

Different feature computation, data delay, a change of source, a feedback loop, the season.

## Delayed answers

While there are no answers, watch proxies: drift, the share of positives, the share of manual overrides. Evaluating only approved objects is biased.

## Statistical tests

Kolmogorov–Smirnov and chi-squared on large samples find even negligible differences significant; PSI and distances estimate the size of the shift.

## Responsibility

Check quality by groups of people, keep the grounds of decisions, allow a human review. Law on decisions about personal data differs between countries.

## Gotchas

- PSI depends on the number of bins and sample size.
- A first-seen category is silently encoded as zeros.
- Time zones change date features.
- A library update changes defaults.

## Trade-offs

Frequent retraining reacts faster but adds risk; rare retraining is steadier.

## Code review

Bad:

```python
model = pickle.loads(requests.get(url).content)
pred = model.predict([[req["days"], req["orders"]]])
```

Comments: executing foreign code; feature order swapped; no check of input or version.

Better: load from your own registry with a hash check, pass a `DataFrame` with names, validate the schema, log the version.

## Code review checklist

- Where does the artifact come from?
- Are the whole pipeline and card saved?
- What happens on bad input and an unavailable model?
- How to roll back?

## Interview questions

**1. What to save with a model?**

<details><summary>Answer</summary>

Preparation, versions, data, metrics.

</details>

**2. Why is `pickle` dangerous?**

<details><summary>Answer</summary>

It executes code on load.

</details>

**3. Batch or online?**

<details><summary>Answer</summary>

By the required latency.

</details>

**4. Data drift versus concept drift?**

<details><summary>Answer</summary>

Inputs changed versus their link with the answer.

</details>

**5. What is a shadow run?**

<details><summary>Answer</summary>

A model works without influencing decisions.

</details>

**6. How to watch quality without answers?**

<details><summary>Answer</summary>

Proxy metrics.

</details>

**7. When to retrain?**

<details><summary>Answer</summary>

By schedule or signal, with a check.

</details>

**8. What is training–serving skew?**

<details><summary>Answer</summary>

A difference of features.

</details>

**9. How to roll a model back?**

<details><summary>Answer</summary>

Return the previous version from the registry.

</details>

**10. What is in a model card?**

<details><summary>Answer</summary>

Purpose, data, metrics, limitations.

</details>

**11. Is a fallback needed?**

<details><summary>Answer</summary>

Yes: a rule or a default value.

</details>

## Cheat sheet

- Pipeline + card → registry → gradual release → monitoring → retraining.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [ONNX](https://onnx.ai/onnx/intro/)
- [Google: Production ML systems](https://developers.google.com/machine-learning/crash-course/production-ml-systems)
