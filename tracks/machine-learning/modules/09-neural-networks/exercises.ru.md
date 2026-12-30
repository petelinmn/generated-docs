---
title: "Упражнения: Нейросети"
lang: ru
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

# Упражнения: Нейросети

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Нейрон

**Задача:** посчитать выход нейрона с весами `[1, -2]`, смещением 0,5, входом `[3, 1]` и `ReLU`.

**Ожидаемый результат:** 1.5.

<details><summary>Подсказка</summary>

Сначала сумма.

</details>

<details><summary>Решение</summary>

```python
print(max(0, 1 * 3 + (-2) * 1 + 0.5))
```

</details>

## 2. 🟡 Сколько нейронов нужно XOR

**Задача:** проверить скрытый слой из 1, 2, 4 нейронов на пяти начальных значениях.

**Ожидаемый результат:** один не решает никогда.

<details><summary>Подсказка</summary>

Оберните обучение в функцию.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Ранняя остановка

**Задача:** включить раннюю остановку для сети на цифрах и вывести число эпох.

**Ожидаемый результат:** эпох намного меньше 2000.

<details><summary>Подсказка</summary>

`early_stopping=True`, атрибут `n_iter_`.

</details>

<details><summary>Решение</summary>

```python
net = MLPClassifier(hidden_layer_sizes=(64,), max_iter=2000, early_stopping=True, random_state=0).fit(X_tr, y_tr)
print(net.n_iter_, round(net.score(X_te, y_te), 3))
```

</details>
