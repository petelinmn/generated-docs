---
title: "Упражнения: Свёртки и последовательности"
lang: ru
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

# Упражнения: Свёртки и последовательности

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Горизонтальная граница

**Задача:** сделать картинку с тёмным верхом и светлым низом и фильтр для неё.

**Ожидаемый результат:** ненулевые значения на границе.

<details><summary>Подсказка</summary>

Транспонированный фильтр.

</details>

<details><summary>Решение</summary>

```python
image = np.zeros((6, 5)); image[3:, :] = 1
k = kernel.T
print(np.array([[np.sum(image[i:i+3, j:j+3] * k) for j in range(3)] for i in range(4)]).astype(int))
```

</details>

## 2. 🟡 Пулинг

**Задача:** реализовать максимум по квадратам 2×2.

**Ожидаемый результат:** матрица вдвое меньше.

<details><summary>Подсказка</summary>

`reshape`.

</details>

<details><summary>Решение</summary>

```python
a = np.arange(16).reshape(4, 4)
print(a.reshape(2, 2, 2, 2).max(axis=(1, 3)))  # [[ 5  7] [13 15]]
```

</details>

## 3. 🔴 Внимание с маской

**Задача:** добавить в пример causal mask.

**Ожидаемый результат:** первое слово видит только себя.

<details><summary>Подсказка</summary>

`-np.inf` выше диагонали.

</details>

<details><summary>Решение</summary>

```python
s = E @ E.T / np.sqrt(3)
s[np.triu_indices(3, k=1)] = -np.inf
w = np.exp(s) / np.exp(s).sum(axis=1, keepdims=True)
print(w.round(2))
```

</details>
