---
title: "Рекомендации и временные ряды: экспертная теория"
lang: ru
track: machine-learning
kind: module
doc: expert
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Рекомендации и временные ряды: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Двухэтапные системы

Отбор кандидатов (быстро, из миллионов сотни) → ранжирование (дорогая модель по признакам) → правила бизнеса. Поиск ближайших векторов — приближённый ([OpenSearch](../../../opensearch/overview.ru.md)).

## Смещения

| Смещение | Суть |
|---|---|
| популярности | хиты показывают чаще |
| позиции | верх списка кликают чаще |
| отбора | видим реакцию только на показанное |

## Исследование

Часть показов отдают новому (ε-жадность, бандиты), иначе система не узнает ничего нового.

## Стационарность

Многие классические методы требуют стационарного ряда; тренд и сезонность убирают разностями или моделируют явно. Деревья тренд не экстраполируют — предсказывают разности.

## Подвохи

- Офлайн-метрика не гарантирует онлайн-эффект.
- MAPE не определена при нуле.
- Праздники и акции ломают сезонность.
- Нулевой спрос из-за отсутствия товара — не спрос.

## Компромиссы

Простые методы объяснимы и дёшевы; нейросетевые требуют данных и эксплуатации.

## Code review

Плохо:

```python
df["mean7"] = df["orders"].rolling(7).mean()
train, test = train_test_split(df, shuffle=True)
```

Замечания: среднее включает предсказываемый день; перемешивание.

Лучше:

```python
df["mean7"] = df["orders"].shift(1).rolling(7).mean()
train, test = df.iloc[:-60], df.iloc[-60:]
```

## Чек-лист code review

- Нет ли будущего в признаках?
- Разбиение по времени?
- Есть ли наивное базовое решение?
- Что получит новый пользователь?

## Вопросы с собеседований

**1. Коллаборативная против контентной фильтрации?**

<details><summary>Ответ</summary>

По поведению людей против по свойствам товаров.

</details>

**2. Что такое холодный старт?**

<details><summary>Ответ</summary>

Нет истории.

</details>

**3. Почему item-item удобен?**

<details><summary>Ответ</summary>

Сходство товаров стабильнее и считается заранее.

</details>

**4. Что такое precision@k?**

<details><summary>Ответ</summary>

Доля подходящих среди первых k.

</details>

**5. Как проверять прогноз?**

<details><summary>Ответ</summary>

На более поздних данных.

</details>

**6. Что такое сезонный наивный прогноз?**

<details><summary>Ответ</summary>

Значение прошлого периода.

</details>

**7. Почему деревья плохо ловят тренд?**

<details><summary>Ответ</summary>

Не экстраполируют.

</details>

**8. Что такое неявная обратная связь?**

<details><summary>Ответ</summary>

Действия вместо оценок.

</details>

**9. Как бороться со смещением популярности?**

<details><summary>Ответ</summary>

Нормировать, исследовать, измерять разнообразие.

</details>

**10. Горизонт прогноза и лаги?**

<details><summary>Ответ</summary>

Лаги должны быть известны в момент прогноза.

</details>

**11. Чем плоха MAPE?**

<details><summary>Ответ</summary>

Ноль и несимметричность.

</details>

## Шпаргалка

- Рекомендации: популярное → item-item. Ряд: наивный → лаги → проверка на будущем.

## Связанные материалы

- [ML в эксплуатации](../12-ml-in-production/overview.ru.md)

## Источники

- [Google: Candidate generation](https://developers.google.com/machine-learning/recommendation/overview/candidate-generation)
- [scikit-learn: Lagged features](https://scikit-learn.org/stable/auto_examples/applications/plot_time_series_lagged_features.html)
