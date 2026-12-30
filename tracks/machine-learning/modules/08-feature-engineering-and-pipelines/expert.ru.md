---
title: "Признаки и конвейеры: экспертная теория"
lang: ru
track: machine-learning
kind: module
doc: expert
slug: 08-feature-engineering-and-pipelines
part: 2
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Признаки и конвейеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Согласованность обучения и работы

Расхождение расчёта признаков (training–serving skew) — частая причина, по которой модель хуже в работе. Лекарство — один код для обоих путей и запись признаков в момент предсказания.

## Агрегаты без утечки

Для каждой строки агрегат считают по событиям строго раньше её момента (`merge_asof`, оконные функции с границей).

## Как работает поиск

`GridSearchCV` клонирует конвейер для каждого сочетания и каждой части, затем (при `refit=True`) обучает лучший на всех обучающих данных. Число обучений — сочетания × части + 1.

## Выход в DataFrame

`set_output(transform="pandas")` сохраняет имена столбцов между шагами.

## Подвохи

- `best_score_` оптимистичен: по нему выбирали.
- Параметр `C` логистической регрессии устарел с 1.10, в сетке используют `alpha`.
- Лучшее значение на краю сетки — сетку надо расширить.
- `FunctionTransformer` не проверяет, что столбцы те же.
- Случайные части при временных признаках дают утечку.

## Компромиссы

Много признаков повышает шанс найти сигнал и переобучиться, удорожает поддержку.

## Code review

Плохо:

```python
df["avg"] = df.groupby("customer")["total"].transform("mean")
X_train, X_test = train_test_split(df)
```

Замечания: среднее включает будущие заказы и тестовые строки.

Лучше:

```python
df = df.sort_values("date")
df["avg_before"] = df.groupby("customer")["total"].transform(lambda s: s.shift().expanding().mean())
```

## Чек-лист code review

- Доступен ли каждый признак в момент предсказания?
- Вся ли подготовка внутри конвейера?
- Где выбирались настройки?
- Не на краю ли лучшее значение?

## Вопросы с собеседований

**1. Зачем конвейер?**

<details><summary>Ответ</summary>

Одинаковая обработка и отсутствие утечки.

</details>

**2. Параметр против гиперпараметра?**

<details><summary>Ответ</summary>

Обучается против задаётся заранее.

</details>

**3. Как назвать параметр шага?**

<details><summary>Ответ</summary>

`step__param`.

</details>

**4. Сетка или случайный поиск?**

<details><summary>Ответ</summary>

Случайный эффективнее при многих параметрах.

</details>

**5. Как кодировать час суток?**

<details><summary>Ответ</summary>

Синус и косинус или категории.

</details>

**6. Что такое training–serving skew?**

<details><summary>Ответ</summary>

Разный расчёт признаков при обучении и работе.

</details>

**7. Почему `best_score_` завышен?**

<details><summary>Ответ</summary>

По нему выбирали.

</details>

**8. Как считать агрегаты по истории?**

<details><summary>Ответ</summary>

Только по прошлому.

</details>

**9. Нужны ли признаки нейросетям и деревьям?**

<details><summary>Ответ</summary>

Да, но другие преобразования.

</details>

**10. Зачем `refit`?**

<details><summary>Ответ</summary>

Обучить лучший вариант на всех данных.

</details>

**11. Где искать идеи признаков?**

<details><summary>Ответ</summary>

В предметной области и ошибках модели.

</details>

## Шпаргалка

- Признаки → `ColumnTransformer` → `Pipeline` → `GridSearchCV`.

## Связанные материалы

- [Подготовка данных](../03-data-preparation/overview.ru.md)

## Источники

- [scikit-learn: set_output](https://scikit-learn.org/stable/auto_examples/miscellaneous/plot_set_output.html)
- [pandas: merge_asof](https://pandas.pydata.org/docs/reference/api/pandas.merge_asof.html)
