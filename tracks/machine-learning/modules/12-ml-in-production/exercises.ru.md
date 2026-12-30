---
title: "Упражнения: ML в эксплуатации"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 12-ml-in-production
part: 3
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# Упражнения: ML в эксплуатации

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Паспорт

**Задача:** добавить в паспорт дату обучения и число строк.

**Ожидаемый результат:** два новых поля.

<details><summary>Подсказка</summary>

Дату передавать параметром, чтобы результат был воспроизводим.

</details>

<details><summary>Решение</summary>

```python
card |= {"trained_on": "2026-03-01", "rows": len(X)}
(folder / "card.json").write_text(json.dumps(card))
```

</details>

## 2. 🟡 Проверка входа

**Задача:** функция, отклоняющая отрицательные дни и пропуски.

**Ожидаемый результат:** список ошибок.

<details><summary>Подсказка</summary>

`math.isnan`.

</details>

<details><summary>Решение</summary>

```python
import math

def validate(row):
    errors = []
    for name in ("orders", "days"):
        value = row.get(name)
        if value is None or math.isnan(value):
            errors.append(f"{name}: missing")
        elif value < 0:
            errors.append(f"{name}: negative")
    return errors

print(validate({"orders": 2, "days": -1}))
```

</details>

## 3. 🔴 Сигнал о дрейфе

**Задача:** функция, возвращающая `ok`, `watch` или `alert` по каждому столбцу.

**Ожидаемый результат:** `alert` для вдвое изменившегося.

<details><summary>Подсказка</summary>

Пороги 0,1 и 0,25.

</details>

<details><summary>Решение</summary>

```python
def report(train, new):
    levels = {}
    for i in range(train.shape[1]):
        value = psi(train[:, i], new[:, i])
        levels[i] = "ok" if value < 0.1 else "watch" if value < 0.25 else "alert"
    return levels

a = rng.exponential(30, (5000, 2))
b = np.column_stack([rng.exponential(30, 5000), rng.exponential(60, 5000)])
print(report(a, b))
```

</details>
