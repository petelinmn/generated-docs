---
title: "Трансформер: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 13-transformer-internals
part: 3
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-03
---

# Трансформер: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/expert.ru.md#справочник). Все примеры — игрушечные, на чистом Python 3.15 с векторами из двух-четырёх чисел; настоящие модели считают то же матрицами. Обучение здесь не запускалось.

## Внимание

У каждого токена есть три вектора: **запрос** (query), **ключ** (key) и **значение** (value). Сходство запроса с ключами (скалярное произведение, делённое на `√d`) через softmax даёт веса; выход — взвешенная сумма значений:

```python
import math

def softmax(xs):
    m = max(xs)
    es = [math.exp(x - m) for x in xs]
    s = sum(es)
    return [e / s for e in es]

def attention(q, keys, values):
    d = len(q)
    scores = [sum(a * b for a, b in zip(q, k)) / math.sqrt(d) for k in keys]
    weights = softmax(scores)
    out = [sum(w * v[i] for w, v in zip(weights, values)) for i in range(len(values[0]))]
    return weights, out

keys = [[1.0, 0.0], [0.0, 1.0], [1.0, 1.0]]
values = [[10.0, 0.0], [0.0, 10.0], [5.0, 5.0]]
w, out = attention([1.0, 0.0], keys, values)
print([round(x, 3) for x in w], round(sum(w), 6))
print([round(x, 3) for x in out])
```

```text
[0.401, 0.198, 0.401] 1.0
[6.017, 3.983]
```

Веса неотрицательны и дают 1. Деление на `√d` нужно, чтобы при большой размерности произведения не росли и softmax не превращался в «почти выбор одного».

## Причинная маска

В генерирующей модели токен не должен видеть будущее. Перед softmax будущим позициям ставят `−∞`, и их вес становится 0:

```python
import math

def causal_weights(scores_row, position):
    # a token may attend only to positions <= its own; later ones get -inf before softmax
    masked = [s if j <= position else float("-inf") for j, s in enumerate(scores_row)]
    m = max(masked)
    es = [math.exp(x - m) for x in masked]
    total = sum(es)
    return [e / total for e in es]

row = [1.0, 2.0, 3.0, 4.0]
for pos in (0, 1, 3):
    print(pos, [round(x, 3) for x in causal_weights(row, pos)])
```

```text
0 [1.0, 0.0, 0.0, 0.0]
1 [0.269, 0.731, 0.0, 0.0]
3 [0.032, 0.087, 0.237, 0.644]
```

Для позиции 0 весь вес на самом себе, для позиции 1 — только на позициях 0 и 1. Поэтому обучение на всём тексте сразу даёт предсказание следующего токена для каждой позиции.

## Позиции

Внимание само по себе не знает порядка: перестановка токенов дала бы ту же смесь. Поэтому к векторам добавляют информацию о позиции. Классический вариант — синусоидальное кодирование:

```python
import math

def sinusoidal(position, dim):
    out = []
    for i in range(0, dim, 2):
        angle = position / (10000 ** (i / dim))
        out += [math.sin(angle), math.cos(angle)]
    return out[:dim]

for pos in (0, 1, 2):
    print(pos, [round(x, 3) for x in sinusoidal(pos, 4)])
print("same position, same vector:", sinusoidal(5, 4) == sinusoidal(5, 4))
```

```text
0 [0.0, 1.0, 0.0, 1.0]
1 [0.841, 0.54, 0.01, 1.0]
2 [0.909, -0.416, 0.02, 1.0]
same position, same vector: True
```

Каждой позиции соответствует свой вектор. В современных моделях часто используют другие схемы (например, вращательные), но задача та же.

## Типичные ошибки новичков

- ❌ Думать, что токен «видит» весь текст → ✅ в LLM только предыдущие токены.
- ❌ Забывать про позиции → ✅ порядок нужно кодировать.
- ❌ Считать веса внимания объяснением решения модели → ✅ это лишь часть вычисления.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [12 · Контекст-инжиниринг](../12-context-engineering/overview.ru.md)

## Источники

- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
- [The Illustrated Transformer — Jay Alammar](https://jalammar.github.io/illustrated-transformer/)
