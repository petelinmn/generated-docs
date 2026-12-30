---
title: "Деревья и ансамбли: базовая теория"
lang: ru
track: machine-learning
kind: module
doc: basics
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Деревья и ансамбли: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-linear-models/overview.ru.md), [модуль 05](../05-model-evaluation/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В «Лавке чая» возвращаются те, кто заказывал часто **и** недавно, а подписчики — почти всегда. Линейная модель складывает признаки по отдельности и такое «и/или» выразить не может без подсказок.

К концу модуля читатель может прочитать решающее дерево, объяснить разницу между лесом и бустингом и проверить, какие признаки действительно важны.

## Модель

Дерево — это игра в «двадцать вопросов»: каждый вопрос делит покупателей на две группы так, чтобы в каждой ответы были как можно однороднее. Ансамбль — консилиум: много разных деревьев голосуют или по очереди поправляют друг друга.

```mermaid
flowchart TB
  A{"subscriber?"} -->|yes| R1["will return"]
  A -->|no| B{"days <= 59.5?"}
  B -->|no| R0["will not"]
  B -->|yes| C{"orders > 4.5?"}
  C -->|yes| R2["will return"]
  C -->|no| R3["will not"]
```

## Основные понятия

**Решающее дерево** (decision tree) — вложенные условия вида «признак ≤ порог». Конечные вершины — **листья** — содержат ответ.

**Глубина** — число вопросов на самом длинном пути.

**Ансамбль** — несколько моделей, чьи ответы объединяются.

**Случайный лес** (random forest) — каждое дерево учится на случайной выборке строк и видит в каждом вопросе случайную часть признаков; ответы усредняются. Деревья ошибаются по-разному, и ошибки гасят друг друга.

**Градиентный бустинг** (gradient boosting) — деревья строятся по очереди, каждое небольшое и предсказывает то, что ещё не объяснено предыдущими. **Темп обучения** определяет, какую долю поправки принять.

**Важность перестановкой** (permutation importance) — значения одного признака перемешивают и смотрят, насколько упало качество. Если не упало, модель на этот признак не опирается.

## Сравнение моделей

В данные заложено правило «(заказов больше 4 и молчание меньше 60 дней) или подписка», после чего 10% ответов перевёрнуты случайно. Есть и бессмысленный признак `noise`.

```python
import numpy as np
from sklearn.ensemble import RandomForestClassifier, HistGradientBoostingClassifier
from sklearn.inspection import permutation_importance
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import train_test_split
from sklearn.tree import DecisionTreeClassifier, export_text

# Return depends on a combination: frequent AND recent, or a subscriber
rng = np.random.default_rng(5)
n = 4000
orders = rng.integers(1, 15, n)
days = rng.integers(1, 180, n)
subscriber = (rng.random(n) < 0.15).astype(int)
noise = rng.random(n)
returned = (((orders > 4) & (days < 60)) | (subscriber == 1)).astype(int)
flip = rng.random(n) < 0.1
returned[flip] = 1 - returned[flip]
X = np.column_stack([orders, days, subscriber, noise])
names = ["orders", "days", "subscriber", "noise"]
X_tr, X_te, y_tr, y_te = train_test_split(X, returned, random_state=0)

small = DecisionTreeClassifier(max_depth=3, random_state=0).fit(X_tr, y_tr)
print(export_text(small, feature_names=names))
models = {
    "logistic regression": LogisticRegression(max_iter=1000),
    "tree, no limit": DecisionTreeClassifier(random_state=0),
    "tree, depth 3": small,
    "random forest": RandomForestClassifier(min_samples_leaf=5, random_state=0),
    "gradient boosting": HistGradientBoostingClassifier(max_depth=3, learning_rate=0.1, random_state=0),
}
for name, model in models.items():
    model.fit(X_tr, y_tr)
    print(f"{name:20} train {model.score(X_tr, y_tr):.3f}  test {model.score(X_te, y_te):.3f}")

forest = models["random forest"]
result = permutation_importance(forest, X_te, y_te, n_repeats=10, random_state=0)
print("permutation importance:", {k: round(float(v), 3) for k, v in zip(names, result.importances_mean)})
```

```text
|--- subscriber <= 0.50
|   |--- days <= 59.50
|   |   |--- orders <= 4.50
|   |   |   |--- class: 0
|   |   |--- orders >  4.50
|   |   |   |--- class: 1
|   |--- days >  59.50
|   |   |--- noise <= 0.99
|   |   |   |--- class: 0
|   |   |--- noise >  0.99
|   |   |   |--- class: 0
|--- subscriber >  0.50
|   |--- days <= 146.50
|   |   |--- orders <= 6.50
|   |   |   |--- class: 1
|   |   |--- orders >  6.50
|   |   |   |--- class: 1
|   |--- days >  146.50
|   |   |--- orders <= 3.50
|   |   |   |--- class: 1
|   |   |--- orders >  3.50
|   |   |   |--- class: 1

logistic regression  train 0.847  test 0.841
tree, no limit       train 1.000  test 0.828
tree, depth 3        train 0.899  test 0.908
random forest        train 0.899  test 0.908
gradient boosting    train 0.899  test 0.908
permutation importance: {'orders': 0.096, 'days': 0.247, 'subscriber': 0.152, 'noise': 0.0}
```

Разбор:

- Дерево глубины 3 восстановило заложенное правило: пороги 59,5 дня и 4,5 заказа. Ветка подписчиков всегда отвечает 1.
- В ветке «молчал долго» дерево задало вопрос про `noise`, но оба листа дают один ответ: вопрос ничего не изменил.
- Линейная модель — 0,841: правило с «и» ей не по силам.
- Дерево без ограничения: 1,000 на обучении и 0,828 на тесте — выучило перевёрнутые ответы.
- Малое дерево, лес и бустинг — 0,908. Выше не получить: 10% ответов случайны, и потолок около 0,9.
- Перемешивание `noise` не изменило качество (0,0): модель на него не опирается. Самый важный признак — `days`.

Здесь правило простое, и одно дерево не уступает ансамблям. На настоящих данных с сотнями слабых зависимостей ансамбли обычно заметно лучше.

## Лес или бустинг

| Свойство | Случайный лес | Градиентный бустинг |
|---|---|---|
| деревья | независимые, глубокие | последовательные, мелкие |
| что уменьшает | разброс | смещение |
| настройка | почти не требует | важны темп, число деревьев, глубина |
| переобучение с ростом числа деревьев | не растёт | растёт |
| качество после настройки | хорошее | обычно лучше |

## Когда использовать

Подходят для таблиц: не нужно масштабирование, выбросы в признаках почти не мешают, пороги находятся сами. Не подходят, когда надо продолжить тренд за пределы данных: дерево отвечает значениями, виденными при обучении. Для картинок и текста — [нейросети](../09-neural-networks/overview.ru.md). Когда решение нужно объяснить одной формулой — [линейная модель](../04-linear-models/overview.ru.md) или маленькое дерево.

## Попробуйте сами

<details>
<summary>Уберите переворот 10% ответов.</summary>

Дерево и ансамбли дадут почти 1,0: правило выражается деревом точно.

</details>

<details>
<summary>Задайте <code>max_depth=1</code>.</summary>

Останется один вопрос — о подписке или днях; качество заметно упадёт.

</details>

<details>
<summary>Добавьте признак-копию <code>days</code> и посчитайте важность.</summary>

Важность разделится между копиями, и каждая покажется менее важной.

</details>

## Ошибки новичка

- ❌ Дерево без ограничения глубины как итоговая модель.
- ❌ Считать `feature_importances_` леса истиной: она завышает признаки с большим числом значений.
- ❌ Масштабировать признаки и ждать улучшения.
- ❌ Ждать от дерева экстраполяции.

## Итоги

- Дерево — читаемые пороги и «и/или».
- Один большой ствол переобучается, ансамбли устойчивее.
- Лес усредняет, бустинг исправляет.
- Важность проверяют перестановкой на тесте.

**Дальше:** часто ответов нет вовсе, а понять устройство покупателей нужно — [модуль 07](../07-unsupervised-learning/overview.ru.md). Настройки бустинга — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Алгоритмы: деревья](../../../algorithms/overview.ru.md)

## Источники

- [scikit-learn: Decision Trees](https://scikit-learn.org/stable/modules/tree.html)
- [scikit-learn: Ensembles](https://scikit-learn.org/stable/modules/ensemble.html)
- [scikit-learn: Permutation importance](https://scikit-learn.org/stable/modules/permutation_importance.html)
