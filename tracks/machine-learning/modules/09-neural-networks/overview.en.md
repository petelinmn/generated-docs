---
title: "Neural networks"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 09-neural-networks
part: 2
levels: [1, 2, 3, 4]
tags: [machine-learning, neural-networks, backpropagation, optimizer, regularization]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Neural networks

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A neural network is layers of weighted sums with non-linearities between them. Intermediate layers build features themselves, and all weights are trained by gradient descent with backpropagation of the error.

## Key ideas

- Without a non-linearity layers collapse into one linear model.
- The forward pass computes the answer, the backward pass gradients.
- The result of training depends on the initial weights.
- More weights need more data and regularization.

## Minimal example

```python
MLPClassifier(hidden_layer_sizes=(64,)).fit(X_train, y_train)
```

## When you need it

- ✅ Pictures, sound, text, a great deal of data.
- ❌ A small table: tree ensembles are usually as good and simpler.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | a neuron and layers, forward and backward pass, training and overfitting |
| [2. Advanced](advanced.en.md) | activations, optimizers, normalization, frameworks |
| [3. Expert](expert.en.md) | vanishing gradients, initialization, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 09-neural-networks level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 09-neural-networks level 6` |

## Related materials

- Before: [04 · Linear models](../04-linear-models/overview.en.md)
- Next: [10 · Convolutions and sequences](../10-convolutions-and-sequences/overview.en.md)
