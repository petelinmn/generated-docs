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
updated: 2026-12-24
---

# Трансформер: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/expert.ru.md#справочник). Все примеры — игрушечные, на чистом Python 3.15 с векторами из двух-четырёх чисел; настоящие модели считают то же матрицами. Обучение здесь не запускалось.

## О чём этот модуль

В [модуле 01](../01-how-llms-work/basics.ru.md) модель была чёрным ящиком, который по токенам выдаёт следующий токен. Здесь ящик открывается: как каждый токен «смотрит» на остальные (внимание, attention), почему он не видит будущее (причинная маска), как модель узнаёт порядок слов (позиции) и зачем хранится KV-кэш. Все вычисления показаны на четырёх токенах и векторах из четырёх чисел — в настоящей модели то же самое делают матрицы, но принцип совпадает. Сквозной пример — фраза «the order is late» из справочной магазина. Опирается на [модуль 01](../01-how-llms-work/basics.ru.md) (токены, контекст, генерация по одному токену) и [модуль 12](../12-context-engineering/basics.ru.md) (длина контекста определяет память); скалярное произведение и списки — из [трека Python](../../../python/modules/08-comprehensions-and-functional/basics.ru.md).

К концу модуля читатель умеет:

- объяснить внимание через запрос, ключ и значение;
- прочитать матрицу весов внимания и объяснить нули в ней;
- назвать, зачем нужны позиции и деление на корень из размерности;
- объяснить, как KV-кэш ускоряет генерацию и почему он занимает память;
- отличить вес внимания от объяснения решения модели.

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

## Аналогия: совещание, где каждый слушает предыдущих

Токен — участник совещания. Он формулирует запрос («что мне нужно узнать?»), а каждый другой участник выставляет ключ («чем я могу помочь») и значение («что я скажу»). Участник сравнивает свой запрос с ключами, выбирает, кого слушать сильнее, и составляет итог как смесь значений с этими весами. Правило генерации: слушать можно только тех, кто уже выступил, — будущих выступлений не слышно. А порядок выступлений надо записывать отдельно: иначе по смеси нельзя понять, кто за кем говорил.

```mermaid
flowchart LR
    X[token vectors + positions] --> Q[query]
    X --> K[keys]
    X --> V[values]
    Q --> S["scores = q·k / sqrt(d)"]
    K --> S
    S --> M[causal mask: future = -inf]
    M --> W[softmax: weights, sum 1]
    W --> O[weighted sum of values]
    V --> O
```

## Сценарий: четыре токена «the order is late»

Скрипт строит одну «голову» внимания без обученных проекций: запрос, ключ и значение равны вектору токена (в настоящей модели это три разных линейных преобразования). Векторы слов заданы вручную. Четыре эксперимента: матрица весов с маской и без; проверка, что без позиций порядок невидим; влияние деления на `√d`; кэш ключей и значений. Скрипт `attn.py` использует только стандартную библиотеку (Python 3.13):

