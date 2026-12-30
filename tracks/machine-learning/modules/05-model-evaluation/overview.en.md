---
title: "Model evaluation"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 05-model-evaluation
part: 1
levels: [1, 2, 3, 4]
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Model evaluation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Evaluation answers the question "will the model be useful on new data". It needs a metric that matches the cost of mistakes and an honest check on objects that took no part in training.

## Key ideas

- With a rare class the share of right answers is useless.
- Precision and recall answer different questions.
- The threshold is chosen by the cost of mistakes.
- Cross-validation gives a steadier estimate than one split.
- Overfitting shows as a gap between training and check.

## Minimal example

```python
print(classification_report(y_test, model.predict(X_test)))
```

## When you need it

- ✅ For any model before deployment.
- ❌ Choosing the metric after seeing the results.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the confusion matrix, precision and recall, threshold and cost, cross-validation, overfitting |
| [2. Advanced](advanced.en.md) | ROC and PR, calibration, splits with groups and time |
| [3. Expert](expert.en.md) | nested cross-validation, uncertainty, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 05-model-evaluation level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 05-model-evaluation level 6` |

## Related materials

- Before: [04 · Linear models](../04-linear-models/overview.en.md)
- Next: [06 · Trees and ensembles](../06-trees-and-ensembles/overview.en.md)
