---
title: "Оценка моделей: экспертная теория"
lang: ru
track: machine-learning
kind: module
doc: expert
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Оценка моделей: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Вложенная кросс-валидация

Подбор настроек и оценка на одних и тех же частях завышают результат. Внутренний цикл выбирает настройки, внешний оценивает весь процесс выбора:

```python
cross_val_score(GridSearchCV(model, grid, cv=3), X, y, cv=5)
```

## Неопределённость метрики

Для доли `p` на `n` примерах стандартная ошибка около `√(p(1−p)/n)`: при `p = 0.9`, `n = 100` это 0,03. Интервалы получают бутстрепом по тестовой выборке. Оценки разных частей кросс-валидации зависимы, и их разброс недооценивает неопределённость.

## Сравнение моделей

Сравнивают на одних и тех же разбиениях и смотрят попарные разности.

## Метрики и оптимизация

Модель обучается на одной функции (log loss), а отбирается по другой (бизнес-цене). Это нормально, пока выбор делается на проверке.

## Подвохи

- ROC AUC может быть высоким при бесполезной точности на редком классе.
- AUC не меняется от монотонного преобразования оценок, то есть не говорит о калибровке.
- `cross_val_score` с целым `cv` для классификатора использует стратификацию без перемешивания.
- `scoring="neg_mean_squared_error"` отрицателен намеренно.
- Подгонка к публичной тестовой выборке случается и без злого умысла.

## Компромиссы

Одна метрика удобна для автоматического выбора, набор метрик честнее. Офлайн-оценка дешевле, A/B-тест показывает настоящий эффект.

## Code review

Плохо:

```python
X_res, y_res = oversample(X, y)
scores = cross_val_score(model, X_res, y_res, scoring="accuracy")
print(scores.max())
```

Замечания: копии по обе стороны разбиения; accuracy; выбран лучший из результатов.

Лучше: передискретизацию внутрь конвейера `imblearn` или `class_weight`; метрика `average_precision`; сообщать среднее и разброс.

## Чек-лист code review

- Соответствует ли метрика цене ошибок?
- Разбиение повторяет реальное применение?
- Тест не участвовал в выборе?
- Есть ли разброс и базовое решение?

## Вопросы с собеседований

**1. Precision против recall?**

<details><summary>Ответ</summary>

Доля верных тревог против доли пойманных.

</details>

**2. Когда accuracy обманывает?**

<details><summary>Ответ</summary>

При несбалансированных классах.

</details>

**3. Что показывает ROC AUC?**

<details><summary>Ответ</summary>

Качество упорядочивания.

</details>

**4. Зачем кросс-валидация?**

<details><summary>Ответ</summary>

Устойчивее оценка и видно разброс.

</details>

**5. Признаки переобучения?**

<details><summary>Ответ</summary>

Разрыв между обучением и проверкой.

</details>

**6. Что делать при переобучении?**

<details><summary>Ответ</summary>

Больше данных, проще модель, регуляризация.

</details>

**7. Как выбрать порог?**

<details><summary>Ответ</summary>

По цене ошибок на проверочных данных.

</details>

**8. Что такое F1?**

<details><summary>Ответ</summary>

Гармоническое среднее precision и recall.

</details>

**9. Что такое калибровка?**

<details><summary>Ответ</summary>

Соответствие оценок настоящим долям.

</details>

**10. Зачем вложенная кросс-валидация?**

<details><summary>Ответ</summary>

Честно оценить подбор настроек.

</details>

**11. Как проверять временные данные?**

<details><summary>Ответ</summary>

Обучать на прошлом, проверять на будущем.

</details>

## Шпаргалка

- Редкий класс → PR; порог → по цене; выбор → CV; тест → один раз.

## Связанные материалы

- [Деревья и ансамбли](../06-trees-and-ensembles/overview.ru.md)

## Источники

- [scikit-learn: Nested cross-validation](https://scikit-learn.org/stable/auto_examples/model_selection/plot_nested_cross_validation_iris.html)
- [scikit-learn: Precision-Recall](https://scikit-learn.org/stable/auto_examples/model_selection/plot_precision_recall.html)