```python
import math
import random

def softmax(xs):
    m = max(xs)
    es = [math.exp(x - m) for x in xs]
    s = sum(es)
    return [e / s for e in es]

def dot(a, b):
    return sum(x * y for x, y in zip(a, b))

def attention(xs, causal=True):
    """One head, no learned projections: query = key = value = the token vector."""
    d = len(xs[0])
    rows, outs = [], []
    for i, q in enumerate(xs):
        scores = [dot(q, k) / math.sqrt(d) if (j <= i or not causal) else float("-inf")
                  for j, k in enumerate(xs)]
        w = softmax(scores)
        rows.append(w)
        outs.append([sum(w[j] * xs[j][c] for j in range(len(xs))) for c in range(d)])
    return rows, outs

def sinusoidal(position, dim):
    out = []
    for i in range(0, dim, 2):
        angle = position / (10000 ** (i / dim))
        out += [math.sin(angle), math.cos(angle)]
    return out[:dim]

# toy 4-dimensional embeddings, set by hand
EMB = {"the": [1.0, 0.0, 0.0, 0.0], "order": [0.0, 1.0, 0.0, 0.0],
       "is": [0.0, 0.0, 1.0, 0.0], "late": [0.0, 1.0, 0.0, 1.0]}

def show(rows):
    for r in rows:
        print("   ", [round(x, 2) for x in r])

sentence = ["the", "order", "is", "late"]
xs = [EMB[w] for w in sentence]

print("1. causal attention weights (row = token, column = token it looks at)")
rows, _ = attention(xs, causal=True)
show(rows)
print("   without the mask, token 0 sees the future:")
show(attention(xs, causal=False)[0][:1])

print("2. order is invisible without positions")
_, a = attention(xs, causal=False)
_, b = attention(list(reversed(xs)), causal=False)
print("   permuted input gives permuted output:", all(
    all(abs(x - y) < 1e-12 for x, y in zip(a[i], b[len(xs) - 1 - i])) for i in range(len(xs))))
with_pos = [[x + p for x, p in zip(v, sinusoidal(i, 4))] for i, v in enumerate(xs)]
with_pos_rev = [[x + p for x, p in zip(v, sinusoidal(i, 4))] for i, v in enumerate(reversed(xs))]
_, c = attention(with_pos, causal=False)
_, d = attention(with_pos_rev, causal=False)
print("   with positions the same test fails:", not all(
    all(abs(x - y) < 1e-9 for x, y in zip(c[i], d[len(xs) - 1 - i])) for i in range(len(xs))))

print("3. why divide by sqrt(d)")
random.seed(1)
for dim in (4, 256):
    q = [random.gauss(0, 1) for _ in range(dim)]
    ks = [[random.gauss(0, 1) for _ in range(dim)] for _ in range(4)]
    raw = softmax([dot(q, k) for k in ks])
    scaled = softmax([dot(q, k) / math.sqrt(dim) for k in ks])
    print(f"   d={dim:3}: largest weight raw {max(raw):.2f}, scaled {max(scaled):.2f}")

print("4. a KV cache gives the same result with less work")
d_ = len(xs[0])
cache_k, cache_v, cached = [], [], []
for i, x in enumerate(xs):
    cache_k.append(x); cache_v.append(x)                      # keys and values are computed once
    w = softmax([dot(x, k) / math.sqrt(d_) for k in cache_k])
    cached.append([sum(w[j] * cache_v[j][c] for j in range(len(cache_v))) for c in range(d_)])
full = sum(range(1, len(xs) + 1))
_, plain = attention(xs, causal=True)
print("   same output:", all(abs(p - q) < 1e-12 for r1, r2 in zip(plain, cached) for p, q in zip(r1, r2)))
print("   new keys computed with the cache:", len(xs), "| without the cache every step recomputes all earlier ones:", full)
```

```text
1. causal attention weights (row = token, column = token it looks at)
    [1.0, 0.0, 0.0, 0.0]
    [0.38, 0.62, 0.0, 0.0]
    [0.27, 0.27, 0.45, 0.0]
    [0.16, 0.26, 0.16, 0.43]
   without the mask, token 0 sees the future:
    [0.35, 0.22, 0.22, 0.22]
2. order is invisible without positions
   permuted input gives permuted output: True
   with positions the same test fails: True
3. why divide by sqrt(d)
   d=  4: largest weight raw 0.92, scaled 0.69
   d=256: largest weight raw 1.00, scaled 0.61
4. a KV cache gives the same result with less work
   same output: True
   new keys computed with the cache: 4 | without the cache every step recomputes all earlier ones: 10
```

### Разбор

