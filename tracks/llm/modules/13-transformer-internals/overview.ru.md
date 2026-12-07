---
title: "Трансформер изнутри"
lang: ru
track: llm
kind: module
doc: overview
slug: 13-transformer-internals
part: 3
levels: [1, 2, 3, 4]
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-07
---

# Трансформер изнутри

🌐 **Русский** · [English](overview.en.md)

> Трансформер строит представление каждого токена, давая ему смотреть на другие токены через внимание; всё остальное — вычисления вокруг этой идеи.

## Коротко

**Трансформер** — архитектура большинства современных LLM. Токены превращаются в векторы ([модуль 06](../06-embeddings/overview.ru.md)), к ним добавляется информация о позиции, затем слои повторяют два шага: **внимание** (self-attention) смешивает информацию между токенами, а небольшая нейросеть обрабатывает каждый токен отдельно. В языковой модели внимание **причинное**: токен видит только предыдущие.

## Ключевые идеи

- **Внимание** — взвешенная сумма значений, веса из сходства запроса и ключей.
- **Масштабирование на `√d`** удерживает softmax от насыщения.
- **Причинная маска** запрещает смотреть вперёд.
- **Позиции** добавляют явно, иначе порядок токенов неразличим.
- **Много голов и слоёв** позволяют учить разные отношения.
- **KV-кэш** убирает повторные вычисления при генерации.
- **Остаточные связи и нормализация** делают глубокую сеть обучаемой.

## Минимальный пример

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

Запрос `[1, 0]` совпал с первым и третьим ключами сильнее, чем со вторым: веса 0.401, 0.198, 0.401 в сумме дают 1, а выход — взвешенная смесь значений. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Хотите понять стоимость и пределы контекста | читать |
| Просто вызываете API | достаточно [модуля 01](../01-how-llms-work/overview.ru.md) |
| Обучаете или меняете модели | нужно знать устройство |

- ❌ Не путайте игрушечные вычисления здесь с реальными: настоящие модели используют матрицы, тензоры и ускорители.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | внимание, маска, позиции |
| [2. Продвинутая теория](advanced.ru.md) | KV-кэш, головы, блок трансформера, стоимость |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 13-transformer-internals level 5` |
| 6. Тесты | пока не созданы — `/learn llm 13-transformer-internals level 6` |

## Связанные материалы

- Раньше: [01 · Как работают LLM](../01-how-llms-work/overview.ru.md), [06 · Эмбеддинги](../06-embeddings/overview.ru.md), [12 · Контекст-инжиниринг](../12-context-engineering/overview.ru.md)
- В Python: [Типы и структуры данных](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Hugging Face Transformers](../../libraries/hf-transformers/overview.ru.md)
