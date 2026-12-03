---
title: "Exercises: how LLMs work"
lang: en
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

# Exercises: how LLMs work

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 Softmax with temperature

**Task:** implement `softmax(logits, t)` and check that the sum of probabilities is 1 for any `t`.

**Expected result:** a sum of `1.0` for `t = 0.5, 1, 2`.

<details><summary>Hint</summary>

Divide the logits by `t`, subtract the maximum and exponentiate.

</details>

<details><summary>Solution</summary>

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

## 2. 🟢 Tokens against words

**Task:** using the toy BPE from the basics get the tokens of the words `lowest` and `wide`. Which is longer and why?

**Expected result:** `wide` did not occur whole in the corpus: it is split into characters or shorter parts.

<details><summary>Hint</summary>

Use `encode(word, merges)` with the learned merges.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 Top-p sampling

**Task:** implement `top_p(probs, p)`: return the indices of the smallest set whose probability sum is at least `p`.

**Expected result:** for `[0.5, 0.3, 0.15, 0.05]` and `p=0.8` — indices `[0, 1]`; for `p=0.9` — `[0, 1, 2]`.

<details><summary>Hint</summary>

Sort by descending probability and collect until the sum reaches `p`.

</details>

<details><summary>Solution</summary>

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

## 4. 🔴 A context budget

**Task:** write a function that drops the oldest messages until the history fits the token budget but **always** keeps the user's last message.

**Expected result:** even with a tiny budget the last message stays.

<details><summary>Hint</summary>

First reserve the last message, then add the previous ones while there is room.

</details>

<details><summary>Solution</summary>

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
