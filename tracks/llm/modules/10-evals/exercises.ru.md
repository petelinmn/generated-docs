---
title: "Упражнения: evals"
lang: ru
track: llm
kind: module
doc: exercises
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-03
---

# Упражнения: evals

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Нормализация и сравнение

**Задача:** напишите `exact(pred, gold)` с нормализацией регистра и пробелов.

**Ожидаемый результат:** `True` для `' Paris '` и `'paris'`.

<details><summary>Подсказка</summary>

Используйте `strip`, `lower` и `split`.

</details>

<details><summary>Решение</summary>

```python
def norm(s):
    return " ".join(s.lower().split())

def exact(pred, gold):
    return norm(pred) == norm(gold)

print(exact(" Paris ", "paris"), exact("a  b", "a b"), exact("x", "y"))   # True True False
```

</details>

## 2. 🟢 Доля попаданий

**Задача:** напишите `accuracy(preds, golds, fn)`.

**Ожидаемый результат:** `0.67` для трёх случаев с двумя верными.

<details><summary>Подсказка</summary>

Суммируйте булевы значения.

</details>

<details><summary>Решение</summary>

```python
def accuracy(preds, golds, fn):
    return sum(fn(p, g) for p, g in zip(preds, golds)) / len(golds)

print(round(accuracy(["a", "b", "x"], ["a", "b", "c"], lambda p, g: p == g), 2))   # 0.67
```

</details>

## 3. 🟡 Регрессионный порог

**Задача:** напишите `gate(base, cand, tol)`, возвращающую список метрик, упавших больше допуска.

**Ожидаемый результат:** `['f1']` для базы `{'f1': .9}` и кандидата `{'f1': .8}` при `tol=.05`.

<details><summary>Подсказка</summary>

Отсутствующую метрику считайте нулём.

</details>

<details><summary>Решение</summary>

```python
def gate(base, cand, tol):
    return [m for m, b in base.items() if b - cand.get(m, 0.0) > tol]

print(gate({"f1": .9}, {"f1": .8}, .05))    # ['f1']
print(gate({"f1": .9}, {"f1": .88}, .05))   # []
print(gate({"f1": .9}, {}, .05))            # ['f1']
```

</details>

## 4. 🔴 Согласие судьи

**Задача:** напишите `agreement(a, b)` — долю совпадений двух списков оценок.

**Ожидаемый результат:** `0.75` для `[1,0,1,1]` и `[1,0,0,1]`.

<details><summary>Подсказка</summary>

Сравните попарно.

</details>

<details><summary>Решение</summary>

```python
def agreement(a, b):
    return sum(x == y for x, y in zip(a, b)) / len(a)

print(agreement([1, 0, 1, 1], [1, 0, 0, 1]))   # 0.75
```

</details>
