---
title: "Exercises: Convolutions and sequences"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 10-convolutions-and-sequences
part: 3
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Exercises: Convolutions and sequences

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A horizontal boundary

**Task:** make a picture with a dark top and light bottom and a filter for it.

**Expected result:** non-zero values at the boundary.

<details><summary>Hint</summary>

A transposed filter.

</details>

<details><summary>Solution</summary>

```python
image = np.zeros((6, 5)); image[3:, :] = 1
k = kernel.T
print(np.array([[np.sum(image[i:i+3, j:j+3] * k) for j in range(3)] for i in range(4)]).astype(int))
```

</details>

## 2. 🟡 Pooling

**Task:** implement the maximum over 2×2 squares.

**Expected result:** a matrix half the size.

<details><summary>Hint</summary>

`reshape`.

</details>

<details><summary>Solution</summary>

```python
a = np.arange(16).reshape(4, 4)
print(a.reshape(2, 2, 2, 2).max(axis=(1, 3)))  # [[ 5  7] [13 15]]
```

</details>

## 3. 🔴 Attention with a mask

**Task:** add a causal mask to the example.

**Expected result:** the first word sees only itself.

<details><summary>Hint</summary>

`-np.inf` above the diagonal.

</details>

<details><summary>Solution</summary>

```python
s = E @ E.T / np.sqrt(3)
s[np.triu_indices(3, k=1)] = -np.inf
w = np.exp(s) / np.exp(s).sum(axis=1, keepdims=True)
print(w.round(2))
```

</details>
