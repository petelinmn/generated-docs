---
title: "Упражнения: как работают LLM"
lang: ru
track: llm
kind: module
doc: exercises
slug: 01-how-llms-work
part: 1
tags: [llm,token,tokenization,bpe,next-token-prediction,temperature,sampling,context-window,hallucination]
versions: "Python 3.12+ (checked on 3.15); no model or provider specifics"
status: draft
updated: 2026-12-03
---

# Упражнения: как работают LLM

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Softmax с температурой

**Задача:** реализуйте `softmax(logits, t)` и проверьте, что сумма вероятностей равна 1 при любом `t`.

**Ожидаемый результат:** сумма `1.0` для `t = 0.5, 1, 2`.

<details><summary>Подсказка</summary>

Разделите логиты на `t`, вычтите максимум и возведите в экспоненту.

</details>

<details><summary>Решение</summary>

```python
import math

def softmax(logits, t=1.0):
    scaled = [x / t for x in logits]
    m = max(scaled)
    exps = [math.exp(x - m) for x in scaled]
    s = sum(exps)
    return [e / s for e in exps]

for t in (0.5, 1, 2):
    print(t, round(sum(softmax([4.0, 2.5, 2.0, 1.0], t)), 6))   # 0.5 1.0 / 1 1.0 / 2 1.0
```

</details>

## 2. 🟢 Токены против слов

**Задача:** с помощью игрушечного BPE из основ получите токены слов `lowest` и `wide`. Какое длиннее и почему?

**Ожидаемый результат:** `wide` не встречалось в корпусе целиком: оно разбито на символы или на более короткие части.

<details><summary>Подсказка</summary>

Используйте `encode(word, merges)` с обученными склейками.

</details>

<details><summary>Решение</summary>

```python
from collections import Counter

corpus = ["low", "low", "low", "lower", "lowest", "newer", "newer", "wider"]

def apply(seq, a, b):
    i = 0
    while i < len(seq) - 1:
        if (seq[i], seq[i + 1]) == (a, b): seq[i:i + 2] = [a + b]
        else: i += 1

def train(words, n):
    seqs, merges = [list(w) for w in words], []
    for _ in range(n):
        pairs = Counter()
        for s in seqs: pairs.update(zip(s, s[1:]))
        if not pairs: break
        (a, b), _c = pairs.most_common(1)[0]
        merges.append((a, b))
        for s in seqs: apply(s, a, b)
    return merges

def encode(word, merges):
    s = list(word)
    for a, b in merges: apply(s, a, b)
    return s

m = train(corpus, 6)
print(encode("lowest", m), encode("wide", m))   # ['low', 'e', 's', 't'] ['w', 'i', 'd', 'e']
```

</details>

## 3. 🟡 Top-p выборка

**Задача:** реализуйте `top_p(probs, p)`: вернуть индексы минимального набора, сумма вероятностей которого не меньше `p`.

**Ожидаемый результат:** для `[0.5, 0.3, 0.15, 0.05]` и `p=0.8` — индексы `[0, 1]`; для `p=0.9` — `[0, 1, 2]`.

<details><summary>Подсказка</summary>

Отсортируйте по убыванию вероятности и набирайте, пока сумма не достигнет `p`.

</details>

<details><summary>Решение</summary>

```python
def top_p(probs, p):
    order = sorted(range(len(probs)), key=lambda i: -probs[i])
    kept, total = [], 0.0
    for i in order:
        kept.append(i)
        total += probs[i]
        if total >= p - 1e-9:      # tolerance for floating-point sums
            break
    return kept

print(top_p([0.5, 0.3, 0.15, 0.05], 0.8), top_p([0.5, 0.3, 0.15, 0.05], 0.9))   # [0, 1] [0, 1, 2]
```

</details>

## 4. 🔴 Бюджет контекста

**Задача:** напишите функцию, которая отбрасывает самые старые сообщения, пока история не поместится в бюджет токенов, но **всегда** оставляет последнее сообщение пользователя.

**Ожидаемый результат:** даже при крошечном бюджете последнее сообщение остаётся.

<details><summary>Подсказка</summary>

Сначала зарезервируйте последнее сообщение, затем добавляйте предыдущие, пока хватает места.

</details>

<details><summary>Решение</summary>

```python
def trim(history, budget, cost=lambda t: len(t.split())):
    kept = [history[-1]]                       # the last message is always kept
    used = cost(history[-1])
    for msg in reversed(history[:-1]):
        c = cost(msg)
        if used + c > budget: break
        kept.insert(0, msg); used += c
    return kept

h = ["my name is Alice", "hello Alice", "what is my name"]
print(trim(h, 100))   # all three
print(trim(h, 1))     # ['what is my name']
```

</details>
