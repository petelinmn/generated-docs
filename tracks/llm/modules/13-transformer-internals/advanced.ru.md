---
title: "Трансформер: продвинутый уровень"
lang: ru
track: llm
kind: module
doc: advanced
slug: 13-transformer-internals
part: 3
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-03
---

# Трансформер: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md).

## KV-кэш

При генерации нового токена его запрос смотрит на ключи и значения всех предыдущих. Их не нужно считать заново: их сохраняют. Проверка на игрушечном примере:

```python
import math

def attend(q, keys, values):
    scores = [sum(a * b for a, b in zip(q, k)) / math.sqrt(len(q)) for k in keys]
    m = max(scores)
    es = [math.exp(s - m) for s in scores]
    t = sum(es)
    w = [e / t for e in es]
    return [sum(wi * v[i] for wi, v in zip(w, values)) for i in range(len(values[0]))]

# toy "projections": identity, so key = value = query = token vector
tokens = [[1.0, 0.0], [0.0, 1.0], [1.0, 1.0]]

# without cache: recompute keys/values for the whole prefix at every step
full = [attend(tokens[t], tokens[:t + 1], tokens[:t + 1]) for t in range(len(tokens))]

# with cache: append each new key/value once
kc, vc, cached, projections = [], [], [], 0
for t in tokens:
    kc.append(t); vc.append(t); projections += 1
    cached.append(attend(t, kc, vc))

print("same outputs:", all(all(abs(a - b) < 1e-12 for a, b in zip(x, y)) for x, y in zip(full, cached)))
print("projections without cache:", sum(range(1, len(tokens) + 1)), "with cache:", projections)
```

```text
same outputs: True
projections without cache: 6 with cache: 3
```

Результаты совпали, а число вычислений ключей и значений для трёх токенов сократилось с 6 до 3. На длинных последовательностях выигрыш растёт, но кэш занимает память, пропорциональную длине ([модуль 11](../11-local-models/advanced.ru.md#kv-кэш)).

## Несколько голов

Внимание считают параллельно в нескольких «головах» с разными проекциями; каждая может ловить своё отношение (согласование слов, ссылки на предыдущее, близость). Выходы голов склеиваются и проецируются.

## Блок трансформера

| Часть | Роль |
|---|---|
| Внимание | смешивает информацию между токенами |
| Остаточная связь | добавляет вход к выходу: градиент проходит глубже |
| Нормализация | стабилизирует масштаб |
| Полносвязная сеть | обрабатывает каждый токен независимо |

Модель — стопка таких блоков, затем слой, дающий логиты по словарю ([модуль 01](../01-how-llms-work/expert.ru.md#справочник)).

## Стоимость

Число пар токенов в вычислении внимания растёт квадратично с длиной контекста, поэтому длинные контексты дороги по времени и памяти; существуют оптимизации, но порядок роста стоимости важно помнить ([контекст-инжиниринг](../12-context-engineering/overview.ru.md)).

## Лучшие практики

- Понимать, что длинный контекст дорог не только в токенах, но и в вычислениях.
- Не принимать веса внимания за объяснение.
- Для практики брать готовые реализации, а не писать свои.

## Частые ошибки

- ❌ Считать, что кэш уменьшает память → ✅ он экономит вычисления, память растёт.
- ❌ Ожидать, что порядок токенов «сам» учтётся → ✅ позиции кодируют явно.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
- [The Illustrated Transformer — Jay Alammar](https://jalammar.github.io/illustrated-transformer/)
