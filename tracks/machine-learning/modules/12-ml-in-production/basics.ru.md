---
title: "ML в эксплуатации: базовая теория"
lang: ru
track: machine-learning
kind: module
doc: basics
slug: 12-ml-in-production
part: 3
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# ML в эксплуатации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 08](../08-feature-engineering-and-pipelines/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Модель «Лавки чая» работает на ноутбуке аналитика. Через месяц никто не помнит, на каких данных она обучена, сервер с другой версией библиотеки не может её загрузить, а покупатели стали вести себя иначе.

К концу модуля читатель может сохранить модель с паспортом, выбрать способ выдачи и измерить, изменились ли входные данные.

## Модель

Модель похожа на скоропортящийся товар: у неё есть состав (код и данные), дата изготовления и срок годности, который неизвестен заранее, — за ним следят.

```mermaid
flowchart LR
  D["data"] --> T["train"] --> R["registry: model + card"] --> S["serve"] --> M["monitor"]
  M -->|drift or worse metrics| T
```

## Основные понятия

**Артефакт** — файл обученной модели.

**Паспорт модели** (model card) — описание: версии библиотек, данные, признаки, метрики, назначение.

**Пакетная выдача** — предсказания для всех разом по расписанию. **Онлайн-выдача** — по запросу через сервис.

**Дрейф данных** — распределение входов изменилось. **Дрейф понятия** — изменилась связь входов и ответа.

**PSI** (population stability index) — число, показывающее, насколько доли по корзинам отличаются от обучающих.

## Сохранить и описать

```python
import hashlib, json, tempfile
from pathlib import Path
import numpy as np
import joblib, sklearn
from sklearn.linear_model import LogisticRegression
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import StandardScaler

rng = np.random.default_rng(12)
X = rng.normal([3, 60], [1, 20], (1000, 2))
y = (rng.random(1000) < 1 / (1 + np.exp(-(X[:, 0] - 3) * 2 + (X[:, 1] - 60) / 20))).astype(int)
model = make_pipeline(StandardScaler(), LogisticRegression()).fit(X, y)

folder = Path(tempfile.mkdtemp())
joblib.dump(model, folder / "model.joblib")
card = {
    "sklearn": sklearn.__version__,
    "data_sha256": hashlib.sha256(np.round(X, 6).tobytes() + y.tobytes()).hexdigest()[:12],
    "features": ["orders", "days"],
    "train_accuracy": round(float(model.score(X, y)), 3),
}
(folder / "card.json").write_text(json.dumps(card))
loaded = joblib.load(folder / "model.joblib")
print("same predictions after loading:", bool((loaded.predict(X) == model.predict(X)).all()))
print("files:", sorted(p.name for p in folder.iterdir()))
print("card keys:", list(card))
```

```text
same predictions after loading: True
files: ['card.json', 'model.joblib']
card keys: ['sklearn', 'data_sha256', 'features', 'train_accuracy']
```

Разбор:

- Сохранён весь конвейер: масштабирование вместе с моделью.
- После загрузки предсказания совпали.
- Паспорт хранит версию библиотеки, отпечаток данных и список признаков. Без этого нельзя воспроизвести модель или объяснить её ошибки.

`joblib` и `pickle` при загрузке выполняют произвольный код: чужие файлы не загружают. Модель, сохранённая одной версией scikit-learn, может не работать в другой.

## Заметить изменения

```python
import numpy as np

def psi(expected, actual, bins=10):
    """Population stability index: how far the new distribution moved."""
    edges = np.quantile(expected, np.linspace(0, 1, bins + 1))
    edges[0], edges[-1] = -np.inf, np.inf
    e = np.histogram(expected, edges)[0] / len(expected)
    a = np.histogram(actual, edges)[0] / len(actual)
    a = np.clip(a, 1e-6, None)
    return float(np.sum((a - e) * np.log(a / e)))

rng = np.random.default_rng(13)
train_days = rng.exponential(30, 5000)
print(f"same source:     PSI {psi(train_days, rng.exponential(30, 5000)):.3f}")
print(f"slightly slower: PSI {psi(train_days, rng.exponential(36, 5000)):.3f}")
print(f"new behaviour:   PSI {psi(train_days, rng.exponential(60, 5000)):.3f}")
```

```text
same source:     PSI 0.006
slightly slower: PSI 0.034
new behaviour:   PSI 0.357
```

Разбор:

- Две выборки из одного источника дают почти ноль.
- Небольшое замедление — 0,034.
- Покупатели стали приходить вдвое реже — 0,357.

Распространённое правило: меньше 0,1 — стабильно, 0,1–0,25 — присмотреться, больше 0,25 — разбираться. Это ориентир, а не закон.

Дрейф входов не означает, что модель стала хуже, и наоборот. Настоящее качество видно, когда приходят ответы, — часто с задержкой в недели.

## Выдача: пакет или онлайн

| Критерий | Пакет | Онлайн |
|---|---|---|
| пример | раз в ночь оценить всех покупателей | проверить заказ при оплате |
| задержка | часы | миллисекунды |
| сложность | низкая | сервис, доступность |
| признаки | из хранилища | в момент запроса |

Если можно пакетом — делают пакетом.

## Что отслеживать

Техническое (задержка, ошибки), данные (пропуски, диапазоны, PSI), предсказания (доля положительных), качество после получения ответов, бизнес-показатель.

## Попробуйте сами

<details>
<summary>Измените порядок столбцов на входе загруженной модели.</summary>

С массивом NumPy ошибки не будет, а предсказания станут неверными: порядок нужно проверять самому или подавать `DataFrame` с именами.

</details>

<details>
<summary>Сдвиньте новые данные на 5 дней: <code>train_days + 5</code>.</summary>

PSI заметно вырастет: пропадут малые значения, и первые корзины опустеют.

</details>

<details>
<summary>Возьмите в проверке 100 объектов вместо 5000.</summary>

PSI того же источника станет больше из-за случайности: на малых выборках порог ненадёжен.

</details>

## Ошибки новичка

- ❌ Сохранить только модель без подготовки.
- ❌ Не фиксировать версии.
- ❌ Загружать `pickle` из непроверенного источника.
- ❌ Следить лишь за тем, что сервис отвечает.

## Итоги

- Артефакт плюс паспорт.
- Пакет проще онлайна.
- Дрейф измеряют, качество подтверждают ответами.
- Переобучение — повторяемый процесс с проверкой.

Это последний модуль трека: от постановки задачи до жизни модели в работе. Реестр и безопасный выпуск — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Data engineering](../../../data-engineering/overview.ru.md)

## Источники

- [scikit-learn: Model persistence](https://scikit-learn.org/stable/model_persistence.html)
- [Google: Rules of Machine Learning](https://developers.google.com/machine-learning/guides/rules-of-ml)
- [Model Cards for Model Reporting](https://arxiv.org/abs/1810.03993)
