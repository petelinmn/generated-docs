---
title: "Neural networks: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 09-neural-networks
part: 2
tags: [machine-learning, neural-networks, backpropagation, optimizer, regularization]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Neural networks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-math-minimum/overview.en.md), [module 04](../04-linear-models/overview.en.md) · **Time:** ~4 h

## What this module is about

[Logistic regression](../04-linear-models/basics.en.md) draws a straight boundary. There is a tiny task where that is impossible: the answer is 1 when exactly one of two inputs is 1 (XOR). And for pictures it is hard to invent the needed features by hand.

By the end you can explain what a hidden layer does, how gradients are computed and train a small network.

## The model

A team of specialists: each neuron of the first layer notices its own thing, the next layer decides by their opinions. Nobody assigned what to notice — it emerges in training.

```mermaid
flowchart LR
  I["inputs"] --> H["hidden layer: sum + nonlinearity"] --> O["output: probability"]
  O -. error flows back .-> H
  H -. .-> I
```

## Key concepts

**A neuron** is a weighted sum of inputs plus an intercept passed through an activation function.

**A layer** is several neurons working on the same inputs. Layers between input and output are called **hidden**.

**An activation function** is a non-linearity: `tanh`, `ReLU` (`max(0, x)`), the sigmoid.

**The forward pass** computes the answer from input to output.

**Backpropagation** computes the derivatives of the error by all weights using the chain rule, from output to input.

**An epoch** is one pass over all training data.

## A network by hand

```python
import numpy as np

# XOR: no straight line separates the classes, a hidden layer does
X = np.array([[0, 0], [0, 1], [1, 0], [1, 1]], dtype=float)
y = np.array([[0], [1], [1], [0]], dtype=float)
rng = np.random.default_rng(1)
W1, b1 = rng.normal(0, 1, (2, 4)), np.zeros(4)
W2, b2 = rng.normal(0, 1, (4, 1)), np.zeros(1)
sigmoid = lambda z: 1 / (1 + np.exp(-z))

for step in range(5001):
    # forward pass
    h = np.tanh(X @ W1 + b1)
    p = sigmoid(h @ W2 + b2)
    if step in (0, 100, 1000, 5000):
        loss = -np.mean(y * np.log(p) + (1 - y) * np.log(1 - p))
        print(f"step {step:4}: loss {loss:.4f}")
    # backward pass: the chain rule, from the output to the input
    dz2 = (p - y) / len(X)
    dW2, db2 = h.T @ dz2, dz2.sum(axis=0)
    dz1 = (dz2 @ W2.T) * (1 - h ** 2)
    dW1, db1 = X.T @ dz1, dz1.sum(axis=0)
    for param, grad in ((W1, dW1), (b1, db1), (W2, dW2), (b2, db2)):
        param -= 0.5 * grad

print("predictions:", np.round(p.ravel(), 2))
```

```text
step    0: loss 0.6712
step  100: loss 0.1231
step 1000: loss 0.0051
step 5000: loss 0.0009
predictions: [0. 1. 1. 0.]
```

Reading it:

- At the start the error is about 0.67 — guessing.
- After 5000 steps 0.0009, all four answers right.
- `W1.shape == (2, 4)`: two inputs, four hidden neurons.
- The backward pass goes in reverse order: first the error at the output, then its share in each hidden neuron. The factor `1 - h ** 2` is the derivative of `tanh`.
- The initial weights are random and matter: with `default_rng(0)` the same network gets stuck at an error of 0.35 with answers 0.5 for two examples. Training a network does not guarantee the best solution.

## Pictures of digits

```python
from sklearn.datasets import load_digits
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import train_test_split
from sklearn.neural_network import MLPClassifier

# 1797 pictures of handwritten digits, 8x8 pixels
X, y = load_digits(return_X_y=True)
X = X / 16
X_tr, X_te, y_tr, y_te = train_test_split(X, y, random_state=0, stratify=y)

linear = LogisticRegression(max_iter=2000).fit(X_tr, y_tr)
print(f"logistic regression: {linear.score(X_te, y_te):.3f}")
for layers in [(4,), (64,), (64, 64)]:
    net = MLPClassifier(hidden_layer_sizes=layers, max_iter=2000, random_state=0).fit(X_tr, y_tr)
    weights = sum(w.size for w in net.coefs_) + sum(b.size for b in net.intercepts_)
    print(f"layers {str(layers):8} weights {weights:5}  train {net.score(X_tr, y_tr):.3f}  test {net.score(X_te, y_te):.3f}")
```

```text
logistic regression: 0.969
layers (4,)     weights   310  train 0.967  test 0.936
layers (64,)    weights  4810  train 1.000  test 0.973
layers (64, 64) weights  8970  train 1.000  test 0.973
```

Reading it:

- Logistic regression already gives 0.969: the task is simple.
- 4 hidden neurons are a bottleneck, worse than the linear model.
- 64 neurons give 0.973, 1.000 on training.
- A second layer doubled the number of weights and added nothing.

Complexity is justified when it gives a measurable gain on the check.

## Against overfitting

| Technique | Idea |
|---|---|
| more data, augmentation | shifts and rotations of pictures |
| early stopping | stop when the check no longer improves |
| L2 (weight decay) | a penalty on large weights |
| dropout | switch neurons off at random in training |

## When to use it

| Data | A sensible first choice |
|---|---|
| a table | [boosting](../06-trees-and-ensembles/overview.en.md) |
| pictures | a ready convolutional network with fine-tuning |
| text | a ready language model ([LLM](../../../llm/overview.en.md)) |
| little data and a need to explain | a linear model |

Large networks are built with PyTorch or similar: they compute gradients automatically and use a GPU. `MLPClassifier` suits small tasks.

## Try it yourself

<details>
<summary>Remove <code>np.tanh</code> in the XOR example (and the derivative factor).</summary>

The network becomes linear and will not solve the task with any number of neurons.

</details>

<details>
<summary>Raise the rate from 0.5 to 50.</summary>

Training becomes unstable: the error jumps and may not converge.

</details>

<details>
<summary>Remove <code>X = X / 16</code>.</summary>

The small network gets noticeably worse (4 neurons: 0.936 → 0.893), the large one hardly changes.

</details>

## Beginner mistakes

- ❌ Starting with a big network without a baseline.
- ❌ Not scaling inputs.
- ❌ Judging by one run.
- ❌ Judging by training quality.

## Summary

- Non-linear hidden layers build features.
- Gradients are computed by backpropagation.
- Initial weights and rate affect the result.
- For tables a network is not the first choice.

**Next:** neighbouring pixels in a picture are related, and in text order matters — [module 10](../10-convolutions-and-sequences/overview.en.md). Optimizers are in [advanced theory](advanced.en.md).

## Related materials

- [LLM](../../../llm/overview.en.md)

## Sources

- [scikit-learn: Neural network models](https://scikit-learn.org/stable/modules/neural_networks_supervised.html)
- [Google ML Crash Course: Neural networks](https://developers.google.com/machine-learning/crash-course/neural-networks)
- [PyTorch: Learn the basics](https://docs.pytorch.org/tutorials/beginner/basics/intro.html)
