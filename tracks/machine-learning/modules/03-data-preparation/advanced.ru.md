---
title: "Подготовка данных: продвинутая теория"
lang: ru
track: machine-learning
kind: module
doc: advanced
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Подготовка данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Почему пропущено

| Механизм | Смысл |
|---|---|
| MCAR | случайно, ни от чего не зависит |
| MAR | зависит от других наблюдаемых столбцов |
| MNAR | зависит от самого пропущенного значения |

При MNAR (доход не указывают те, у кого он высок) заполнение искажает; помогает флаг пропуска.

## Разные столбцы — разная обработка

```python
prepare = ColumnTransformer([
    ("num", make_pipeline(SimpleImputer(strategy="median"), StandardScaler()), ["age", "basket"]),
    ("cat", OneHotEncoder(handle_unknown="ignore"), ["city"]),
])
model = make_pipeline(prepare, LogisticRegression())
```

## Даты

Из даты извлекают то, что повторяется или измеряет расстояние: день недели, месяц, дни с прошлого события. Периодические величины кодируют синусом и косинусом, чтобы декабрь был рядом с январём.

## Тексты

Простой путь — частоты слов (`TfidfVectorizer`); сложный — векторы из готовой модели ([LLM](../../../llm/overview.ru.md)).

## Дубликаты и группы

Одинаковые строки и несколько строк одного покупателя не должны оказаться по разные стороны разбиения.

## Лучшие практики

- Проверять схему и диапазоны при каждой загрузке.
- Хранить конвейер вместе с моделью.

## Частые ошибки

- ❌ Считать `0` и пропуск одним и тем же.
- ❌ Кодировать по цели без внутренней кросс-валидации.

## Связанные материалы

- [Признаки и конвейеры](../08-feature-engineering-and-pipelines/overview.ru.md)

## Источники

- [scikit-learn: ColumnTransformer](https://scikit-learn.org/stable/modules/compose.html)
- [scikit-learn: TargetEncoder](https://scikit-learn.org/stable/modules/preprocessing.html#target-encoder)
