---
title: "ML in production"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 12-ml-in-production
part: 3
levels: [1, 2, 3, 4]
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# ML in production

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A trained model is only the start. It has to be saved together with preparation, one has to know which data and code produced it, serve predictions and notice when the world has changed.

## Key ideas

- The whole pipeline is saved, not only weights.
- A model has a passport: versions, data, metrics.
- A model file from a foreign source is dangerous.
- Data drifts and quality falls unnoticed.

## Minimal example

```python
joblib.dump(pipeline, "model.joblib")
```

## When you need it

- ✅ Any model whose predictions someone uses.
- ❌ A one-off analysis.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | saving a model, versions, batch and online serving, drift |
| [2. Advanced](advanced.en.md) | a registry, schemas, shadow runs, monitoring |
| [3. Expert](expert.en.md) | reproducibility, scheduled retraining, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 12-ml-in-production level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 12-ml-in-production level 6` |

## Related materials

- Before: [08 · Features and pipelines](../08-feature-engineering-and-pipelines/overview.en.md), [05 · Model evaluation](../05-model-evaluation/overview.en.md)
- [Observability](../../../observability/overview.en.md), [CI/CD](../../../cicd/overview.en.md)
