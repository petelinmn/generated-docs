---
title: "Квиз: Оценка моделей"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Квиз: Оценка моделей

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое recall?

- A) доля верных среди отмеченных
- B) доля пойманных среди всех положительных
- C) доля верных ответов
- D) площадь под кривой

<details><summary>Ответ</summary>

**B.** Вариант A — precision.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Порог снизили. Что обычно происходит с recall?

<details><summary>Ответ</summary>

Растёт.

</details>

## 3. 🟢 2% положительных, accuracy 98%. Достижение?

<details><summary>Ответ</summary>

Нет: столько даёт ответ «нет».

</details>

## 4. 🟢 Сколько раз обучается модель при 5-кратной кросс-валидации?

<details><summary>Ответ</summary>

Пять.

</details>

## 5. 🟡 TP=60, FP=40, FN=20. Precision и recall?

<details><summary>Ответ</summary>

0,60 и 0,75.

</details>

## 6. 🟡 Обучение 0,046, проверка 2684. Что это?

<details><summary>Ответ</summary>

Сильное переобучение.

</details>

## 7. 🟡 Какое разбиение для нескольких заказов одного покупателя?

<details><summary>Ответ</summary>

Групповое.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: порог подобран на тесте и там же измерено качество

<details><summary>Ответ</summary>

Оценка завышена.

</details>

## 9. 🔴 Меняется ли ROC AUC, если все оценки возвести в квадрат?

<details><summary>Ответ</summary>

Нет (для неотрицательных): порядок сохраняется.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Модель A: 0,91, модель B: 0,92 на 100 примерах. Что сказать?

<details><summary>Ключевые пункты ответа</summary>

- разница меньше неопределённости;
- сравнить на тех же разбиениях, собрать больше данных.

</details>
