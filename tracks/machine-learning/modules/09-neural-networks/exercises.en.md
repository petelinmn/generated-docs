---
title: "Exercises: Neural networks"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 09-neural-networks
part: 2
tags: [machine-learning, neural-networks, backpropagation, optimizer, regularization]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Exercises: Neural networks

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A neuron

**Task:** compute the output of a neuron with weights `[1, -2]`, bias 0.5, input `[3, 1]` and `ReLU`.

**Expected result:** 1.5.

<details><summary>Hint</summary>

The sum first.

</details>

<details><summary>Solution</summary>

```python
print(max(0, 1 * 3 + (-2) * 1 + 0.5))
```

</details>

## 2. 🟡 How many neurons XOR needs

**Task:** check a hidden layer of 1, 2, 4 neurons on five seeds.

**Expected result:** one never solves it.

<details><summary>Hint</summary>

Wrap training in a function.

</details>

<details><summary>Solution</summary>

```python
def solve(hidden, seed):
    rng = np.random.default_rng(seed)
    W1, b1 = rng.normal(0, 1, (2, hidden)), np.zeros(hidden)
    W2, b2 = rng.normal(0, 1, (hidden, 1)), np.zeros(1)
    for _ in range(5000):
        h = np.tanh(X @ W1 + b1)
        p = sigmoid(h @ W2 + b2)
        d2 = (p - y) / len(X)
        d1 = (d2 @ W2.T) * (1 - h ** 2)
        W2 -= 0.5 * h.T @ d2; b2 -= 0.5 * d2.sum(axis=0)
        W1 -= 0.5 * X.T @ d1; b1 -= 0.5 * d1.sum(axis=0)
    return bool(((p > 0.5) == y).all())

for hidden in (1, 2, 4):
    print(hidden, sum(solve(hidden, s) for s in range(5)), "of 5")
```

</details>

## 3. 🔴 Early stopping

**Task:** switch on early stopping for the digit network and print the number of epochs.

**Expected result:** far fewer than 2000 epochs.

<details><summary>Hint</summary>

`early_stopping=True`, the `n_iter_` attribute.

</details>

<details><summary>Solution</summary>

```python
net = MLPClassifier(hidden_layer_sizes=(64,), max_iter=2000, early_stopping=True, random_state=0).fit(X_tr, y_tr)
print(net.n_iter_, round(net.score(X_te, y_te), 3))
```

</details>
