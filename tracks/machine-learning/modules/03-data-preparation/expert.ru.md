---
title: "Подготовка данных: экспертная теория"
lang: ru
track: machine-learning
kind: module
doc: expert
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Подготовка данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Виды утечек

| Вид | Пример |
|---|---|
| подготовка по всем данным | масштаб, отбор признаков |
| признак из будущего | «дата закрытия счёта» |
| следствие цели | «скидка за отток» |
| дубликаты | один объект в обеих частях |
| время | обучение на более поздних данных |

Признак утечки — неправдоподобно высокое качество и один признак с огромным весом.

## Высокая кардинальность

`OneHotEncoder(min_frequency=…)` объединяет редкие значения. `FeatureHasher` ограничивает число столбцов ценой коллизий. `TargetEncoder` использует внутреннее перекрёстное кодирование в `fit_transform`.

## Разрежённые матрицы

One-hot по умолчанию возвращает sparse-матрицу; не всякий шаг её принимает, а центрирование разрушило бы разрежённость.

## Подвохи

- `fit_transform` на тесте — тихая ошибка.
- `LabelEncoder` предназначен для целевой переменной.
- Столбец из чисел со строкой читается как строки.
- Сравнение `df["x"] == np.nan` всегда ложно.
- Порядок столбцов при предсказании важен, если не передавать `DataFrame`.

## Компромиссы

Удалять строки проще, заполнять — сохраняет данные; модели на деревьях вроде `HistGradientBoosting` принимают пропуски без заполнения.

## Code review

Плохо:

```python
df = df.dropna()
X = StandardScaler().fit_transform(df.drop(columns="y"))
X_train, X_test, y_train, y_test = train_test_split(X, df["y"])
```

Замечания: теряются строки; масштаб по всем данным; преобразование нельзя повторить при предсказании.

Лучше:

```python
X_train, X_test, y_train, y_test = train_test_split(df.drop(columns="y"), df["y"], random_state=0)
model = make_pipeline(SimpleImputer(strategy="median"), StandardScaler(), LogisticRegression())
model.fit(X_train, y_train)
```

## Чек-лист code review

- Всё ли `fit` только на обучении?
- Нет ли признаков из будущего?
- Что будет с новой категорией и пропуском?
- Одинакова ли подготовка при обучении и работе?

## Вопросы с собеседований

**1. Что такое утечка?**

<details><summary>Ответ</summary>

Информация, недоступная при предсказании, попала в обучение.

</details>

**2. Как заполнять пропуски?**

<details><summary>Ответ</summary>

Зависит от причины; медиана и флаг — разумное начало.

</details>

**3. One-hot против порядковых номеров?**

<details><summary>Ответ</summary>

Номера вводят ложный порядок.

</details>

**4. Когда масштаб не нужен?**

<details><summary>Ответ</summary>

Для деревьев.

</details>

**5. Что делает `fit`, а что `transform`?**

<details><summary>Ответ</summary>

Запоминает параметры; применяет их.

</details>

**6. Что делать с выбросом?**

<details><summary>Ответ</summary>

Выяснить, ошибка ли это; затем исправить, ограничить или оставить.

</details>

**7. Что такое MNAR?**

<details><summary>Ответ</summary>

Пропуск зависит от самого значения.

</details>

**8. Как кодировать тысячу городов?**

<details><summary>Ответ</summary>

Объединить редкие, хеширование или кодирование по цели.

</details>

**9. Зачем конвейер?**

<details><summary>Ответ</summary>

Одинаковая подготовка и защита от утечки.

</details>

**10. Как заподозрить утечку?**

<details><summary>Ответ</summary>

Слишком хорошее качество, один доминирующий признак.

</details>

**11. Как обработать новую категорию?**

<details><summary>Ответ</summary>

`handle_unknown`.

</details>

## Шпаргалка

- Осмотр → разбиение → конвейер → `fit` на train.

## Связанные материалы

- [Оценка моделей](../05-model-evaluation/overview.ru.md)

## Источники

- [scikit-learn: OneHotEncoder](https://scikit-learn.org/stable/modules/generated/sklearn.preprocessing.OneHotEncoder.html)
- [pandas: Missing data](https://pandas.pydata.org/docs/user_guide/missing_data.html)
