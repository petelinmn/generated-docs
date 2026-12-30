---
title: "Упражнения: Признаки и конвейеры"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 08-feature-engineering-and-pipelines
part: 2
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Упражнения: Признаки и конвейеры

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Признак выходного

**Задача:** заменить день недели признаком `weekend`.

**Ожидаемый результат:** качество около 0,77.

<details><summary>Подсказка</summary>

`day_of_week >= 5`.

</details>

<details><summary>Решение</summary>

```python
def add_weekend(frame):
    return frame.assign(weekend=(frame["first_order"].dt.day_of_week >= 5).astype(int))

model = Pipeline([
    ("parts", FunctionTransformer(add_weekend)),
    ("prepare", ColumnTransformer([("num", StandardScaler(), ["basket", "weekend"])])),
    ("model", LogisticRegression()),
]).fit(X_tr, y_tr)
print(round(model.score(X_te, y_te), 3))
```

</details>

## 2. 🟡 Результаты поиска

**Задача:** вывести среднюю оценку и разброс для каждого `alpha`.

**Ожидаемый результат:** пять строк.

<details><summary>Подсказка</summary>

`cv_results_`.

</details>

<details><summary>Решение</summary>

```python
r = search.cv_results_
for params, mean, std in zip(r["params"], r["mean_test_score"], r["std_test_score"]):
    print(params["model__alpha"], round(mean, 3), round(std, 3))
```

</details>

## 3. 🔴 Агрегат без утечки

**Задача:** для каждого заказа посчитать число прошлых заказов того же клиента.

**Ожидаемый результат:** 0 для первого заказа.

<details><summary>Подсказка</summary>

`cumcount` после сортировки.

</details>

<details><summary>Решение</summary>

```python
orders = pd.DataFrame({"customer": [1, 2, 1, 1], "date": pd.to_datetime(["2026-03-01", "2026-03-02", "2026-03-05", "2026-04-01"])})
orders = orders.sort_values("date")
orders["previous"] = orders.groupby("customer").cumcount()
print(orders["previous"].tolist())  # [0, 0, 1, 2]
```

</details>
