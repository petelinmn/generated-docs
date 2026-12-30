---
title: "Свёртки и последовательности: базовая теория"
lang: ru
track: machine-learning
kind: module
doc: basics
slug: 10-convolutions-and-sequences
part: 3
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Свёртки и последовательности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 09](../09-neural-networks/overview.ru.md), [модуль 02](../02-math-minimum/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Фото упаковки чая — сотни тысяч чисел. Обычный слой выучил бы отдельно «край в левом углу» и «край в правом». В отзыве «не понравился, совсем не горький» смысл зависит от порядка слов и их связей. Оба случая требуют архитектур, знающих о структуре входа.

К концу модуля читатель может объяснить, что делают свёртка и внимание, и посчитать их на маленьком примере.

## Модель

Свёртка — лупа, которой проводят по странице: ищет один и тот же узор везде. Внимание — обсуждение: каждое слово смотрит на все остальные и решает, чьё мнение для него важно.

```mermaid
flowchart LR
  P["picture"] --> C["convolution: same filter everywhere"] --> F["feature map"]
  W["words"] --> A["attention: weigh other words"] --> V["context-aware vectors"]
```

## Основные понятия

**Свёртка** (convolution) — в каждом положении маленького окна перемножить пиксели с числами фильтра и сложить.

**Фильтр** (ядро) — эти числа. В сети они не задаются, а обучаются.

**Карта признаков** — результат: где в картинке найден узор.

**Пулинг** — уменьшение карты, например максимум по квадратам 2×2.

**Вектор слова** (embedding) — набор чисел, представляющий слово; близкие по смыслу получают близкие векторы.

**Внимание** (attention) — новый вектор элемента есть взвешенная сумма векторов всех элементов; веса зависят от их сходства.

**Трансформер** — архитектура из блоков внимания и обычных слоёв; на ней построены языковые модели.

## Свёртка руками

```python
import numpy as np

# A vertical edge detector: one small filter slides over the picture
image = np.zeros((5, 6))
image[:, 3:] = 1
kernel = np.array([[-1, 0, 1], [-1, 0, 1], [-1, 0, 1]])

out = np.array([[np.sum(image[i:i + 3, j:j + 3] * kernel) for j in range(4)] for i in range(3)])
print(image.astype(int))
print(out.astype(int))
print("filter weights:", kernel.size, "| dense layer for the same shapes:", image.size * out.size)
```

```text
[[0 0 0 1 1 1]
 [0 0 0 1 1 1]
 [0 0 0 1 1 1]
 [0 0 0 1 1 1]
 [0 0 0 1 1 1]]
[[0 3 3 0]
 [0 3 3 0]
 [0 3 3 0]]
filter weights: 9 | dense layer for the same shapes: 360
```

Разбор:

- Картинка: слева темно, справа светло.
- Фильтр «правое минус левое» даёт 3 там, где проходит граница, и 0 на ровных участках.
- Фильтр состоит из 9 чисел и одинаков во всех положениях. Обычному слою тех же размеров нужно 360 весов, и он не перенёс бы умение на другое место.

## Внимание руками

Векторы трёх слов заданы вручную: `green` и `tea` похожи.

```python
import numpy as np

# Self-attention over three words with hand-made vectors
words = ["green", "tea", "arrived"]
E = np.array([[1.0, 0.0, 0.0], [0.9, 0.8, 0.0], [0.0, 0.2, 1.0]])

scores = E @ E.T / np.sqrt(E.shape[1])
weights = np.exp(scores) / np.exp(scores).sum(axis=1, keepdims=True)
output = weights @ E

for word, row in zip(words, weights):
    print(f"{word:8} attends to", {w: round(float(v), 2) for w, v in zip(words, row)})
print("new vector of 'tea':", np.round(output[1], 2))

# Order is invisible without positions
order = [2, 0, 1]
P = E[order]
s = P @ P.T / np.sqrt(3)
w = np.exp(s) / np.exp(s).sum(axis=1, keepdims=True)
print("shuffled input gives shuffled output:", np.allclose(w @ P, output[order]))
```

```text
green    attends to {'green': 0.4, 'tea': 0.38, 'arrived': 0.22}
tea      attends to {'green': 0.33, 'tea': 0.45, 'arrived': 0.22}
arrived  attends to {'green': 0.26, 'tea': 0.28, 'arrived': 0.47}
new vector of 'tea': [0.74 0.41 0.22]
shuffled input gives shuffled output: True
```

Разбор:

- В каждой строке веса в сумме дают 1 — это softmax.
- `tea` смотрит на себя (0,45) и на `green` (0,33) больше, чем на `arrived`.
- Новый вектор `tea` содержит примесь соседей: теперь это «зелёный чай», а не чай вообще.
- Перестановка слов на входе переставляет выход и ничего больше: внимание само по себе не знает порядка. Поэтому к векторам добавляют информацию о позиции.

В настоящих моделях сравнивают не сами векторы, а их преобразования — запросы, ключи и значения (Q, K, V) с обучаемыми матрицами.

## Когда что использовать

| Данные | Архитектура |
|---|---|
| картинки | свёрточные сети, визуальные трансформеры |
| тексты | трансформеры |
| звук | свёртки и трансформеры |
| короткие ряды событий | простые признаки и [бустинг](../06-trees-and-ensembles/overview.ru.md) |

На практике берут готовую модель и дообучают или используют как есть.

## Попробуйте сами

<details>
<summary>Транспонируйте фильтр (<code>kernel.T</code>).</summary>

Он ищет горизонтальные границы; на этой картинке все значения станут нулями.

</details>

<details>
<summary>Уберите деление на корень из размерности.</summary>

Веса внимания станут резче; при больших размерностях без деления softmax насыщается и обучение затрудняется.

</details>

<details>
<summary>Сделайте векторы трёх слов одинаковыми.</summary>

Все веса станут по 1/3.

</details>

## Ошибки новичка

- ❌ Обучать свёрточную сеть с нуля на сотне картинок.
- ❌ Забыть о позициях в тексте.
- ❌ Читать веса внимания как объяснение решения.
- ❌ Подавать картинки не в том формате и масштабе, что при обучении модели.

## Итоги

- Свёртка использует соседство и общие веса.
- Внимание учитывает связи между любыми элементами.
- Порядок добавляется отдельно.
- Обычно дообучают готовое.

**Дальше:** что порекомендовать покупателю и сколько заказов ждать завтра — [модуль 11](../11-recommendations-and-time-series/overview.ru.md). Блок трансформера — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [LLM](../../../llm/overview.ru.md)

## Источники

- [PyTorch: Conv2d](https://docs.pytorch.org/docs/stable/generated/torch.nn.Conv2d.html)
- [Attention Is All You Need](https://arxiv.org/abs/1706.03762)
- [PyTorch: MultiheadAttention](https://docs.pytorch.org/docs/stable/generated/torch.nn.MultiheadAttention.html)
