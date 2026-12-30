---
title: "Model evaluation: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Model evaluation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The F-measure

`F1 = 2PR / (P + R)` is the harmonic mean; `Fβ` gives recall `β` times more weight.

## ROC versus PR

| Curve | Axes | When |
|---|---|---|
| ROC | TPR against FPR | general ability to order |
| PR | precision against recall | a rare positive class |

The base level of a PR curve is the share of positives, so at 2% a value of 0.2 is already ten times better than chance.

## Calibration

A model is calibrated if about 30% of objects scored 0.3 are positive. It is checked with `calibration_curve` and fixed with `CalibratedClassifierCV`.

## Splits

| Class | For |
|---|---|
| `StratifiedKFold` | keeps class shares |
| `GroupKFold` | objects of one group do not separate |
| `TimeSeriesSplit` | training on the past only |

## A threshold automatically

`TunedThresholdClassifierCV` picks a threshold for a given metric by cross-validation.

## Best practices

- Fix the metric before experiments.
- Look at metrics by slices: cities, new buyers.
- Go through a dozen mistakes by hand.

## Common mistakes

- ❌ Oversampling before splitting: copies get into the check.
- ❌ Averaging class metrics without saying how (macro, weighted).

## Related materials

- [ML in production](../12-ml-in-production/overview.en.md)

## Sources

- [scikit-learn: Probability calibration](https://scikit-learn.org/stable/modules/calibration.html)
- [scikit-learn: Tuning the decision threshold](https://scikit-learn.org/stable/modules/classification_threshold.html)
