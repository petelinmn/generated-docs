---
title: "Нейросети: базовая теория"
lang: ru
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

# Нейросети: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-math-minimum/overview.ru.md), [модуль 04](../04-linear-models/overview.ru.md) · **Время:** ~4 ч

## О чём этот модуль

[Логистическая регрессия](../04-linear-models/basics.ru.md) проводит прямую границу. Есть простейшая задача, где это невозможно: ответ 1, когда ровно один из двух входов равен 1 (XOR). А на картинках нужные признаки вручную придумать трудно.

К концу модуля читатель может объяснить, что делает скрытый слой, как вычисляются градиенты, и обучить небольшую сеть.

## Модель

Команда специалистов: каждый нейрон первого слоя замечает что-то своё, следующий слой принимает решение по их мнениям. Что именно замечать, никто не назначал — это появляется при обучении.

```mermaid
flowchart LR
  I["inputs"] --> H["hidden layer: sum + nonlinearity"] --> O["output: probability"]
  O -. error flows back .-> H
  H -. .-> I
```

## Основные понятия

**Нейрон** — взвешенная сумма входов плюс свободный член, пропущенная через функцию активации.

**Слой** — несколько нейронов, работающих с одними входами. Слои между входом и выходом называют **скрытыми**.

**Функция активации** — нелинейность: `tanh`, `ReLU` (`max(0, x)`), сигмоида.

**Прямой проход** — вычисление ответа от входа к выходу.

**Обратное распространение** (backpropagation) — вычисление производных ошибки по всем весам по правилу цепочки, от выхода к входу.

**Эпоха** — один проход по всем обучающим данным.

## Сеть своими руками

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

Разбор:

- В начале ошибка около 0,67 — гадание.
- Через 5000 шагов — 0,0009, все четыре ответа верны.
- `W1.shape == (2, 4)`: два входа, четыре скрытых нейрона.
- Обратный проход идёт в обратном порядке: сначала ошибка на выходе, затем её вклад в каждый скрытый нейрон. Множитель `1 - h ** 2` — производная `tanh`.
- Начальные веса случайны и важны: с `default_rng(0)` та же сеть застревает с ошибкой 0,35 и ответами 0,5 на двух примерах. Обучение нейросети не гарантирует лучшего решения.

## Картинки цифр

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

Разбор:

- Логистическая регрессия уже даёт 0,969: задача простая.
- 4 скрытых нейрона — узкое горлышко, результат хуже линейной модели.
- 64 нейрона — 0,973, на обучении 1,000.
- Второй слой удвоил число весов и ничего не добавил.

Сложность оправдана, когда она даёт измеримый прирост на проверке.

## Против переобучения

| Приём | Суть |
|---|---|
| больше данных, аугментация | сдвиги и повороты картинок |
| ранняя остановка | прекратить, когда проверка не улучшается |
| L2 (weight decay) | штраф за большие веса |
| dropout | случайно выключать нейроны при обучении |

## Когда использовать

| Данные | Разумный первый выбор |
|---|---|
| таблица | [бустинг](../06-trees-and-ensembles/overview.ru.md) |
| картинки | готовая свёрточная сеть с дообучением |
| тексты | готовая языковая модель ([LLM](../../../llm/overview.ru.md)) |
| мало данных и нужна объяснимость | линейная модель |

Крупные сети строят на PyTorch или аналогах: они считают градиенты автоматически и используют GPU. `MLPClassifier` годится для небольших задач.

## Попробуйте сами

<details>
<summary>Уберите <code>np.tanh</code> в примере XOR (и множитель производной).</summary>

Сеть станет линейной и не решит задачу при любом числе нейронов.

</details>

<details>
<summary>Увеличьте темп с 0.5 до 50.</summary>

Обучение станет неустойчивым: ошибка скачет и может не сойтись.

</details>

<details>
<summary>Уберите <code>X = X / 16</code>.</summary>

Маленькой сети станет заметно хуже (4 нейрона: 0,936 → 0,893), большая почти не изменится.

</details>

## Ошибки новичка

- ❌ Начинать с большой сети без базового решения.
- ❌ Не масштабировать входы.
- ❌ Судить по одному запуску.
- ❌ Оценивать по качеству на обучении.

## Итоги

- Нелинейные скрытые слои строят признаки.
- Градиенты считаются обратным распространением.
- Начальные веса и темп влияют на результат.
- Для таблиц сеть — не первый выбор.

**Дальше:** на картинках соседние пиксели связаны, а в тексте важен порядок — [модуль 10](../10-convolutions-and-sequences/overview.ru.md). Оптимизаторы — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [LLM](../../../llm/overview.ru.md)

## Источники

- [scikit-learn: Neural network models](https://scikit-learn.org/stable/modules/neural_networks_supervised.html)
- [Google ML Crash Course: Neural networks](https://developers.google.com/machine-learning/crash-course/neural-networks)
- [PyTorch: Learn the basics](https://docs.pytorch.org/tutorials/beginner/basics/intro.html)
