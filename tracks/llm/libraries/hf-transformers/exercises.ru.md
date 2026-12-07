---
title: "Упражнения: Hugging Face Transformers"
lang: ru
track: llm
kind: library
doc: exercises
slug: hf-transformers
part: 2
tags: [transformers, tokenizer, generation, open-weight-models]
versions: "transformers 5.26.0, torch 2.15.0, SmolLM2-135M-Instruct"
status: draft
updated: 2026-12-07
---

# Упражнения: Hugging Face Transformers

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Выборка top-k

**Задача:** из вероятностей оставьте две лучшие и перенормируйте.

**Ожидаемый результат:** `a` 0.625, `b` 0.375.

<details><summary>Подсказка</summary>

сортировка по убыванию.

</details>

<details><summary>Решение</summary>

```python
probs = {"a": 0.5, "b": 0.3, "c": 0.2}
top = sorted(probs.items(), key=lambda p: -p[1])[:2]
total = sum(p for _, p in top)
print({k: round(p / total, 3) for k, p in top})
```

```text
{'a': 0.625, 'b': 0.375}
```

</details>

## 2. Left padding

**Задача:** дополните списки номеров слева и постройте маску.

**Ожидаемый результат:** нули перед короткой строкой.

<details><summary>Подсказка</summary>

длина самой длинной.

</details>

<details><summary>Решение</summary>

```python
rows, pad = [[5], [7, 8, 9]], 0
width = max(map(len, rows))
print([[pad] * (width - len(r)) + r for r in rows])
print([[0] * (width - len(r)) + [1] * len(r) for r in rows])
```

```text
[[0, 0, 5], [7, 8, 9]]
[[0, 0, 1], [1, 1, 1]]
```

</details>

## 3. Softmax с температурой

**Задача:** посчитайте вероятности для logits `[2, 1]` при T=1 и T=0.5.

**Ожидаемый результат:** лидер растёт при меньшей T.

<details><summary>Подсказка</summary>

`math.exp`.

</details>

<details><summary>Решение</summary>

```python
import math

for t in (1, 0.5):
    e = [math.exp(x / t) for x in (2, 1)]
    print(t, [round(v / sum(e), 3) for v in e])
```

```text
1 [0.731, 0.269]
0.5 [0.881, 0.119]
```

</details>
