---
title: "Оценка моделей: базовая теория"
lang: ru
track: machine-learning
kind: module
doc: basics
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Оценка моделей: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-what-is-machine-learning/overview.ru.md), [модуль 04](../04-linear-models/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

«Лавка чая» ищет мошеннические заказы. Модель отчитывается: 98% верных ответов. Директор доволен, а мошенники проходят: отвечая «честный» всегда, можно получить те же 98%.

К концу модуля читатель может прочитать матрицу ошибок, выбрать порог по цене ошибок, применить кросс-валидацию и увидеть переобучение.

## Модель: охранник на входе

Охранник может ошибиться двумя способами: задержать честного или пропустить вора. Задерживая всех, он поймает каждого вора и разгонит покупателей. Не задерживая никого, не обидит никого и не поймает никого. Настройка строгости — это порог.

```mermaid
flowchart LR
  P["model: probability"] --> T{"above threshold?"}
  T -->|yes| F["flagged: TP or FP"]
  T -->|no| H["passed: TN or FN"]
```

## Основные понятия

Для двух классов каждый ответ попадает в одну из четырёх клеток **матрицы ошибок** (confusion matrix):

| | Отмечен | Не отмечен |
|---|---|---|
| **Мошенник** | TP — пойман | FN — пропущен |
| **Честный** | FP — ложная тревога | TN — прошёл |

**Accuracy** — доля верных ответов, `(TP + TN) / всех`.

**Precision** (точность) — доля настоящих мошенников среди отмеченных: можно ли верить тревоге.

**Recall** (полнота) — доля пойманных среди всех мошенников: сколько не упущено.

**ROC AUC** — вероятность, что случайный положительный объект получит оценку выше случайного отрицательного. 0,5 — гадание, 1 — идеальное упорядочивание. От порога не зависит.

**Кросс-валидация** — данные делят на `k` частей и `k` раз обучают на всех, кроме одной, проверяя на ней. Получается `k` оценок: видно и среднее, и разброс.

**Переобучение** — на обучении хорошо, на проверке плохо. **Недообучение** — плохо и там и там.

## Редкий класс и порог

Пропущенный мошенник стоит 20, ложная тревога (звонок покупателю) — 1.

```python
import numpy as np
from sklearn.dummy import DummyClassifier
from sklearn.linear_model import LogisticRegression
from sklearn.metrics import confusion_matrix, precision_score, recall_score, roc_auc_score
from sklearn.model_selection import train_test_split

# Fraud: about 2% of orders
rng = np.random.default_rng(3)
n = 20000
amount = rng.exponential(30, n)
new_account = (rng.random(n) < 0.2).astype(int)
p = 1 / (1 + np.exp(-(-5.5 + 0.02 * amount + 2.0 * new_account)))
fraud = (rng.random(n) < p).astype(int)
X = np.column_stack([amount, new_account])
X_tr, X_te, y_tr, y_te = train_test_split(X, fraud, test_size=0.5, random_state=0, stratify=fraud)

print(f"share of fraud in test: {y_te.mean():.3f}")
dummy = DummyClassifier().fit(X_tr, y_tr)
print(f"always 'honest': accuracy {dummy.score(X_te, y_te):.3f}, recall {recall_score(y_te, dummy.predict(X_te)):.2f}")

model = LogisticRegression().fit(X_tr, y_tr)
proba = model.predict_proba(X_te)[:, 1]
print(f"ROC AUC: {roc_auc_score(y_te, proba):.3f}")
for threshold in (0.5, 0.1, 0.03):
    pred = proba >= threshold
    tn, fp, fn, tp = confusion_matrix(y_te, pred).ravel()
    print(f"threshold {threshold:<4}: tp={tp:4} fp={fp:5} fn={fn:4} precision={precision_score(y_te, pred):.2f} "
          f"recall={recall_score(y_te, pred):.2f} cost={20 * fn + 1 * fp}")
```

```text
share of fraud in test: 0.021
always 'honest': accuracy 0.980, recall 0.00
ROC AUC: 0.825
threshold 0.5 : tp=   8 fp=    0 fn= 197 precision=1.00 recall=0.04 cost=3940
threshold 0.1 : tp=  61 fp=  198 fn= 144 precision=0.24 recall=0.30 cost=3078
threshold 0.03: tp= 142 fp= 2071 fn=  63 precision=0.06 recall=0.69 cost=3331
```

Разбор:

- Всегда «честный»: 98% верных и ни одного пойманного.
- ROC AUC 0,825: модель неплохо упорядочивает заказы по подозрительности, хотя при пороге 0,5 это незаметно — отмечено всего 8.
- Порог 0,1: поймано 61, ложных 198. Порог 0,03: поймано 142, но ложных уже 2071.
- Полнота растёт, точность падает — они меняются в противоположные стороны.
- Наименьшая суммарная цена из трёх — при 0,1. Другая цена звонка дала бы другой порог.

Порог — это решение бизнеса, а не свойство модели. Выбирать его нужно на проверочной части, а не на финальном тесте.

## Переобучение и выбор сложности

Зависимость плавная, точек всего 30. Модели различаются степенью многочлена: чем она выше, тем извилистее кривая.

```python
import numpy as np
from sklearn.linear_model import LinearRegression
from sklearn.model_selection import KFold, cross_val_score
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import PolynomialFeatures, StandardScaler

# Noisy smooth dependence, few points
rng = np.random.default_rng(4)
x = rng.uniform(-3, 3, 30).reshape(-1, 1)
y = np.sin(x[:, 0]) + rng.normal(0, 0.3, 30)
folds = KFold(n_splits=5, shuffle=True, random_state=0)

print("degree  train MSE  cv MSE")
for degree in (1, 3, 5, 15):
    model = make_pipeline(PolynomialFeatures(degree), StandardScaler(), LinearRegression())
    train = np.mean((model.fit(x, y).predict(x) - y) ** 2)
    cv = -cross_val_score(model, x, y, cv=folds, scoring="neg_mean_squared_error")
    print(f"{degree:6}  {train:9.3f}  {cv.mean():.3f}")
```

```text
degree  train MSE  cv MSE
     1      0.185  0.202
     3      0.054  0.071
     5      0.054  0.084
    15      0.046  2684.781
```

Разбор:

- Степень 1 (прямая): ошибка велика и на обучении, и на проверке — недообучение.
- Степень 3: ошибка проверки минимальна.
- Степени 5 и 15: на обучающих точках не хуже или лучше, на проверке — хуже, а при 15 катастрофически: между точками кривая улетает.
- Ошибка на обучении с ростом сложности только падает, поэтому по ней выбирать модель нельзя.

## Какую метрику взять

| Задача | Метрика |
|---|---|
| классы примерно равны, ошибки равноценны | accuracy |
| редкий класс | precision и recall, площадь под PR-кривой |
| сравнить способность упорядочивать | ROC AUC |
| нужны честные вероятности | log loss, Brier score |
| регрессия, ошибки в понятных единицах | MAE |
| регрессия, крупные промахи недопустимы | RMSE |

## Когда что использовать

Много данных — одно разбиение на обучение, проверку и тест. Мало — кросс-валидация. Данные во времени — проверка на более позднем периоде.

## Попробуйте сами

<details>
<summary>Сделайте пропуск мошенника в 200 раз дороже ложной тревоги.</summary>

Самым выгодным станет порог 0,03: лучше много звонить, чем пропускать.

</details>

<details>
<summary>Увеличьте число точек во втором примере до 3000.</summary>

Разница между обучением и проверкой почти исчезнет даже для степени 15: данных много, переобучиться трудно.

</details>

<details>
<summary>Уберите <code>shuffle=True</code> из <code>KFold</code>.</summary>

Здесь `x` не отсортирован, и оценки изменятся немного; на отсортированных данных части оказались бы из разных областей, и ошибка проверки резко выросла бы.

</details>

## Ошибки новичка

- ❌ Accuracy при редком классе.
- ❌ Выбирать модель и порог по тесту.
- ❌ Сообщать одно число без разброса.
- ❌ Считать 0,5 естественным порогом.

## Итоги

- Четыре клетки матрицы объясняют все метрики классификации.
- Порог задаёт цена ошибок.
- Выбор модели — по проверке, не по обучению.
- Тест используют один раз, в конце.

**Дальше:** линейная модель видит только прямые границы — [модуль 06](../06-trees-and-ensembles/overview.ru.md). PR-кривые и калибровка — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Что такое машинное обучение](../01-what-is-machine-learning/overview.ru.md)

## Источники

- [scikit-learn: Metrics and scoring](https://scikit-learn.org/stable/modules/model_evaluation.html)
- [scikit-learn: Cross-validation](https://scikit-learn.org/stable/modules/cross_validation.html)
- [Google ML Crash Course: Classification](https://developers.google.com/machine-learning/crash-course/classification)
