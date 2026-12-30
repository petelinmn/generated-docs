---
title: "Квиз: Линейные модели"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 04-linear-models
part: 1
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Квиз: Линейные модели

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что предсказывает линейная регрессия?

- A) класс
- B) число
- C) группу без ответов
- D) порядок

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает сигмоида в логистической регрессии?

<details><summary>Ответ</summary>

Переводит сумму в вероятность.

</details>

## 3. 🟢 Что значит вес −0,05 у «дней молчания»?

<details><summary>Ответ</summary>

Чем дольше молчание, тем ниже оценка.

</details>

## 4. 🟢 Зачем регуляризация?

<details><summary>Ответ</summary>

Сдержать веса и переобучение.

</details>

## 5. 🟡 Какая регуляризация обнуляет веса?

<details><summary>Ответ</summary>

L1 (lasso).

</details>

## 6. 🟡 Почему MSE не упала ниже ~7?

<details><summary>Ответ</summary>

В данных есть шум.

</details>

## 7. 🟡 `alpha` увеличили. Что с весами?

<details><summary>Ответ</summary>

Станут меньше.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: веса немасштабированных «возраст» и «доход» сравнивают по величине

<details><summary>Ответ</summary>

Единицы разные, сравнение бессмысленно.

</details>

## 9. 🔴 Что будет при идеально разделимых классах без регуляризации?

<details><summary>Ответ</summary>

Веса растут без предела.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Два почти одинаковых признака. Что с моделью?

<details><summary>Ключевые пункты ответа</summary>

- предсказания почти те же;
- веса неустойчивы, объяснения ненадёжны;
- убрать один или регуляризовать.

</details>
