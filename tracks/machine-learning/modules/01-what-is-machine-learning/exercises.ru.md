---
title: "Упражнения: Что такое машинное обучение"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 01-what-is-machine-learning
part: 1
tags: [machine-learning, supervised-learning, baseline, generalization]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Упражнения: Что такое машинное обучение

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Базовое решение

**Задача:** посчитать точность ответа самым частым классом для `y = [0, 0, 1, 0, 1]`.

**Ожидаемый результат:** 0.6.

<details><summary>Подсказка</summary>

Доля большинства.

</details>

<details><summary>Решение</summary>

```python
y = [0, 0, 1, 0, 1]
majority = max(set(y), key=y.count)
print(sum(v == majority for v in y) / len(y))
```

</details>

## 2. 🟡 Постановка задачи

**Задача:** для «какие покупатели оформят подписку» записать объект, целевую переменную, три признака и действие по предсказанию.

**Ожидаемый результат:** все признаки известны до подписки.

<details><summary>Подсказка</summary>

Начните с момента предсказания.

</details>

<details><summary>Решение</summary>

Объект — покупатель на 1-е число месяца без подписки. Цель — оформил подписку в следующие 30 дней. Признаки: число заказов за 90 дней, доля повторяющихся сортов, дней с последнего заказа. Действие — показать предложение тем, у кого высокая вероятность.

</details>

## 3. 🔴 Переобучение своими руками

**Задача:** в первом примере модуля заменить модель деревом решений без ограничений и сравнить качество на обучении и тесте; затем задать `max_depth=3`.

**Ожидаемый результат:** разрыв без ограничения и малый разрыв с ограничением.

<details><summary>Подсказка</summary>

`DecisionTreeClassifier(max_depth=...)`.

</details>

<details><summary>Решение</summary>

```python
from sklearn.tree import DecisionTreeClassifier

for depth in (None, 3):
    tree = DecisionTreeClassifier(max_depth=depth, random_state=0).fit(X_train, y_train)
    print(depth, tree.score(X_train, y_train), tree.score(X_test, y_test))
```

Ограничение глубины не даёт дереву запоминать отдельных покупателей.

</details>