- Эксперимент 1: строка — токен, столбец — тот, на кого он смотрит. Нули справа от диагонали — маска: перед softmax будущим позициям присваивается `−∞`, и их вес становится нулём. Первый токен видит только себя (`1.0`), последний — всех. Без маски первый токен «подсматривает» вперёд: `[0.35, 0.22, 0.22, 0.22]`. Если бы модель при обучении видела будущее, она бы просто копировала следующее слово, а не училась его предсказывать.
- Эксперимент 2: если переставить токены, выход переставляется так же (`True`): внимание само по себе работает как «мешок» векторов и порядка не знает. После добавления к векторам синусоидального кодирования позиций тот же тест не выполняется (`True` у утверждения «тест не выполняется»): одно и то же слово в разных позициях теперь даёт разные векторы. Так модель различает «заказ опоздал» и «опоздал заказ» — если схема кодирования позиций ей это позволяет.
- Эксперимент 3: при размерности 256 без деления на `√d` один ключ получает вес `1.00`, а с делением `0.61`. Скалярные произведения растут с размерностью, и softmax превращается в «выбор одного»: градиенты почти исчезают, обучение застревает. Деление возвращает масштаб оценок к одному порядку при любой размерности. Числа зависят от случайных векторов (в скрипте задан `seed`), но тенденция — нет.
- Эксперимент 4: при генерации нового токена ключи и значения прошлых токенов не меняются (маска запрещает им смотреть вперёд), поэтому их считают один раз и хранят — это KV-кэш. Результат тот же (`same output: True`), а вычислений для ключей четыре вместо десяти: без кэша на каждом шаге пересчитывали бы всё прежнее. Платой становится память: кэш растёт с длиной контекста (см. [модуль 11](../11-local-models/basics.ru.md)).

## Когда что использовать

| Идея | Что решает | Цена |
|---|---|---|
| внимание | связь любого токена с любым прошлым | квадратичный рост вычислений с длиной |
| причинная маска | не подсматривать вперёд при обучении и генерации | нет «взгляда назад и вперёд» |
| позиции | порядок слов | ограничивают длину или требуют схемы расширения |
| деление на `√d` | устойчивость softmax | нет |
| KV-кэш | не пересчитывать прошлое | память |

Сравнение: рекуррентные сети передавали информацию по цепочке и читали текст по одному слову, а внимание даёт прямую связь между любыми двумя токенами и считается параллельно, но стоит квадратичное время и память от длины. Поэтому у моделей конечное окно ([модуль 01](../01-how-llms-work/basics.ru.md)) и поэтому длинный контекст дорог.

## Попробуйте сами

1. Вызовите `attention([EMB["order"], EMB["order"]])`. Какие веса получит второй токен?
2. Передайте один токен: `attention(xs[:1])`. Что вернётся?
3. Передайте `[[1.0,0,0,0],[100.0,0,0,0]]`. Кому второй токен отдаст вес?

<details>
<summary>Ответы</summary>

1. `[0.5, 0.5]`: векторы одинаковы, оценки равны, softmax делит вес поровну.
2. `[[1.0]]`: единственному токену остаётся смотреть на себя.
3. Себе: `[0.0, 1.0]`. Вектор с большим значением даёт огромное скалярное произведение с самим собой, и softmax почти целиком выбирает его — ещё одна иллюстрация того, почему оценки нужно масштабировать.

</details>

## Итоги

- Внимание: каждый токен смешивает значения других токенов с весами, полученными из сходства запроса и ключей.
- Причинная маска обнуляет вес будущих позиций.
- Позиции добавляют к векторам, иначе порядок неразличим.
- Деление на `√d` удерживает softmax от вырождения.
- KV-кэш экономит вычисления и тратит память; вес внимания — не объяснение решения.

**Дальше:** предобученная модель умеет продолжать текст, но не знает ваших форматов и терминов. Как дообучить её на своих примерах — в модуле [«Дообучение»](../14-fine-tuning/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [12 · Контекст-инжиниринг](../12-context-engineering/overview.ru.md)

## Источники

- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
- [The Illustrated Transformer — Jay Alammar](https://jalammar.github.io/illustrated-transformer/)
