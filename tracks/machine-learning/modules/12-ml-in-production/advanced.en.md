---
title: "ML in production: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 12-ml-in-production
part: 3
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# ML in production: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Formats

| Format | Feature |
|---|---|
| `joblib` / `pickle` | simple; executes code on load |
| `skops` | checks types on load |
| ONNX | portable, runs without Python |

## A registry

MLflow and similar keep model versions, metrics and stages; a rollback is moving the version pointer.

## Safe release

A shadow run (the new model computes but does not influence) → part of traffic → all. An A/B test measures the business effect.

## Input schema

Check types, ranges, required fields; on violation use a fallback rule.

## Reproducibility

Version code, data (a snapshot or a query with a date), environment (a lock file) and seed.

## Best practices

- Log inputs, outputs and model version (without unnecessary personal data).
- Have an answer without the model.

## Common mistakes

- ❌ Retraining automatically without a quality check.
- ❌ Different feature code in training and service.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [skops: persistence](https://skops.readthedocs.io/en/stable/persistence.html)
- [MLflow: Model Registry](https://mlflow.org/docs/latest/ml/model-registry/)
